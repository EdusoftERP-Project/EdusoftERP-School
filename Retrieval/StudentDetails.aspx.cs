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
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Threading;

public partial class RecordRetrieval_StudentDetails : System.Web.UI.Page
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
            Response.Redirect("~/ERPLogin", false);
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
            string Ab = myCookie.Values["Access"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;
            HttpContext.Current.Session["Access"] = Ab;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

        if (!IsPostBack)
        {
            if (Request.QueryString["ReceiptNo"] != null)
            {
                HttpContext.Current.Session["A_M"] = null;
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    if (Request.QueryString["ReceiptNo"] == "0")
                    {
                        var data = Convert.ToString(Session["StudentCode"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
                        // hiddenreceipt.Value = Convert.ToString(Session["ReceiptNo"]);
                        hiddenreceipt.Value = Convert.ToString(Session["StudentCode"]);
                        hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Session["StudentCode"]) + ");", true);
                        HttpContext.Current.Session["A_M"] = Convert.ToString(Request.QueryString["ReceiptNo"]);
                    }
                    else
                    {
                        var data = Convert.ToString(Request.QueryString["ReceiptNo"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
                        hiddenreceipt.Value = Convert.ToString(Request.QueryString["ReceiptNo"]);
                        hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Request.QueryString["ReceiptNo"]) + ");", true);
                    }
                }
            }
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["StudentCode"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:ViewAcadmicyeardetails(" + Convert.ToString(Request.QueryString["StudentCode"]) + ");", true);
                    Session["StudentCode"] = Convert.ToString(Request.QueryString["StudentCode"]);
                }
            }
        }
    }

    //-----------------PrintDocumentsNOC---------------
    [WebMethod]
    public static string getmotiNOC(string student, string Year)
    {
        string moti = "";
        try
        {
            OperationClass moti2 = new OperationClass();
            moti = moti2.ExecuteScalar4Command(string.Format(@"IF EXISTS(select distinct c.student_code,Batch_Code from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and a.division=d.division and a.class_name=b.batch_for and isnull(iscancelled,0)=0 
and a.acadmic_year=b.acadmic_year and a.Acadmic_Year={0} and applicant_type='{1}' and applicant_type in(select distinct convert(varchar, Student_Code) from tblnocdetails
where acadmic_year={0} and ISNULL(issued,0)=1))
begin select 'my_moti' end else begin select 'jaishreeram' end", Year, student));
        }

        catch (Exception e)
        {
            moti = "chalnikal";
        }
        return moti;
    }

    [WebMethod]
    public static string CreateMarksheet(string StudentCode, string Year)
    {
        string strmsg = "Error", strNo = "";
        try
        {
            OperationClass operation = new OperationClass();
            string noc_no = operation.ExecuteScalar4Command(string.Format(@"select noc_no from tblnocdetails where student_code='{0}' and acadmic_year='{1}'", StudentCode, Year));
            RecordRetrieval_StudentDetails hnoc = new RecordRetrieval_StudentDetails();
            hnoc.CreateWordHtmlNoc(StudentCode, noc_no, "NocLetter", "NO OBJECTION CERTIFICATE", Year);
            strmsg = "Success";


        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public string CreateWordHtmlNoc(string studentcode, string strNo, string FileName, string HeaderName, string Year)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = new DataTable();
            dt = operation.GetTable4Command(string.Format(@"select CONVERT (varchar(10), b.created_on, 103) as created_on, b.Student_Code, b.division,b.class,b.noc_no  ,a.Name +' '+ a.Father_Name+' '+a.SurName as name,c.Roll_Number,a.Gender,c.Batch_Code,d.acadmicyear as acadmic_year
from tblnocdetails b , tblstudentmaster a,tbladmissionfeemaster c  ,tblcompanymaster d where b.Student_Code={1} and b.acadmic_year={0}
and a.Student_Code=b.Student_Code
and c.Applicant_type=b.Student_Code
and c.Applicant_type!='new'
 and b.noc_no={2} 
and c.acadmic_year={0}
and b.acadmic_year=d.CompanyCode", Year, studentcode, strNo));

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {


                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear,phonenumber,emailaddress from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");

                string batch = Convert.ToString(dt.Rows[0]["Batch_Code"]);
                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }


                string hisher = "";
                string missmaster = "";
                if (Convert.ToString(dt.Rows[0]["gender"]).ToUpper() == "MALE")
                {
                    hisher = "his";
                    missmaster = "Master";
                }
                else
                {
                    hisher = "her";
                    missmaster = "Mistress";
                }

                sb.Append("<header valign='top'>");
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
                sb.Append(" .test1 {     width: 11em;            padding: 10px;      word-wrap: break-word;       font-size: 20px;    } ");
                sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
                sb.Append("</style>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width: 420 px;background:white;'>");
                sb.Append("<Tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<Td align='right' rowspan='3' style='margin-right:188px; padding-left:10px'>");
                sb.Append("<img style='width:117px; margin:0px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                sb.Append(@"<Td style='text-align:left;margin:0px; '> <font style='font-size:18.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:#147b88;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + " </font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + " </Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt;padding-left: 10px;'>" + "Tel.: " + dtmain.Rows[0]["phonenumber"] + " </Td></Tr>");

                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto; padding-right:15%;'>");
                //sb.Append("<tr><td  style='width:100%; text-align:center;font-weight: bold;' colspan='6'><h1> <u style='color: red;'>" + HeaderName + "</u></h1></td><br/></tr>");
                //sb.Append("<tr style='font-size:12pt;font-weight: bold; '><td style='text-align:left'>NOC. No</td><td style='text-align:left'>:" + Convert.ToString(strNo) + "</td><td></td><td></td><td style='text-align:right'>Date</td><td style='text-align:right width:100px;'>:" + Convert.ToString(date) + "</td></tr>");
                /////sb.Append("<tr><td>-</td><td>-</td><td>-</td><td>-</td><td>Date</td><td>-</td></tr>");

                sb.Append("<tr><td>&emsp;</td></tr>");


                sb.Append("<tr><td style='height:40px;' colspan='3'><br/><br/></td></tr>");
                sb.Append("<tr><td style='font-size:17pt;font-weight: bold; ' colspan='3'>&emsp;&emsp;NOC. No &nbsp;:&nbsp;" + Convert.ToString(strNo) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + " </td></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");


                sb.Append("<tr><td  style='width:100%; text-align:center;font-weight: bold;' colspan='3'><h1> <u style='color: red;'>" + HeaderName + "</u></h1></td><br/></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<div style='text-align: justify;'><tr><td  style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;This is to certify that " + missmaster + "&nbsp;<b class='test1'>" + Convert.ToString(dt.Rows[0]["name"]) + "</b> is a </td></tr>");
                sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;regular student of standard &nbsp;<b>" + Convert.ToString(dt.Rows[0]["class"]) + "</b> and Div. <b>" + Convert.ToString(dt.Rows[0]["division"]) + "</b>. During the </td></tr>");
                sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;academic year<b>" + Convert.ToString(dt.Rows[0]["acadmic_year"]) + "</b> and has been passed / detained </td></tr>");
                sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;</b>in standard &nbsp;<b>" + Convert.ToString(dt.Rows[0]["class"]) + "</b>.</td></tr>");
                sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;We have no objection for " + hisher + " future studies at any other  </td></tr>");
                sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;centre / institution. </td></tr></div>");
                sb.Append("<tr><td style='height:60px;' colspan='3'></td></tr>");
                string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{0}%0AStd/Div%3A{1}+/+{2}%0AAcademic-Year%3A+{3}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["name"], dt.Rows[0]["class"], dt.Rows[0]["division"], dt.Rows[0]["acadmic_year"]);
                sb.Append("<tr><td><img style='width:100px;height:80px;margin-left: 550px; margin-bottom: -60px;' src=\"" + moti2 + "\"/></td><tr/>");
                sb.Append("<tr><td style='font-size:22pt;line-height: 100px; ' colspan='3'>&emsp;&emsp;<b>HeadMistress</b> </td></tr>");
                sb.Append("</Table>");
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
        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
    //-----------------PrintDocumentsNOC==END---------------
    //-----------------PrintDocumentsBC---------------
    [WebMethod]
    public static string getmotiBC(string student, string Year)
    {
        string moti = "";
        try
        {
            OperationClass moti2 = new OperationClass();
            moti = moti2.ExecuteScalar4Command(string.Format(@"IF EXISTS(select distinct Student_Code,b.IsissuedBona 
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode) and convert(varchar,student_code)=applicant_type 
and rtrim(ltrim(a.student_code))={1}  and b.acadmic_year={0} and isnull(IsissuedBona,0)=1 and batch_for=class_name )
begin 
select 'my_moti' end else begin select 'jaishreeram' end", Year, student));
        }

        catch (Exception e)
        {
            moti = "chalnikal";
        }
        return moti;
    }
    //-----------------PrintDocumentsLC---------------
    [WebMethod]
    public static string getmotiLC(string student, string Year)
    {
        string moti = "";
        try
        {
            OperationClass moti2 = new OperationClass();
            moti = moti2.ExecuteScalar4Command(string.Format(@"IF EXISTS(select * from tblleavingcertificatedetails where Acadmic_Year={0} 
and (convert(varchar(50),StudentCode) in (select applicant_type from 
tbladmissionfeemaster where Acadmic_Year={0} and applicant_type ='{1}' and isnull(iscancelled,0)=1 )  ) and Isissued=1)begin 
select 'my_moti' end else begin select 'jaishreeram' end", Year, student));
        }

        catch (Exception e)
        {
            moti = "chalnikal";
        }
        return moti;
    }


    [WebMethod]
    public static List<BusinessEntities> getprintdocument(string studentCode, string AcadmicCode)
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            details = string.Format(@"    select distinct applicant_type 'Student Code',a.logincode, isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.HandicapId
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type 
  and b.acadmic_year=c.companyCode 
  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name  and applicant_type='{1}' and b.acadmic_year=" + AcadmicCode, HttpContext.Current.Session["Year"], studentCode);
            DataTable dt = operation.GetTable4Command(details);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    BusinessEntities buss = new BusinessEntities();
                    //buss._Enqid = Convert.ToInt32(rows["Id"]);
                    buss.strClass = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper();
                    buss.RollNumber = Convert.ToInt32(rows["RN"]);
                    buss.StudentCode = Convert.ToString(rows["Student Code"]);
                    buss.Name = Convert.ToString(rows["Name"]);

                    buss.Confirm = Convert.ToString(rows["division"]);
                    buss.StuSchool = Convert.ToString(rows["std"]);
                    //buss.ParentName = Convert.ToString(rows["BatchCode"]);


                    ilist.Add(buss);
                }
            }
        }



        catch (Exception ex)
        {
        }
        return ilist;
    }
    //-------------------------------bonafied certificate from-----------------------
    [WebMethod]
    public static string CreateBonafiedCertificateForm(string studentcode, string AcadmicCode)
    {
        string strmsg = "Error", words = "", updt = "", upbona = "";
        try
        {
            RecordRetrieval_StudentDetails bona = new RecordRetrieval_StudentDetails();
            OperationClass operation = new OperationClass();
            string type = "";
            string other = "";

            // updt = operation.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set bonafied_type={2} ,IsissuedBona=1 where acadmic_year={0} and applicant_type='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, type));
            type = operation.ExecuteScalar4Command(string.Format(@"select bonafied_type from tbladmissionfeemaster where acadmic_year={0} and applicant_type='{1}' ", AcadmicCode, studentcode));
            if (type != "")
            {
                upbona = operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set bonNo=(select max(bonNo)+1 from tblbonafieddetails) where bonNo=(select max(bonNo) from tblbonafieddetails)"));

                DataTable dt = operation.GetTable4Command(string.Format(@"select distinct f.name+' '+f.father_name+' '+f.surname  as'name',f.class_name,upper(f.division) division,
acadmicyear,f.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Res_Address,
f.Gr_Number,f.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',
f.imagepath,
f.Batch_Code,Roman_Keyword 'class',f.bonafied_type,f.IsissuedBona,a.per_Address,convert(varchar,
f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,
birth_date,(select max(bonNo)+1 from  tblbonafieddetails) No
from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tbladmissionfeemaster f
where convert(varchar(20),a.student_code)=f.applicant_type 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(f.class_name))
 and f.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year 
and c.CompanyCode=b.Acadmic_Year 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) 
and f.division=d.division and a.student_code='{0}' and f.acadmic_year={1}
            ", studentcode, AcadmicCode));

                

                string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Mst." : "Miss";
                string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";
                string heshe = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "He" : "She";

                //string romann = Convert.ToString(dt_Rows.Rows[0]["Class_name"]);
                string romann = Convert.ToString(dt.Rows[0]["Class"]);
                HttpContext.Current.Session["romann"] = romann;
                Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                //DateTime dt1 = DateTime.Parse(Convert.ToString(dt.Rows[0]["Birth_date"]));
                string dates = Convert.ToString(dt.Rows[0]["date"]);
                DateTime dt4 = DateTime.ParseExact(dates, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                words = DateToText(dt4, true);

                if (dt != null)
                    if (dt.Rows.Count > 0)
                    {
                        DataSet ds = new DataSet();
                        ds = new BonafiedCertificate();
                        DataRow dr1 = ds.Tables["BonafiedCertificate"].NewRow();
                        //dr1["No"] = Convert.ToString(dt.Rows[0]["No"]);
                        dr1["No"] = Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"];

                        //dr1["Name"] = MrMrs + ". " + Convert.ToString(dt.Rows[0]["name"]).Trim();
                        dr1["Name"] = Convert.ToString(dt.Rows[0]["name"]).Trim();
                        dr1["AcadmicYear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim();
                        dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                        dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                        dr1["MsMr"] = MrMrs;
                        dr1["RefNo"] = Convert.ToInt32(Convert.ToString(Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"]));
                        // dr1["RefNo"] = Convert.ToInt32(Convert.ToString(Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"]));
                        dr1["birthdate"] = Convert.ToString(dt.Rows[0]["birth_date"]);
                        dr1["birthplace"] = Convert.ToString(dt.Rows[0]["birth_place"]);
                        dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"] == "" ? "0" : dt.Rows[0]["Gr_Number"] == DBNull.Value ? "0" : dt.Rows[0]["Gr_Number"]);
                        // dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"]);
                        dr1["Religion"] = Convert.ToString(dt.Rows[0]["Religion"]).ToUpper();
                        dr1["Caste"] = Convert.ToString(dt.Rows[0]["Caste"]).ToUpper();
                        dr1["DOB"] = Convert.ToString(dt.Rows[0]["Dob"]);
                        dr1["DOBWord"] = words + " ";
                        dr1["HisHer"] = Convert.ToString(hisher);
                        dr1["HeShe"] = Convert.ToString(heshe);
                        dr1["Admission_Date"] = Convert.ToString(dt.Rows[0]["Admission_Date"]);
                        dr1["per_Address"] = Convert.ToString(dt.Rows[0]["per_Address"]);
                        dr1["Total_fee"] = Convert.ToInt32(dt.Rows[0]["Total_fee"]);
                        dr1["imagepath"] = Convert.ToString(dt.Rows[0]["imagepath"]);
                        dr1["Res_Address"] = Convert.ToString(dt.Rows[0]["Res_Address"]);

                        if (romann == "I")
                        {
                            dr1["Standard"] = "First";
                        }
                        if (romann == "II")
                        {
                            dr1["Standard"] = "Second";
                        }
                        if (romann == "III")
                        {
                            dr1["Standard"] = "Third";
                        }
                        if (romann == "IV")
                        {
                            dr1["Standard"] = "Fourth";
                        }
                        if (romann == "V")
                        {
                            dr1["Standard"] = "Fifth";
                        }
                        if (romann == "VI")
                        {
                            dr1["Standard"] = "Sixth";
                        }
                        if (romann == "VII")
                        {
                            dr1["Standard"] = "Senveth";
                        }
                        if (romann == "VIII")
                        {
                            dr1["Standard"] = "Eight";
                        }
                        if (romann == "IX")
                        {
                            dr1["Standard"] = "Ninth";
                        }
                        if (romann == "X")
                        {
                            dr1["Standard"] = "Tenth";
                        }


                        ds.Tables["BonafiedCertificate"].Rows.Add(dr1);
                        HttpContext.Current.Session["BonafiedCertificates"] = ds;

                        DataTable dta = ds.Tables[0];
                        if (dta.Rows.Count > 0)
                        {
                            if (type == "2" || type == "1")
                            {                                
                                bona.createBonafiedCertificateinHtmlLeave(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN", other, type, studentcode, AcadmicCode);
                            }
                            if (type == "3")
                            {                                
                                bona.createBonafiedCertificateinHtmlaadhar(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                            }
                            if (type == "4")
                            {                                
                                bona.createBonafiedCertificateinHtmlother(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN", other);
                            }
                            else
                                bona.createBonafiedCertificateinHtmlLeave(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN", other, type, studentcode, AcadmicCode);
                            //if (type == "4")
                            //{
                            //    operation.createBonafiedCertificateinHtmlAADHAR(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                            //}
                            //if (type == "5")
                            //{
                            //    operation.createBonafiedCertificateinHtmlDomisile(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                            //}

                            operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1 where  no={0}", Convert.ToString(dt.Rows[0]["no"])));
                            //operation.createBonafiedCertificateinHtml(dta, "BonafideCertificate", "Bonafide Certificate");
                        }
                        strmsg = "Success";

                    }
            }
        }
        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Tenth","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth",
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = dt.Year;
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + " " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
    }
    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }
    public void createBonafiedCertificateinHtmlother(DataTable dt, string FileName, string HeaderName, string other)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";


                //      if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                //      {

                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");
                //}
                //      else
                //      {
                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");


                //      }

                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                // sb.Append(" <br/>");
                //   sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri;  width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                  <font style='font-size:12.0pt;text-align:left; font-family:Book Antiqua; marin:0px;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<Td align='right' rowspan='4' style='margin-right:200px; padding-left:20px'>");
                sb.Append("<img style='    width: 70px;margin-left: 42px;  height: 69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<tr><Td style='color:Black; font-size:11.0pt; font-family:Book Antiqua; text-transform: capitalize;padding-left: 10px;'> " + trust.Rows[0]["trust"].ToString().ToLower() + "</Td><tr/><br/>");
                sb.Append(@"<Td style='text-align:left;margin:0px; font-family:Book Antiqua; '> <font style='font-size:16.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:black;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + "</font></Td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //         sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //           <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //       sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //       <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;SANATAN INTERNATIONAL ACADEMY</font></Td>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'> NEAR KAPODRA PATIYA, SWASTIK PARK, VALIA ROAD,</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>  KOSAMDI, ANKLESHWAR, GUJRAT 393001</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; font-family:Book Antiqua; margin-top:0px; text-align:left;  color:black; font-size:11.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + "</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt;padding-left: 34px;'>" + "Tel.:+91-22- 2377 5017" + "</Td></Tr>");

                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; margin-left: 90px;'>");
                //sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'>&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;Date:&nbsp;" + Convert.ToString(date) + " </td></tr>");
                sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date:&nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:13pt;width:100%; text-align:center;font-family:Book Antiqua;    margin-left: -280px;' colspan='4'; ><h3 style='   margin-right: 200px;'> <br/> <br/><u>" + HeaderName + "</u></h></td></tr>");


                //if (Convert.ToString(dt.Rows[0]["imagepath"]) != "")
                //{
                //    if (File.Exists(Convert.ToString(dt.Rows[0]["imagepath"])))
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/> </td> </tr>");

                //    }
                //    else
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //    }
                //}
                //else
                //{
                //    sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //}

                sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
              <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region oldimg

                //                sb.Append(@"<tr rowspan='3'><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px;    padding-bottom: 0%; '>
                //&nbsp;&nbsp;This is to certify that &nbsp; <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;is a bonafide student<br/> &nbsp;&nbsp;of our school. <br/> &nbsp;&nbsp;"
                //                                                + Convert.ToString(dt.Rows[0]["heshe"]) + " &nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) +
                //                                                " (" + Convert.ToString(dt.Rows[0]["Standard"]) + ")&nbsp;in the Academic  Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] +
                //                                                ". </td><td colspan='2' style='width:27%;' align='left'><img style=' width:100px; height:100px;margin-left: -94px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");

                //   sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'> &nbsp; As per our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "  in words is <br/>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ".</td></tr>");



                #endregion oldimg









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                //var addressssss12 = Convert.ToString(dt.Rows[0]["per_Address"]);
                //var str1234 = addressssss12.Split(',');

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + Convert.ToString(dt.Rows[0]["GrNo"]) + ". " + Convert.ToString(dt.Rows[0]["hisher"]) + "</br>" + " present address is &nbsp;" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4' rowspan='2'> </td></tr>");
                //sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td>&nbsp;</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span style='text-decoration: underline;'> " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(other).ToUpper() + "  </span> on parents wish. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=GR+Number%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", dt.Rows[0]["grno"]);
                sb.Append("<td style='margin-top: 50px;font-size:15pt;font-family:Arial;line-height: 25px;width:310px;' colspan='0'>__________&emsp;&emsp;&emsp;&emsp;__________ &emsp;&nbsp;<img style='width: 184px;height: 43px;  margin-bottom: -90px; margin-left: -20px; margin-top: -161px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.Append("<tr><td style='font-size:15pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                sb.Append("</Table>");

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
        }
        catch (Exception d)
        {

        }
    }

    public void createBonafiedCertificateinHtmlLeaveold(DataTable dt, string FileName, string HeaderName, string other, string type, string studentcode, string AcadmicCode)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";



                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri;  width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr>");
                sb.Append("<Td align='right' rowspan='4' style='margin-right:200px; padding-left:20px'>");
                sb.Append("<img style='    width: 70px;margin-left: 0px;  height: 69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<tr><Td style='color:Black; font-size:9pt; font-family:Book Antiqua; text-transform: capitalize;padding-left: 10px;'> " + trust.Rows[0]["trust"].ToString().ToLower() + "</Td><tr/><br/>");
                sb.Append(@"<Td style='text-align:left;margin:0px; font-family:Book Antiqua; '> <font style='font-size:10.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:black;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; font-family:Book Antiqua; margin-top:0px; text-align:left;  color:black; font-size:9.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + "</Td></Tr>");

                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; margin-left: 30px;'>");
                sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date:&nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:13pt;width:100%; text-align:center;font-family:Book Antiqua;    margin-left: -280px;' colspan='4'; ><h4 style='   margin-right: 100px;'> <br/> <br/><u>" + HeaderName + "</u></h4></td></tr>");




                sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
              <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region oldimg




                #endregion oldimg









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + Convert.ToString(dt.Rows[0]["GrNo"]) + ". " + Convert.ToString(dt.Rows[0]["hisher"]) + "</br>" + " present address is  &nbsp;</br>" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                string Isupdate = "2";
                string bonreason = operation.ExecuteScalar4Command(string.Format(@"select bonafied_Reason from tblbonafieddetails where acadmic_year='{0}' and studentCode='{1}' and Bonafied_type='{2}'", Convert.ToInt32(AcadmicCode), studentcode, type));

                if (type != "1")
                {
                    if (Isupdate == "2")
                    {
                        sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(bonreason).ToUpper() + " </span> on parents wish. </u></td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");

                    }

                }
                else
                {
                    sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > LEAVING CERTIFICATE </span> on parents wish. </u></td></tr>");

                }

                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                string moti2 = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data=GR+Number%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", dt.Rows[0]["grno"]);
                sb.Append("<td style='margin-top: 50px;font-size:15pt;font-family:Arial;line-height: 25px;width:310px;' colspan='0'>__________&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;__________ &emsp;&nbsp;<img style='width: 184px;height: 43px;   margin-bottom: -90px;   margin-left: -120px; margin-top: -25px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.Append("<tr><td style='font-size:15pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                sb.Append("</Table>");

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
        }
        catch (Exception d)
        {

        }
    }


    public void createBonafiedCertificateinHtmlLeave(DataTable dt, string FileName, string HeaderName, string other, string type, string bonreason, string Isupdate)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                //var str1 = strp.Split(' ');
                //string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; /*margin-left: 30px;*/'>");
                sb.Append("<tr><td  style=' font-size:10pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date : &nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Certificate No : " + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:11pt;width:100%; text-align:center;font-family:Book Antiqua;   /* margin-left: -280px;*/' colspan='4'; ><h4 style=' /*  margin-right: 100px;*/'> <br/> <br/><u style='font-size:11pt;'>" + HeaderName + "</u></h4></td></tr>");




                //  sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
                //<b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                //  "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                //  ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region new add
                string input = Convert.ToString(dt.Rows[0]["MsMr"]);
                string inputs = Convert.ToString(dt.Rows[0]["heshe"]);
                sb.AppendFormat("<tr><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;text-align:justify;'>This is to certify that " + char.ToUpper(input[0]) + input.Substring(1).ToLowerInvariant() + " <b>{0}</b> is a bonafide student" +
               " of our school. {1} is studying in Standard <b>{2}({3})</b> in the Academic Year {4}. As per our school record " +
               "{5} date of birth is {6} ({7}).</td></tr>", Convert.ToString(dt.Rows[0]["name"]).ToUpper(), (char.ToUpper(inputs[0]) + inputs.Substring(1).ToLowerInvariant()),
               Convert.ToString(dt.Rows[0]["Std"]).ToUpper(), Convert.ToString(dt.Rows[0]["Standard"]), HttpContext.Current.Session["AcadmicYear"], Convert.ToString(dt.Rows[0]["hisher"]).ToLower(), Convert.ToString(dt.Rows[0]["DOB"]), Convert.ToString(dt.Rows[0]["DOBWord"]));

                #endregion end









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + (Convert.ToString(dt.Rows[0]["GrNo"]) == "0" ? "_____" : Convert.ToString(dt.Rows[0]["GrNo"])) + "." + Convert.ToString(dt.Rows[0]["hisher"]) + "" + " present address is  &nbsp;" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.AppendFormat("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                sb.Append("</tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                if (type != "1")
                {
                    if (Isupdate == "2")
                    {
                        sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(bonreason).ToUpper() + " </span> on parents wish. </u></td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");

                    }

                }
                else
                {
                    sb.AppendFormat("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > <u> LEAVING CERTIFICATE </u> </span> as per the wish of parents </td></tr>");

                }

                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.AppendFormat("<tr>");
                string moti2 = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data=Certificate+No%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", Convert.ToString(dt.Rows[0]["No"]));
                sb.AppendFormat("&emsp;<td style='margin-top: 60px;font-size:15pt;font-family:Arial;line-height: 15px;width:330px;' colspan='0'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;_________&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;__________ &emsp;&nbsp;<img style='width: 225px;height: 43px;   margin-bottom: -100px;   margin-left: -120px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.AppendFormat("<tr><td style='font-size:15pt;line-height: 25px; width:310px; padding-bottom: 1em;' colspan='0'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Principal</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td><br><br>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("</Table>");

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
        }
        catch (Exception d)
        {

        }
    }
    public void createBonafiedCertificateinHtmlaadhar(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster   where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:120px; margin:0px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //               <font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:15.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                <font style='font-size:10.5pt; font-family:Book Antiqua; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(trust) + "</font>" + "<br/><font style='font-size:14pt; font-family:Book Antiqua; font-weight:bolder; marin:0px;color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]).ToUpper() + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;font-family:Book Antiqua; font-size:10.5pt; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //sb.Append("<Td style='word-wrap: break-word; margin-top:0px;font-family:Book Antiqua; font-size:15.5pt; text-align:left;'>&emsp;&emsp;&emsp;&emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td>");
                sb.Append("</td></tr>");
                sb.Append("<td style='height:30px;' colspan='3'></td>");
                sb.Append("<tr><td style='font-size:12pt;font-family:Book Antiqua;font-weight: bold;padding-left:70%; ' colspan='3'>&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + "</td></tr>");

                //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h3> <u>" + HeaderName + "</u></h3><br/></td></tr>");
                //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'>This is to certify that&nbsp;<span style='text-decoration: underline;'><b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b></span>&nbsp;is a bonafide student of this School Studying in std&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + " &nbsp;" + Convert.ToString(dt.Rows[0]["hisher"]) + " G.R.No is&nbsp;<span style='text-decoration: underline;'>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "</span>&nbsp;and D.O.B is" + Convert.ToString(dt.Rows[0]["DOB"]) + ".</td></tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; 'colspan='3'> " + Convert.ToString(dt.Rows[0]["hisher"]) + "&nbsp;persent address is &nbsp;<span style='text-decoration: underline;'>" + Convert.ToString(dt.Rows[0]["per_Address"]) + ".</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");


                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'>This certificate is being issued for <span style='text-decoration: underline;'> AADHAR CARD </span> as per the wish of  the parents. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                // sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='1'>____________&emsp;&nbsp;&nbsp;&nbsp; ___________</td></tr>");
                // sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal</td></tr>");

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px;text-align:left;text-decoration:overline;' colspan='1'>Clerk </u></td>");
                sb.Append("<td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px;text-align:right;text-decoration:overline;' colspan='2'>&nbsp;Principal&nbsp;&nbsp; </u></td></tr>");
                sb.Append("</Table>");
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
        }
        catch (Exception d)
        {

        }
    }

    // ------------- Personal REmark ------------

    [WebMethod]
    public static List<BusinessEntities> getPersonalRemarks(string studentCode, string AcadmicCode)
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            details = string.Format(@"
  select distinct Id,convert(varchar,issuedate,103) as 'Date',issuedate,DATENAME(dw, issuedate) AS [Day], notice,Subject,DATENAME(dw, issuedate) AS [Weekday],isactive Active,
  (select username from tblusermaster where userid='{0}') as 'username'      
  from tblstudentnotice where isactive=1 and 
  (Section=(select distinct Batch_Code from tbladmissionfeemaster where applicant_type=Convert(varchar,{0}) and acadmic_year={2}) 
  or Section in ('ALL','YYY'))
  and  (std=(select distinct Class_Name from tbladmissionfeemaster where applicant_type=Convert(varchar,{1}) and acadmic_year={2})
  or std in ('ALL','YYY'))
	and  (div=(select distinct Division from tbladmissionfeemaster where applicant_type=Convert(varchar,{1}) and acadmic_year={2})
	or div in ('ALL','YYY'))
	and    (student_code=(select distinct Applicant_type from tbladmissionfeemaster where applicant_type=Convert(varchar,{1}) and acadmic_year={2}) 
	or student_code in ('ALL','YYY'))
  and Acadmic_Year=1 order by issuedate,id  desc ", HttpContext.Current.Session["Year"], studentCode, AcadmicCode);
            DataTable dt = operation.GetTable4Command(details);


            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(rows["Active"]) == "1")
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss._EnqDate = Convert.ToString(rows["notice"]);
                        buss.Subject = Convert.ToString(rows["Subject"]);
                        buss.School = Convert.ToString(rows["Weekday"]);
                        buss.Name = Convert.ToString(rows["username"]);
                        ilist.Add(buss);
                    }
                }
            }
        }

        catch (Exception ex)
        {
        }
        return ilist;
    }

    // ------------- Personal REmark End ------------

    //---------------- Attendence ------------------


    #region Commented NK

    //    [WebMethod]
    //    public static List<BusinessEntities> Totalpresent(string studentCode, string AcadmicCode)
    //    {
    //        string strResult = "";
    //        string selectStatement = "";
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();

    //        string jan = "";
    //            //, feb = "february", mar = "march", apr = "april", may = "may", june = "june", july = "july", aug = "august", sep = "september", oct = "october", nov = "november", dec = "december";
    //        BusinessEntities business = new BusinessEntities();
    //        for (int i = 1; i <= 12; i++)
    //        {
    //            if (i == 7)
    //            {
    //                 jan = "july"; 
    //            }
    //            else if (i == 8)
    //            {
    //                jan = "august"; 
    //            }
    //            else if (i == 9)
    //            {
    //                jan = "september";
    //            }
    //            else if (i == 10)
    //            {
    //                jan = "october";
    //            }
    //            else if (i == 11)
    //            {
    //                jan = "november";
    //            }
    //            else if (i == 12)
    //            {
    //                jan = "december";
    //            }
    //            else if (i == 1)
    //            {
    //                jan = "january";
    //            }
    //            else if (i == 2)
    //            {
    //                jan = "february";
    //            }
    //            else if (i == 3)
    //            {
    //                jan = "march";
    //            }
    //            else if (i == 4)
    //            {
    //                jan = "april";
    //            }
    //            else if (i == 5)
    //            {
    //                jan = "may";
    //            }
    //            else if (i == 6)
    //            {
    //                jan = "june";
    //            }

    //            selectStatement = string.Format(@"
    //select count(present) {3} 
    //from tblstudentattendencedetails 
    //where StudentCode={0} and Acadmic_year={1} and Present='P'and AttendenceMonth='{3}'
    //and DATEPART(MM,AttendenceDate)='{2}'
    //group by Present  ", studentCode, AcadmicCode, i, jan);


    //            DataTable dt = opration.GetTable4Command(selectStatement);

    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow row in dt.Rows)
    //                {

    //                    if (i == 7) {
    //                        business.CompanyAddress = Convert.ToString(dt.Rows[0]["july"]).ToString();
    //                    }
    //                    else if (i == 8)
    //                    {
    //                        business.CollgCode = Convert.ToString(dt.Rows[0]["august"]).ToString();
    //                    }
    //                    else if (i == 9)
    //                    {
    //                        business.DD = Convert.ToString(dt.Rows[0]["september"]).ToString();
    //                    }
    //                    else if (i == 10)
    //                    {
    //                        business.FatherMail = Convert.ToString(dt.Rows[0]["october"]).ToString();
    //                    }
    //                    else if (i == 11)
    //                    {
    //                        business.Arrival_AMPM = Convert.ToString(dt.Rows[0]["november"]).ToString();
    //                    }
    //                    else if (i == 12)
    //                    {
    //                        business.Classname = Convert.ToString(dt.Rows[0]["december"]).ToString();
    //                    }
    //                    else if (i == 1)
    //                    {
    //                        business.Expenditure_Type = Convert.ToString(dt.Rows[0]["january"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["january"] );
    //                        //Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i] == "" ? "0" : row[i]);
    //                    }
    //                    else if (i == 2)
    //                    {
    //                        business.EndTime = Convert.ToString(dt.Rows[0]["february"]).ToString();
    //                    }
    //                    else if (i == 3)
    //                    {
    //                        business.Monday = Convert.ToString(dt.Rows[0]["march"]).ToString();
    //                    }
    //                    else if (i == 4)
    //                    {
    //                        business.Tuesday = Convert.ToString(dt.Rows[0]["april"]).ToString();
    //                    }
    //                    else if (i == 5)
    //                    {
    //                        business.Wednesday = Convert.ToString(dt.Rows[0]["may"]).ToString();
    //                    }
    //                    else if (i == 6)
    //                    {
    //                        business.Thursday = Convert.ToString(dt.Rows[0]["june"]).ToString();
    //                    }
    //                    //business.Date = Convert.ToString(row["Date"]);
    //                    //business.Name = Convert.ToString(row["present"]);
    //                    ilist.Add(business);
    //                }

    //            }

    //        }



    ////        string selectStatement = string.Format(@"select count(present) january 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='january'
    ////group by Present   
    ////
    ////select count(present) february 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='february'
    ////group by Present   
    ////
    ////select count(present) march 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='march'
    ////group by Present   
    ////
    ////select count(present) april 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='april'
    ////group by Present   
    ////
    ////select count(present) may 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='may'
    ////group by Present   
    ////
    ////select count(present) june 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='june'
    ////group by Present   
    ////
    ////select count(present) july 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1} and Present='P'and AttendenceMonth='july'
    ////group by Present   
    ////
    ////select count(present) august 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='august'
    ////group by Present   
    ////
    ////select count(present) september 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='september'
    ////group by Present   
    ////
    ////select count(present) ocober 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='ocober'
    ////group by Present   
    ////
    ////select count(present) november 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='november'
    ////group by Present   
    ////
    ////select count(present) december 
    ////from tblstudentattendencedetails 
    ////where StudentCode={0} and Acadmic_year={1} and Present='P'and AttendenceMonth='december'
    ////group by Present  ", studentCode, AcadmicCode);

    //        //DataTable dt = opration.GetTable4Command(selectStatement);

    //        //if (dt.Rows.Count > 0)
    //        //{
    //        //    foreach (DataRow row in dt.Rows)
    //        //    {
    //        //        BusinessEntities business = new BusinessEntities();
    //        //        business.Date = Convert.ToString(row["Date"]);
    //        //        business.Name = Convert.ToString(row["present"]);
    //        //        ilist.Add(business);
    //        //    }

    //        //}

    //        return ilist;
    //    }

    #endregion Commented NK


    #region Code NK
    [WebMethod]
    //public static List<BusinessEntities> Totalpresent(string studentCode, string AcadmicCode)
    public static string AllAttendence(string studentCode, string AcadmicCode)
    {
        string selectStatement = "";
        String strResult = "";
        //List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        DataTable dtmain = new DataTable();
        string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = 1; i <= 12; i++)
        {
            for (i = 1; i <= 12; i++)
            {
                switch (i)
                {
                    case 1:
                        zz = Convert.ToString(January);
                        break;
                    case 2:
                        zz = Convert.ToString(February);
                        break;
                    case 3:
                        zz = Convert.ToString(March);
                        break;
                    case 4:
                        zz = Convert.ToString(April);
                        break;
                    case 5:
                        zz = Convert.ToString(May);
                        break;
                    case 6:
                        zz = Convert.ToString(June);
                        break;
                    case 7:
                        zz = Convert.ToString(July);
                        break;
                    case 8:
                        zz = Convert.ToString(August);
                        break;
                    case 9:
                        zz = Convert.ToString(September);
                        break;
                    case 10:
                        zz = Convert.ToString(October);
                        break;
                    case 11:
                        zz = Convert.ToString(November);
                        break;
                    case 12:
                        zz = Convert.ToString(December);
                        break;
                }


                selectStatement = string.Format(@"
select count(present)Total,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present !='A' and attendencemonth='{2}')Present,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present='A' and   attendencemonth='{2}')Absent
from tblstudentattendencedetails 
where StudentCode={0} and Acadmic_year={1} 
and attendencemonth='{2}' ", studentCode, AcadmicCode, zz);

                DataTable dt = opration.GetTable4Command(selectStatement);
                dtmain.Merge(dt);

            }
        }
        strResult = opration.ConvertDataTableTojSonString(dtmain);

        //foreach (DataRow row in dtmain.Rows)
        //{
        //    BusinessEntities bs = new BusinessEntities();
        //    bs.subject1 = Convert.ToString(row["Total"]);
        //    bs.subject2 = Convert.ToString(row["Present"]);
        //    bs.subject3 = Convert.ToString(row["Absent"]);
        //    ilist.Add(bs);
        //}


        return strResult;
    }

    #endregion Code NK

    #region Present

    [WebMethod]
    public static List<BusinessEntities> getPresent(int id, string studentcode, string year)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = id; i <= id; i++)
        {
            switch (i)
            {
                case 1:
                    zz = Convert.ToString(January);
                    break;
                case 2:
                    zz = Convert.ToString(February);
                    break;
                case 3:
                    zz = Convert.ToString(March);
                    break;
                case 4:
                    zz = Convert.ToString(April);
                    break;
                case 5:
                    zz = Convert.ToString(May);
                    break;
                case 6:
                    zz = Convert.ToString(June);
                    break;
                case 7:
                    zz = Convert.ToString(July);
                    break;
                case 8:
                    zz = Convert.ToString(August);
                    break;
                case 9:
                    zz = Convert.ToString(September);
                    break;
                case 10:
                    zz = Convert.ToString(October);
                    break;
                case 11:
                    zz = Convert.ToString(November);
                    break;
                case 12:
                    zz = Convert.ToString(December);
                    break;
            }

            string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and Present !='A'
and attendencemonth='{0}' order by AttendenceDate", zz, studentcode, year);

            DataTable dt = opration.GetTable4Command(selectStatement);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Date = Convert.ToString(row["Date"]);
                    business.Name = Convert.ToString(row["present"]).ToUpper();
                    ilist.Add(business);
                }

            }
        }

        return ilist;
    }

    #endregion Present

    #region Absent

    [WebMethod]
    public static List<BusinessEntities> getAbsent(int id, string studentcode, string year)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = id; i <= id; i++)
        {
            switch (i)
            {
                case 1:
                    zz = Convert.ToString(January);
                    break;
                case 2:
                    zz = Convert.ToString(February);
                    break;
                case 3:
                    zz = Convert.ToString(March);
                    break;
                case 4:
                    zz = Convert.ToString(April);
                    break;
                case 5:
                    zz = Convert.ToString(May);
                    break;
                case 6:
                    zz = Convert.ToString(June);
                    break;
                case 7:
                    zz = Convert.ToString(July);
                    break;
                case 8:
                    zz = Convert.ToString(August);
                    break;
                case 9:
                    zz = Convert.ToString(September);
                    break;
                case 10:
                    zz = Convert.ToString(October);
                    break;
                case 11:
                    zz = Convert.ToString(November);
                    break;
                case 12:
                    zz = Convert.ToString(December);
                    break;
            }

            string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and Present='A'
and attendencemonth='{0}' order by AttendenceDate ", zz, studentcode, year);

            DataTable dt = opration.GetTable4Command(selectStatement);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Date = Convert.ToString(row["Date"]);
                    business.Name = Convert.ToString(row["present"]).ToUpper();
                    ilist.Add(business);
                }

            }
        }

        return ilist;
    }

    #endregion Absent

    #region TotalAttendence

    [WebMethod]
    public static List<BusinessEntities> getTotalAttendence(int id, string studentcode, string year)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        //string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        //string[] year = acadmicyear.Split('-');
        //acadmicyear = year[0];

        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and datepart(MM,AttendenceDate)='{0}' order by AttendenceDate ", id, studentcode, year);

        DataTable dt = opration.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["present"]).ToUpper();
                ilist.Add(business);
            }

        }

        return ilist;
    }

    #endregion TotalAttendence



    #region gradecard
    [WebMethod]
    public static List<BusinessEntities> fngetsem_(string StudentCode, string Year)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();

        DataTable StdBatch = opration.GetTable4Command(string.Format(@" select distinct Class_Name,Batch_Code from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(Year), StudentCode));
        string BatchCode = StdBatch.Rows[0][1].ToString(), strclass = StdBatch.Rows[0][0].ToString();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select A.EXAM_ID,A.EXAM_NAME,A.ID from (select * from  TBL_EXAM_MASTER WHERE EXAM_ID IN (1,3,4,2,6,8,10)) A
JOIN
(select Semester from tblcoursemaster where Acadmic_year={0} and BatchCode='{1}' and Class_Name='{2}' ) B
on A.EXAM_ID=B.Semester GROUP BY A.EXAM_ID,A.EXAM_NAME,A.ID ORDER BY A.ID", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, strclass);
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(row["EXAM_ID"]);

                bussiness.Exam = Convert.ToString(row["EXAM_NAME"]);



                ilist.Add(bussiness);

            }
            BusinessEntities bussiness1 = new BusinessEntities();

            bussiness1.ID = 11;

            bussiness1.Exam = "Anual Report";



            ilist.Add(bussiness1);
        }
        return ilist;
    }


    [WebMethod]
    public static string GetResultDetailsJunior(string studentCode, string AcadmicCode, string semester, string semesterName)
    {
        OperationClass operation = new OperationClass();
        string Formate = "1";
        int sem = 0; int unit = 0;
        if (semester == "1"||semester == "3")
        {
            sem = 1; unit = 3;
        }
        else if (semester == "2"|| semester == "4")
        {
            sem = 2; unit = 4;
        }
        string std = operation.ExecuteScalar4Command(string.Format(@" select distinct Class_Name from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(AcadmicCode), studentCode));
        string Div = operation.ExecuteScalar4Command(string.Format(@" select distinct division from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(AcadmicCode), studentCode));
        string html = "";

        if (semester == "11")
        {
            for (int i = 1; i < 3; i++)
            {
                if (i == 1)
                {
                    sem = 1; unit = 3;
                }
                else if (i == 2)
                {
                    sem = 2; unit = 4;
                }
                html += CreateHTMLFile_I_X(std, studentCode, sem, unit, AcadmicCode);
                if(html!="")
                html += "<BR><BR>";
           

            }
           
            if(std=="X"|| std == "IX") { Formate = "2"; }
            if (html != "")
                html += string.Format(@"
    <div style='text-align:center; margin-top:15px;'>
        <input 
            type='button' 
            class='btn btn-primary'
            value='Download File'
            style='width:120px; background-color:#3393FF; color:white; border:none; padding:6px 10px; border-radius:4px; cursor:pointer;'
            onclick=fnGreesheet1(" + studentCode + ",'" + std + "',"+ Formate + ",'" + Div + "'); /></div>");
        }
        else
        {
            if(semester=="3"|| semester == "4")
            html += CreateHTMLFile_I_Xunit(std, studentCode, sem, unit, AcadmicCode, semesterName);
            else
                html += CreateHTMLFile_I_X(std, studentCode, sem, unit, AcadmicCode);

            if (html != "")
                html += string.Format(@"
    <div style='text-align:center; margin-top:15px;'>
        <input 
            type='button' 
            class='btn btn-primary'
            value='Download File'
            style='width:120px; background-color:#3393FF; color:white; border:none; padding:6px 10px; border-radius:4px; cursor:pointer;'
            onclick=fnGreesheet2(" + studentCode + ",'" + std + "'," + Formate + ",'" + Div + "'); /></div>");

        }

       

        return html;
    }



    public static string CreateHTMLFile_I_X( string std,string studentcode,int sem,int unit,string AcadmicCode)
    {
        StringBuilder strresult = new StringBuilder();
        StringBuilder str = new StringBuilder();

        OperationClass operation = new OperationClass();

        bool is_procedure = true;
        DataSet DS = new DataSet();
        Hashtable ht = new Hashtable();

        ht.Add("@std", std);
        ht.Add("@STUDENT_CODE", studentcode);
        ht.Add("@acadmic_year", Convert.ToInt32(AcadmicCode));
        ht.Add("@unit", unit);
        ht.Add("@sem", sem);

        DataTable dt_marks = operation.FetchDatatable("sp_Green_Shet", ht, is_procedure);

        if (dt_marks.Rows.Count > 0)
        {
            // ============================
            //  CSS STYLING ADDED HERE
            // ============================
            strresult.Append(
                "<style>" +
                "table{border-collapse:collapse;width:100%;font-family:Segoe UI,Calibri,Arial;font-size:11pt;color:#333;}" +
                "th,td{border:1px solid #cfd8dc;padding:6px;}" +
                ".leftborder{border-left:1px solid #90a4ae;}" +
                ".topborder{border-top:1px solid #90a4ae;}" +
                ".lefttopborder{border-left:1px solid #90a4ae;border-top:1px solid #90a4ae;}" +
                "tr:nth-child(even){background:#f8f9fa;}" +
                "tr:hover{background:#e3f2fd;}" +
                "th{background:#455a64;color:white;font-weight:bold;font-size:10pt;text-align:center;}" +
                ".sectionheader{background:#607d8b;color:white;font-weight:bold;text-align:center;font-size:11pt;padding:8px;}" +
                "</style>"
            );

            int ColumnNo = dt_marks.Columns.Count;

            // Convert empty to "0"
            for (int l = 0; l < dt_marks.Rows.Count; l++)
            {
                DataRow paid = dt_marks.Rows[l];
                for (int k = 0; k < dt_marks.Columns.Count; k++)
                {
                    if (String.IsNullOrEmpty(Convert.ToString(paid[k])))
                    {
                        paid[k] = "0";
                    }
                }
            }

            List<int> TotalIndex = new List<int>();
            List<string> Total_marks = new List<string>();

            // Build COLUMN HEADER CELLS
            for (int columnIndex = 4; columnIndex < ColumnNo; columnIndex++)
            {
                string ColumName = Convert.ToString(
                    HttpUtility.HtmlEncode(dt_marks.Columns[columnIndex].ColumnName.ToUpper())
                );

                if (ColumName == "TOTAL(A)" || ColumName == "TOTAL(B)" ||
                    ColumName == "TOTAL(A+B)" || ColumName == "GRADE")
                {
                    TotalIndex.Add(columnIndex);
                }

                str.Append("<th class='lefttopborder'>" + ColumName + "</th>");
            }

           
            strresult.Append("<table>");

            int colspanMainHeader =
                (TotalIndex[0] - 3) +
                (TotalIndex[2] + 1 - TotalIndex[0] +
                ((std.ToUpper() == "X" || std.ToUpper() == "IX") ? 0 : 1));

            
            strresult.Append("<tr><td colspan='" +
                colspanMainHeader +
                "' class='sectionheader'>" +
                (sem == 1 ? "FIRST SEMESTER" : "SECOND SEMESTER") +
                "</td></tr>");

            
            strresult.Append("<tr><td colspan='" +
                (TotalIndex[2] + ((std.ToUpper() == "X" || std.ToUpper() == "IX") ? 1 : 2)) +
                "' style='border:0;height:5px;'>&nbsp;</td></tr>");

          
            strresult.Append("<tr>");
            strresult.Append("<td rowspan='2' class='sectionheader'>" +
                (sem == 1 ? "FIRST SEMESTER" : "SECOND SEMESTER") +
                "</td>");

            strresult.Append("<td colspan='" +
                (TotalIndex[0] - 3) +
                "' class='sectionheader'>FORMATIVE EVALUATION (A)</td>");

            strresult.Append("<td colspan='" +
                (TotalIndex[2] - TotalIndex[0] +
                ((std.ToUpper() == "X" || std.ToUpper() == "IX") ? 0 : 1)) +
                "' class='sectionheader'>SUMMATIVE EVALUATION (B)</td>");

            strresult.Append("</tr>");

            strresult.Append("<tr>");
            strresult.Append(str.ToString());
            strresult.Append("</tr>");

            int PriviusGroup = 0;

            // ------------- DATA ROWS -----------------
            foreach (DataRow row in dt_marks.Rows)
            {
                strresult.Append("<tr>");

                if (Convert.ToInt32(row[1]) > 0)
                {
                    if (PriviusGroup != Convert.ToInt32(row[1]))
                    {
                        string[] paramName1 =
                        { "@sem", "@unit", "@Acadmicyear", "@StudentCode", "@group_id", "@Class_name" };

                        object[] paramVal1 =
                        { sem, unit, AcadmicCode, studentcode, row[1], std };

                        DataTable TotalMarks =
                            operation.GetTable("Sp_totalMarks", paramName1, paramVal1);

                        // SAME FUNCTIONALITY PRESERVED
                        if (Convert.ToInt32(row[2]) == 1)
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][3]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][3]));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                                Total_marks.Add(grade);
                            }
                        }
                        else
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][2]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][2]));
                                Total_marks.Add(Convert.ToString(
                                    Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                    Convert.ToInt32(TotalMarks.Rows[1][2])
                                ));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                            }
                        }
                    }
                }

                int zz = 0;
                int Valueindex = 0;

                // Data cells
                for (int i = 3; i < dt_marks.Columns.Count; i++)
                {
                    for (int t = 0; t < TotalIndex.Count; t++)
                    {
                        if (i == TotalIndex[t])
                        {
                            zz = TotalIndex[t];
                            Valueindex = t;
                            break;
                        }
                    }

                    // SUBJECT NAME COLUMN
                    if (i == 3)
                    {
                        strresult.Append("<td class='lefttopborder' style='font-weight:bold;'>" +
                                         row[i].ToString().ToUpper() + "</td>");
                    }
                    else if (i == zz)
                    {
                        if (Convert.ToInt32(row[1]) == 0)
                        {
                            string val = row[i].ToString();
                            if (val.Contains("*"))
                                val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                            strresult.Append("<td class='lefttopborder' style='text-align:center;font-weight:bold;color:#37474f;'>" +
                                             val + "</td>");
                        }
                        else
                        {
                            if (PriviusGroup != Convert.ToInt32(row[1]))
                            {
                                string query =
                                    "select count(distinct subjectCode) from tblcoursemaster where acadmic_year=" +
                                    AcadmicCode + " and class_name='" + std +
                                    "' and group_id=" + Convert.ToInt32(row[1]);

                                string group_count = operation.ExecuteScalar4Command(query);

                                strresult.Append("<td rowspan='" + group_count +
                                                 "' class='lefttopborder' style='text-align:center;background:#eceff1;font-weight:bold;color:#1e88e5;'>" +
                                                 Total_marks[Valueindex] +
                                                 "</td>");
                            }
                        }
                    }
                    else
                    {
                        string val = row[i].ToString();
                        if (val.Contains("*"))
                            val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                        strresult.Append("<td style='text-align:center;'>" + val + "</td>");
                    }
                }

                strresult.Append("</tr>");
                PriviusGroup = Convert.ToInt32(row[1]);
            }

            strresult.Append("</table>");
        }

        return strresult.ToString();
    }

    public static string CreateHTMLFile_I_Xunit(string std,string studentcode,int sem,int unit,string AcadmicCode,string semesterName)
    {
        StringBuilder strresult = new StringBuilder();
        StringBuilder str = new StringBuilder();

        OperationClass operation = new OperationClass();

        bool is_procedure = true;
        DataSet DS = new DataSet();
        Hashtable ht = new Hashtable();

        ht.Add("@std", std);
        ht.Add("@STUDENT_CODE", studentcode);
        ht.Add("@acadmic_year", Convert.ToInt32(AcadmicCode));
        ht.Add("@unit", unit);
        ht.Add("@sem", sem);

        DataTable dt_marks = operation.FetchDatatable("sp_Green_Shet", ht, is_procedure);

        if (dt_marks.Rows.Count > 0)
        {
         
            strresult.Append(
                "<style>" +
                "table{border-collapse:collapse;width:100%;font-family:Segoe UI,Calibri,Arial;font-size:11pt;color:#333;}" +
                "th,td{border:1px solid #cfd8dc;padding:6px;}" +
                ".leftborder{border-left:1px solid #90a4ae;}" +
                ".topborder{border-top:1px solid #90a4ae;}" +
                ".lefttopborder{border-left:1px solid #90a4ae;border-top:1px solid #90a4ae;}" +
                "tr:nth-child(even){background:#f8f9fa;}" +
                "tr:hover{background:#e3f2fd;}" +
                "th{background:#455a64;color:white;font-weight:bold;font-size:10pt;text-align:center;}" +
                ".sectionheader{background:#607d8b;color:white;font-weight:bold;text-align:center;font-size:11pt;padding:8px;}" +
                "</style>"
            );

            int ColumnNo = dt_marks.Columns.Count;

            // Convert empty to "0"
            for (int l = 0; l < dt_marks.Rows.Count; l++)
            {
                DataRow paid = dt_marks.Rows[l];
                for (int k = 0; k < dt_marks.Columns.Count; k++)
                {
                    if (String.IsNullOrEmpty(Convert.ToString(paid[k])))
                    {
                        paid[k] = "0";
                    }
                }
            }

            List<int> TotalIndex = new List<int>();
            List<string> Total_marks = new List<string>();

  
            strresult.Append("<table>");
            str.Append("<tr>");
          
            str.Append("<th class='lefttopborder'>SUBJECT</th>");
            int unitcounty = 0, newcount = 0;
            for (int columnIndex = 4; columnIndex < ColumnNo; columnIndex++)
            {
                string ColumName = Convert.ToString(
                    HttpUtility.HtmlEncode(dt_marks.Columns[columnIndex].ColumnName.ToUpper())
                );

                if (ColumName == "TOTAL(A)" || ColumName == "TOTAL(B)" ||
                    ColumName == "TOTAL(A+B)" || ColumName == "GRADE")
                {
                    TotalIndex.Add(columnIndex);
                    if (newcount == 0)
                    {
                        unitcounty = columnIndex;
                        newcount++;
                    }


                }

                if (unitcounty ==0 || unitcounty == columnIndex)
                {
                    str.Append("<th class='lefttopborder'>" + ColumName + "</th>");
                }
            }
            str.Append("</tr>");
            strresult.Append("<tr><th colspan='" +
                (unitcounty - 2) +
                "'class='lefttopborder'>"+ semesterName + "</th></tr><br><br>");
            strresult.Append(str.ToString());

            int PriviusGroup = 0;

            // ------------- DATA ROWS -----------------
            foreach (DataRow row in dt_marks.Rows)
            {
                strresult.Append("<tr>");

                if (Convert.ToInt32(row[1]) > 0)
                {
                    if (PriviusGroup != Convert.ToInt32(row[1]))
                    {
                        string[] paramName1 =
                        { "@sem", "@unit", "@Acadmicyear", "@StudentCode", "@group_id", "@Class_name" };

                        object[] paramVal1 =
                        { sem, unit, AcadmicCode, studentcode, row[1], std };

                        DataTable TotalMarks =
                            operation.GetTable("Sp_totalMarks", paramName1, paramVal1);

                     
                        if (Convert.ToInt32(row[2]) == 1)
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][3]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][3]));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                                Total_marks.Add(grade);
                            }
                        }
                        else
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][2]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][2]));
                                Total_marks.Add(Convert.ToString(
                                    Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                    Convert.ToInt32(TotalMarks.Rows[1][2])
                                ));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                            }
                        }
                    }
                }

                int zz = 0;
                int Valueindex = 0;

                
                for (int i = 3; (unitcounty+1)>i; i++)
                {
                    for (int t = 0; t < TotalIndex.Count; t++)
                    {
                        if (i == TotalIndex[t])
                        {
                            zz = TotalIndex[t];
                            Valueindex = t;
                            break;
                        }
                    }

                   
                    if (i == 3)
                    {
                        strresult.Append("<td class='lefttopborder' style='font-weight:bold;'>" +
                                         row[i].ToString().ToUpper() + "</td>");
                    }
                    else if (i == zz)
                    {
                        if (Convert.ToInt32(row[1]) == 0)
                        {
                            string val = row[i].ToString();
                            if (val.Contains("*"))
                                val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                            strresult.Append("<td class='lefttopborder' style='text-align:center;font-weight:bold;color:#37474f;'>" +
                                             val + "</td>");
                        }
                        else
                        {
                            if (PriviusGroup != Convert.ToInt32(row[1]))
                            {
                                string query =
                                    "select count(distinct subjectCode) from tblcoursemaster where acadmic_year=" +
                                    AcadmicCode + " and class_name='" + std +
                                    "' and group_id=" + Convert.ToInt32(row[1]);

                                string group_count = operation.ExecuteScalar4Command(query);

                                strresult.Append("<td rowspan='" + group_count +
                                                 "' class='lefttopborder' style='text-align:center;background:#eceff1;font-weight:bold;color:#1e88e5;'>" +
                                                 Total_marks[Valueindex] +
                                                 "</td>");
                            }
                        }
                    }
                    else
                    {
                        string val = row[i].ToString();
                        if (val.Contains("*"))
                            val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                        strresult.Append("<td style='text-align:center;'>" + val + "</td>");
                    }
                }

                strresult.Append("</tr>");
                PriviusGroup = Convert.ToInt32(row[1]);
            }

            strresult.Append("</table>");
        }

        return strresult.ToString();
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }
    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrade");
            if (percent == 0)
            {
                if (outofmarks != 0)
                    percent = Convert.ToDecimal(total / outofmarks) * 100;
                else
                    percent = -1;
            }
            if (outofmarks != 0)
            {
                foreach (DataRow rgrade in dtgrade.Rows)
                {
                    bool isgrade = false;
                    string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');
                    if (splititem.Length > 1)
                    {
                        foreach (string ss in splititem)
                            if (Convert.ToDecimal(ss) <= percent)
                            {
                                Grade = Convert.ToString(rgrade["Grades"]);
                                isgrade = true;
                                break;
                            }
                            else
                                Grade = "F";
                    }
                    else
                    {
                        if (Convert.ToDecimal(rgrade["marks"]) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            isgrade = true;
                            break;
                        }
                        else
                            Grade = "F";
                    }
                    if (isgrade)
                        break;
                }
            }
            else
                Grade = "";
        }
        catch (Exception)
        {
            return null;
        }
        return Grade;
    }

    #endregion gradecard

    [WebMethod]
    public static List<BusinessEntities> getAttendence(string id)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        string[] year = acadmicyear.Split('-');
        acadmicyear = year[0];

        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
     as Date ,present from tblstudentattendencedetails where StudentCode='{0}'
     and datepart(MM,AttendenceDate)='{1}' and datepart(yyyy,AttendenceDate)='{2}'", HttpContext.Current.Session["StudentCode"], id, acadmicyear);


        DataTable dt = opration.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["present"]);
                ilist.Add(business);
            }

        }

        return ilist;
    }

    //---------------- Attendence ------------------
    [WebMethod]
    public static void ViewFile1(string ReceiptNo, string moti, string Year)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            if (moti == "MISF")
            {
                string applicantno = string.Format(@" select Applicant_No from tbladditionfee where Acadmic_Year={0} and  Receipt_No={1} ", Year, ReceiptNo);
                DataTable dt1 = operationclass.GetTable4Command(applicantno);
                if (Convert.ToInt32(dt1.Rows[0]["Applicant_No"]) != 0)
                {
                    string sqll = string.Format(@"select distinct penalty_amount, upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(e.Name+' '+e.SurName) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,e.Created_On,103) date,c.Class_Name 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.additional_fee_type,b.batchcode,c.Class_name,ltrim(rtrim(g.address)),
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode, f.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbladditionfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code) =convert(varchar,b.batchcode)  and 
ltrim(rtrim(e.Class_Name))=ltrim(rtrim(c.Class_Name)) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and ltrim(rtrim(e.Class_Name))=ltrim(rtrim(f.Class_id)) and f.fee_type=7 and e.receipt_no={0} and 
e.acadmic_year={1} ", ReceiptNo, Year);
                    DataTable dt = operationclass.GetTable4Command(sqll);
                    //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                    RecordRetrieval_StudentDetails esadasd = new RecordRetrieval_StudentDetails();

                    HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
                }
                else
                {
                    string sqll = string.Format(@"select convert(varchar,Created_on,103) date,*,upper(Name+' '+SurName) as 'Name' from tbladditionfee where receipt_no={0}  and acadmic_year={1} ", ReceiptNo, System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dt = operationclass.GetTable4Command(sqll);
                    //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                    RecordRetrieval_StudentDetails esadasd = new RecordRetrieval_StudentDetails();

                    HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
                }
            }
            else if (moti.ToUpper() == "OF")
            {
                string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(Name+' '+SurName) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.other_fee_type,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch, e.paymentmode , e.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tblotherfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=14  and e.receipt_no={0} and e.acadmic_year={1} ",
ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt = operationclass.GetTable4Command(sqll);
                RecordRetrieval_StudentDetails other = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = other.createotherTextFile_other(dt, "otherfeereceipt.txt", "Other Fee Receipt");
            }
            else if (moti.ToUpper() == "UF")
            {
                string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(Name+' '+SurName) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,f.uniform_type,e.No_Of_set,e.Uniform_size,f.Uniform_fee,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch,  e.paymentmode , e.currency   
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbluniformfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and f.Fee_type=5 and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=5 and e.receipt_no={0} and e.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt = operationclass.GetTable4Command(sqll);
                RecordRetrieval_StudentDetails motiUniform = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = motiUniform.createuniformTextFileextra_UniforminHtml(dt, "Uniformfeereceipt", "UNIFORM FEE RECEIPT", 1);
            }
            else if (moti.ToUpper() == "BOF")
            {
                string moti123 = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(isnull(g.address,''))) address,e.Receipt_no Receiptno,
e.Roll_Number RollNumber,e.currency,
upper(isnull(Name,'')+' '+isnull(SurName,'')) as 'Name',case when 
isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',
e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',e.Receipt_Amount 'PaidFee',e.Batch_Code,0 'Balance',0 Panalty_amount,
convert(varchar,a.Created_On,103) date,
a.Class_ID 'Class',0 Addmission_Fee ,0 Tuition_Fees,0 Term_Fee_I,a.term_fee_II,0 Computer_Fee,0 Other_Fee,
e.balance_amount,e.Cansessionamount,e.Consessiondescription,
isnull(upper(c.Division),'') division,No_Month_Fees,a.uniform_type,a.uniform_size,a.no_of_set,e.Book_type 
as 'booktype',case when 
ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103)
 cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode , e.currency  
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblstudentmaster d,tblcompanymaster g,tblbookfee e
where e.applicant_no=d.student_code and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
and a.acadmic_year=g.companycode and b.acadmic_year=a.acadmic_year and c.division=a.division and 
a.Applicant_no=e.applicant_no and a.acadmic_Year=e.Acadmic_Year and a.Roll_number=e.Roll_number and 
b.BatchCode=c.BatchCode and a.Batch_code=e.Batch_code and b.Acadmic_year=e.Acadmic_year and a.Receipt_No=e.Receipt_No and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and e.receipt_no={0} and fee_type=6 and 
a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable book_fee = operationclass.GetTable4Command(moti123);
                RecordRetrieval_StudentDetails MC_BK = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = MC_BK.createbookTextFile_book_fee(book_fee, "bookfeereceipt", "BOOK FEE RECEIPT", 0);
            }
        }
        catch (Exception)
        {

            throw;
        }

    }
    public object createbookTextFile_book_fee(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                //                sb.Append("</td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;color:red;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                Int32 i = 1;
                decimal totaluniformbook = 0;
                sb.Append("<Table style='width:576px;'>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:189px; font-size:11pt; '>Date &emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='3'>&nbsp;Student Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                ////sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Student Code &nbsp;&nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Class &emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td></tr>");

                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("</tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; font-size:14.0pt; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='3'>&nbsp;Student's Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Class &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                //for specific subjects
                Int32 j = 0;
                decimal Totalamount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["booktype"])).Split(',');
                foreach (string word in words)
                {
                    j++;
                    string getbookfeetype = string.Format(@"select distinct b.category_id,booktype,a.NewAmount from tblbooktypefeeMaster a, tblBookTypeMaster b 
where a.BookTypeID=b.category_id and a.acadmic_year={0} and b.category_id={1} and 
BatchCode='{2}' and Class_Name=ltrim(rtrim('{3}'))",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["Batch_Code"]), Convert.ToString(dt.Rows[0]["Class"]));

                    DataTable dtbookType = operation.GetTable4Command(getbookfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + j + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtbookType.Rows[0]["booktype"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtbookType.Rows[0]["NewAmount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtbookType.Rows[0]["NewAmount"]);
                }

                //for all subjects
                //if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                //{
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Book Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                //    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&emsp; &emsp;Book Type</td>");
                //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(dt.Rows[0]["booktype"]).ToUpper() + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&emsp; &emsp;No of Set</td>");
                //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(dt.Rows[0]["No_Of_set"]) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                //    i++;
                //}


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Paid Fee<td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr></tr><br/><br><tr><td style='width:189px; font-size:11pt; ' colspan='3'> Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }
    public object createuniformTextFileextra_UniforminHtml(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                //sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");              
                //sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + Convert.ToString(dt.Rows[0]["address"]) + "</Td></Tr>");               
                //sb.Append("</td></tr></Table>");
                //sb.Append("</header>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                Int32 i = 1, set1 = 0, set2 = 0;

                string type = "", size = "", set = "0", unifee1 = "0", unifee2 = "0";
                type = Convert.ToString(dt.Rows[0]["uniform_type"]);
                set = Convert.ToString(dt.Rows[0]["no_of_set"]);
                size = Convert.ToString(dt.Rows[0]["Uniform_size"]);

                string[] sts = set.Split(',');
                string[] tpes = type.Split(',');
                string[] szes = size.Split(',');

                string uni1 = "", uni2 = "";
                for (int p = 0; p < tpes.Length; p++)
                {
                    if (p == 0)
                    {
                        uni1 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[0])));
                        unifee1 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));
                        set1 = Convert.ToInt32(sts[0]);
                    }
                    else if (p == 1)
                    {
                        uni2 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[1])));
                        unifee2 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));

                        set2 = Convert.ToInt32(sts[1]);
                    }
                }
                // sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center; color:RED;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }
                decimal Totalamount = 0;
                decimal totaluniformbook = 0;
                //sb.Append("<Table style='width:576px;'>");
                //sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");               
                //sb.Append("<tr><td style='font-size:14.0pt;' colspan='1'>&nbsp;Academic Year </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " </td><td style='font-size:14.0pt;' colspan='1'>Date </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");              
                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='1'>Student Code </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //sb.Append("<tr><td style='font-size:13.0pt; ' colspan='1'>&nbsp;Student's Name </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:12.0pt;'colspan='1' >&nbsp;Class </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td><td style='font-size:14.0pt;' colspan='1'>Division</td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                //sb.Append("</Table>");
                //sb.Append("<Table style='width:576px;'>");
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp; &emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Uniform Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                    if (uni1 != "" && uni2 != "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + " ,<br>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(uni2) + "</br></td></tr>");
                    else if (uni1 != "" && uni2 == "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + "</td></tr>");
                    //if (uni1 != "" && uni2 != "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + " , " + Convert.ToString(uni2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (uni1 != "" && uni2 == "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    if (set1 != 0 && set2 != 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td></tr>");
                    else if (set1 != 0 && set2 == 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + "</td></tr>");
                    //if (set1 != 0 && set2 != 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (set1 != 0 && set2 == 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");

                    totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                    i++;
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["uniform_fee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }

                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                //sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");
                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
    public object createadditionalTextFile_inHtml(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                Int32 i = 1;
                // decimal totalAmount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["additional_fee_type"])).Split(',');
                //   old             foreach (string word in words)
                //                {
                //                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
                //        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
                //            Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));
                //                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                //                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + Convert.ToString(dtAddiotionalType.Rows[0]["additional_type"]) + "</td><td style=' width:170px;font-size:11pt; '></td>");
                //                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                //                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                //                    i++;
                //                }
                //---new
                foreach (string word in words)
                {
                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), word);
                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                    #region Avnish  pahle jo tha vo else main hain
                    string[] av = words[0].Split(new string[] { "xx" }, StringSplitOptions.None);
                    if (av.Count() > 0)
                    {
                        int count = 0;
                        foreach (var item in av)
                        {
                            if (item != "")
                            {
                                count++;
                                string[] NewValues = item.Split('_');
                                string NamePaymorde = operation.ExecuteScalar4Command(string.Format(@"SELECT Additional_Type  FROM tbladditionaltypemaster where acadmic_year={0} and id={1}", HttpContext.Current.Session["Year"], NewValues[0]));
                                sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + count + "&emsp;&nbsp;&nbsp;" + NamePaymorde + "</td><td style=' width:170px;font-size:11pt; '></td>");
                                sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + (NewValues[1] + ".00") + "</font></td></tr>");
                            }

                        }
                    }
                    else
                    {
                        sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + words[0] + "</td><td style=' width:170px;font-size:11pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                    }
                    #endregion                   
                    i++;
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:11pt;'>Currency: </td>
		  <td style='font-size:11pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");

                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }

    public object createotherTextFile_other(DataTable dt, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"])))) ;
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }

                #region
                //                sb.Append("<header valign='top'>");
                //                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; margin:0px; color:blue;'><center>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</center></font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //                sb.Append("</td></tr></Table>");
                //                sb.Append("</header>");
                //                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                //                }
                //                else
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                //                }

                //                sb.Append("<Table style='width:576px;'>");
                //                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");

                //                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //                sb.Append("</tr>");               
                //                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;&emsp;Enrollment no&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Standard &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
                #endregion
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No.&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                decimal Totalamount = 0;
                Int32 i = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["other_fee_type"])).Split(',');
                foreach (string word in words)
                {
                    i++;
                    string getotherfeetype = string.Format(@"select other_type,Convert(numeric(18,2),fee_amount) fee_amount
                    from tblothertypemaster a,tblotherfeemaster b where a.id={1} and a.id=b.other_type_id and b.acadmic_year={0} and 
                    batchcode='{2}' and class_name=ltrim(rtrim('{3}'))",
     Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));

                    DataTable dtOtherType = operation.GetTable4Command(getotherfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtOtherType.Rows[0]["other_type"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtOtherType.Rows[0]["fee_amount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtOtherType.Rows[0]["fee_amount"]);
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                // decimal amiunt = gettotalamoutn(dt);
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:35%;font-size:11pt;'>Currency: </td>
                    //		  <td style='font-size:11pt;' colspan='3'> {0}</td>
                    //		
                    //	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Currency : &nbsp;&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' ') + "</td></tr>");
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                //sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
    [WebMethod]
    public static void ViewFile(string ReceiptNo, string moti, string Year)
    {
        try
        {

            OperationClass operationclass = new OperationClass();
            if (moti == "FEE")
            {
                DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(Name+' '+SurName) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,'0') end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9  and a.paymentmode=3  and receipt_no={0} and a.acadmic_year={1}",
                                                                         ReceiptNo, Convert.ToInt32(Year)));

                if (dtPaymentmode.Rows.Count > 0)
                {
                    DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.Name+' '+d.SurName) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode,  isnull(a.discount_note,'') discount_note, 
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year",
                                                                         ReceiptNo, Convert.ToInt32(Year)));


                    RecordRetrieval_StudentDetails allse = new RecordRetrieval_StudentDetails();

                    HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
                }

                else
                {

                    DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.Name+' '+d.SurName) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note,
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year",
                                                         ReceiptNo, Convert.ToInt32(Year)));


                    RecordRetrieval_StudentDetails allse = new RecordRetrieval_StudentDetails();
                    HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
                }
            }
            if (moti == "AF")
            {
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,Roll_Number RollNumber,card,
upper(Name+' '+SurName) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',SecurityDeposite,
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',a.uniform_type,
convert(varchar,a.Admission_Date,103) date,a.class_name  'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,isnull(a.ITLabfee1,0),a.Currency,a.latefees,
a.Term_Fee_II,a.ITLabfee,a.Month_Fee,a.materialcharge,a.IDCard,g.address,Discount_fee,isnull(a.SchoolActivities,0) SchoolActivities,isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,
a.Other_Fee,isnull(upper(c.Division),'') division,No_Month_Fees,a.batch_code,a.size,ISNULL(Isdiscount,0) Isdiscount,isnull(b.noofcomputermonth,0) computerduration,
isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch , isnull(a.formfee,0) formfee,isnull(a.noofcomputermonth,0) noofcomputermonth,
isnull(a.total_fee,0) 'batchtotal',isnull(a.Schoolfund,0) 'Schoolfund',isnull(exam,0) Exam,
(select distinct isnull(f.Booktype,'') from tblBookTypeMaster f where acadmic_year={1} and f.Category_ID=a.Book_type) Book ,phonenumber,paymentmode,card
,isnull(concession_reason,'')concession_reason
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster g
where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.Class_name=b.Batch_for and ltrim(rtrim(a.division))=ltrim(rtrim(c.division))
and a.acadmic_year=g.companycode and a.acadmic_year=b.acadmic_year and 
ltrim(rtrim(a.Class_Name))=ltrim(rtrim(c.Class_Name))  and receipt_no={0} and a.acadmic_year={1}",
                      ReceiptNo, Convert.ToInt32(Year)));

                RecordRetrieval_StudentDetails rsdsds = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = rsdsds.createTextFileNewRenew_Admissionfee(dt, "admissionreceipt", "Student Admission", Convert.ToInt32(Year));
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    public object createTextFileNewRenew_Admissionfee(DataTable dt, string FileName, string HeaderName, int Year)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));
            decimal discount = 0; string sem = "", strResult = "";
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            StringBuilder sb = new StringBuilder();


            HttpContext.Current.Session["Year"] = Convert.ToInt32(Year);
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");            

            if (dt.Rows.Count < 65536)
            {
                string radio = "2";
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";

                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>FEE-RECEIPT</b></font></td></tr><tr><td>&emsp;<b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + " ENGLISH MEDIUM</b></td></tr></Table>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>ADMISSION-RECEIPT</b></font></td></tr><tr><td>&emsp;" + Convert.ToString(dt.Rows[0]["batch_code"]) + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Form No </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Form No </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }

                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman'>Academic Year&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman;' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</font></td></tr>");

                //sb.Append("<td width='30%'><font style='font-size:11.0pt; font-family:Times New Roman';>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font></td><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman' align='left'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</font></td>");
                //sb.Append("<tr><td colspan='3'><font style='font-size:11.0pt; font-family:Times New Roman';>Student's Name&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</font></td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Class&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt' font-family:Times New Roman' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division &nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</font></td></tr>");



                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.AppendFormat(@"<td colspan='4' style='border-top:solid 1px black; border-bottom:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody><tr>
      <td style='width:10%;'>Sr No.</td>
      <td style='width:40%;'>Description's</td>
      <td style='width:35%; padding-right:20px;' align='right'>Amount(Rs.)</td>
    </tr>
    </tbody></table>
  </td>");
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman;'>Sr No.&nbsp;&nbsp;</font>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>Particulars </font>");
                //sb.Append("</td><td style='width:30%'>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Amount(Rs.)</font></td></tr>");

                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.Append(@"<tr><td colspan='4'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0' border='0'>");
                Int32 i = 1, Computerdur = 0;
                if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 1)
                    Computerdur = 1;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 2)
                    Computerdur = 3;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 3)
                    Computerdur = 6;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 4)
                    Computerdur = 12;

                Int32 intCMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["noofcomputermonth"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["noofcomputermonth"])) * Convert.ToInt32(Computerdur);
                string MonthCst = operation.GetMonth(6);
                for (int ipr = 0; ipr < intCMonth; ipr++)
                {
                    if (ipr == intCMonth - 1)
                        if (intCMonth < 6)
                        {
                            if ((ipr + 6) != 6)
                                MonthCst = MonthCst + "-" + operation.GetMonth(ipr + 6);
                        }
                        else
                            MonthCst = MonthCst + "-" + operation.GetMonth(ipr - 6);
                }

                Int32 intMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["No_Month_Fees"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["No_Month_Fees"]));
                string Monthst = operation.GetMonth(6);
                for (int ip = 0; ip < intMonth; ip++)
                {
                    if (ip == intMonth - 1)
                    {
                        if (intMonth <= 6)
                        {
                            if ((ip + 6) != 6)
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                        }
                        else
                        {
                            if (intMonth > 6 && intMonth < 8)
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                            }
                            else
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip - 6);
                            }
                        }

                    }
                }
                string acti = Convert.ToString(Convert.ToString(dt.Rows[0]["Exam"]));
                string[] id = acti.Split(',');
                string amount = "0"; decimal amt = 0;
                for (int j = 0; j < id.Length; j++)
                {
                    if (id[j] == "1")
                        strResult = "Sem-I";
                    else if (id[j] == "2")
                        strResult = "Sem-II";
                    if (sem != "")
                        sem = sem + "&" + strResult;
                    else
                        sem = strResult;
                }
                string charity = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Total,0) from tblCharitableEntry where form_no='{1}' and Receiptno={2} and acadmicyear={0}",
                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["FormNumber"]), Convert.ToInt32(dt.Rows[0]["Receiptno"])));

                amount = operation.ExecuteScalar4Command(string.Format(@"select isnull(fee_paid,0) - ((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster a where Receipt_No={0} and roll_number= {1} and a.acadmic_year={2} ",
                  Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(dt.Rows[0]["Rollnumber"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                if (Convert.ToDecimal(amount) > 0)
                    amt = Convert.ToDecimal(amount);
                //- Convert.ToDecimal(charity == "" ? "0" : charity == null ? "0" : charity);
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Admission Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Addmission_Fee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Addmission_Fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "0" && Convert.ToString(dt.Rows[0]["formfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Registration Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["formfee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["formfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:27%;'>Tuition Fee</td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term I Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_I"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term II Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_II"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Monthly Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Tuition_Fees"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Tuition_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T </td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"])), MonthCst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"]) * Convert.ToInt32(dt.Rows[0]["noofcomputermonth"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["other_fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["other_fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Lab Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["MaterialCharge"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["MaterialCharge"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I-Card & Class Photo </td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["IDCard"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["IDCard"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Activity Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["SchoolActivities"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["SchoolActivities"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Smart Class Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Sportsfee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Sportsfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Exam Fee</td>
	                                      <td style='width:32%;'>[ {2} ]</td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Bookfee"])), sem);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Bookfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Student Welfare Fund</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Schoolfund"])));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Schoolfund"]);
                    i++;
                }
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "" && Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 0 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "null")
                {
                    sb.AppendFormat(@"<tr><td colspan='4'>RTE STUDENT</td></tr>");
                }
                sb.Append("</table></td></tr>");

                string netfee = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Net_Fee,0)-((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster where Receipt_No='{0}' and Acadmic_Year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                //sb.Append("<tr><td colspan='2'>_________________________________________________________________</td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>TOTAL FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</font></td></tr>");
                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>NET FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(netfee) + "</font></td></tr>");
                sb.AppendFormat(@"<tr>
                                  <td colspan='4' style='border-top:solid 1px black'>
                                  <table border='0' style='width:100%;font-size:11.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
                                    <tr>
                                          <td style='width:25%;font-size:14.0pt;'><b>Total Fees</b></td>
                                          <td style='width:15%;font-size:14.0pt;'><b> {0}</b></td>
                                          <td style='width:35%;font-size:14.0pt;'><b>Selected</b></td>
                                          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> {1}</b></td>
                                            
                                    </tr>
                                ", Convert.ToDecimal(dt.Rows[0]["batchtotal"]), Convert.ToDecimal(netfee));

                if (radio == "1")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                        sb.AppendFormat(@"<tr>
                                              <td style='width:25%;font-size:14.0pt;'><b>Concession</b></td>
                                               <td style='width:25%;font-size:14.0pt;'><b>{0}</b></td>
                                                <td style='width:15%;font-size:14.0pt;'><b>Received</b></td>
                                              <td style='width:31%;font-size:14.0pt; padding-right:40px;' align='right'><b>{1}</b></td>
                                                                  </tr>", decimal.Round(Convert.ToDecimal(dt.Rows[0]["Discount_fee"]), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }

                    else
                    {
                        sb.AppendFormat(@"<tr>
                      <td style='width:25%;'></td>
                      <td style='width:20%;'></td>
                      <td style='width:30%;font-size:14.0pt;'><b>Received</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = Convert.ToDecimal(dt.Rows[0]["Discount_fee"]);
                }
                else if (radio == "2")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.AppendFormat(@"<tr>
      <td style='width:20%;font-size:14.0pt;'><b>Concession</b></td>
      <td style='width:15%;font-size:14.0pt;'><b>{0}</b></td>
      <td style='width:25%;font-size:14.0pt;'><b>Received</b></td>
      <td style='width:40%;font-size:14.0pt; padding-right:40px;' align='right'>  <b>{1} %</b></td>
    </tr>", Convert.ToInt32(dt.Rows[0]["Discount_fee"]), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    else
                    {
                        sb.AppendFormat(@"<tr>
                      <td style='width:25%;'></td>
                      <td style='width:20%;'></td>
                      <td style='width:30%;font-size:14.0pt;'><b>Received</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = ((Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) / 100) * Convert.ToDecimal(dt.Rows[0]["batchtotal"]));

                }



                sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //sb.Append("<tr><td colspan='4' style='border-top:solid 1px black'></td></tr>");
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> {0}</td>
                    //          <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //      </tr>
                    //      </tr>",
                    //          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
                    //           decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b></b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
          <td style='width:35%;font-size:14.0pt;'><b>Balance</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> {0}</b></td>
      </tr>
      </tr>",
          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
           decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'><b>Currency</b></td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }


                //                if (Convert.ToString(dt.Rows[0]["Latefees"]).Length > 0)
                //                                {
                //                                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                                    sb.AppendFormat(@"<tr>
                //                		  <td style='width:35%;font-size:14.0pt;'>LateFee: </td>
                //                		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
                //                		
                //                	</tr>", Convert.ToString(dt.Rows[0]["latefees"]).ToUpper().PadLeft(10, ' '));
                //                }
                //                }
                else if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> 0.00</td>
                    //		 <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //	</tr>", decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b> </b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
		 <td style='width:35%;font-size:14.0pt;'><b>Balance</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> 0.00</b></td>
	</tr>", decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }
                //                if (Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]) != 0)
                //                {
                //                    sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                    sb.AppendFormat(@"<tr>
                //		  <td style='width:35%;font-size:14.0pt;'>Security Deposit</td>
                //		  <td style='font-size:14.0pt;'> {0}.00</td>
                //		
                //	</tr>", Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]));
                //                }


                sb.Append(@"</table></td></tr>");

                //  sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                    {
                        sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                    }
                    else
                        sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp; CASH</font></td></tr>");

                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                    // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                    //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                    //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                    // card
                    sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                }

                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("</table></td></tr>");
                }
                if (Convert.ToString(discount) != "" && Convert.ToString(dt.Rows[0]["concession_reason"]) != "")
                {
                    sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'><b>Concession Reason : &nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]) + "</b></font></td></tr>");
                    //sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]).ToUpper() + "</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #d20de8e8;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
                }


                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style=' font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");

                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine("");
                sw.Close();
            }
        }

        return FileName + ".html";
    }

    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Description's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    //if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    //{
                    //    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    //    sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                    //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    //    i++;
                    //}
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    //if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    //{
                    //    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    //    sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                    //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    //    i++;
                    //}
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");

                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }


                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Total Fees &emsp;&emsp;&emsp; &emsp;" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</b></td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Net Amount</b> </td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Selected</b></td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0)-isnull(sum(latefee),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
  and isnull(isbounced,0)=0 and receipt_no <(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance &emsp;&emsp; </b>" + Previous_Balance + "</td>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance&emsp;&nbsp;&nbsp;" + Previous_Balance + "</b></td>");

                sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Received</b></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</b></td></tr>");
                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");

                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession &emsp;&nbsp; &nbsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</b></td>");

                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                           Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));
                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance</td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<td style='width:189px; font-size:14pt;'> &emsp;&emsp; " + yearly_Balance + "</b></td></tr>");


                    }
                    else
                    {
                        sb.Append("<td style='width:189px; font-size:14pt;'>&emsp;&emsp;&nbsp" + yearly_Balance + "</b></td>");


                    }
                    //sb.Append("<td> &emsp;"  "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }
                else
                {
                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                                               Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));

                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt;'></td>");

                    sb.Append("<td colspan='2' style='width:189px; font-size:14pt;'><b>Balance &emsp;&emsp;&emsp;&emsp;&emsp;&nbsp" + Convert.ToDecimal(yearly_Balance) + "</b></td></tr>");


                    //sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    //if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    //{
                    //    sb.Append("<td > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    //}
                    //else
                    //{
                    //    sb.Append("<td > &emsp;&emsp; " + yearly_Balance + "</td>");


                    //}
                }




                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{

                //}
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td colspan='6'>Concession Reason:-" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</td><tr>");
                //sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason :&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</font></td></tr>");
                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");


            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

            sb.Append("<tr><td style='width:30%; height:90px;'></td>");
            sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
    public object createTextFileFeeReceiptold(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }


                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }


                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Fee &emsp;&emsp;&emsp; &emsp; </b>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Net Amount</b> </td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Selected Amount</b> </td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                else
                {
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0)-isnull(sum(latefee),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
  and isnull(isbounced,0)=0 and receipt_no <(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance &emsp;&emsp; </b>" + Previous_Balance + "</td>");
                sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Received Amount</b></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");

                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");


                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                           Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));
                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;' > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    }
                    else
                    {
                        sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;' > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    }
                    //sb.Append("<td> &emsp;"  "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }





                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{

                //}
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td colspan='6'>Concession Reason:-" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</td><tr>");
                //sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason :&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</font></td></tr>");
                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");


            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

            sb.Append("<tr><td style='width:30%; height:90px;'></td>");
            //sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }



    [WebMethod]
    public static List<BusinessEntities> FeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
name+' '+father_name+' '+surname as 'Name',fee_paid 'Amount',acadmicyear 'Year',Discount_Fee,convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,No_Month_Fees 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee',Discount_Fee 'Discount Amount',Cheque_DD_No 'Cheque No',isbounced 'Cheque Bounced',TrustDiscount 'IsDiscount' from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00'  and a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1} order by a.created_on asc
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
            }
            else
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
name+' '+father_name+' '+surname as 'Name',(isnull(Fee_Paid,0)-((ISNULL(BOOK_FEE,0))+(ISNULL(UNIFORM_FEE,0)))) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,103) 'Date',(isnull(latefees,0))'Latefee',case when isnull(isdiscount,0)=0 then 'AF'
when isnull(isdiscount,0)=1 then 'RTE' end 'Fee Type',
b.BatchCode,a.class_name std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,isnull(No_Month_Fees,0) 'noofmonth',
isnull(a.noofcomputermonth,0) 'Nofocompmonth' ,
1 Fee_Type,a.id,a.total_fee 'Total Fee',Discount_Fee 'Discount Amount',Cheque_DD_No 'Cheque No',Isbounced 'Cheque Bounced',TrustDiscount 'Isdiscount',isnull(isdiscount,0) 'discnt' 
,a.paymentmode
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and b.acadmic_year=d.Acadmic_year  and a.class_name=d.class_name and b.acadmic_year={0} and applicant_type='{1}' and batch_for=a.class_name 
union all
select distinct a.receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,f.name+' '+f.father_name+' '+f.surname as 'Name',(receipt_amount-(isnull(latefee,0))) 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',(isnull(latefee,0))'Latefee',
case
    when Fee_Type=3 then 'COMPUTER' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=9 then 'FEE' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
        when Fee_Type=13 then 'EF'
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,a.class_id std,upper(a.division),a.created_on, 0 istransfer,a.Acadmic_Year,isnull(a.No_month_fees,0) 'noofmonth',
isnull(a.Nofocompmonth,0) 'Nofocompmonth' ,
Fee_Type,a.id,f.total_fee 'Total Fee',Discount as 'Discount Amount',a.Cheque_DD_No collate database_default 'Cheque No',isnull(a.IsBounced,0) 'Cheque Bounced',0 'Isdiscount',0 'discnt' 
,a.paymentmode
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e,tbladmissionfeemaster f
where Fee_Type!=2 and Fee_Type!=10 and Fee_Type!=7 and Fee_Type!=11 and Fee_Type!=14 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode
and a.Acadmic_Year=d.CompanyCode   and a.Acadmic_Year=c.Acadmic_Year and a.acadmic_year=e.acadmic_year and a.class_id=e.class_name and a.uniform_fee is null 
and a.book_fee is null and dance_fee is null and bus_fee is null and a.other_fee is null and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name 
and a.acadmic_year=f.acadmic_year and convert(varchar,a.applicant_no)=f.Applicant_type   order by Fee_Type,a.created_on", AcadmicCode, studentCode);

            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);
            DataTable dtincome = new DataTable();
            dtincome.Columns.Add("SrNo");
            dtincome.Columns.Add("Total");
            dtincome.Columns.Add("DiscountAmount");
            dtincome.Columns.Add("TotalAmount");
            dtincome.Columns.Add("ReceivedAmount");
            dtincome.Columns.Add("Latefees");
            dtincome.Columns.Add("PaymentMode");
            dtincome.Columns.Add("Date");
            dtincome.Columns.Add("ReceiptNo");
            dtincome.Columns.Add("Type");
            dtincome.Columns.Add("Month");
            dtincome.Columns.Add("Balance");
            //dtincome.Columns.Add("AcadmicYear");
            int cnt = 1;
            if (dtfees.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfees;
                int count = 1;
                int paymentmode = 0;
                decimal totalAmount = 0, discountamount = 0, balanceamount = 0, balanceamount2 = 0, balanceamount3 = 0;
                int Bounced = 0;
                decimal balanceamount1 = 0;
                BusinessEntities bussiness = null;
                for (int j = 0; j < dtfees.Rows.Count; j++)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(dtfees.Rows[j]["date"]);
                    string acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(dtfees.Rows[j]["fee type"]);

                    if (j == 0)
                        bussiness.Acadmicyear = acadmicyear;
                    else if (acadmicyear == (Convert.ToString(dtfees.Rows[j - 1]["year"]).ToUpper()))
                        bussiness.Acadmicyear = "-";
                    else
                        bussiness.Acadmicyear = acadmicyear;
                    bussiness.ReceiptNo = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                    string div = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);

                    if (j == 0)
                        bussiness.strClass = div;
                    else if (div.Trim() == (Convert.ToString(dtfees.Rows[j - 1]["division"]) == "" ? Convert.ToString(dtfees.Rows[j - 1]["std"]) : Convert.ToString(dtfees.Rows[j - 1]["std"]) + "/" + Convert.ToString(dtfees.Rows[j - 1]["division"])).Trim())
                        bussiness.strClass = "-";
                    else
                        bussiness.strClass = div;
                    bussiness.BatchCode = Convert.ToString(dtfees.Rows[j]["BatchCode"]);
                    string rollno = Convert.ToString(dtfees.Rows[j]["Roll No"]);

                    if (j == 0)
                        bussiness.GRNumber = rollno;
                    else if (rollno == Convert.ToString(dtfees.Rows[j - 1]["Roll No"]))
                        bussiness.GRNumber = "-";
                    else
                        bussiness.GRNumber = rollno;

                    decimal totalyearlyfees = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                    if (j == 0)
                        bussiness.TotalFeeNEW = totalyearlyfees;
                    else if (totalyearlyfees == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                        bussiness.TotalFeeNEW = 0;
                    else
                        bussiness.TotalFeeNEW = totalyearlyfees;

                    string name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    if (j == 0)
                        bussiness.Name = name;
                    else if (name == (Convert.ToString(dtfees.Rows[j - 1]["Name"]).ToUpper()))
                        bussiness.Name = "-";
                    else
                        bussiness.Name = name;
                    string studentcode = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();

                    if (j == 0)
                        bussiness.StudentCode = studentcode;
                    else if (studentcode == (Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper()))
                        bussiness.StudentCode = "-";
                    else
                        bussiness.StudentCode = studentcode;
                    string Month = ""; //---- int ChequeNumber = 0;
                    string ChequeNumber = "0";
                    if (Convert.ToInt32(dtfees.Rows[j]["discnt"]) != 1)
                    {
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);

                        bussiness.LateFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        discountamount = totalyearlyfees - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"])));
                        decimal discountamount2 = discountamount;
                        decimal discountamount1 = discountamount;

                        if (j == 0)
                            bussiness.Amount = discountamount;
                        else if (discountamount == discountamount1)
                            bussiness.Amount = 0;
                        else
                            bussiness.Amount = discountamount;
                        decimal discount = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]));

                        if (j == 0)
                            bussiness.DiscountFee = discount;
                        else if (discount == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j - 1]["Discount Amount"])))
                            bussiness.DiscountFee = 0;
                        else
                            bussiness.DiscountFee = discount;

                        if (Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 1 || Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 2)
                        {
                            balanceamount = totalyearlyfees - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]))) - totalAmount;
                            balanceamount1 = balanceamount;
                        }
                        else
                        {
                            if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "AF")
                                balanceamount = discountamount - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                            else
                                balanceamount = balanceamount1 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) - discount;//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                            balanceamount1 = balanceamount;
                        }
                        bussiness.BalanceFee = balanceamount;
                        //---- ChequeNumber = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"] == DBNull.Value ? 0 : dtfees.Rows[j]["Cheque No"] == "" ? 0 : dtfees.Rows[j]["Cheque No"]));
                        ChequeNumber = Convert.ToString(Convert.ToString(dtfees.Rows[j]["Cheque No"] == DBNull.Value ? 0 : dtfees.Rows[j]["Cheque No"] == "" ? 0 : dtfees.Rows[j]["Cheque No"]));
                        ///---bussiness.ChequeNo = ChequeNumber;   //  SeatNumber
                        bussiness.SeatNumber = ChequeNumber;
                        if (Convert.ToString(dtfees.Rows[j]["Cheque Bounced"]).ToLower() == "true")
                            Bounced = 1;
                        else
                            Bounced = 0;




                        //else if (ChequeNumber == "0")
                        //    bussiness.Category = "CASH";
                        //else
                        //    bussiness.Category = "CHEQUE" + "-" + ChequeNumber;


                        //---- Paymentmode ----

                        //int paymentmode = 0;
                        paymentmode = Convert.ToInt32(dtfees.Rows[j]["paymentmode"] == DBNull.Value ? "1" : dtfees.Rows[j]["paymentmode"] == "0" ? "1" : dtfees.Rows[j]["paymentmode"]);
                        if (Bounced == 1)
                        {
                            bussiness.City = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                            bussiness.BalanceFee = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + 500 + discount;
                            balanceamount1 = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + discount;

                        }
                        else
                        {
                            bussiness.City = "-";
                        }
                        if (paymentmode == 1)
                        {
                            bussiness.Category = "CASH";
                        }
                        else if (paymentmode == 2)
                        {
                            bussiness.Category = "CHEQUE" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 3)
                        {
                            bussiness.Category = "Online" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 4)
                        {
                            bussiness.Category = "DD" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 5)
                        {
                            bussiness.Category = "UPI" + "-" + ChequeNumber;
                        }

                        //---- Paymentmode ----
                        #region //1
                        if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            Month = operation.GetMonth(6);
                            if (intMonth != 0)
                            {
                                for (int i = 0; i < intMonth; i++)
                                {
                                    if (i == intMonth - 1)
                                        if (intMonth < 6)
                                        {
                                            if ((i + 6) != 6)
                                                Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                        else
                                            Month = Month + "-" + operation.GetMonth(i - 6);
                                }
                            }
                            else
                            {
                                Month = "-";
                            }
                        }
                        #endregion
                        #region //5
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "3")
                        {
                            #region oldcomp
                            //                            string previousmonth = operation.ExecuteScalar4Command(
                            //    string.Format(@"select isnull(No_Month_Fees,0)
                            // from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and  student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            //                            string previousmonth1 = operation.ExecuteScalar4Command(
                            //    string.Format(@"select isnull(c.Noofcomputermonth,0)
                            // from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1}  and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                            //                            Int32 CMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(previousmonth1 == "" ? "0" : previousmonth1);

                            //                            string NoofMonth_fee = operation.ExecuteScalar4Command(
                            //        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=3 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            //                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            //                            Int32 PMonth = CMonth + NMonth;

                            // Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            //if (intMonth <= 6)
                            //{
                            //    Month = operation.GetMonth(PMonth + 6);
                            //    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                            //        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            //}
                            //else
                            //{
                            //    intMonth = PMonth + 6;
                            //    if (intMonth <= 6)
                            //    {
                            //        Month = operation.GetMonth(PMonth + 6);
                            //        if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                            //            Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            //    }
                            //    else
                            //    {
                            //        Month = operation.GetMonth(intMonth);
                            //        int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                            //        for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                            //        {
                            //            if (i == (MonthNew + intMonth) - 1)
                            //            {
                            //                if (i > 12)
                            //                    Month = Month + "-" + operation.GetMonth(i - 12);
                            //                else
                            //                    Month = Month + "-" + operation.GetMonth(i);

                            //            }
                            //        }
                            //    }
                            //}


                            //   Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            //    Month = operation.GetMonth(6);
                            //    if (intMonth != 0)
                            //    {
                            //        for (int i = 0; i < intMonth; i++)
                            //        {
                            //            if (i == intMonth - 1)
                            //                if (intMonth < 6)
                            //                {
                            //                    if ((i + 6) != 6)
                            //                        Month = Month + "-" + operation.GetMonth(i + 6);
                            //                }
                            //                else
                            //                    Month = Month + "-" + operation.GetMonth(i - 6);
                            //        }
                            //    }
                            //    else
                            //    {
                            //        Month = "-";
                            //    }
                            //}
                            #endregion oldcomp

                            //------------COMPUTER----------------------
                            //{
                            string previousmonth = operation.ExecuteScalar4Command(string.Format(@"select isnull(noofcomputermonth,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dtfees.Rows[j]["Studentcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(Nofocompmonth) from  tblfeemaster where applicant_no={0} and fee_type=3 and acadmic_year={1} and id<{2}", Convert.ToInt32(dtfees.Rows[j]["Studentcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["ID"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1);
                            }


                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1);
                                }


                                else
                                {
                                    if (intMonth > 12)
                                        Month = operation.GetMonth(intMonth - 12);
                                    else
                                        Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }

                                    }
                                }
                            }

                            // }
                            if (Month.Length == 6)
                                Month = Month.Remove(0, 1);
                        }
                        //------------COMPUTER----------------------

                        #endregion
                        #region //9
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "9")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6 && intMonth != 0)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else if (intMonth > 6 && intMonth != 0)
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //10
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "10")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //11
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "11")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //12
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "12")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=12 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);
                                        }
                                    }
                                }
                            }
                        }
                        #endregion

                        #region //7
                        if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "7")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            Month = operation.GetMonth(6);
                            if (intMonth != 0)
                            {
                                for (int i = 0; i < intMonth; i++)
                                {
                                    if (i == intMonth - 1)
                                        if (intMonth < 6)
                                        {
                                            if ((i + 6) != 6)
                                                Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                        else
                                            Month = Month + "-" + operation.GetMonth(i - 6);
                                }
                            }
                            else
                            {
                                Month = "-";
                            }
                        }
                        #endregion
                        bussiness.TotalFee = totalAmount;
                        bussiness.Remark1 = Month.ToUpper();
                    }
                    else
                    {
                        bussiness.PaidFee = 0; bussiness.BalanceFee = 0;
                        bussiness.Remark1 = ""; bussiness.Category = "";
                    }
                    ilist.Add(bussiness);
                    HttpContext.Current.Session["StudentName"] = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    HttpContext.Current.Session["Standard"] = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]); ;
                    HttpContext.Current.Session["RollNo"] = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    HttpContext.Current.Session["Acadmicyear"] = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    HttpContext.Current.Session["StudentCode"] = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();
                    try
                    {
                        DataRow dr1 = dtincome.NewRow();
                        dr1["SRNo"] = count;
                        decimal totalyearlyfees1 = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                        if (j == 0)
                            dr1["Total"] = totalyearlyfees1;
                        else if (totalyearlyfees1 == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                            dr1["Total"] = "";
                        else
                            dr1["Total"] = totalyearlyfees1;
                        dr1["Date"] = Convert.ToString(dtfees.Rows[j]["date"]);
                        dr1["ReceiptNo"] = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);

                        if (Convert.ToInt32(dtfees.Rows[j]["discnt"]) != 1)
                        {
                            decimal discount2 = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]));
                            if (j == 0)
                                dr1["DiscountAmount"] = discount2;
                            else if (discount2 == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j - 1]["Discount Amount"])))
                                dr1["DiscountAmount"] = "";
                            else
                                dr1["DiscountAmount"] = discount2;
                            decimal discountamount3 = totalyearlyfees1 - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"])));
                            decimal discountamount5 = discountamount3;
                            decimal discountamount4 = discountamount3;
                            if (j == 0)
                                dr1["TotalAmount"] = discountamount3;
                            else if (discountamount3 == discountamount4)
                                dr1["TotalAmount"] = "";
                            else
                                dr1["TotalAmount"] = discountamount3;

                            dr1["ReceivedAmount"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                            dr1["Latefees"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);

                            if (Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 1 || Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 2)
                            {
                                balanceamount2 = totalyearlyfees1 - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]))) - totalAmount;
                                balanceamount3 = balanceamount2;
                            }
                            else
                            {
                                if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "AF")
                                    balanceamount2 = discountamount3 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                                else
                                    balanceamount2 = balanceamount3 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) - discount2;//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                                balanceamount3 = balanceamount2;
                            }
                            dr1["Balance"] = balanceamount2;
                            //--- int ChequeNumber1 = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"]));
                            string ChequeNumber1 = Convert.ToString(Convert.ToString(dtfees.Rows[j]["Cheque No"]));
                            if (Convert.ToString(dtfees.Rows[j]["Cheque Bounced"]).ToLower() == "true")
                                Bounced = 1;
                            else
                                Bounced = 0;


                            //else if (ChequeNumber == "0")
                            //    dr1["PaymentMode"] = "CASH";
                            //else
                            //    dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            //---- mode----
                            if (Bounced == 1)
                            {
                                dr1["PaymentMode"] = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                                dr1["Balance"] = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + 500;
                                balanceamount3 = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);

                            }
                            else if (paymentmode == 1)
                            {
                                dr1["PaymentMode"] = "CASH";
                            }
                            else if (paymentmode == 2)
                            {
                                dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 3)
                            {
                                dr1["PaymentMode"] = "ONLINE" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 4)
                            {
                                dr1["PaymentMode"] = "DD" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 5)
                            {
                                dr1["PaymentMode"] = "UPI" + "-" + ChequeNumber;
                            }

                            //---- mode----

                            dr1["Type"] = Convert.ToString(dtfees.Rows[j]["fee type"]);
                            dr1["Month"] = Month.ToUpper();
                        }
                        else
                        {
                            dr1["DiscountAmount"] = 0; dr1["PaymentMode"] = "";
                            dr1["ReceivedAmount"] = 0; dr1["Balance"] = "";
                            dr1["Balance"] = 0;
                            dr1["Type"] = "RTE";
                            dr1["Month"] = 0;

                        }
                        dtincome.Rows.Add(dr1);
                    }
                    catch (Exception ex)
                    {
                    }
                    count++;

                }
            }
            HttpContext.Current.Session["FeeDetails1"] = dtincome;
        }

        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> AdditionalFeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
name+' '+father_name+' '+surname as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,No_Month_Fees 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee' from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1}
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
            }
            else
            {
                DataTable dtuniform_book = operation.GetTable4Command(string.Format(@"select uniform_fee,book_fee from tbladmissionfeemaster where applicant_type='{0}' and receipt_no={1} and Acadmic_Year={2} and applicant_type!='NEW'", studentCode, ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                if ((Convert.ToInt32(dtuniform_book.Rows[0]["uniform_fee"]) != null && Convert.ToInt32(dtuniform_book.Rows[0]["uniform_fee"]) != 0) || (Convert.ToInt32(dtuniform_book.Rows[0]["book_fee"]) != null && Convert.ToInt32(dtuniform_book.Rows[0]["book_fee"]) != 0))
                {

                    selectstatement = string.Format(@"select distinct(a.Receipt_No)'Receipt No',a.Roll_Number 'Roll No',a.GR_number 'GR No',
convert(varchar,a.applicant_type) Studentcode,
a.name+' '+a.father_name+' '+a.surname as 'Name',(a.uniform_fee)'Amount',b.AcadmicYear 'Year',convert(varchar,a.Created_On,103)'Date',
(select 'UF') 'Fee Type',a.Batch_Code 'BatchCode',a.class_name std,upper(a.division) 'division',
a.created_on,a.istransfer,a.Acadmic_Year,
isnull(a.No_month_fees,0) 'noofmonth',a.uniform_type 'Fee_Type',a.id,a.total_fee 'Total Fee' 
from tbladmissionfeemaster a, tblcompanymaster b
where  a.acadmic_year={0} and a.applicant_type='{1}' and a.Acadmic_Year=b.CompanyCode and a.applicant_type!='NEW' and a.uniform_fee!=0.00
UNION ALL
select distinct(a.Receipt_No)'Receipt No',a.Roll_Number 'Roll No',a.GR_number 'GR No',convert(varchar,a.applicant_type) Studentcode,
a.name+' '+a.father_name+' '+a.surname as 'Name',(a.book_fee)'Amount',b.AcadmicYear 'Year',convert(varchar,a.Created_On,103)'Date',
(select 'BKF') 'Fee Type',a.Batch_Code 'BatchCode',a.class_name std,upper(a.division) 'division',
a.created_on,a.istransfer,a.Acadmic_Year,
isnull(a.No_month_fees,0) 'noofmonth',a.Book_type 'Fee_Type',a.id,a.total_fee 'Total Fee' 
from tbladmissionfeemaster a, tblcompanymaster b
where  a.acadmic_year={0} and a.applicant_type='{1}' and a.Acadmic_Year=b.CompanyCode and a.applicant_type!='NEW' and a.book_fee!=0.00
UNION ALL
select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,name+' '+father_name+' '+surname as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'ITF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name
", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentCode);
                }
                else
                {

                    //                    selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,name+' '+father_name+' '+surname as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
                    //case when Fee_Type=2 then 'TF' 
                    //	 when Fee_Type=3 then 'ITF' 
                    //	 when Fee_Type=4 then 'TRF' 
                    //	 when Fee_Type=5 then 'UF' 
                    //	 when Fee_Type=6 then 'BKF' 
                    //	 when Fee_Type=7 then 'ADF'
                    //     when Fee_Type=8 then 'TF'
                    //     when Fee_Type=9 then 'TUF' 
                    //     when Fee_Type=10 then 'DF' 
                    //     when Fee_Type=11 then 'BF' 
                    //     when Fee_Type=12 then 'IF' 
                    //     when Fee_Type=14 then 'OF' 
                    //END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
                    //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
                    //where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4  and Fee_Type!=6 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and
                    //a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and 
                    //c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  and a.acadmic_year=c.acadmic_year and a.Acadmic_Year=e.Acadmic_Year 
                    //  order by receipt_no", AcadmicCode, studentCode);
                    selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,name+' '+father_name+' '+surname as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'ITF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BOF' 
	 when Fee_Type=7 then 'MISF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BUF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4  and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and
a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and 
c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  and a.acadmic_year=c.acadmic_year and a.Acadmic_Year=e.Acadmic_Year 
  order by receipt_no", AcadmicCode, studentCode);




                }
            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);
            //DataSet ds1 = new DataSet();
            //ds1 = new AdditionalFeeDetails();
            DataTable dtExpence = new DataTable();
            dtExpence.Columns.Add("SrNo");
            //dtExpence.Columns.Add("Standard");
            //dtExpence.Columns.Add("RollNo");
            //dtExpence.Columns.Add("StudentCode");
            //dtExpence.Columns.Add("Name");
            dtExpence.Columns.Add("ReceivedAmount");
            dtExpence.Columns.Add("Date");
            dtExpence.Columns.Add("ReceiptNo");
            dtExpence.Columns.Add("Type");
            int cnt = 1;
            if (dtfees.Rows.Count > 0)
            {
                // save datatable for download
                HttpContext.Current.Session["dt"] = dtfees;
                // operation.createhtml(dtfees, "DailyCollectionRegister", "Daily Collection Receipt Register");
                int count = 1;
                decimal totalAmount1 = 0;
                BusinessEntities bussiness = null;
                for (int j = 0; j < dtfees.Rows.Count; j++)//(DataRow dtfees.Rows[j] in dtfees.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(dtfees.Rows[j]["date"]);
                    string acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    if (j == 0)
                        bussiness.Acadmicyear = acadmicyear;
                    else if (acadmicyear == (Convert.ToString(dtfees.Rows[j - 1]["year"]).ToUpper()))
                    {
                        bussiness.Acadmicyear = "-";
                    }
                    else
                        bussiness.Acadmicyear = acadmicyear;
                    //bussiness.Acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                    string div = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);
                    if (j == 0)
                        bussiness.strClass = div;// Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);
                    else if (div.Trim() == (Convert.ToString(dtfees.Rows[j - 1]["division"]) == "" ? Convert.ToString(dtfees.Rows[j - 1]["std"]) : Convert.ToString(dtfees.Rows[j - 1]["std"]) + "/" + Convert.ToString(dtfees.Rows[j - 1]["division"])).Trim())
                    {
                        bussiness.strClass = "-";
                    }
                    else
                        bussiness.strClass = div;
                    bussiness.BatchCode = Convert.ToString(dtfees.Rows[j]["BatchCode"]);
                    string rollno = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    if (j == 0)
                        bussiness.GRNumber = rollno;
                    else if (rollno == Convert.ToString(dtfees.Rows[j - 1]["Roll No"]))
                    {
                        bussiness.GRNumber = "-";
                    }
                    else
                        bussiness.GRNumber = rollno;

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                    totalAmount1 += Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);

                    string name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();

                    if (j == 0)
                        bussiness.Name = name;
                    else if (name == (Convert.ToString(dtfees.Rows[j - 1]["Name"]).ToUpper()))
                    {
                        bussiness.Name = "-";
                    }
                    else
                        bussiness.Name = name;
                    string studentcode = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();
                    if (j == 0)
                        bussiness.StudentCode = studentcode;
                    else if (studentcode == (Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper()))
                    {
                        bussiness.StudentCode = "-";
                    }
                    else
                        bussiness.StudentCode = studentcode;

                    bussiness.Remarks = Convert.ToString(dtfees.Rows[j]["fee type"]);
                    bussiness.TotalFee = totalAmount1;
                    string Month = "";

                    if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "10")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);


                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "11")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "7")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=7 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "13")
                    {
                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=13 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = NMonth;

                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    bussiness.Remark1 = Month.ToUpper();
                    ilist.Add(bussiness);
                    try
                    {
                        DataRow dr1 = dtExpence.NewRow();
                        dr1["SRNo"] = count;
                        dr1["ReceivedAmount"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        dr1["Date"] = Convert.ToString(dtfees.Rows[j]["date"]);
                        dr1["ReceiptNo"] = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                        dr1["Type"] = Convert.ToString(dtfees.Rows[j]["fee type"]);
                        dtExpence.Rows.Add(dr1);

                    }
                    catch (Exception ex)
                    {
                    }
                    count++;

                }
            }
            HttpContext.Current.Session["AdditionalFeeDetails1"] = dtExpence;
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> ViewStudentAcadmicyeardetails(string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            #region old 
            //            string selectstatment = string.Format(@"SELECT Applicant_Type 'Code',Receipt_No 'ReceiptNo',
            //UPPER(Name)+' '+upper(FATHER_NAME)+' '+upper(SURNAME) as 'Name',acadmicyear 'Year',CompanyCode 'Acadmic Year'
            //            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type='{0}'", StudentCode);
            #endregion old
            string selectstatment = string.Format(@"SELECT Applicant_Type 'Code',Receipt_No 'ReceiptNo',
UPPER(Name)+' '+upper(FATHER_NAME)+' '+upper(SURNAME) as 'Name',acadmicyear 'Year',CompanyCode 'Acadmic Year'
            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type='{0}'   order by acadmicYear desc", StudentCode);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["ReceiptNo"]);
                    //business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.StudentCode = Convert.ToString(rows["Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.Acadmicyear = Convert.ToString(rows["Year"]);
                    business.AccountId = Convert.ToInt32(rows["Acadmic Year"]);
                    business.Remark1 = Convert.ToInt32(rows["Acadmic Year"]) + "_" + Convert.ToInt32(rows["ReceiptNo"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DataTable dtIncome = new DataTable();
        DataTable dtExpence = new DataTable();

        dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
        dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

        Double dtIncomevalue = 0;
        Double dtExpencevalue = 0;
        OperationClass operation = new OperationClass();
        for (int i = 0; i < dtIncome.Rows.Count; i++)
        {
            dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
        }
        for (int i = 0; i < dtExpence.Rows.Count; i++)
        {
            dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
        }
        DataRow dr = dtIncome.NewRow();
        dr["SrNo"] = "";
        dr["TotalAmount"] = "Total Fees";
        dr["ReceivedAmount"] = dtIncomevalue;
        dr["Date"] = "";
        dr["ReceiptNo"] = "";
        dr["Type"] = "";
        dr["Month"] = "";
        dr["Balance"] = "";
        dtIncome.Rows.Add(dr);


        DataRow dr1 = dtExpence.NewRow();
        dr1["SrNo"] = "Total Fees";
        dr1["ReceivedAmount"] = dtExpencevalue;
        dr1["Date"] = "";
        dr1["ReceiptNo"] = "";
        dr1["Type"] = "";
        dtExpence.Rows.Add(dr1);
        //HttpContext.Current.Session["dtIncomess"] = dtIncome;
        //HttpContext.Current.Session["dtExpencess"] = dtExpence;
        //double val1 =dtIncomevalue;
        //HttpContext.Current.Session["dtIncomevalue"] = val1;
        //double val11 = dtExpencevalue;
        //HttpContext.Current.Session["dtExpencevalue"] = val11;
        try
        {
            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dtIncome;
            GridView1.CellPadding = 5;
            GridView1.DataBind();

            GridView GridView2 = new GridView();
            GridView2.AllowPaging = false;
            GridView2.DataSource = dtExpence;
            GridView2.CellPadding = 5;
            GridView2.DataBind();
            Response.ContentType = "application/pdf ";
            Response.AddHeader("content-disposition",
                "attachment;filename=AllFeeDetails.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();

            DataTable dt = operation.GetTable4Command("select upper(OrgName) OrgName,Address,Trust from tblorgmaster");


            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:medium; font-family:Book Antiqua; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td style='text-align:center;'><span style='font-size:14px; font-weight:bold; font-family:Book Antiqua;'>" + dt.Rows[0]["Trust"] + "</span><br/><span style='font-size:18px; font-family:Book Antiqua;'>" + dt.Rows[0]["OrgName"] + "</span></td>");
            sw.WriteLine("<Tr><Td align='center' >" + dt.Rows[0]["Address"] + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table style='font-size:medium; font-weight:500; font-style:times new roman;' ><tr><td colspan='2' style='height:20px;'></td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("NAME : " + HttpContext.Current.Session["StudentName"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("STUDENT CODE : " + HttpContext.Current.Session["StudentCode"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("STD : " + HttpContext.Current.Session["Standard"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("ROLLNO : " + HttpContext.Current.Session["RollNo"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>ACADMIC YEAR : " + HttpContext.Current.Session["Acadmicyear"]);
            sw.WriteLine("</td><td>Date:" + System.DateTime.Today.ToShortDateString());
            sw.WriteLine("</td></tr>");
            sw.WriteLine("</Table>");
            sw.WriteLine("<table border='0'><tr><td colspan='2'><b>FEE DETAILS : </b></td></tr>");

            sw.WriteLine("<tr><td colspan='2'>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.RenderControl(hw);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td colspan='2'><blockquote>    </blockquote></td></tr>");
            if (dtExpence.Rows.Count < 0)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            else if (dtExpence.Rows.Count > 1)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table ><tr><td><b></b></td><td></td><td><b></b></td><td><b></b></td></tr>");
            sw.WriteLine("<tr><td colspan='4'>");
            sw.WriteLine("* FEE TYPES");
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>AF : Admission Fee </td>");
            sw.WriteLine("<td>ITF : IT Lab Fees </td>");
            sw.WriteLine("<td>TRF : Term Fees </td>");
            sw.WriteLine("<td>OF : Other Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>UF : Uniform Fees </td>");
            sw.WriteLine("<td>BKF : Book Fees </td>");
            sw.WriteLine("<td>ADF : Additional Fees </td>");
            sw.WriteLine("<td>TF : Transfer Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>TUF : Tution Fees </td>");
            sw.WriteLine("<td>DF : Dance Fees </td>");
            sw.WriteLine("<td>BF : Bus Fees </td>");
            sw.WriteLine("<td>IF : Installment Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>Cheque Bounce Fees : 500 </td>");
            sw.WriteLine("<td>EF : Exam Fees</td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<tr>");

            sw.WriteLine("</Table>");
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);

            Response.End();
        }
        catch (Exception ex)
        {

        }

    }

    [WebMethod]
    public static List<BusinessEntities> PersonalDetails(string Receipt, string AcadmicCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        string cond = "";
        if (Convert.ToString(HttpContext.Current.Session["A_M"]) == "0")
        {
            cond = "and Applicant_type='" + Receipt + "'";
        }
        else
        {
            cond = "and b.Receipt_No='" + Receipt + "'";
        }
        try
        {
            #region
            //            string select = @"select distinct applicant_type 'Student Code',a.logincode, isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
            //b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
            //upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,b.AdmissionForm,b.LeavingCertificate,b.BirthCertificate,b.imagepath,a.imagepathF,a.imagepathM,b.AddressProofPhoto,b.AadharCardPhoto,
            //upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
            // convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
            // b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
            //  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
            //  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
            //  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
            //  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
            //  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.Religion --a.HandicapId
            //  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
            //  where Convert(varchar,student_code)=applicant_type 
            //  and b.acadmic_year=c.companyCode 
            //  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and b.acadmic_year=" + AcadmicCode + " and b.Receipt_No=" + Receipt + "";
            #endregion
            string select = string.Format(@"select distinct applicant_type 'Student Code',a.logincode, isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,b.AdmissionForm,b.LeavingCertificate,b.BirthCertificate,b.imagepath,a.imagepathF,a.imagepathM,b.AddressProofPhoto,b.AadharCardPhoto,
upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.Religion,a.PEN,a.APAAR_ID_NO --a.HandicapId
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type 
  and b.acadmic_year=c.companyCode 
  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and b.acadmic_year={0}{1}", AcadmicCode, cond);
            DataTable dtpersonal = oc.GetTable4Command(select);
            DataSet ds = new DataSet();
            ds = new PersonalDetails();
            if (dtpersonal.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtpersonal;
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.LeaveReason = Convert.ToString(rows["logincode"]);
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
                    business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.GRNumber = Convert.ToString(rows["GR"]);
                    business.StudentCode = Convert.ToString(rows["Student Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.FormNumber = Convert.ToString(rows["Form Number"]);
                    business._StuAddress = Convert.ToString(rows["AddressProofPhoto"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AddressProofPhoto"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AddressProofPhoto"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AddressProofPhoto"]);
                    business.EmailAddress = Convert.ToString(rows["AadharCardPhoto"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AadharCardPhoto"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AadharCardPhoto"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AadharCardPhoto"]);
                    business.ISBN = Convert.ToString(rows["imagepathF"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathF"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathF"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathF"]);
                    business.institute = Convert.ToString(rows["imagepathM"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathM"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathM"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathM"]);
                    business.Imagepath = Convert.ToString(rows["imagepath"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepath"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepath"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepath"]);
                    business.ATD = Convert.ToString(rows["BirthCertificate"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["BirthCertificate"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["BirthCertificate"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["BirthCertificate"]);
                    business.Author = Convert.ToString(rows["LeavingCertificate"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["LeavingCertificate"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["LeavingCertificate"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["LeavingCertificate"]);
                    business.AC = Convert.ToString(rows["AdmissionForm"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AdmissionForm"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AdmissionForm"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AdmissionForm"]);
                    business.LocalAddress = Convert.ToString(rows["Res Address"]) == "null" ? "-" : Convert.ToString(rows["Res Address"]) == "NULL" ? "-" : Convert.ToString(rows["Res Address"]) == " " ? "-" : Convert.ToString(rows["Res Address"]);
                    business.Address = Convert.ToString(rows["Per Address"]) == "null" ? "-" : Convert.ToString(rows["Per Address"]) == "NULL" ? "-" : Convert.ToString(rows["Per Address"]) == " " ? "-" : Convert.ToString(rows["Per Address"]);
                    business.Caste = Convert.ToString(rows["Caste"]) == "null" ? "-" : Convert.ToString(rows["Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Caste"]) == " " ? "-" : Convert.ToString(rows["Caste"]).ToUpper();
                    business.SubCaste = Convert.ToString(rows["Sub Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Sub Caste"]) == " " ? "-" : Convert.ToString(rows["Sub Caste"]).ToUpper();
                    business.BirthDate = Convert.ToString(rows["Birth Date"]) == "null" ? "-" : Convert.ToString(rows["Birth Date"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Date"]) == " " ? "-" : Convert.ToString(rows["Birth Date"]);
                    business.BirthPlace = Convert.ToString(rows["Birth Place"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Place"]) == "null" ? "-" : Convert.ToString(rows["Birth Place"]) == "0" ? "-" : Convert.ToString(rows["Birth Place"]) == " " ? "-" : Convert.ToString(rows["Birth Place"]).ToUpper();
                    business.Gender = Convert.ToString(rows["Gender"]);
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Father Name"]).ToUpper();
                    business.MotherName = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    business.MotherTongue = Convert.ToString(rows["Mother Tongue"]) == "null" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "NULL" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "0" ? "-" : Convert.ToString(rows["Mother Tongue"]) == " " ? "-" : Convert.ToString(rows["Mother Tongue"]).ToUpper();
                    business.FatherMobile = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Mobile"]) == "0" ? "-" : Convert.ToString(rows["Father Mobile"]);
                    business.MotherMobile = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Mobile"]) == "0" ? "-" : Convert.ToString(rows["Mother Mobile"]);
                    business.SelfMobile = Convert.ToString(rows["Self Mobile"]) == "NULL" ? "-" : Convert.ToString(rows["Self Mobile"]) == "0" ? "-" : Convert.ToString(rows["Self Mobile"]);
                    business.Height = Convert.ToString(rows["Height"]) == "NULL" ? "-" : Convert.ToString(rows["Height"]) == "null" ? "-" : Convert.ToString(rows["Height"]) == "0" ? "-" : Convert.ToString(rows["Height"]) == " " ? "-" : Convert.ToString(rows["Height"]);
                    business.Weight = Convert.ToString(rows["Weight"]) == "NULL" ? "-" : Convert.ToString(rows["Weight"]) == "null" ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]) == " " ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]);
                    business.Remark1 = Convert.ToString(rows["AadharCard"]) == "NULL" ? "-" : Convert.ToString(rows["AadharCard"]) == "null" ? "-" : Convert.ToString(rows["AadharCard"]) == "0" ? "-" : Convert.ToString(rows["AadharCard"]) == " " ? "-" : Convert.ToString(rows["AadharCard"]); ;
                    business.strClass = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper();
                    business.Acadmicyear = Convert.ToString(rows["Acadmic Year"]);
                    business.Email = Convert.ToString(rows["Email_Address"]) == "NULL" ? "-" : Convert.ToString(rows["Email_Address"]) == "null" ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]) == " " ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]);
                    business.BloodGroup = Convert.ToString(rows["Blood_Group"]) == "NULL" ? "-" : Convert.ToString(rows["Blood_Group"]) == "null" ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]) == " " ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"].ToString().ToUpper() == "SELECT" ? "-" : Convert.ToString(rows["Blood_Group"]));
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]) == "NULL" ? "-" : Convert.ToString(rows["Applicant_type"]) == "null" ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]) == " " ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]);
                    business.Date = Convert.ToString(rows["Admission_Date"]) == "NULL" ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]) == " " ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]);
                    business.Uid = Convert.ToString(rows["Uid"]) == "NULL" ? "-" : Convert.ToString(rows["Uid"]) == "null" ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]) == " " ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]);
                    business.HandicapId = Convert.ToString(rows["Religion"]) == "NULL" ? "-" : Convert.ToString(rows["Religion"]) == "null" ? "-" : Convert.ToString(rows["Religion"]) == " " ? "-" : Convert.ToString(rows["Religion"]);
                    business.pen = Convert.ToString(rows["PEN"]) == "NULL" ? "-" : Convert.ToString(rows["PEN"]) == "null" ? "-" : Convert.ToString(rows["PEN"]) == "" ? "-" : Convert.ToString(rows["PEN"]);
                    business.apaarID = Convert.ToString(rows["APAAR_ID_NO"]) == "NULL" ? "-" : Convert.ToString(rows["APAAR_ID_NO"]) == "null" ? "-" : Convert.ToString(rows["APAAR_ID_NO"]) == "" ? "-" : Convert.ToString(rows["APAAR_ID_NO"]);
                    //DataTable dt1 = oc.GetTable4Command(string.Format(@"select handicaptype from tblhandicap where handicapid={0}", Convert.ToString(rows["handicapid"] == DBNull.Value ? "0" : rows["handicapid"])));
                    //if (Convert.ToString(rows["handicapid"]) == "0" || rows["handicapid"] == DBNull.Value)
                    //{
                    //    string handi = "-";
                    //    business.HandicapId = handi;

                    //}
                    //else
                    //{
                    //    business.HandicapId = Convert.ToString(dt1.Rows[0]["handicaptype"]) == "NULL" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "null" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "0" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == " " ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "0" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"] == DBNull.Value ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]));

                    //}
                    ilist.Add(business);
                    DataRow dr1 = ds.Tables["PersonalDetails"].NewRow();
                    dr1["Standard"] = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper(); ;
                    dr1["RollNumber"] = Convert.ToInt32(rows["RN"]);
                    dr1["GrNo"] = Convert.ToString(rows["GR"]);
                    dr1["FormNo"] = Convert.ToString(rows["Form Number"]);
                    dr1["StudentName"] = Convert.ToString(rows["Name"]);
                    dr1["SelfMobileNo"] = Convert.ToString(rows["Self Mobile"]) == "NULL" ? " " : Convert.ToString(rows["Self Mobile"]) == "0" ? " " : Convert.ToString(rows["Self Mobile"]);
                    dr1["FatherName"] = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    dr1["FatherMobileNo"] = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Father Mobile"]) == "0" ? " " : Convert.ToString(rows["Father Mobile"]);
                    dr1["MotherName"] = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    dr1["MotherMobileNo"] = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Mother Mobile"]) == "0" ? " " : Convert.ToString(rows["Mother Mobile"]);
                    dr1["ResidentialAddress"] = Convert.ToString(rows["Res Address"]);
                    dr1["PermanantAddress"] = Convert.ToString(rows["Per Address"]);
                    dr1["Gender"] = Convert.ToString(rows["Gender"]);
                    dr1["DateOfBirth"] = Convert.ToString(rows["Birth Date"]);
                    dr1["BirthPlace"] = Convert.ToString(rows["Birth Place"]) == "NULL" ? " " : Convert.ToString(rows["Birth Place"]);
                    dr1["AcadmicYear"] = Convert.ToString(rows["Acadmic Year"]);
                    dr1["Caste"] = Convert.ToString(rows["Caste"]);
                    dr1["Sub-Caste"] = Convert.ToString(rows["Sub Caste"]) == "null" ? " " : Convert.ToString(rows["Sub Caste"]); ;
                    dr1["Height"] = Convert.ToString(rows["Height"]) == "NULL" ? " " : Convert.ToString(rows["Height"]) == "0" ? " " : Convert.ToString(rows["Height"]);
                    dr1["Weight"] = Convert.ToString(rows["Weight"]) == "NULL" ? " " : Convert.ToString(rows["Weight"]) == "0" ? " " : Convert.ToString(rows["Weight"]);
                    dr1["MotherTongue"] = Convert.ToString(rows["Mother Tongue"]);
                    dr1["AadharNo"] = Convert.ToString(rows["AadharCard"]) == "NULL" ? " " : Convert.ToString(rows["AadharCard"]);

                    dr1["EmailID"] = Convert.ToString(rows["Email_Address"]) == "NULL" ? " " : Convert.ToString(rows["Email_Address"]);
                    dr1["Blood"] = Convert.ToString(rows["Blood_Group"]) == "NULL" ? " " : Convert.ToString(rows["Blood_Group"]);
                    dr1["AdmDate"] = Convert.ToString(rows["Admission_Date"]) == "NULL" ? " " : Convert.ToString(rows["Admission_Date"]);
                    dr1["Applicant"] = Convert.ToString(rows["Applicant_type"]) == "NULL" ? " " : Convert.ToString(rows["Applicant_type"]);
                    dr1["Uid"] = Convert.ToString(rows["Uid"]) == "NULL" ? " " : Convert.ToString(rows["Uid"]);
                    // dr1["Handicap"] = Convert.ToString(rows["HandicapId"]) == "NULL" ? " " : Convert.ToString(rows["HandicapId"]);
                    dr1["Handicap"] = Convert.ToString(rows["Religion"]) == "NULL" ? " " : Convert.ToString(rows["Religion"]);
                    ds.Tables["PersonalDetails"].Rows.Add(dr1);

                }
            }
            HttpContext.Current.Session["PersonalDetails1"] = ds;
            DataTable dtrs = ds.Tables[0];
            HttpContext.Current.Session["PersonalStudentDetails"] = dtrs;
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> FamilyDetails(string Receipt, string AcadmicCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string select = @"SELECT upper(a.Father_Name) 'Father Name',isnull(Father_Occupation,'') Father_Occupation,
            isnull(Mother_Occupation,'') Mother_Occupation FROM tblstudentmaster a,tbladmissionfeemaster b where  convert(varchar,a.Student_Code)=b.Applicant_type  
            and b.Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + " and Receipt_No=" + Receipt + "";
            DataTable dtfamily = oc.GetTable4Command(select);
            if (dtfamily.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfamily;
                foreach (DataRow rows in dtfamily.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    business.FatherOccupation = Convert.ToString(rows["Father_Occupation"]);
                    business.MotherOccupation = Convert.ToString(rows["Mother_Occupation"]);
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
    public static List<BusinessEntities> PreviousFeeDetails(string studentCode, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (studentCode != "" && studentCode.ToUpper() != "NEW")
            {
                string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',
applicant_type Studentcode,name+' '+father_name+' '+surname as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,No_Month_Fees 'noofmonth',1 Fee_Type,a.id from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and a.class_name=d.class_name and a.acadmic_year={0} and applicant_type='{1}'
union all
select receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,name+' '+father_name+' '+surname as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'CF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'SLB'
     when Fee_Type=8 then 'TRF'
     when Fee_Type=9 then 'CF' 
END	 'Fee Type',b.BatchCode,a.created_on, 0 istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,No_Month_Fees 'noofmonth',1 Fee_Type,a.id
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = convert(varchar(10),b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_id and a.acadmic_year={0} and applicant_no='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1, studentCode);
                DataTable dtfees = operation.GetTable4Command(selectstatement);

                if (dtfees.Rows.Count > 0)
                {
                    // save datatable for download
                    HttpContext.Current.Session["dt"] = dtfees;
                    // operation.createhtml(dtfees, "DailyCollectionRegister", "Daily Collection Receipt Register");
                    int count = 1;
                    decimal totalAmount = 0;
                    BusinessEntities bussiness = null;
                    foreach (DataRow row in dtfees.Rows)
                    {
                        bussiness = new BusinessEntities();
                        bussiness.SrNo = count;
                        bussiness.Date = Convert.ToString(row["date"]);

                        bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);

                        bussiness.IsTransfer = Convert.ToBoolean(row["istransfer"]);

                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["studentcode"]).ToUpper();
                        bussiness.Remarks = Convert.ToString(row["fee type"]);
                        bussiness.TotalFee = totalAmount;

                        //get month 
                        string Month = "";
                        if (Convert.ToString(row["fee_type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "" ? "0" : Convert.ToString(row["noofmonth"]));
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                    if (intMonth < 6)
                                    {
                                        if (i + 6 != 6)
                                        {
                                            Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                    }
                                    else
                                        Month = Month + "-" + operation.GetMonth(i - 6);
                            }
                        }
                        else if (Convert.ToString(row["fee_type"]) == "2")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1}  and student_code={0}", bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(sum(No_Month_Fees),0)
 from tblfeemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.acadmic_year={1} and applicant_no='{0}' and receipt_no!={2} and a.id < {3}", bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1, bussiness.ReceiptNo, Convert.ToInt32(row["Id"])));


                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "" ? "0" : Convert.ToString(row["noofmonth"]));
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1);

                                // Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "0" ? "0" : Convert.ToString(row["noofmonth"])) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        bussiness.Remark1 = Month.ToUpper();

                        ilist.Add(bussiness);
                        count++;

                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> PendingFeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        try
        {

            int ii = 0, zx = 12, zb = 0, busm = 0, DropMonth = 5;

            string condition = "", sqlstatement = "";

            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.name+' '+a.father_name+' '+a.surname) Name,a.Division,a.Roll_Number 'Roll No',
Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,
--isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,
--isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,
a.Fee_Paid,isbounced,
a.Net_Fee,isnull(a.Term_Fee_I,0)Term_Fee_I,
isnull(a.Term_Fee_II,0)Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
where  a.batch_code=b.BatchCode and a.Class_name=b.Batch_for and a.Division=c.division and b.Batch_for=c.Class_Name and b.BatchCode=c.BatchCode and a.acadmic_year=b.acadmic_year and
b.Acadmic_Year=c.Acadmic_year and a.Acadmic_Year={0} and applicant_type='{1}'
order by a.Batch_Code,a.Class_name,a.Roll_Number", AcadmicCode, studentCode);

            dtadmission = operation.GetTable4Command(sqlstatement);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("Code"),         new DataColumn("Name"),
                                new DataColumn("Roll No"),   new DataColumn("Std"),    //4   
                                new DataColumn("Tuition"),
                                new DataColumn("Tuition Fee"),      new DataColumn("Computer"),     //7        
                                new DataColumn("Computer Fee"),          new DataColumn("Term-I"),//9
                                new DataColumn("Term-II"),//10
                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),//12
                                new DataColumn("Installment"),              new DataColumn("Total Pending"),//14
                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//16
                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//18
                                new DataColumn("TuitionMon"),      new DataColumn("ComputerMon"),//20
                                new DataColumn("BusMon"),      new DataColumn("DanceMon"),//22
                                new DataColumn("IsDiscount"),  new DataColumn("balance_Amount"),
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe1 = 0, Termrowfe = 0, Installrowfe = 0,
                        TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0, balance_Amount = 0, TotalExam = 0;
                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";


                    decimal TuitionMonth = 0, ComputerMonth = 0, TermI = 0, TermII = 0, Installment = 0, Duration = 0;
                    string ExamType = ""; string[] Exm12;

                    Int32 CalMonth = 0;

                    decimal PreviousInstallment = 0;

                    //DataView dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataView dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);



                    DataRow row = dtmain.NewRow();
                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,isnull((select sum(isnull(no_month_fees,0)) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}),0) noofmonth
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                         studentCode, AcadmicCode));

                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.ServiceStart) 'date'from tblbusdetailsinfo a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,ServiceStart,
                                    c.acadmic_year", studentCode, AcadmicCode));

                    if (dtDance.Rows.Count > 0)
                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
                    if (dtBus.Rows.Count > 0)
                        RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);

                    //                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
                    //(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
                    //(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
                    //(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi2,
                    //(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
                    //(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year=1 and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
                    //(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
                    //(select max(ISNULL(balance_Amount,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) balance_Amount
                    //from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));



                    string prema = operation.ExecuteScalar4Command(string.Format(@"select top 1 cast( balance_amount as varchar) from tblfeemaster 
where Applicant_No='{1}' 
and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc", AcadmicCode, studentCode));

                    DataTable DtFeemaster = new DataTable();
                    if (prema != "")
                    {

                        DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi2,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
(select top 1  balance_amount from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) balance_amount,
(select top 1  PreviousInstallment from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) PreviousInstallment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));
                    }

                    else
                    {
                        DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi2,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
(select top 1 cast ( balance_fee as varchar)from tbladmissionfeemaster where Applicant_type='{1}'  and Acadmic_Year={0} order by receipt_no desc) balance_amount,
(select top 1  PreviousInstallment from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) PreviousInstallment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));
                    }

                    #region

                    if (RegBus == 6 || RegDance == 6)
                        zb = 1;
                    else if (RegBus == 7 || RegDance == 7)
                        zb = 2;
                    else if (RegBus == 8 || RegDance == 8)
                        zb = 3;
                    else if (RegBus == 9 || RegDance == 9)
                        zb = 4;
                    else if (RegBus == 10 || RegDance == 10)
                        zb = 5;
                    else if (RegBus == 11 || RegDance == 11)
                        zb = 6;
                    else if (RegBus == 12 || RegDance == 12)
                        zb = 7;
                    else if (RegBus == 1 || RegDance == 1)
                        zb = 8;
                    else if (RegBus == 2 || RegDance == 2)
                        zb = 9;
                    else if (RegBus == 3 || RegDance == 3)
                        zb = 10;
                    else if (RegBus == 4 || RegDance == 4)
                        zb = 11;
                    else if (RegBus == 5 || RegDance == 5)
                        zb = 12;

                    busm = 12 - (zb - 1);

                    #endregion

                    if (DtFeemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows1 in DtFeemaster.Rows)
                        {
                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
                            TermI = Convert.ToDecimal(rows1["Termi2"]);
                            TermII = Convert.ToDecimal(rows1["Termii"]);
                            // isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
                            balance_Amount = Convert.ToDecimal(rows1["balance_Amount"] == DBNull.Value ? 0 : rows1["balance_Amount"]);
                            PreviousInstallment = Convert.ToDecimal(rows1["PreviousInstallment"] == DBNull.Value ? 0 : rows1["PreviousInstallment"]);
                            if (Convert.ToString(dtadmission.Rows[0]["isbounced"]) == "True")
                            {
                                Installment = 0;
                            }
                            else
                                Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"select distinct Exams from tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0}",
                                  AcadmicCode, studentCode));
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermI = 0; TermII = 0; Installment = 0; balance_Amount = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[12] = 0; row[13] = 0; row[14] = 0; row[15] = 0; row[16] = 0; row[17] = 0; row[18] = 0; row[21] = 0; row[22] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        decimal GrandPending = 0;
                        row[0] = Convert.ToInt32(ii);

                        #region Tuition

                        Int32 strmon21 = 0;
                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"].ToString() == "" ? "1" : rr["No_Month_Fees"]));
                        if (Convert.ToInt32(MonthT) < Convert.ToInt32(zx))
                            counts = Convert.ToInt32(zx) - Convert.ToInt32(MonthT);
                        else
                            counts = 0;

                        if (counts > 0)
                        {
                            CalMonth = Convert.ToInt32(12 - Convert.ToInt32(MonthT.ToString() == "" ? "0" : MonthT.ToString()));

                            strmon21 = 12 - CalMonth + 1;
                            if (strmon21 > 0 && strmon21 < 13)
                            {
                                string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
                                string c2 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (b2 == c2)
                                    Tuitionrowty = Convert.ToString(b2) + " | " + counts;
                                else
                                    Tuitionrowty = Convert.ToString(b2 + "-" + c2) + " | " + counts;
                                Tuitionrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["month_fee"]) * Convert.ToInt32(counts.ToString() == "" ? "0" : counts.ToString()));
                                GrandPending += Tuitionrowfe;
                                Tuitionrowmn = counts;
                            }
                        }
                        #endregion

                        #region Computer

                        Int32 strmon2 = 0, compmonth1 = 0;
                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
                        {
                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

                            if (Convert.ToInt32(rr["Duration"]) == 1)
                            {
                                strmon2 = 12 - Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                                compmonth1 = Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 2)
                            {
                                strmon2 = 4 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 3);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 3)
                            {
                                strmon2 = 2 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 6);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 4)
                            {
                                strmon2 = 1 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 12);
                            }
                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
                            if (a11 > 0 && a11 < 13)
                            {
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + strmon2;
                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
                                GrandPending += Computerrowfe;
                                Computerrowmn = compmonth1;
                            }
                        }

                        #endregion


                        #region TermI

                        decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
                        Termrowfe1 = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
                        GrandPending += Convert.ToDecimal(Termrowfe1.ToString() == "" ? "0" : Termrowfe1.ToString());

                        #endregion

                        #region TermII

                        decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
                        Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());
                        GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

                        #endregion

                        #region Installment
                        int isbounce = 0;
                        string sql1 = operation.ExecuteScalar4Command(string.Format(@"select top 1(Receipt_Amount) from tblfeemaster where
applicant_no={0} and acadmic_year={1}", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        if (sql1 == "")
                        {

                            isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
                        }
                        int Isbounced = 0;
                        Isbounced = isbounce;
                        decimal discountamt = 0;
                        string sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster where Applicant_No={0}
and acadmic_year={1}
order by Created_On desc", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
                        where applicant_no='{0}' and acadmic_year={1}", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        string str1 = operation.ExecuteScalar4Command(str);

                        //Commented NK
                        //if (Isbounced == 1 && str1 == "")
                        //{
                        //    //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        //    Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                        //}

                        //else if (Isbounced == 1 && str1 != "")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                        //}
                        //else if (sql2.ToUpper() == "TRUE")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                        //}
                        //else
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));


                        //Code NK
                        if (DtFeemaster.Rows.Count > 0)
                        {
                            Installrowfe = PreviousInstallment;
                        }
                        else
                        {
                            if (Isbounced == 1 && str1 == "")
                            {
                                //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                                Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                            }

                            else if (Isbounced == 1 && str1 != "")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                            }
                            else if (sql2.ToUpper() == "TRUE")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                            }
                            //moti new
                            // else if(sql2.ToUpper() =="")
                            //  {                               
                            //     Installrowfe = Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment);
                            // }
                            //moti end
                            else
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                            }
                        }


                        GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());



                        #endregion

                        #region Exam

                        int Exax = 0, a = 0, b11 = 0, b22 = 0;
                        string ExamA = Convert.ToString(rr["Exam"]);
                        string[] Exm2 = ExamType.Split(',');
                        string[] Exm1 = ExamA.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "" || pqr.Trim() == "0")
                                a = 1;
                            else if (pqr.Trim() == "1")
                                b11 = 1;
                            else if (pqr.Trim() == "2")
                                b22 = 2;
                        }
                        Examrowty = Convert.ToString(b11.ToString() != "1" && b22.ToString() != "2" ? "Sem-I & Sem-II" : b11.ToString() == "1" && b22.ToString() == "2" ? "--" : (b11.ToString() == "1" && b22.ToString() != "2") ? "Sem=II" : b11.ToString());
                        Examrowfe = Convert.ToDecimal(b11.ToString() != "1" && b22.ToString() != "2" ? (Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : b11.ToString() == "1" && b22.ToString() == "2" ? "0" : (b11.ToString() == "1" && b22.ToString() != "2") ? Convert.ToDecimal(rr["ExamFee"]).ToString() : b11.ToString());
                        GrandPending += Examrowfe;

                        #endregion

                        #region Bus

                        Int32 count = 0;

                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetBusdetails) == 2)
                        {
                            Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                            //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
                            Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

                            Busrowfe = Busrowmn * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                            Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
                            if (Convert.ToString(aa1) != "0")
                            {
                                for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
                                {
                                    if (i > 12)
                                        count = i - 12;
                                    else
                                        count = i;
                                }
                                string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                string c = Convert.ToString(operation.GetMonthDan("5"));
                                if (b == c)
                                    Busrowty = Convert.ToString(b) + " | " + Busrowmn;
                                else
                                    Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                            }
                            GrandPending += Busrowfe;
                        }

                        #endregion

                        #region Dance

                        //                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblStudentRegisterforDance
                        //                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                        //                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        //                        if (Convert.ToInt32(GetDancedetails) == 2)
                        //                        {
                        //                            Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                        //                            string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                        //                            Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                        //                            Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                        //                            Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                        //                            if (Dancerowmn != 0)
                        //                            {
                        //                                if (Convert.ToInt32(danc) > 12)
                        //                                    danc = Convert.ToInt32(danc) - 12;
                        //                                for (Int32 i = danc; i < total; i++)
                        //                                {
                        //                                    if (i > 12)
                        //                                        a = i - 12;
                        //                                    else
                        //                                        a = i;
                        //                                }
                        //                                string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                        //                                string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        //                                if (getmonth == getmonth1)
                        //                                    Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
                        //                                else
                        //                                    Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
                        //                                Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
                        //                            }
                        //                            GrandPending += Dancerowfe;
                        //                        }
                        #endregion

                        if (Tuitionrowmn < zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0 || Termrowfe1 != 0)
                        {
                            row[1] = rr["Code"]; row[2] = rr["Name"];
                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
                            row[22] = rr["Isdiscount"];
                            row[24] = balance_Amount;
                            if (Tuitionrowmn <= zx)
                            {
                                row[5] = Tuitionrowty;
                                row[6] = Tuitionrowfe;
                                row[19] = Tuitionrowmn;
                            }
                            if (Computerrowmn < zx)
                            {
                                row[7] = Computerrowty;
                                row[8] = Computerrowfe;
                                row[20] = Computerrowmn;
                            }
                            if (Examrowty != "--")
                            {
                                row[11] = Examrowty;
                                row[12] = Examrowfe;
                            }
                            if (Installrowfe != 0 || balance_Amount != 0)
                            {
                                row[13] = Installrowfe + balance_Amount;
                            }
                            if (Termrowfe1 != 0)
                                row[9] = Termrowfe1;
                            if (Termrowfe != 0)
                                row[10] = Termrowfe;
                            if (RegBus != 0)
                            {
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == DBNull.Value ? "0" : dtBus.Rows[0]["Dmonth"]) - 1) < zx)
                                {
                                    row[15] = Busrowty;
                                    row[16] = Busrowfe;
                                }
                            }
                            if (RegDance != 0)
                            {
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtDance.Rows[0]["noofmonth"] == DBNull.Value ? "0" : dtDance.Rows[0]["noofmonth"]) - 1) < zx)
                                {
                                    row[17] = Dancerowty;
                                    row[18] = Dancerowfe;
                                }
                            }
                            row[14] = GrandPending;
                        }
                    }
                    dtmain.Rows.Add(row);
                }
                HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total Pending");
                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termi2 = 0, Termii = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0, balance_Amount1 = 0, totalbusdance = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    TotalPending = 0;

                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);

                    //if (Convert.ToBoolean(row["Isdiscount"]) == true)
                    //    business.num = 1;
                    //else
                    //    business.num = 0;
                    if (Convert.ToString(row["Isdiscount"] == DBNull.Value ? "0" : row["Isdiscount"]) == "1")
                        business.num = 1;
                    else
                        business.num = 0;

                    business.uniform = Convert.ToString(row["Tuition"]);
                    business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                    TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
                    Tuition += Convert.ToDecimal(row["Tuition Fee"]);
                    business.monthfee = Tuition;

                    business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    Termi2 += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    business.GrandTermI = Termi2;

                    business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    business.GrandTermII = Termii;

                    business.Arrears = Convert.ToDecimal(row["balance_Amount"]);

                    //TotalPending += Convert.ToDecimal(row["balance_Amount"]);

                    balance_Amount1 += Convert.ToDecimal(row["balance_Amount"]);
                    business.GrandSchoolfund = balance_Amount1;

                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                    TotalPending += Convert.ToDecimal(row["Installment"]);
                    Installmnt += Convert.ToDecimal(row["Installment"]);
                    business.GrandSchoolfund = Installmnt;

                    business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);
                    business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
                    TotalPending += Convert.ToDecimal(row["Exam Fee"]);
                    Exam += Convert.ToDecimal(row["Exam Fee"]);
                    business.Grandsport = Exam;

                    business.BookName = Convert.ToString(row["Computer"]);
                    business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
                    TotalPending += Convert.ToDecimal(row["Computer Fee"]);
                    Computer += Convert.ToDecimal(row["Computer Fee"]);
                    business.GrandComputer = Computer;

                    business.Source = Convert.ToString(row["Dance"]);
                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                    totalbusdance += Convert.ToDecimal(row["Dance Fee"]);
                    //TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                    Dance += Convert.ToDecimal(row["Dance Fee"]);
                    business.GrandDance = Dance;


                    business.Destination = Convert.ToString(row["Bus"]);
                    business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
                    totalbusdance += Convert.ToDecimal(row["Bus Fee"]);
                    //TotalPending += Convert.ToDecimal(row["Bus Fee"]);
                    Bus += Convert.ToDecimal(row["Bus Fee"]);
                    business.GrandBus = Bus;


                    /////Other fees
                    business._StuSchool = Convert.ToString(row["Dance"]);
                    business.dancefee = Convert.ToDecimal(row["Dance Fee"]);
                    totalbusdance += Convert.ToDecimal(row["Dance Fee"]);
                    //TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                    Dance += Convert.ToDecimal(row["Dance Fee"]);
                    business.GrandDance = Dance;

                    business.GrandTotal = TotalPending;
                    business.GrandBalance = totalbusdance;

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
    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtIncome = new DataTable();
            DataTable dtExpence = new DataTable();

            dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
            dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

            Double dtIncomevalue = 0, dtExpencevalue = 0;

            for (int i = 0; i < dtIncome.Rows.Count; i++)
            {
                dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
            }
            for (int i = 0; i < dtExpence.Rows.Count; i++)
            {
                dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
            }
            DataRow dr = dtIncome.NewRow();
            dr["SrNo"] = "";
            dr["TotalAmount"] = "Total Fees";
            dr["ReceivedAmount"] = dtIncomevalue;
            dr["Latefees"] = "";
            dr["Date"] = "";
            dr["ReceiptNo"] = "";
            dr["Type"] = "";
            dr["Month"] = "";
            dr["Balance"] = "";
            dtIncome.Rows.Add(dr);

            DataTable dts = dtIncome.DefaultView.ToTable(true, "SrNo", "Total", "DiscountAmount", "ReceivedAmount", "Latefees", "PaymentMode", "Date", "ReceiptNo", "Type", "Month", "Balance");

            DataRow dr1 = dtExpence.NewRow();
            dr1["SrNo"] = "Total Fees";
            dr1["ReceivedAmount"] = dtExpencevalue;
            dr1["Date"] = "";
            dr1["ReceiptNo"] = "";
            dr1["Type"] = "";
            dtExpence.Rows.Add(dr1);

            operation.CreateHTMLFileStudentDetails(dts, dtExpence, dtIncomevalue, dtExpencevalue, "StudentRecordDetails");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }
    [WebMethod]
    public static string CreateStudentdeatilsinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtdetails = (DataTable)HttpContext.Current.Session["PersonalStudentDetails"];

            operation.CreateHTMLFileRetrievalStudentDetails(dtdetails, "StudentPersonalDetails");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }



}
