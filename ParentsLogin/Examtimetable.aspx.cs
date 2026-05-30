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
using System.IO;
using System.Text;

public partial class Document_Examtimetable : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //HttpContext.Current.Session["StudentCode"] = Session["StudentCode"];
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> GetCourseCodeDetails( string semester, Int32 exam, Int32 IsEnter)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string BatchID = opration.ExecuteScalar4Command(string.Format(@" select distinct BatchCode from tblExamtimetablemaster a,tbladmissionfeemaster b
  where a.Acadmic_year=b.Acadmic_Year
  and a.BatchCode=b.Batch_Code and a.Class_Name=b.Class_Name and
   semester={0} and a.Acadmic_year={1} and Applicant_type='{2}'", semester, HttpContext.Current.Session["Year"],HttpContext.Current.Session["StudentCode"]));
            string ClassID = opration.ExecuteScalar4Command(string.Format(@" select distinct b.Class_Name from tblExamtimetablemaster a,tbladmissionfeemaster b
  where  a.Acadmic_year=b.Acadmic_Year
  and a.BatchCode=b.Batch_Code and a.Class_Name=b.Class_Name and 
  semester={0} and a.Acadmic_year={1} and Applicant_type='{2}'", semester, HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]));
            string batchcode = opration.ExecuteScalar4Command(string.Format(@"select distinct batchcode from tblbatchcodeMaster where BatchCode='{1}' and acadmic_year={0}",
               Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchID));

            string selectstatment = "";

            if (IsEnter == 1)
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,
RIGHT(LTRIM(RIGHT(CONVERT(varchar, ExamstartTime, 100),8)),8)  + ' - ' +
       RIGHT( LTRIM(RIGHT(CONVERT(varchar, ExamendTime, 100),8)),8) AS ExamTime ,a.batchCode ,Blockid
FROM tblExamtimetablemaster a,tblbatchmaster b  
where a.batchcode=b.batchcode and a.batchcode='{1}' and a.acadmic_year={0} and 
semester={2} and class_name=ltrim(rtrim('{4}')) order by ExamDate", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);
            else
                selectstatment = string.Format(@"SELECT  distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,
ExamTime,batchCode,Blockid FROM tblExamtimetablemaster a,tblbatchmaster b  where a.batch_id=b.batch_id and a.acadmic_year={0} and a.batch_id 
in (select batch_id from tblbatchmaster where batchcode like '{1}%' and acadmic_year={0}) and semester={2} and class_id={3} order by
ExamDate", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.BatchCode = Convert.ToString(row["batchCode"]);
                    bussinesss.SubjectCode = Convert.ToString(row["SubjectCode"]);
                    bussinesss.Title = Convert.ToString(row["title"]);
                    bussinesss.Date = Convert.ToString(row["ExamDate"]);
                    bussinesss.Time = Convert.ToString(row["ExamTime"]);
                    bussinesss.Name = Convert.ToString(row["Blockid"]);
                    ilist.Add(bussinesss);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    public static void CreateWordFile(DataTable dt, string semester, Int32 exam)
    {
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
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab");
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par \fs20 \b " + Address + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");

            strmomreport.Append(@"\par");

            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);
            strmomreport.Append(@"\par \fs26 \b DATE: " + SendDate + @" \b0 \cf0\qr");
            strmomreport.Append(@"\par\fs24\cf0\ql");
            strmomreport.Append("");

            semester = semester == "1" ? "FIRST SEMESTER" : semester == "2" ? "SECOND SEMESTER" : semester == "3" ? "FIRST UNIT" : "SECOND UNIT";
            string ExamName = "";
            string[] arrYear = HttpContext.Current.Session["acadmicyear"].ToString().Split('-');
            string College = dt.Rows[0]["class"].ToString();
            strmomreport.Append(@"\par\fs26 \b " + semester + ExamName + "-" + arrYear[0] + @"\b0 \cf0\qc");

            strmomreport.Append(@"\par\fs26 \b TIME TABLE OF " + College +  @" Standard\b0 \cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append("");
            strmomreport.Append(@"\par\fs24 \b0 \cf0\ql");

            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            DataView dv = new DataView(dt, "", "", DataViewRowState.CurrentRows);
            DataTable dtnew = dv.ToTable(true, "class");
            if (dtnew.Rows.Count > 0)
                for (int o = 0; o < dtnew.Rows.Count; o++)
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4000\clshdrawnil\trowd\trautofit1\cellx" + (4 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1     Date \b0\cell\qc");
            strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Time \b0\cell\qc");
            strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Day  \b0\cell\qc");

            if (dtnew.Rows.Count > 0)
                for (int o = 0; o < dtnew.Rows.Count; o++)
                    strmomreport.Append(@"\fs26 \b Subjects \b0\cell\qc");

            if (dtnew.Rows.Count > 0)
                for (int o = 0; o < dtnew.Rows.Count; o++)
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            strmomreport.Append(@"}");
            DataTable dtDetails = dv.ToTable(true, "ExamDate", "dayofweek","ExamTime");
            if (dtDetails.Rows.Count > 0)
                for (int k = 0; k < dtDetails.Rows.Count; k++)
                {
                    strmomreport.Append(@"{");
                    strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    if (dv.Count > 0)
                        for (int o = 0; o < dtnew.Rows.Count; o++)
                            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4000\clshdrawnil\cellx" + (4 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                    strmomreport.Append(@"\row }");

                    strmomreport.Append(@"{");
                    strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    if (dv.Count > 0)
                        for (int o = 0; o < dtnew.Rows.Count; o++)
                            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4000\clshdrawnil\trowd\trautofit1\cellx" + (4 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                    strmomreport.Append(@"{");
                    for (int i = 0; i < 4; i++)
                        if (i == 0)
                            strmomreport.Append(@"\fs26 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  " + dtDetails.Rows[k]["examdate"].ToString() + @" \cell\qc");
                        else if (i == 1)
                            strmomreport.Append(@"\fs26   " + dtDetails.Rows[k]["examtime"].ToString() + @"\cf0\ql \cell\qc");
                        else if (i == 2)
                            strmomreport.Append(@"\fs26   " + dtDetails.Rows[k]["dayofweek"].ToString() + @"\cf0\ql \cell\qc");
                        else
                        {
                            if (dv.Count > 0)
                                for (int o = 0; o < dtnew.Rows.Count; o++)
                                {
                                    DataView dvdetails = new DataView(dt, "examdate='" + dtDetails.Rows[k]["examdate"].ToString() + "' and class='" + dtnew.Rows[o][0].ToString() + "'", "", DataViewRowState.OriginalRows);
                                    if (dvdetails.Count > 0)
                                        for (int u = 0; u < dvdetails.Count; u++)
                                            strmomreport.Append(@"\pard\fs26     " + dvdetails[u]["Title"].ToString() + @" \cell\ql");
                                    else
                                        strmomreport.Append(@"\fs26  \cell\qc");
                                }
                        }

                    strmomreport.Append(@"}");
                    strmomreport.Append(@"}");
                }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            if (dv.Count > 0)
                for (int o = 0; o < dtnew.Rows.Count; o++)
                {
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4000\clshdrawnil\cellx" + (4 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
            strmomreport.Append(@"\row }");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs26 \b Note: Examination Seating arrangement  will be displayed on: \b0 \cf0\ql");
            strmomreport.Append(@"\par \fs26 \b       \b0 \cf0\ql"); 
            strmomreport.Append(@"}");
            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/timetable.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception)
        {

        }
    }

    [WebMethod]
    public static string CreateTimeTable(string BatchID, string semester, Int32 exam, Int32 IsEnter,string ClassID)
    {
        string strmsg = "Error";
        try
        {
            OperationClass opration = new OperationClass();
            string selectstatment = "";
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                opration.AcadmicYear();

            string batchcode = opration.ExecuteScalar4Command(string.Format(@"select distinct batchcode from tblbatchcodeMaster where batchid={1} and acadmic_year={0}",
              Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID));

            
            if (IsEnter == 1)
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,
RIGHT(LTRIM(RIGHT(CONVERT(varchar, ExamstartTime, 100),8)),8)  + ' - ' + RIGHT( LTRIM(RIGHT(CONVERT(varchar, ExamendTime, 100),8)),8) AS ExamTime,
batch_for,datename(dw,ExamDate) dayofweek,Roman_Keyword class 
FROM tblExamtimetablemaster a,tblbatchmaster b,tblclassmaster c
where a.class_name=b.batch_for and a.batchcode=b.batchcode and a.acadmic_year={0} and a.batchcode='{1}' and semester={2} and 
a.class_name=c.class_name and a.class_name=ltrim(rtrim('{4}')) order by ExamDate",
                            Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);
            else
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,ExamTime,batch_for,datename(dw,ExamDate) dayofweek,Roman_Keyword class FROM tblExamtimetablemaster a,tblbatchmaster b,tblclassmaster c  where a.class_id=c.class_id and a.batch_id=b.batch_id and a.acadmic_year={0} and a.batch_id in (select batch_id from tblbatchmaster where batchcode like '{1}%' and acadmic_year={0}) and semester={2} and a.class_Id={4} order by ExamDate", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);

            
            DataTable dt = opration.GetTable4Command(selectstatment);
            DataTable dts = dt.DefaultView.ToTable(true, "title", "ExamDate", "dayofweek", "ExamTime");
            //HttpContext.Current.Session["dt"] = dt;
            if (dt != null)
                if (dt.Rows.Count > 0)
                {
                    opration.CreateHTMLFileTimeTable(dts, "TimeTable", semester, exam,ClassID);
                    strmsg = "Success";
                }
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
}
