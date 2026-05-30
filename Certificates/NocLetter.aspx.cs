using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Threading;
using System.Globalization;

public partial class HR_NocLetter : System.Web.UI.Page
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
       
        string Duplicate = "", NewNOC = "";
        if (!IsPostBack)
        {
            if (Request.QueryString["StudentCode"] != null && Request.QueryString["StudentCode"] != string.Empty)
            {
                //already taken NOC
                Duplicate = Request.QueryString["StudentCode"].ToString();
                Session["StudentCode"] = Duplicate;
            }
            else if (Request.QueryString["StudentCode"] != null && Request.QueryString["StudentCode"] != string.Empty)
            { //new  NOC
                NewNOC = Request.QueryString["StudentCode"].ToString();
                Session["StudentCode"] = NewNOC;
            }
        }
        
        //motistart   
        if (!IsPostBack)
        {
            HttpContext.Current.Session["student_for_NOC1"] = 0;
            if (Request.QueryString["jaanu"] != null && Request.QueryString["jaanu"] != string.Empty)
            {
                HttpContext.Current.Session["student_for_NOC1"] = Convert.ToString(Request.QueryString["jaanu"] == null ? Request.QueryString["moticode"] : Request.QueryString["jaanu"]);
            }

        }
        //endstart 
    }
    [WebMethod]
    public static List<BusinessEntities> Getstudentmoti(string moticode)
    {
        List<BusinessEntities> moti = new List<BusinessEntities>();
        OperationClass babu = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type, a.SurName +' '+ a.Name + ' '+ a.Father_Name as Name,batchCode,class_name,Division from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and a.acadmic_year={0} and a.applicant_type= '{1}' and isnull(iscancelled,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), moticode);

            DataTable dt = babu.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow no in dt.Rows)
                {
                    BusinessEntities sona = new BusinessEntities();
                    sona.Applicant = Convert.ToString(no["Applicant_type"]);
                    sona.BatchCode = Convert.ToString(no["batchCode"]);
                    sona.Name = Convert.ToString(no["Name"]);
                    sona.Caste = Convert.ToString(no["class_name"]);
                    sona.Division = Convert.ToString(no["Division"]);
                    moti.Add(sona);
                }
            }
        }

        catch (Exception es)
        {

        }
        return moti;
    }
    [WebMethod]
    public static List<BusinessEntities> fngetDivison(string class_name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "";
        Int32 inc;
        OperationClass opration = new OperationClass();
        try
        {
            sql = string.Format(@"select division from tblclassmaster where Acadmic_year={0} and Class_Name='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), class_name);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();


                   
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();

                    ilist.Add(bussiness);

                }
            }
        }
          catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string Std, string division, string Applicant, Int32 Isupdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "";
        Int32 inc;
        OperationClass opration = new OperationClass();
        try
        {
            if (BatchCode != "" && BatchCode.ToLower() != "yyy" && BatchCode.ToLower() != "select")
                condition += "and a.batch_code='" + Convert.ToString(BatchCode) + "'";
            if (Std != "" && Std.ToLower() != "select" && Std != "0")
                condition += "and a.class_name='" + Convert.ToString(Std) + "'";
            if (division != "" && division.ToLower() != "yyy" && division != "0" && division.ToLower() != "select")
                condition += "and a.division='" + Convert.ToString(division) + "'";
            if (Applicant != "" && Applicant.ToLower() != "yyy")
                condition += "and a.applicant_type='" + Convert.ToString(Applicant) + "'";
            int code = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            //string year = "select SUBSTRING(acadmicyear,1,4) from tblcompanymaster where CompanyCode='+code+' ";

            string year = opration.ExecuteScalar4Command(string.Format(@"select SUBSTRING(acadmicyear,1,4) from tblcompanymaster where CompanyCode={0}", code));

            string maxNoc = opration.ExecuteScalar4Command(string.Format(@"select isnull(MAX(noc_no),0) from tblnocdetails where acadmic_year={0}", code));
            if (maxNoc != "0")
            {
                inc = Convert.ToInt32((maxNoc.Substring(4))) + 1;
            }
            else
            {
                inc = 1;
            }
            //inc += 1;
            string noc_no = string.Concat(year, Convert.ToString(inc));
           
              string s = opration.ExecuteScalar4Command(string.Format(@"INSERT INTO tblnocdetails
                      (Student_Code, BatchCode, class, division, created_on, created_by, acadmic_year,issued,noc_no)
VALUES     ({0},'{1}','{2}','{3}',Getdate(),{4},{5},1,{6}) select @@identity", Applicant, BatchCode, Std, division, HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["year"]), noc_no));
              sql = string.Format(@"select CONVERT (varchar(10), b.created_on, 103) as created_on, b.Student_Code, b.division,b.class,b.noc_no  ,a.Name +' '+ a.Father_Name+' '+a.SurName as name,c.Roll_Number
from tblnocdetails b , tblstudentmaster a,tbladmissionfeemaster c  where b.Student_Code={1} and b.acadmic_year={0}
and a.Student_Code=b.Student_Code

and c.Applicant_type=b.Student_Code
and c.Applicant_type!='new'
and c.acadmic_year={0} order by b.noc_no", Convert.ToInt32(HttpContext.Current.Session["year"]), Applicant);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                ///HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(row["created_on"]);
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();

                    bussiness.strClass = Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();

                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.GRNumber = Convert.ToString(row["noc_no"]);
                  
                    bussiness.Name = Convert.ToString(row["name"]);
                    ilist.Add(bussiness);
                }
            }


        }
          catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwiseOnUpdation(string BatchCode, Int32 Year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class,Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(BatchCode) like lower('{0}%') and Acadmic_Year={1}) order by BatchCode", BatchCode, Year);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    public static void CreateWordFile(DataTable dt, string strNo)
    {
        OperationClass operation = new OperationClass();
        try
        {

            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Arial;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            strmomreport.Append(@"\par\fs24\cf0\ql");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);
            strNo = strNo.Length == 1 ? "0" + strNo : strNo;
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs32 \tab \b Ref No.: " + strNo + @" \tab\tab\tab\tab\tab   Date: " + SendDate + @" \b0 \cf0\ql");
            strmomreport.Append(@"\par\fs32\cf0\ql");
            strmomreport.Append("");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs33\ul \b NO OBJECTION CERTIFICATE \b0 \ul0\cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append("");
            strmomreport.Append(@"\par\fs31 \b0 \cf0\ql");

            string roman_keyword = dt.Rows[0]["roman_keyword"].ToString().ToUpper().Substring(0, 1) + dt.Rows[0]["roman_keyword"].ToString().ToLower().Substring(1, dt.Rows[0]["roman_keyword"].ToString().Length - 1);
            strmomreport.Append(@"\par \fs32\tab \b This\tab is to certify that " + Convert.ToString(dt.Rows[0]["Name"]).Trim() + @"" + @" \b0 \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs32\tab \b is a student of Std.  " + dt.Rows[0]["roman_keyword"].ToString().ToUpper() + @" and Div.  " + dt.Rows[0]["division"].ToString().ToUpper() + @". During the academic \b0 \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs32\tab \b year" + dt.Rows[0]["acadmicyear"].ToString().ToUpper() + @" and has been passed / detained in  " + @" \b0 \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs32\tab \b Std.  " + dt.Rows[0]["roman_keyword"].ToString().ToUpper() + @". \b0 \cf0\ql");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par \fs31\tab   and Div.  " + dt.Rows[0]["division"].ToString().ToUpper() + @".\cf0\ql");
            //strmomreport.Append(@"\par \fs26\tab " + roman_keyword + @".\cf0\ql");

            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs32\tab\tab \b We have no objection for (his/her) future studies at \b0 \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs32\tab \b any other centre / institution. \b0 \cf0\ql");

            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");

            strmomreport.Append(@"\par \fs37 \b Principal\b0 \cf0\qr");

            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/NocLetter.doc"), false))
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
    public static string CreateMarksheet(string StudentCode, string noc_no)
    {
        string strmsg = "Error", strNo = "";
        try
        {
            OperationClass operation = new OperationClass();
            HR_NocLetter hnoc = new HR_NocLetter();
            hnoc.CreateWordHtmlNoc(StudentCode, noc_no, "NocLetter", "NO OBJECTION CERTIFICATE");
            strmsg = "Success";


        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }


    [WebMethod]
    public static List<BusinessEntities> fnrecord(Int32 isCondition, string surname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        string sql = "";



        try
        {

            sql = string.Format(@"select CONVERT (varchar(10), b.created_on, 103) as created_on, b.Student_Code, b.division,b.class,b.noc_no  ,
a.name+' '+a.father_name+' '+a.surname as name,c.Roll_Number
from tblnocdetails b , tblstudentmaster a,tbladmissionfeemaster c  where b.Student_Code={1} and b.acadmic_year={0}
and a.Student_Code=b.Student_Code
and isnull(c.iscancelled,0)!=1
and c.Applicant_type=b.Student_Code
and c.Applicant_type!='new'
and c.acadmic_year={0}
order by b.noc_no  ", Convert.ToInt32(HttpContext.Current.Session["year"]), surname);

             dt = opration.GetTable4Command(sql);




            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    

                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(row["created_on"]);
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();

                    bussiness.strClass = Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();

                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.GRNumber = Convert.ToString(row["noc_no"]);

                    bussiness.Name = Convert.ToString(row["name"]);
                    ilist.Add(bussiness);

                }
            }


            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();




        }
        catch (Exception g)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string GetstudentCodeByBatch(string surname)
    {
        List<string> ilist = new List<string>(); string condition = "", selectstatment = "";
        string strResult = "";
        OperationClass opration = new OperationClass();
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,class_name,Division 
from tbladmissionfeemaster a,tblbatchmaster c where isnull(a.iscancelled,0)=0 
and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and Batchcode in ({2}) and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%'  or rtrim(ltrim(a.name)) like '%{1}%'
 or rtrim(ltrim(a.applicant_type)) = '{1}')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["year"]), surname,BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatment);
            strResult = opration.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }   
    public string CreateWordHtmlNoc(string studentcode, string strNo, string FileName, string HeaderName)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt= new DataTable();
            dt = operation.GetTable4Command(string.Format(@"select CONVERT (varchar(10), b.created_on, 103) as created_on, b.Student_Code, b.division,b.class,b.noc_no  ,a.name+' '+a.father_name+' '+a.surname as name,c.Roll_Number,a.Gender,c.Batch_Code,d.acadmicyear as acadmic_year
from tblnocdetails b , tblstudentmaster a,tbladmissionfeemaster c  ,tblcompanymaster d where b.Student_Code={1} and b.acadmic_year={0}
and a.Student_Code=b.Student_Code
and c.Applicant_type=b.Student_Code
and isnull(c.iscancelled,0)!=1
and c.Applicant_type!='new'
 and b.noc_no={2} 
and c.acadmic_year={0}
and b.acadmic_year=d.CompanyCode", Convert.ToInt32(HttpContext.Current.Session["year"]), studentcode, strNo));

            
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
                    hisher="his";
                    missmaster = "Master";
                }
                else {
                    hisher = "her";
                    missmaster = "Mistress";
                }

                //sb.Append("<header valign='top'>");
                //sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
                //sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
                //sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
                //sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
                //sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
                //sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
                //sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
                //sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
                //sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
                //sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
                //sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
                //sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
                //sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
                //sb.Append(" .test1 {     width: 11em;            padding: 10px;      word-wrap: break-word;       font-size: 20px;    } ");
                //sb.Append("div { border-top:solid 0px; border-bottom:solid 0px;  }");
                //sb.Append("</style>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width: 420 px;background:white;'>");
                //sb.Append("<Tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<Td align='right' rowspan='3' style='margin-right:188px; padding-left:10px'>");
                //sb.Append("<img style='width:117px; margin:0px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                //sb.Append(@"<Td style='text-align:left;margin:0px; '> <font style='font-size:18.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:#147b88;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + " </font></Td>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + " </Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt;padding-left: 10px;'>" + "Tel.: " + dtmain.Rows[0]["phonenumber"] + " </Td></Tr>");

                //sb.Append("</td></tr></Table>");
                //sb.Append("</header>");

                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:95px; margin:0px; height:90px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;font-size:18px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:24px; font-family:Book Antiqua;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='font-size:16px;word-wrap: break-word; margin-top:0px;padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:Book Antiqua; width:100%;background:white; margin:0px auto; /*margin-left: 30px;*/'>");
                //sb.Append("<tr><td  style='width:100%; text-align:center;font-weight: bold;' colspan='6'><h1> <u style='color: red;'>" + HeaderName + "</u></h1></td><br/></tr>");
                //sb.Append("<tr style='font-size:12pt;font-weight: bold; '><td style='text-align:left'>NOC. No</td><td style='text-align:left'>:" + Convert.ToString(strNo) + "</td><td></td><td></td><td style='text-align:right'>Date</td><td style='text-align:right width:100px;'>:" + Convert.ToString(date) + "</td></tr>");
                /////sb.Append("<tr><td>-</td><td>-</td><td>-</td><td>-</td><td>Date</td><td>-</td></tr>");

                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3'>&nbsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;NOC. No &nbsp;:&nbsp;" + Convert.ToString(strNo) + " </td></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");            


                sb.Append("<tr><td  style='width:100%; text-align:center;font-weight: bold;' colspan='3'><h3> <u style='color: red;'>" + HeaderName + "</u></h3></td><br/></tr>");
                sb.Append("<tr><td>&emsp;</td></tr>");
                sb.Append("<div style='text-align: justify;'>");
                sb.AppendFormat("<tr><td style='font-size:14pt;line-height: 25px;'>Dear Parent/Guardian,</br></br></br> This is to inform you that the school has <b>no objecetion</b> to your request for <b>participation in external competition</b> for your ward <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>.</br></br>The school confirms that your child is a bonafide student of our school, currently enrolled in <b>Class " + Convert.ToString(dt.Rows[0]["class"]) + "</b>. </br></br>  You may proceed with the necessary formalities as required by the concerned authority.</br></br> This letter is issued at your request for your official purpose. </br></br> We wish the student success in all future activities and endeavours.</td></tr>");
                sb.Append("</div>");


                //sb.Append("<div style='text-align: justify;'><tr><td  style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;This is to certify that " + missmaster + "&nbsp;<b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b> is a </td></tr>");
                //sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;regular student of standard &nbsp;<b>" + Convert.ToString(dt.Rows[0]["class"]) + "</b> and Div. <b>" + Convert.ToString(dt.Rows[0]["division"]) + "</b>. During the </td></tr>");
                //sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;academic year<b>" + Convert.ToString(dt.Rows[0]["acadmic_year"]) + "</b> and has been passed / detained </td></tr>");
                //sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;</b>in standard &nbsp;<b>" + Convert.ToString(dt.Rows[0]["class"]) + "</b>.</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;We have no objection for " + hisher + " future studies at any other  </td></tr>");
                //sb.Append("<tr><td style='font-size:19pt;line-height: 35px; ' colspan='3'>&emsp;&emsp;centre / institution. </td></tr></div>");
                sb.Append("<tr><td style='height:100px;' colspan='12'></td></tr>");
                //string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{0}%0AStd/Div%3A{1}+/+{2}%0AAcademic-Year%3A+{3}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["name"], dt.Rows[0]["class"], dt.Rows[0]["division"], dt.Rows[0]["acadmic_year"]);
                //sb.Append("<tr><td><img style='width:150px;height:150px;margin-left: 550px; margin-bottom: -60px;' src=\"" + moti2 + "\"/></td><tr/>");
                //sb.Append("<tr><td style='font-size:22pt;line-height: 100px; ' colspan='3'>&emsp;&emsp;<b>HeadMistress</b> </td></tr>");
                //sb.Append("</Table>");

          
                sb.AppendFormat("<tr>");
                string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=School+Name%3A{4}%0AName%3A{0}%0AStd/Div%3A{1}+/+{2}%0AAcademic-Year%3A+{3}%0ANOC-No%3A+{5}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["name"], dt.Rows[0]["class"], dt.Rows[0]["division"], dt.Rows[0]["acadmic_year"], Convert.ToString(orgdt.Rows[0]["orgname"]), strNo);
                sb.AppendFormat("&emsp;<td style='margin-top: 60px;font-size:15pt;font-family:Arial;line-height: 15px;width:330px;' colspan='0'>&emsp;&emsp;_________&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;__________ &emsp;&nbsp;<img style='width: 109px;height: 100px;padding-left:120px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.AppendFormat("<tr><td style='font-size:15pt;line-height: 25px; width:310px; padding-bottom: 1em;' colspan='0'>&emsp;&emsp;&emsp;&nbsp;&nbsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Principal</td></tr>");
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
            sb = null;
        }
        return FileName + ".html";
    }


    [WebMethod]
    public static string CreateWordFile_1(DataTable dt, string strNo)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataSet ds = new DataSet();
            ds = new NocLetter();
            DataRow dr1 = ds.Tables["NocLetter"].NewRow();
            strNo = strNo.Length == 1 ? "0" + strNo : strNo;
            dr1["No"] = strNo;
            dr1["Name"] = Convert.ToString(dt.Rows[0]["Name"]).Trim();
            dr1["Class"] = dt.Rows[0]["roman_keyword"].ToString().ToUpper() + "-" + dt.Rows[0]["division"].ToString().ToUpper();
            dr1["Acadmic_year"] = dt.Rows[0]["acadmicyear"].ToString().ToUpper();
            dr1["Division"] = dt.Rows[0]["roman_keyword"].ToString().ToUpper() + "-" + dt.Rows[0]["division"].ToString().ToUpper();
            ds.Tables["NocLetter"].Rows.Add(dr1);
            HttpContext.Current.Session["NocLetter"] = ds;
            strmsg = "Success";

        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

}
