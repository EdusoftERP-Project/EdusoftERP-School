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
using System.Web.Services;
using System.Collections.Generic;
using System.IO;
using System.Text;

public partial class Master_PrePrimaryCourseMaster : System.Web.UI.Page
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
            string Name = myCookie.Values["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();


            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;

        }
    }

    [WebMethod]
    public static string InsertupdateCourseDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            //            string batchID = operationclass.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblbatchmaster where 
            //lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string insertstatement = "";
            int z = 3, x = 4;
            for (int i = 0; i < 7; i++)
            {
                string code = ilist[13].ToUpper().Trim();
                string title = ilist[2].ToUpper().Trim();
                string Min = "0", Max = "0";
                // Min = Convert.ToString(ilist[i + z] == "" ? "0" : ilist[i + z] == "null" ? "0" : ilist[i + z]);
                Min = Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]);
                Max = Convert.ToString(ilist[i + z] == "" ? "0" : ilist[i + z] == "null" ? "0" : ilist[i + z]);


                insertstatement = string.Format(@"if not exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}')
and rtrim(ltrim(LOWER(acadmic_year)))={7}  and Semester={1} and upper(BatchCode)='{0}' and exam={6} and class_name='{9}')
begin
insert into tblcoursemaster(
BatchCode,
Semester,
subjectCode,
Title,
MinMarks,
MaxMarks,
Exam,
acadmic_year,
created_on,
created_by,class_name)
values('{0}',{1},'{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},'{9}')
select @@IDENTITY
end else begin UPDATE tblcoursemaster SET MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}', title='{3}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end",
ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
Min, Max, i + 8, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[12]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(ilist[11]) == 1 && Convert.ToString(strResult) != "-2")
                {
                    for (int ii = 1; ii < 5; ii++)
                    {
                        if (ii != 3)
                        {
                            operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}')
and rtrim(ltrim(LOWER(acadmic_year)))={5}  and Semester={1} and upper(BatchCode)='{0}' and exam={4} and class_name='{7}')
begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,MaxMarks,
Exam,acadmic_year,created_on,created_by,class_name)
values('{0}',{1},'{2}','{3}','NA','NA',{4},{5},getdate(),{6},'{7}')
select @@IDENTITY end else begin select -2 end",
    ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ii), code, title,
     i + 8, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[12]));
                        }
                    }
                }
                //z++;
                //x++;
            }
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static Int32 FunctionDelete(string BatchCode, string Semester, string strclass)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct upper(BatchCode) from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1} ", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string sql = string.Format("delete from tblcoursemaster where upper(BatchCode)='{0}' and semester={1} and class_name='{2}'", BatchCode.ToUpper().Trim(), Semester, strclass);
            return (opration.Insert4Command(sql));
        }
        catch (Exception) { return -1; }
    }



    [WebMethod]
    public static Int32 FunctionDelete1(string BatchCode, string Semester, string strclass)
    {
        OperationClass opration = new OperationClass();
        Int32 batchID = 2;
        try
        {
           
            string batchID1 = "";
            batchID1 = opration.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblcoursemaster where   Acadmic_Year={3} and Semester={1} and upper(BatchCode)='{0}'  and class_name='{2}') begin select 1 end else begin select 2 end ", BatchCode.ToUpper().Trim(), Semester, strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));

           // string sql = string.Format(");
            if (batchID1 == "" || batchID1 == null)
            {
                batchID = 2;
            }
            else
            {
                batchID = Convert.ToInt32(batchID1);
            }
        }
        catch (Exception)
        { 
           // return -1; 
        }
        return batchID;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingCourseDetails(string BatchCode, string Semester, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string TotalA = "";
        try
        {
            //string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct upper(BatchCode) from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            DataTable dtColumns = new DataTable();
            dtColumns.Columns.AddRange(new DataColumn[] { 
                    new DataColumn("subjectCode"), 
                    new DataColumn("Title"), 
                    new DataColumn("DDOMin"), 
                    new DataColumn("DDOMax"), 
                    new DataColumn("SSMin"), 
                    new DataColumn("SSMax"), 
                    new DataColumn("UTMin"),
                    new DataColumn("UTMax"),
                    new DataColumn("PROJMin"),
                    new DataColumn("PROJMax"),
                    new DataColumn("PRACMin"),
                    new DataColumn("PRACMax"),
                    new DataColumn("WRTMin"),
                    new DataColumn("WRTMax"),
                    new DataColumn("ORALMin"),
                    new DataColumn("ORALMax")
                });
            //subjectcode
            string sql = string.Format(@"select * from tblcoursemaster where upper(BatchCode)='{0}' and semester={1} and Acadmic_Year={2} and class_name='{3}' ", BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);
            DataTable dtsubject = opration.GetTable4Command(sql);
            DataView dvsubjectcode = new DataView(dtsubject);
            foreach (DataRow row in dvsubjectcode.ToTable(true, "subjectcode").Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                for (int i = 8; i < 15; i++)
                {
                    DataTable dt = opration.GetTable4Command(string.Format("select a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and upper(a.BatchCode)='{0}' and semester={1} and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=batch_for and class_name='{5}'", BatchCode.ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                    if (dt.Rows.Count > 0)
                    {
                        bussiness.SubjectCode = Convert.ToString(dt.Rows[0]["subjectCode"]);
                        bussiness.Title = Convert.ToString(dt.Rows[0]["Title"]);
                        TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam<=15 and Semester={1} and acadmic_year={2}",
                                   BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                        if (Semester == "3")
                            bussiness.UniformFee = Convert.ToDecimal(TotalA);
                        else
                            bussiness.UniformFee = Convert.ToDecimal(TotalA);
                        switch (i)
                        {
                            case 8:
                                bussiness.DDOMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 9:
                                bussiness.SSMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 10:
                                bussiness.UTMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 11:
                                bussiness.PROMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 12:
                                bussiness.PRACMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 13:
                                bussiness.WRTMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 14:
                                bussiness.ORALMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]).ToUpper();
                                bussiness.ORALMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                        }
                    }
                }
                ilist.Add(bussiness);
            }
        }
        catch (Exception)
        {
        }
        HttpContext.Current.Session["ilist"] = ilist;
        return ilist;
    }

    [WebMethod]
    public static void DownloadFile(int strclass, string BatchCode)
    {
        List<BusinessEntities> ilist = (List<BusinessEntities>)(HttpContext.Current.Session["ilist"]);
        CreateWordFile(ilist, strclass, BatchCode);
    }

    public static void CreateWordFile(List<BusinessEntities> ilist, int ClassID, string BatchCode)
    {
        OperationClass operation = new OperationClass();
        try
        {
            int ilistCount = ilist.Count();
            decimal bookrate = 0, noterate = 0, rate;
            DataTable dtmarks = new DataTable();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/bharatmata_hs.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            StringBuilder strmomreport = new StringBuilder();

            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana ;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"\par\fs26 \b");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab\tab");

            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            string class_name = operation.ExecuteScalar4Command("select upper(Roman_Keyword) from tblclassmaster where class_name='" + ClassID + "'");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0\cf0\qj");
            strmomreport.Append(@"\par\fs22  " + Address.ToUpper() + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            strmomreport.Append(@"\par\fs22\b EXAM MARKS DETAILS \b0\cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs20 Section: " + BatchCode + @"  \tab\tab\tab STD: " + class_name + @"\tab\tab\tab\tab   Date:" + SendDate + @" \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            Int32 i = 0;
            Int32 width = 0;
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Subject \b0\cell \qc");

            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  DDO  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  S S \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  U T  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  PRJT \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  PRAC  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  WRN \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  ORAL \b0\cell \qc");

            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            for (i = 1; i < 10; i++)
            {
                switch (i)
                {
                    case 1:
                        width = 500;
                        break;
                    case 2:
                        width = 2000;
                        break;
                    default:
                        width = 1000;
                        break;

                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }
            strmomreport.Append(@"\row }");

            for (var z = 0; z < ilistCount; z++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 11; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 2:
                            width = 2000;
                            break;
                        default:
                            width = 1000;
                            break;

                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                for (i = 1; i < 10; i++)
                {

                    int count = z + 1;
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18   " + count + @"\cell\qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].SubjectCode) + @"\cell\qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].DDOMaxMarks) + @"\cell\qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].SSMaxMarks) + @"\cell\qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].UTMaxMarks) + @"\cell\qc");
                            break;
                        case 6:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].PROMaxMarks) + @"\cell\qc");
                            break;
                        case 7:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].PRACMaxMarks) + @"\cell\qc");
                            break;
                        case 8:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].WRTMaxMarks) + @"\cell\qc");
                            break;
                        case 9:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].ORALMaxMarks) + @"\cell\qc");
                            break;

                    }
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 10; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 2:
                            width = 2000;
                            break;
                        default:
                            width = 1000;
                            break;

                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"\row }");
            }
            rate = noterate + bookrate;
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append("}");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/secondaryMarksDetails.doc"), false))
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
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'prim%' and ltrim(rtrim(batchcode)) not like 'seco%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

}
