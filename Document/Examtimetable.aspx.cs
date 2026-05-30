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
    public static List<BusinessEntities> GetCourseCodeDetails(string BatchID, string semester, Int32 exam, Int32 IsEnter,string ClassID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();


        try
        {
            string batchcode = opration.ExecuteScalar4Command(string.Format(@"select distinct batchcode from tblbatchcodeMaster where batchid={1} and acadmic_year={0}",
               Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchID));

            string selectstatment = "";

            if (IsEnter == 1)
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,
RIGHT(LTRIM(RIGHT(CONVERT(varchar, ExamstartTime, 100),8)),8)  + ' - ' +
       RIGHT( LTRIM(RIGHT(CONVERT(varchar, ExamendTime, 100),8)),8) AS ExamTime ,a.batchCode,upper(isnull(Blockid,'-'))Blockid
FROM tblExamtimetablemaster a,tblbatchmaster b  
where a.batchcode=b.batchcode and a.batchcode='{1}' and a.acadmic_year={0} and 
semester={2} and class_name=ltrim(rtrim('{4}')) order by SubjectCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);
            else
                selectstatment = string.Format(@"SELECT  distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,
ExamTime,batchCode,upper(isnull(Blockid,'-'))Blockid FROM tblExamtimetablemaster a,tblbatchmaster b  where a.batch_id=b.batch_id and a.acadmic_year={0} and a.batch_id 
in (select batch_id from tblbatchmaster where batchcode like '{1}%' and acadmic_year={0}) and semester={2} and class_id={3} order by SubjectCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);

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
                    bussinesss.Blood_Gr = Convert.ToString(row["Blockid"]);
                    //bussinesss.Name = Convert.ToString(row["EndTime"]);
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

            string batchcode = opration.ExecuteScalar4Command(string.Format(@"select distinct batchcode,CompanyCode,CompanyName,Address,acadmicyear,phonenumber,emailaddress from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
             // Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID));

            
            if (IsEnter == 1)
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title,b.BatchCode,convert(varchar(12),ExamDate,103) ExamDate,
RIGHT(LTRIM(RIGHT(CONVERT(varchar, ExamstartTime, 100),8)),8)  + ' - ' + RIGHT( LTRIM(RIGHT(CONVERT(varchar, ExamendTime, 100),8)),8) AS ExamTime,
batch_for,datename(dw,ExamDate) dayofweek,Roman_Keyword class,isnull(Blockid,'-')Blockid 
FROM tblExamtimetablemaster a,tblbatchmaster b,tblclassmaster c
where a.class_name=b.batch_for and a.batchcode=b.batchcode and a.acadmic_year={0} and a.batchcode='{1}' and semester={2} and 
a.class_name=c.class_name and a.class_name=ltrim(rtrim('{4}')) order by SubjectCode asc",
                            Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);
            else
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title,convert(varchar(12),ExamDate,103) ExamDate,ExamTime,batch_for,datename(dw,ExamDate) dayofweek,Roman_Keyword class,isnull(Blockid,'-')Blockid  FROM tblExamtimetablemaster a,tblbatchmaster b,tblclassmaster c  where a.class_id=c.class_id and a.batch_id=b.batch_id and a.acadmic_year={0} and a.batch_id in (select batch_id from tblbatchmaster where batchcode like '{1}%' and acadmic_year={0}) and semester={2} and a.class_Id={4} order by SubjectCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, semester, exam, ClassID);

            
            DataTable dt = opration.GetTable4Command(selectstatment);
            DataTable dts = dt.DefaultView.ToTable(true, "title", "ExamDate", "dayofweek", "ExamTime", "BatchCode", "batch_for", "Blockid");
            //HttpContext.Current.Session["dt"] = dt;
            Document_Examtimetable rxxxxx = new Document_Examtimetable();
            if (dt != null)
                if (dt.Rows.Count > 0)
                {
                    rxxxxx.CreateHTMLFileTimeTable(dts, "TimeTable", semester, exam, ClassID);
                    strmsg = "Success";
                }
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public string CreateHTMLFileTimeTable(DataTable dtdetails, string FileName, string semester, Int32 exam, string ClassID)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string batch = Convert.ToString(dtdetails.Rows[0]["BatchCode"]);
            string standard = Convert.ToString(dtdetails.Rows[0]["batch_for"]);
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}

            DataView dvV = new DataView(dtdetails);
            DataTable dtfiler = dvV.ToTable(true, "title", "ExamDate");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string roman = operation.ExecuteScalar4Command(string.Format(@"select * from tblclassmaster where Class_Name='{0}' and Acadmic_year={1}", ClassID, Convert.ToInt32(HttpContext.Current.Session["year"])));
            semester = semester == "1" ? "FIRST SEMESTER EXAM" : semester == "2" ? "SECOND SEMESTER EXAM" : semester == "3" ? "FIRST UNIT EXAM" : "SECOND UNIT EXAM";
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select * from tblcompanymaster where isselected=1");
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear,phonenumber,emailaddress from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            string[] arrYear = HttpContext.Current.Session["acadmicyear"].ToString().Split('-');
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
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<Table style='margin-right: -245px;'>");
            sb.Append("<tr><td align='right' rowspan='4' style='width: 661px;padding-right: 4px;'><img style='width:86px; margin:0px; height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;padding-right: 364px;width: 15243px;'><font style='font-size:11.5pt;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 90px;/* color: red; */'><font style='padding-left: 11px;font-size: 26pt;font-weight:bolder;font-family: Lucida Fax;marin:0px;/* font-style: italic; */'>" + name + "</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td></tr>");
            sb.Append(@"<tr><td style='font-family:Times New Roman;text-align:center;font-size: 16px;padding-right:460px;width: 1558px;'>" + Convert.ToString(dtmain.Rows[0]["Address"]).ToUpper() + "</td></tr> <tr><td style='height:25px;font-family:Times New Roman;text-align: center;padding-right:417px;width: 15553px;' colspan='3'><center>Phone:-" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;&emsp;&emsp;&emsp;E-mail:-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]).ToLower() + "</center></td></tr><tr><td style='font-family:Lucida Fax;font-weight:bold;font-size: 13pt;/* text-align:left; *//* width: 375px; */padding-left: 246px;'>&emsp;&emsp;" + semester + "-" + arrYear[0] + "</td></tr>");         
            sb.Append("</Table>");          
            sb.AppendFormat(@"<span style='text-align:center;font-size:20px;font-weight:bold;'>&emsp;&emsp; &emsp;&emsp; 
            &emsp; &emsp; &emsp; &emsp;&emsp;&emsp;Section :&nbsp;" + batch + "  &emsp;&emsp; Stdandard : &nbsp;" + standard + " <span style='display:inline-block;'>&emsp;&emsp;&emsp;DATE : {1}</span></span>", roman, Convert.ToString(DateTime.Today.ToString("MM/dd/yyyy")));
            //            sb.AppendFormat(@"<span style='text-align:center;font-size:20px;font-weight:bold;'>&emsp;&emsp; &emsp;&emsp; 
            //            &emsp; &emsp; &emsp; &emsp;&emsp;&emsp;Stdandard &nbsp;:" + standard + "</span>");

            sb.Append(@"<table border='1' cellspacing='0' cellpadding='4' style='font-size:11.0pt; font-family:Calibri; width:100%;' class=''>
<tbody><tr class=''>
    <td style=' width:20%;text-align:center;text-transform: uppercase;' class=''>Subject</td>
	<td style=' width:20%;text-align:center;' class=''>Date</td>
    <td style=' width:20%;text-align:center;' class=''>Day</td>
	<td style=' width:20%;text-align:center;' class=''>Time</td>
	<td style=' width:20%;text-align:center;' class=''>Block Number</td>
	
</tr>");
            for (int v = 0; v < dtdetails.Rows.Count; v++)
            {
                sb.Append("<tr class=''>");
                DataView dvdetailss = new DataView(dtdetails, "title='" + Convert.ToString(dtfiler.Rows[v][0]) + "'", "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetailss.ToTable();
                sb.Append("<td style=' width:20%;text-align:left;' class=''>" + dtnew.Rows[0]["title"] + "</td>");
                sb.Append("<td style=' width:20%;text-align:center;' class=''>" + dtnew.Rows[0]["ExamDate"] + "</td>");
                sb.Append("<td style=' width:20%;text-align:center;' class=''>" + dtnew.Rows[0]["dayofweek"] + "</td>");
                sb.Append("<td style=' width:20%;text-align:center;' class=''>" + dtnew.Rows[0]["ExamTime"] + "</td>");
                sb.Append("<td style=' width:20%;text-align:center;' class=''>" + dtnew.Rows[0]["blockid"] + "</td>");
                sb.Append("</tr>");
            }
            sb.Append(@"</table></div></div>");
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
}
