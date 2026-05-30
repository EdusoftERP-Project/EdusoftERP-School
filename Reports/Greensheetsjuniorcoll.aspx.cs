using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Text;
using System.Globalization;//interpreat bold equal

public partial class Reports_Greensheetsjunior : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static List<BusinessEntities> Getgreetsheetdetails(string BatchId)
    {
        string str = "";
        string str2 = "";
        string batchcode = "";
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        DataTable dt_CR = new DataTable();
        DataTable dtSC_CompSciElect_CR = new DataTable();
        DataTable dt_Commerce = new DataTable();
        DataTable dt_LAST_CReport = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sql = string.Format(@"SELECT Student_Code,upper(BatchCode) BatchCode,b.roll_number,upper(Batch_for) Batch_for,
upper(c.stream) stream,upper(a.subjectcode) subjectcode,UPPER(g.SURNAME)+' '+upper(g.Name)+' '+UPPER(g.FATHER_NAME) as 'name',
upper(a.Marks) Marks,a.exam,upper(title) title,acadmicyear,upper(address) address,class,g.gr_number,upper(CompanyName) CompanyName 
FROM tblstudentMarksDetails A, tblstudentmaster B,tbladmissionfeemaster g,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E WHERE
g.Applicant_type=b.Student_Code and a.batch_id=c.batch_id and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectcode  and Applicant_type!='NEW'  
and b.student_code=a.studentcode and g.Applicant_type=convert(varchar,b.Student_Code) and   isNull(IsCancelled,0)!=1 and
a.Acadmic_year = CompanyCode and a.batch_id=d.batch_id and a.BATCH_ID ={0} and  a.Acadmic_year ='{1}' group by Student_Code,
BatchCode ,Batch_for ,a.subjectcode,g.Name ,a.Marks,a.exam,title,acadmicyear ,Address,c.stream,class,g.FATHER_NAME,g.SURNAME,CompanyName,g.gr_number,b.roll_number 
order by convert(int,b.roll_number),a.subjectcode,convert(int,a.exam),Student_Code", BatchId, Convert.ToInt32(HttpContext.Current.Session["Year"]));

//            string sql = string.Format(@"SELECT Student_Code,upper(BatchCode) BatchCode,b.roll_number,upper(Batch_for) Batch_for,
//upper(c.stream) stream,upper(a.subjectcode) subjectcode,UPPER(g.SURNAME)+' '+upper(g.Name)+' '+UPPER(g.FATHER_NAME) as 'name',
//upper(a.Marks) Marks,a.exam,upper(title) title,acadmicyear,upper(address) address,class,g.gr_number,upper(CompanyName) CompanyName 
//FROM tblstudentMarksDetails A, tblstudentmaster B,tbladmissionfeemaster g,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E WHERE
//g.Applicant_type=b.Student_Code and a.batch_id=c.batch_id and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectcode  and Applicant_type!='NEW'  
//and b.student_code=a.studentcode and g.Applicant_type=convert(varchar,b.Student_Code) and   isNull(IsCancelled,0)!=1 and
//a.Acadmic_year = CompanyCode and a.batch_id=d.batch_id and a.BATCH_ID ={0} and  a.Acadmic_year ='{1}' group by Student_Code,
//BatchCode ,Batch_for ,a.subjectcode,g.Name ,a.Marks,a.exam,title,acadmicyear ,Address,c.stream,class,g.FATHER_NAME,g.SURNAME,CompanyName,g.gr_number,b.roll_number 
//order by convert(int,a.exam),convert(int,b.roll_number),Student_Code,a.subjectcode", BatchId, Convert.ToInt32(HttpContext.Current.Session["Year"]));



            DataTable dtgreensheet = opration.GetTable4Command(sql);
            if (dtgreensheet.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("Student_Code"),new DataColumn("BatchCode"),new DataColumn("Batch_for"),new DataColumn("subjectcode"),
                    new DataColumn("Name"),//4
                    new DataColumn("FUMinMarks"),new DataColumn("FUMaxMarks"), new DataColumn("FSMinMarks"),new DataColumn("FSMaxMarks"),
                    new DataColumn("SUMinMarks"),new DataColumn("SUMaxMarks"), new DataColumn("SSMinMarks"),new DataColumn("SSMaxMarks"),
                    new DataColumn("PAMinMarks"),new DataColumn("PAMaxMarks"),//14
                    new DataColumn("FU"),new DataColumn("FS"), new DataColumn("SU"),new DataColumn("SS"),new DataColumn("PA"),
                    new DataColumn("acadmicyear"),
                    new DataColumn("title"),
                    new DataColumn("GR"),
                    new DataColumn("STREAM"),
                    new DataColumn("PE"),   new DataColumn("TotalMarksofSubject"), new DataColumn("address"), new DataColumn("companyname"),
                    new DataColumn("RN"),
                    new DataColumn("TotalMaxMarks") //29
                });
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    //if (rows.ToString() == "3155")
                    //{
                    //    var a=0;
                    //}
                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "exam", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Student_Code"];
                        row[1] = rr["BatchCode"];
                        str2 = Convert.ToString(rr["BatchCode"]);
                        row[2] = rr["Batch_for"];
                        row[3] = rr["subjectcode"];
                        row[4] = rr["Name"];
                        row[26] = rr["address"]; row[27] = rr["companyname"];
                        row[28] = rr["roll_number"];

                        DataTable dtfu = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=5  and batch_id={0} and subjectcode='{1}' and acadmic_year='{2}'", BatchId, Convert.ToString(rr["subjectcode"]), Convert.ToString(HttpContext.Current.Session["Year"])));
                        if (dtfu != null && dtfu.Rows.Count > 0)
                        {
                            row[5] = dtfu.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtfu.Rows[0]["MinMarks"].ToString();
                            row[6] = dtfu.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtfu.Rows[0]["MaxMarks"].ToString();
                        }
                        else
                        {
                            row[5] = "0";
                            row[6] = "0";
                        }
                        DataTable dtfs = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=6  and batch_id={0} and subjectcode='{1}' and acadmic_year='{2}'", BatchId, Convert.ToString(rr["subjectcode"]), Convert.ToString(HttpContext.Current.Session["Year"])));
                        if (dtfs != null && dtfs.Rows.Count > 0)
                        {
                            row[7] = dtfs.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtfs.Rows[0]["MinMarks"].ToString();
                            row[8] = dtfs.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtfs.Rows[0]["MaxMarks"].ToString();
                        }
                        else
                        {
                            row[7] = "0";
                            row[8] = "0";
                        }
                        DataTable dtsu = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=7  and batch_id={0} and subjectcode='{1}' and acadmic_year='{2}'", BatchId, Convert.ToString(rr["subjectcode"]), Convert.ToString(HttpContext.Current.Session["Year"])));
                        if (dtsu != null && dtsu.Rows.Count > 0)
                        {
                            row[9] = dtsu.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtsu.Rows[0]["MinMarks"].ToString();
                            row[10] = dtsu.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtsu.Rows[0]["MaxMarks"].ToString();
                        }
                        else
                        {
                            row[9] = "0";
                            row[10] = "0";
                        }
                        DataTable dtss = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=8  and batch_id={0} and subjectcode='{1}' and acadmic_year='{2}'", BatchId, Convert.ToString(rr["subjectcode"]), Convert.ToString(HttpContext.Current.Session["Year"])));
                        if (dtss != null && dtss.Rows.Count > 0)
                        {
                            row[11] = dtss.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtss.Rows[0]["MinMarks"].ToString();
                            row[12] = dtss.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtss.Rows[0]["MaxMarks"].ToString();
                        }
                        else
                        {
                            row[11] = "0";
                            row[12] = "0";
                        }
                        DataTable dtpa = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=9  and batch_id={0} and subjectcode='{1}' and acadmic_year='{2}'", BatchId, Convert.ToString(rr["subjectcode"]), Convert.ToString(HttpContext.Current.Session["Year"])));
                        if (dtpa != null && dtpa.Rows.Count > 0)
                        {
                            row[13] = dtpa.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtpa.Rows[0]["MinMarks"].ToString();
                            row[14] = dtpa.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtpa.Rows[0]["MaxMarks"].ToString();
                        }
                        else
                        {
                            row[13] = "0";
                            row[14] = "0";
                        }
                        //row[15] = "0"; row[16] = "0"; row[17] = "0"; row[18] = "0"; row[19] = "0"; row[24] = "0";
                        if (Convert.ToString(rr["Exam"]) == "5")
                            row[15] = rr["Marks"];
                        else if (Convert.ToString(rr["Exam"]) == "6")
                            row[16] = rr["Marks"];
                        else if (Convert.ToString(rr["Exam"]) == "7")
                            row[17] = rr["Marks"];
                        else if (Convert.ToString(rr["Exam"]) == "8")
                            row[18] = rr["Marks"];
                        else if (Convert.ToString(rr["Exam"]) == "9")
                            row[19] = rr["Marks"];
                        else if (Convert.ToString(rr["Exam"]) == "10")
                            row[24] = rr["Marks"];
                        row[20] = rr["acadmicyear"];
                        row[21] = rr["title"];
                        row[22] = rr["gr_number"];
                        row[23] = rr["stream"];
                        if (row[15].ToString() == "" || row[15].ToString().ToUpper() == "A")
                            row[15] = 0;
                        if (row[16].ToString() == "" || row[16].ToString().ToUpper() == "A")
                            row[16] = 0;
                        if (row[17].ToString() == "" || row[17].ToString().ToUpper() == "A")
                            row[17] = 0;
                        if (row[18].ToString() == "" || row[18].ToString().ToUpper() == "A")
                            row[18] = 0;
                        if (row[19].ToString() == "" || row[19].ToString().ToUpper() == "A")
                            row[19] = 0;
                        if (row[24].ToString() == "" || row[24].ToString().ToUpper() == "A")
                            row[24] = 0;
                        row[25] = Convert.ToString(Convert.ToInt32(row[15]) + Convert.ToInt32(row[16]) + Convert.ToInt32(row[17]) +
                            Convert.ToInt32(row[18]) + Convert.ToInt32(row[19]));

                        row[29] = Convert.ToString(Convert.ToInt32(row[6]) + Convert.ToInt32(row[8]) + Convert.ToInt32(row[10]) +
                            Convert.ToInt32(row[12]) + Convert.ToInt32(row[14]));

                    }
                    dtmain.Rows.Add(row);
                }
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    batchcode = Convert.ToString(row["BatchCode"]);
                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Title = Convert.ToString(row["title"]);
                    bussiness.FirstUnitMarks = Convert.ToString(row["FU"]);
                    bussiness.FirstSemMarks = Convert.ToString(row["FS"]);
                    bussiness.SecondUnitMarks = Convert.ToString(row["SU"]);
                    bussiness.SecondSemMarks = Convert.ToString(row["SS"]);
                    bussiness.PracticalMarks = Convert.ToString(row["PA"]).ToUpper();
                    bussiness.PE = Convert.ToString(row["PA"]).ToUpper();
                    bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]);
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]);
                    ilist.Add(bussiness);
                    if (Convert.ToString(row["Stream"]) == "COMMERCE")
                    {
                        str = "C";
                    }
                    else
                    {
                        str = "S";
                    }
                }
                HttpContext.Current.Session["dt"] = dtmain;
                //CreateGreensheet(dtmain, "Greensheet", BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]));
            }
            string val_result = getBatchCount(BatchId, str2, str);
            if (val_result != null)
            {
                if (str == "C")
                {
                    string sqlsubject = string.Format(@"select distinct subjectcode,title from tblcoursemaster where batch_id={0} and acadmic_year={1}", BatchId,
                        Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dtsubject = opration.GetTable4Command(sqlsubject);
                    if (dtmain.Rows.Count > 0)
                    {
                        dt_Commerce.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("student_code"), new DataColumn("RN"), new DataColumn("GR"), new DataColumn("Name"),
                    new DataColumn("Eng_1unit"), new DataColumn("Eng_1sem"), new DataColumn("Eng_2unit"), new DataColumn("Eng_2sem"),  new DataColumn("EngTotal"),
                    new DataColumn("HM_1unit"), new DataColumn("HM_1sem"), new DataColumn("HM_2unit"), new DataColumn("HM_2sem"),new DataColumn("HMTotal"), 
                    new DataColumn("OC_1unit"), new DataColumn("OC_1sem"), new DataColumn("OC_2unit"), new DataColumn("OC_2sem"),new DataColumn("OCTotal"), 
                    new DataColumn("BKC_1unit"), new DataColumn("BKC_1sem"), new DataColumn("BKC_2unit"), new DataColumn("BKC_2sem"),  new DataColumn("BKCTotal"), 
                    new DataColumn("MathsSp_1unit"), new DataColumn("MathsSp_1sem"), new DataColumn("MathsSp_2unit"), new DataColumn("MathsSp_2sem"),new DataColumn("MathsSpTotal"), 
                    new DataColumn("Eco_1unit"), new DataColumn("Eco_1sem"), new DataColumn("Eco_2unit"), new DataColumn("Eco_2sem"),new DataColumn("EcoTotal"), 
                    new DataColumn("Evs_1unit"), new DataColumn("Evs_1sem"), new DataColumn("Evs_2unit"), new DataColumn("Evs_2sem"),new DataColumn("EvsTotal"),   
                    new DataColumn("EngAvg"),new DataColumn("HMAvg"),new DataColumn("OCAvg"),new DataColumn("bkaAvg"),new DataColumn("MathsSpAvg"),new DataColumn("EcoAvg"),new DataColumn("EvsAvg")
                     , new DataColumn("Total"),new DataColumn("TotalPer"),new DataColumn("PE"),new DataColumn("Remark"),new DataColumn("Year"),new DataColumn("Div")
                });
                        DataView dvfilter = new DataView(dtmain);
                        DataTable dt = dvfilter.ToTable(true, "student_code");
                        foreach (DataRow rows in dt.Rows)
                        {
                            DataTable dt_Attempt = dvfilter.ToTable(true, "student_code", "name"); DataRow rrs = dt_Commerce.NewRow();
                            foreach (DataRow rrows in dt_Attempt.Rows)
                            {
                                if (dtsubject != null && dtsubject.Rows.Count > 0)
                                {
                                    foreach (DataRow row_subject in dtsubject.Rows)
                                    {
                                        //DataView dvstudentwise = new DataView(dtmain, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(row_subject["subjectcode"]) + "'", "subjectcode", DataViewRowState.CurrentRows);
                                        DataView dvstudentwise = new DataView(dtmain, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + "", "subjectcode", DataViewRowState.CurrentRows);
                                        DataTable avgmrk1;
                                        DataTable avgmrk2 = null;
                                        if (dvstudentwise.Count > 0)
                                        {

                                            foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                                            {
                                                rrs[0] = rr["Student_Code"]; rrs[1] = rr["RN"]; rrs[2] = rr["GR"]; rrs[3] = rr["Name"];
                                                if (Convert.ToString(rr["subjectcode"]) == "01")
                                                {
                                                    rrs[4] = rr["FU"]; rrs[5] = rr["FS"]; rrs[6] = rr["SU"]; rrs[7] = rr["SS"]; rrs[8] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select Eng from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                    {
                                                        rrs[39] = avgmrk.Rows[0]["Eng"];

                                                    }
                                                    else
                                                    {
                                                        rrs[39] = "0";

                                                    }




                                                }
                                                else if (Convert.ToString(rr["subjectcode"]) == "02")
                                                {
                                                    rrs[9] = rr["FU"]; rrs[10] = rr["FS"]; rrs[11] = rr["SU"]; rrs[12] = rr["SS"]; rrs[13] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select Hindhi from tblResult_grace where studentcode='" + rrs[0] + "' and Hindhi is Not null"));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                    {
                                                        rrs[40] = avgmrk.Rows[0]["Hindhi"];

                                                    }
                                                    else if (avgmrk.Rows.Count == 0)
                                                    {
                                                        avgmrk1 = opration.GetTable4Command(string.Format(@"select It from tblResult_grace where studentcode='" + rrs[0] + "' and It is Not null"));
                                                        if (avgmrk1.Rows.Count == 0)
                                                        {
                                                            avgmrk2 = opration.GetTable4Command(string.Format(@"select marathi from tblResult_grace where studentcode='" + rrs[0] + "'and marathi is Not null "));
                                                            if (avgmrk2.Rows.Count == 0)
                                                                rrs[40] = "0";
                                                            else
                                                                rrs[40] = avgmrk2.Rows[0]["marathi"];
                                                        }
                                                        else
                                                        {
                                                            rrs[40] = avgmrk1.Rows[0]["It"];

                                                        }


                                                    }
                                                    else
                                                    {

                                                        rrs[40] = "0";
                                                    }



                                                }
                                                else if (Convert.ToString(rr["subjectcode"]) == "03")
                                                {
                                                    rrs[14] = rr["FU"]; rrs[15] = rr["FS"]; rrs[16] = rr["SU"]; rrs[17] = rr["SS"]; rrs[18] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);

                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select oc from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                    {
                                                        rrs[41] = avgmrk.Rows[0]["oc"];

                                                    }
                                                    else
                                                    {
                                                        rrs[41] = "0";

                                                    }
                                                }
                                                else if (Convert.ToString(rr["subjectcode"]) == "04")
                                                {
                                                    rrs[19] = rr["FU"]; rrs[20] = rr["FS"]; rrs[21] = rr["SU"]; rrs[22] = rr["SS"]; rrs[23] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select bka from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                    {
                                                        rrs[42] = avgmrk.Rows[0]["bka"];

                                                    }
                                                    else
                                                    {
                                                        rrs[42] = "0";

                                                    }
                                                }
                                                else if (Convert.ToString(rr["subjectcode"]) == "05")
                                                {
                                                    rrs[24] = rr["FU"]; rrs[25] = rr["FS"]; rrs[26] = rr["SU"]; rrs[27] = rr["SS"]; rrs[28] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);

                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select sp from tblResult_grace where studentcode='" + rrs[0] + "' and sp is Not null"));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                    {
                                                        if (avgmrk.Rows.Count == 0)
                                                        {
                                                            rrs[43] = "0";
                                                        }
                                                        else
                                                        {
                                                            rrs[43] = avgmrk.Rows[0]["sp"];

                                                        }

                                                    }
                                                    else if (avgmrk.Rows.Count == 0)
                                                    {
                                                        DataTable avgmaths = opration.GetTable4Command(string.Format(@"select Maths from tblResult_grace where studentcode='" + rrs[0] + "' and Maths is Not null"));
                                                        if (avgmaths.Rows.Count == 0)
                                                        {
                                                            rrs[43] = "0";
                                                        }
                                                        else
                                                        {
                                                            rrs[43] = avgmaths.Rows[0]["Maths"];
                                                        }
                                                    }


                                                    else
                                                    {
                                                        rrs[43] = "0";

                                                    }
                                                }
                                                else if (Convert.ToString(rr["subjectcode"]) == "06")
                                                {
                                                    rrs[29] = rr["FU"]; rrs[30] = rr["FS"]; rrs[31] = rr["SU"]; rrs[32] = rr["SS"]; rrs[33] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select eco from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                    {

                                                        rrs[44] = avgmrk.Rows[0]["eco"];

                                                    }
                                                    else
                                                    {
                                                        rrs[44] = "0";

                                                    }

                                                }
                                                //else if (Convert.ToString(rr["subjectcode"]) == "06")
                                                //{
                                                //    rrs[34] = rr["FU"]; rrs[35] = rr["FS"]; rrs[36] = rr["SU"]; rrs[37] = rr["SS"]; rrs[38] = rr["PA"];
                                                //    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select eco from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                //    if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                //    {
                                                //        rrs[44] = avgmrk.Rows[0]["eco"];

                                                //    }
                                                //    else
                                                //    {
                                                //        rrs[44] = "0";

                                                //    }

                                                //}
                                                else if (Convert.ToString(rr["subjectcode"]) == "07")
                                                {
                                                    rrs[34] = rr["FU"]; rrs[35] = rr["FS"]; rrs[36] = rr["SU"]; rrs[36] = rr["SS"]; rrs[37] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select evs,total,Physical_education,Percentage,status from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                    {
                                                        rrs[45] = avgmrk.Rows[0]["evs"];
                                                        rrs[46] = avgmrk.Rows[0]["total"];
                                                        rrs[47] = avgmrk.Rows[0]["Physical_education"];
                                                        rrs[48] = avgmrk.Rows[0]["Percentage"];
                                                        rrs[49] = avgmrk.Rows[0]["status"];
                                                    }
                                                    else
                                                    {
                                                        rrs[45] = "0"; rrs[46] = "0"; rrs[47] = "0"; rrs[48] = "0"; rrs[49] = "0";

                                                    }


                                                    DataTable get_detail = opration.GetTable4Command(string.Format(@"select Acadamic_yer from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    if (get_detail != null && get_detail.Rows.Count > 0 && get_detail.Rows.Count != 0)
                                                    {
                                                        rrs[50] = get_detail.Rows[0]["Acadamic_yer"];

                                                    }
                                                    else
                                                    {
                                                        rrs[50] = "0";
                                                    }

                                                    DataTable get_Div = opration.GetTable4Command(string.Format(@"select distinct  Divison from tblbatchmaster where BatchCode = '" + str2 + "'"));
                                                    if (get_Div != null && get_Div.Rows.Count > 0 && get_Div.Rows.Count != 0)
                                                    {
                                                        rrs[51] = get_Div.Rows[0]["Divison"];

                                                    }
                                                    else
                                                    {
                                                        rrs[51] = "0";
                                                    }

                                                    //if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                    //{
                                                    //    rrs[45] = avgmrk.Rows[0]["evs"];
                                                    //    rrs[46] = avgmrk.Rows[0]["total"];
                                                    //    rrs[47] = avgmrk.Rows[0]["Physical_education"];
                                                    //    rrs[48] = avgmrk.Rows[0]["Percentage"];
                                                    //    rrs[49] = avgmrk.Rows[0]["status"];
                                                    //}
                                                    //else
                                                    //{
                                                    //    rrs[45] = "0"; rrs[46] = "0"; rrs[47] = "0"; rrs[48] = "0"; rrs[49] = "0";

                                                    //}
                                                }
                                            }
                                        }
                                    }


                                }
                            }
                            dt_Commerce.Rows.Add(rrs);

                        }
                        HttpContext.Current.Session["dt1"] = dt_Commerce;
                    }

                }
                else
                {
                    string sqlsubject = string.Format(@"select distinct subjectcode,title from tblcoursemaster where batch_id={0} and acadmic_year={1}", BatchId,
                 Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dtsubject = opration.GetTable4Command(sqlsubject);
                    if (batchcode == "11SACOMP")
                    {
                        if (dtmain.Rows.Count > 0)
                        {
                            dt_CR.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("student_code"),new DataColumn("RN"),new DataColumn("GR"),new DataColumn("Name"),
                    new DataColumn("English1unit"), new DataColumn("English1sem"), new DataColumn("English2unit"), new DataColumn("English2sem"), new DataColumn("EngTotal"),
                    new DataColumn("HMIT_1unit"), new DataColumn("HMIT_1sem"), new DataColumn("HMIT_2unit"), new DataColumn("HMIT_2sem"),  new DataColumn("HMITTotal"),
                    new DataColumn("Physics_1unit"), new DataColumn("Physics_1sem"), new DataColumn("Physics_2unit"), new DataColumn("Physics_2sem"),new DataColumn("PhysicsTotal"),
                    new DataColumn("Chemistry_1unit"), new DataColumn("Chemistry_1sem"), new DataColumn("Chemistry_2unit"), new DataColumn("Chemistry_2sem"),new DataColumn("ChemistryTotal"),
                    new DataColumn("Biology_1unit"), new DataColumn("Biology_1sem"), new DataColumn("Biology_2unit"), new DataColumn("Biology_2sem"),new DataColumn("BiologyTotal"),
                    new DataColumn("MathsStat_1unit"), new DataColumn("MathsStat_1sem"), new DataColumn("MathsStat_2unit"), new DataColumn("MathsStat_2sem"),new DataColumn("MathsStatTotal"),
                    new DataColumn("EVS_1unit"), new DataColumn("EVS_1sem"), new DataColumn("EVS_2unit"), new DataColumn("EVS_2sem"),new DataColumn("EVSTotal"),
                     new DataColumn("EngAvg"),new DataColumn("HMITAvg"),new DataColumn("PhysicsAvg"),new DataColumn("ChemistryAvg"),new DataColumn("BiologyAvg"),new DataColumn("MathsStatAvg"),new DataColumn("EVSAvg")
                     , new DataColumn("Total"),new DataColumn("TotalPer"),new DataColumn("PE"),new DataColumn("Remark"),new DataColumn("Year"),new DataColumn("Div"),
                });
                            DataView dvfilter = new DataView(dtmain);
                            DataTable dt = dvfilter.ToTable(true, "student_code");
                            foreach (DataRow rows in dt.Rows)
                            {
                                DataTable dt_Attempt = dvfilter.ToTable(true, "student_code", "name"); DataRow rrs = dt_CR.NewRow();
                                foreach (DataRow rrows in dt_Attempt.Rows)
                                {
                                    if (dtsubject != null && dtsubject.Rows.Count > 0)
                                    {
                                        foreach (DataRow row_subject in dtsubject.Rows)
                                        {
                                            //DataView dvstudentwise = new DataView(dtmain, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(row_subject["subjectcode"]) + "'", "subjectcode", DataViewRowState.CurrentRows);
                                            DataView dvstudentwise = new DataView(dtmain, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + "", "subjectcode", DataViewRowState.CurrentRows);
                                            DataTable avgmrk1;
                                            DataTable avgmrk2 = null;
                                            if (dvstudentwise.Count > 0)
                                            {

                                                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                                                {
                                                    rrs[0] = rr["Student_Code"]; rrs[1] = rr["RN"]; rrs[2] = rr["GR"]; rrs[3] = rr["Name"];
                                                    if (Convert.ToString(rr["subjectcode"]) == "01")
                                                    {
                                                        rrs[4] = rr["FU"]; rrs[5] = rr["FS"]; rrs[6] = rr["SU"]; rrs[7] = rr["SS"]; rrs[8] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select ENGLISH from Science_Grace where studentcode='" + rrs[0] + "'"));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                        {
                                                            rrs[39] = avgmrk.Rows[0]["ENGLISH"];

                                                        }
                                                        else
                                                        {
                                                            rrs[39] = "0";

                                                        }




                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "02")
                                                    {
                                                        rrs[9] = rr["FU"]; rrs[10] = rr["FS"]; rrs[11] = rr["SU"]; rrs[12] = rr["SS"]; rrs[13] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [INFORMATION TECHNOLOGY] from Science_Grace where studentcode='" + rrs[0] + "' and [INFORMATION TECHNOLOGY] is Not null"));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                        {
                                                            rrs[40] = avgmrk.Rows[0]["INFORMATION TECHNOLOGY"];

                                                        }
                                                        else
                                                        {

                                                            rrs[40] = "0";
                                                        }



                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "03")
                                                    {
                                                        rrs[14] = rr["FU"]; rrs[15] = rr["FS"]; rrs[16] = rr["SU"]; rrs[17] = rr["SS"]; rrs[18] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);

                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [PHYSIC] from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            rrs[41] = avgmrk.Rows[0]["PHYSIC"];

                                                        }
                                                        else
                                                        {
                                                            rrs[41] = "0";

                                                        }
                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "04")
                                                    {
                                                        rrs[19] = rr["FU"]; rrs[20] = rr["FS"]; rrs[21] = rr["SU"]; rrs[22] = rr["SS"]; rrs[23] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [CHEMISTRY] from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            rrs[42] = avgmrk.Rows[0]["CHEMISTRY"];

                                                        }
                                                        else
                                                        {
                                                            rrs[42] = "0";

                                                        }
                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "05")
                                                    {
                                                        rrs[24] = rr["FU"]; rrs[25] = rr["FS"]; rrs[26] = rr["SU"]; rrs[27] = rr["SS"]; rrs[28] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);

                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [BIOLOGY] from Science_Grace where studentcode='" + rrs[0] + "' and [BIOLOGY] is Not null"));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            if (avgmrk.Rows.Count == 0)
                                                            {
                                                                rrs[43] = "0";
                                                            }
                                                            else
                                                            {
                                                                rrs[43] = avgmrk.Rows[0]["BIOLOGY"];

                                                            }

                                                        }
                                                        else if (avgmrk.Rows.Count == 0)
                                                        {
                                                            DataTable avgmaths = opration.GetTable4Command(string.Format(@"select [MATHEMATICS] from Science_Grace where studentcode='" + rrs[0] + "' and Maths is Not null"));
                                                            if (avgmaths.Rows.Count == 0)
                                                            {
                                                                rrs[43] = "0";
                                                            }
                                                            else
                                                            {
                                                                rrs[43] = avgmaths.Rows[0]["MATHEMATICS"];
                                                            }
                                                        }


                                                        else
                                                        {
                                                            rrs[43] = "0";

                                                        }
                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "06")
                                                    {
                                                        rrs[29] = rr["FU"]; rrs[30] = rr["FS"]; rrs[31] = rr["SU"]; rrs[32] = rr["SS"]; rrs[33] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [MATHEMATICS] from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {

                                                            rrs[44] = avgmrk.Rows[0]["MATHEMATICS"];

                                                        }
                                                        else
                                                        {
                                                            rrs[44] = "0";

                                                        }

                                                    }
                                                    //else if (Convert.ToString(rr["subjectcode"]) == "06")
                                                    //{
                                                    //    rrs[34] = rr["FU"]; rrs[35] = rr["FS"]; rrs[36] = rr["SU"]; rrs[37] = rr["SS"]; rrs[38] = rr["PA"];
                                                    //    DataTable avgmrk = opration.GetTable4Command(string.Format(@"select eco from tblResult_grace where studentcode='" + rrs[0] + "' "));
                                                    //    if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                    //    {
                                                    //        rrs[44] = avgmrk.Rows[0]["eco"];

                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        rrs[44] = "0";

                                                    //    }

                                                    //}
                                                    else if (Convert.ToString(rr["subjectcode"]) == "07")
                                                    {
                                                        rrs[34] = rr["FU"]; rrs[35] = rr["FS"]; rrs[36] = rr["SU"]; rrs[37] = rr["SS"]; rrs[38] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [ENVIRONMENTAL EDUCATION],[total],[Physical_education],[Percentage],[status] from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            rrs[45] = avgmrk.Rows[0]["ENVIRONMENTAL EDUCATION"];
                                                            rrs[46] = avgmrk.Rows[0]["total"];
                                                            rrs[47] = avgmrk.Rows[0]["Percentage"];
                                                            rrs[48] = avgmrk.Rows[0]["Physical_education"];
                                                            rrs[49] = avgmrk.Rows[0]["status"];
                                                        }
                                                        else
                                                        {
                                                            rrs[45] = "0"; rrs[46] = "0"; rrs[47] = "0"; rrs[48] = "0"; rrs[49] = "0";

                                                        }


                                                        DataTable get_detail = opration.GetTable4Command(string.Format(@"select Acadamic_yer from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (get_detail != null && get_detail.Rows.Count > 0 && get_detail.Rows.Count != 0)
                                                        {
                                                            rrs[50] = get_detail.Rows[0]["Acadamic_yer"];

                                                        }
                                                        else
                                                        {
                                                            rrs[50] = "0";
                                                        }

                                                        DataTable get_Div = opration.GetTable4Command(string.Format(@"select distinct  Divison from tblbatchmaster where BatchCode = '" + str2 + "'"));
                                                        if (get_Div != null && get_Div.Rows.Count > 0 && get_Div.Rows.Count != 0)
                                                        {
                                                            rrs[51] = get_Div.Rows[0]["Divison"];

                                                        }
                                                        else
                                                        {
                                                            rrs[51] = "0";
                                                        }

                                                        //if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                        //{
                                                        //    rrs[45] = avgmrk.Rows[0]["evs"];
                                                        //    rrs[46] = avgmrk.Rows[0]["total"];
                                                        //    rrs[47] = avgmrk.Rows[0]["Physical_education"];
                                                        //    rrs[48] = avgmrk.Rows[0]["Percentage"];
                                                        //    rrs[49] = avgmrk.Rows[0]["status"];
                                                        //}
                                                        //else
                                                        //{
                                                        //    rrs[45] = "0"; rrs[46] = "0"; rrs[47] = "0"; rrs[48] = "0"; rrs[49] = "0";

                                                        //}
                                                    }
                                                }
                                            }
                                        }


                                    }
                                }
                                dt_CR.Rows.Add(rrs);

                            }

                            HttpContext.Current.Session["ScienceGreensheet"] = dt_CR;




                        }

                    }
                    else
                    {

                        if (dtmain.Rows.Count > 0)
                        {
                            dtSC_CompSciElect_CR.Columns.AddRange(new DataColumn[]
                {//                    0                            1                    2           3
                    new DataColumn("student_code"),new DataColumn("RN"),new DataColumn("GR"),new DataColumn("Name"),
                    //               4                              5                                6                             7               8             
                    new DataColumn("English1unit"), new DataColumn("English1sem"), new DataColumn("English2unit"), new DataColumn("English2sem"), new DataColumn("EngTotal"),
                    //                  9                      10                                  11                                12                   13 
                    new DataColumn("Physics_1unit"), new DataColumn("Physics_1sem"), new DataColumn("Physics_2unit"), new DataColumn("Physics_2sem"),new DataColumn("PhysicsTotal"),
 //                                     14                             15                             16                                  17                     18                          
                    new DataColumn("Chemistry_1unit"), new DataColumn("Chemistry_1sem"), new DataColumn("Chemistry_2unit"), new DataColumn("Chemistry_2sem"),new DataColumn("ChemistryTotal"),
                    //                 19                                     20                                 21                              22                         23               
                    new DataColumn("CompSciElect_1unit"), new DataColumn("CompSciElect_1sem"), new DataColumn("CompSciElect_2unit"), new DataColumn("CompSciElect_2sem"),new DataColumn("CompSciElectTotal"),
                    //                24                                   25                              26                     27                                     28 
                    new DataColumn("MathsStat_1unit"), new DataColumn("MathsStat_1sem"), new DataColumn("MathsStat_2unit"), new DataColumn("MathsStat_2sem"),new DataColumn("MathsStatTotal"),
                    //                29                 30                          31                          32                       33                 
                    new DataColumn("EVS_1unit"), new DataColumn("EVS_1sem"), new DataColumn("EVS_2unit"), new DataColumn("EVS_2sem"),new DataColumn("EVSTotal"),
                    //                34                   35                            36                                  37                     38                        39             
                    new DataColumn("EngAvg"),new DataColumn("PhysicsAvg"),new DataColumn("ChemistryAvg"),new DataColumn("CompSciElectAvg"),new DataColumn("MathsStatAvg"),new DataColumn("EVSAvg")
                    //      40                    41                         42                     43                          44                 45            
                  , new DataColumn("Total"),new DataColumn("TotalPer"),new DataColumn("PE"),new DataColumn("Remark"),new DataColumn("Year"),new DataColumn("Div"),

                });
                        }
                        // DataView dvstudentwise = new DataView(dtmain, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + "", "subjectcode", DataViewRowState.CurrentRows);
                        //DataTable avgmrk1;
                        // DataTable avgmrk2 = null;
                        if (dtmain.Rows.Count > 0)
                        {
                            DataView dvfilter = new DataView(dtmain);
                            DataTable dt = dvfilter.ToTable(true, "student_code");
                            foreach (DataRow rows in dt.Rows)
                            {
                                DataTable dt_Attempt = dvfilter.ToTable(true, "student_code", "name");
                                DataRow rrs = dtSC_CompSciElect_CR.NewRow();
                                foreach (DataRow rrows in dt_Attempt.Rows)
                                {
                                    if (dtsubject != null && dtsubject.Rows.Count > 0)
                                    {
                                        foreach (DataRow row_subject in dtsubject.Rows)
                                        {
                                            DataView dvstudentwise = new DataView(dtmain, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + "", "subjectcode", DataViewRowState.CurrentRows);
                                            DataTable avgmrk1;
                                            DataTable avgmrk2 = null;
                                            if (dvstudentwise.Count > 0)
                                            {
                                                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                                                {
                                                    rrs[0] = rr["Student_Code"]; rrs[1] = rr["RN"]; rrs[2] = rr["GR"]; rrs[3] = rr["Name"];
                                                    if (Convert.ToString(rr["subjectcode"]) == "01")
                                                    {
                                                        rrs[4] = rr["FU"]; rrs[5] = rr["FS"]; rrs[6] = rr["SU"]; rrs[7] = rr["SS"]; rrs[8] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select ENGLISH from Science_Grace where studentcode='" + rrs[0] + "'"));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                        {
                                                            rrs[34] = avgmrk.Rows[0]["ENGLISH"];

                                                        }
                                                        else
                                                        {
                                                            rrs[34] = "0";

                                                        }
                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "02")
                                                    {
                                                        rrs[9] = rr["FU"]; rrs[10] = rr["FS"]; rrs[11] = rr["SU"]; rrs[12] = rr["SS"]; rrs[13] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [PHYSIC] from Science_Grace where studentcode='" + rrs[0] + "' and [PHYSIC] is Not null"));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0)
                                                        {
                                                            rrs[35] = avgmrk.Rows[0]["PHYSIC"];

                                                        }
                                                        else
                                                        {

                                                            rrs[35] = "0";
                                                        }



                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "03")
                                                    {
                                                        rrs[14] = rr["FU"]; rrs[15] = rr["FS"]; rrs[16] = rr["SU"]; rrs[17] = rr["SS"]; rrs[18] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);

                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [CHEMISTRY] from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            rrs[36] = avgmrk.Rows[0]["CHEMISTRY"];

                                                        }
                                                        else
                                                        {
                                                            rrs[36] = "0";

                                                        }
                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "04")
                                                    {
                                                        rrs[19] = rr["FU"]; rrs[20] = rr["FS"]; rrs[21] = rr["SU"]; rrs[22] = rr["SS"]; rrs[23] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [COMPUTER SCIENCE] from Science_Grace where studentcode='" + rrs[0] + "'and [COMPUTER SCIENCE] is Not null "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            rrs[37] = avgmrk.Rows[0]["COMPUTER SCIENCE"];

                                                        }
                                                        else
                                                        {
                                                            DataTable avgmrk11 = opration.GetTable4Command(string.Format(@"select [ELECTRONICS] from Science_Grace where studentcode='" + rrs[0] + "'and [ELECTRONICS] is Not null "));
                                                            if (avgmrk11 != null && avgmrk11.Rows.Count > 0 && avgmrk11.Rows.Count != 0)
                                                            {
                                                                rrs[37] = avgmrk11.Rows[0]["ELECTRONICS"];
                                                            }
                                                            else
                                                            {
                                                                rrs[37] = "0";
                                                            }
                                                        }
                                                    }
                                                    else if (Convert.ToString(rr["subjectcode"]) == "05")
                                                    {
                                                        rrs[24] = rr["FU"]; rrs[25] = rr["FS"]; rrs[26] = rr["SU"]; rrs[27] = rr["SS"]; rrs[28] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);

                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [MATHEMATICS] from Science_Grace where studentcode='" + rrs[0] + "' and [MATHEMATICS] is Not null"));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {
                                                            if (avgmrk.Rows.Count == 0)
                                                            {
                                                                rrs[38] = "0";
                                                            }
                                                            else
                                                            {
                                                                rrs[38] = avgmrk.Rows[0]["MATHEMATICS"];

                                                            }

                                                        }
                                                    }

                                                    else if (Convert.ToString(rr["subjectcode"]) == "06")
                                                    {
                                                        rrs[29] = rr["FU"]; rrs[30] = rr["FS"]; rrs[31] = rr["SU"]; rrs[32] = rr["SS"]; rrs[33] = Convert.ToInt32(rr["FU"]) + Convert.ToInt32(rr["FS"]) + Convert.ToInt32(rr["SU"]) + Convert.ToInt32(rr["SS"]);
                                                        DataTable avgmrk = opration.GetTable4Command(string.Format(@"select [ENVIRONMENTAL EDUCATION],[total],[Physical_education],[Percentage],[status] from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (avgmrk != null && avgmrk.Rows.Count > 0 && avgmrk.Rows.Count != 0)
                                                        {

                                                            rrs[39] = avgmrk.Rows[0]["ENVIRONMENTAL EDUCATION"];
                                                            rrs[40] = avgmrk.Rows[0]["total"];
                                                            rrs[41] = avgmrk.Rows[0]["Physical_education"];
                                                            rrs[42] = avgmrk.Rows[0]["Percentage"];
                                                            rrs[43] = avgmrk.Rows[0]["status"];
                                                        }
                                                        else
                                                        {
                                                            rrs[39] = "0"; rrs[40] = "0"; rrs[41] = "0"; rrs[42] = "0"; rrs[43] = "0";

                                                        }


                                                        DataTable get_detail = opration.GetTable4Command(string.Format(@"select Acadamic_yer from Science_Grace where studentcode='" + rrs[0] + "' "));
                                                        if (get_detail != null && get_detail.Rows.Count > 0 && get_detail.Rows.Count != 0)
                                                        {
                                                            rrs[44] = get_detail.Rows[0]["Acadamic_yer"];

                                                        }
                                                        else
                                                        {
                                                            rrs[44] = "0";
                                                        }

                                                        DataTable get_Div = opration.GetTable4Command(string.Format(@"select distinct  Divison from tblbatchmaster where BatchCode = '" + str2 + "'"));
                                                        if (get_Div != null && get_Div.Rows.Count > 0 && get_Div.Rows.Count != 0)
                                                        {
                                                            rrs[45] = get_Div.Rows[0]["Divison"];

                                                        }
                                                        else
                                                        {
                                                            rrs[45] = "0";
                                                        }

                                                    }
                                                }

                                            }

                                        }

                                    }

                                }
                                dtSC_CompSciElect_CR.Rows.Add(rrs);

                            }
                            HttpContext.Current.Session["ScienceELECOMPGreensheet"] = dtSC_CompSciElect_CR;

                        }


                    }

                }
            }
            else
            {

                return null;

            }


        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    public static void CreateGreensheet(DataTable dt, string FileName, string BatchId, string Address, string CollegeName)
    {
        string stream = Convert.ToString(dt.Rows[0].ItemArray[23]);
        //DataView dvstudentwise = new DataView(dt, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "exam", DataViewRowState.OriginalRows);
        DataView dvfilter = new DataView(dt);
        DataTable dts = dvfilter.ToTable(true, "student_code");
        foreach (DataRow rows in dt.Rows)
        {
            DataView dvstudentwise = new DataView(dt, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + "", "subjectcode", DataViewRowState.CurrentRows);
        }
    }

    [WebMethod]
    public static void ViewFile(string BatchId)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
            string address = operation.ExecuteScalar4Command(
            string.Format(@"select address from tblcompanymaster where Isselected=1"));
            //HttpContext.Current.Session["dt"]
            HttpContext.Current.Session["FileName"] = operation.createhtmlgreensheetjunior_old(dtadmission, "Greensheet", "GREEN SHEET", BatchId, address);
        }
        catch (Exception ex)
        {

            throw;
        }

    }


    [WebMethod]
    public static string getBatchCount(string batchId, string batchcode, string stream)
    {
        Int32 no, no1;
        OperationClass opration = new OperationClass();
        DataTable get_detail = opration.GetTable4Command(string.Format(@"select  count(Applicant_type)as Student_NO from dbo.tbladmissionfeemaster where Batch_Id=" + batchId + " and isNull(IsCancelled,0) !=1"));
        if (get_detail != null && get_detail.Rows.Count > 0 && get_detail.Rows.Count != 0)
        {
            no = Convert.ToInt32((get_detail.Rows[0]["Student_NO"]));

        }
        else
        {
            no = 0;
        }
        if (stream == "C")
        {

            DataTable get_detail2 = opration.GetTable4Command(string.Format(@"select  count(studentcode)as Stud_count from dbo.tblResult_grace where batchcode='" + batchcode + "'"));
            if (get_detail2 != null && get_detail2.Rows.Count > 0 && get_detail2.Rows.Count != 0)
            {
                no1 = Convert.ToInt32((get_detail2.Rows[0]["Stud_count"]));

            }
            else
            {
                no1 = 0;
            }


        }
        else
        {

            DataTable get_detail2 = opration.GetTable4Command(string.Format(@"select  count(studentcode)as Stud_count from dbo.Science_Grace where batchcode='" + batchcode + "'"));
            if (get_detail2 != null && get_detail2.Rows.Count > 0 && get_detail2.Rows.Count != 0)
            {
                no1 = Convert.ToInt32((get_detail2.Rows[0]["Stud_count"]));

            }
            else
            {
                no1 = 0;
            }


        }
        if (no != no1)
        {
            return "1";
        }
        else
        {
            return "1";
        }
    }

    public string createhtmlgreensheetjunior_old(System.Data.DataTable dt, string FileName, string HearderName, string BatchId, string Address)
    {
        //FileName = FileName + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".html";

        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
        if (ff.Exists)
            ff.Delete();

        StringBuilder sb = new StringBuilder();
        decimal percent;
        decimal percent1;
        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<BR>");
        if (dt.Rows.Count <= 65536)
        {
            sb.Append("<div align='center' style='width:100%;'><table><tr><td>");
            sb.Append
                ("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/logo.gif")) + "\"/></td><td>");
            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            sb.Append("<font style='font-size:15.0pt; font-family:algerian;'>" + CollegeName + "</font></td></tr></table></div>");
            sb.Append("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>________________________________________________________________________________________________</font></div>");
            sb.Append("<div align='center' style='width:100%;'><font style='font-size:8.0pt; font-family:arial;'>" + Address + "</font></div>");
            sb.Append("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'>" + HearderName + "</font></div>");

            sb.Append("<div align='center' style='width:100%;'><font size='4px'>     " + Convert.ToString(dt.Rows[0]["Batch_for"]).ToUpper() + " : " + Convert.ToString(dt.Rows[0]["STREAM"]).ToUpper() + "      ACADMIC YEAR " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</font></div>");
            sb.Append("<font style='font-size:6.0pt; font-family:Calibri;'>");

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:8.0pt; font-family:Calibri; background:white;'><TR>");

            sb.Append("<Td align='center' rowspan='2' >");
            sb.Append("<B>");
            sb.Append("NO");
            sb.Append("</B>");
            sb.Append("</Td>");

            sb.Append("<Td align='center' rowspan='2' >");
            sb.Append("<B>");
            sb.Append("GR NO");
            sb.Append("</B>");
            sb.Append("</Td>");

            sb.Append("<Td rowspan='2' align=center style='width:45%;'>");
            sb.Append("<B>");
            sb.Append("STUDENT'S NAME");
            sb.Append("</B>");
            sb.Append("</Td>");

            System.Data.DataTable dtsubject = GetTable4Command(string.Format(@"select distinct subjectcode,title,isrule,subject_ID from tblcoursemaster where batch_id={0} and acadmic_year={1} order by subject_ID", BatchId, Convert.ToString(HttpContext.Current.Session["Year"])));
            System.Data.DataTable dtsub = null;
            if (dtsubject.Rows.Count > 0)
            {
                DataView dvsubject = new DataView(dtsubject);
                dtsub = dvsubject.ToTable(true, "subjectcode", "title", "isrule");
                foreach (DataRow rr in dtsub.Rows)
                {
                    sb.Append("<Td colspan='9' style='word-break:break-all;' align='center'>");
                    sb.Append("<B>");
                    sb.Append(Convert.ToString(rr["subjectcode"]) + "<br> " + Convert.ToString(rr["title"]).ToUpper().Trim());
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
            }
            for (int t = 0; t < 3; t++)
            {
                sb.Append("<Td align=center rowspan=2>");
                sb.Append("<B>");
                switch (t)
                {
                    case 0:
                        sb.Append("GR<br>TOTAL");
                        break;
                    case 1:
                        sb.Append("PER<BR/>(%)");
                        break;
                    case 2:
                        sb.Append("REMARK");
                        break;

                }
                sb.Append("</B>");
                sb.Append("</Td>");
            }

            sb.Append("</TR>");
            # region second header
            //second header
            sb.Append("<TR>");

            //FILTER FOR MAXMARKS
            DataView dvV = null;
            foreach (DataRow r in dtsub.Rows)
            {
                dvV = new DataView(dt, "subjectcode='" + Convert.ToString(r["subjectcode"]) + "' and FUMaxMarks<>'' and FSMaxMarks<>'' and SUMaxMarks<>'' and SSMaxMarks<>'' and PAMaxMarks<>''", "", DataViewRowState.CurrentRows);
                System.Data.DataTable dtt = dvV.ToTable(true, "subjectcode", "FUMaxMarks", "FSMaxMarks", "SUMaxMarks", "SSMaxMarks", "PAMaxMarks");
                for (var z = 0; z < dtt.Rows.Count; z++)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        sb.Append("<Td align='center'>");
                        //Get column headers  and make it as bold in excel columns 
                        sb.Append("<B>");
                        //Write in new column 
                        switch (i)
                        {
                            case 0:
                                sb.Append("I<br>Unit");
                                break;
                            case 1:
                                sb.Append("I<br>Sem.");
                                break;
                            case 2:
                                sb.Append("II<br>Unit");
                                break;
                            case 3:
                                sb.Append("II<br>Sem.");
                                break;
                            case 4:
                                Int32 Tmarks = Convert.ToInt32(Convert.ToString(dtt.Rows[z]["FUMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["FUMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["FUMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["FSMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["FSMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["FSMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["SUMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["SUMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["SUMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["SSMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["SSMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["SSMaxMarks"]));
                                sb.Append("TOTAL<br>(WR) <br>&nbsp;(" + Tmarks + " )&nbsp;");
                                break;
                            case 5:
                                sb.Append("WR<BR/>%");
                                break;
                            case 6:
                                if (Convert.ToString(dtt.Rows[z]["PAMaxMarks"]).ToUpper() != "NA" && Convert.ToString(dtt.Rows[z]["PAMaxMarks"]) != "" && Convert.ToString(dtt.Rows[z]["PAMaxMarks"]) != "0")
                                {
                                    sb.Append("P.A.<br><br> &nbsp;( " + Convert.ToString(dtt.Rows[z]["PAMaxMarks"]) + " )&nbsp; ");
                                }
                                break;
                            case 7:
                                Int32 Tmarks1 = Convert.ToInt32(Convert.ToString(dtt.Rows[z]["FUMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["FUMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["FUMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["FSMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["FSMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["FSMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["SUMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["SUMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["SUMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["SSMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["SSMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["SSMaxMarks"])) +
                                    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["PAMaxMarks"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["PAMaxMarks"]).ToLower() == "na" ? "0" : Convert.ToString(dtt.Rows[z]["PAMaxMarks"]));
                                sb.Append("TOTAL<br><br>&nbsp;(" + Tmarks1 + " )&nbsp;");

                                break;
                            case 8: ;
                                sb.Append("AVG<BR/>%");
                                break;

                        }
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                }
            }
            // Get System.Data.DataTable Column's Row 
            sb.Append("</TR>");
            #endregion
            dvV = new DataView(dt, "FUMaxMarks<>'' and FSMaxMarks<>'' and SUMaxMarks<>'' and SSMaxMarks<>'' and PAMaxMarks<>''", "", DataViewRowState.CurrentRows);
            System.Data.DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GR");
            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                //start tr here
                sb.Append("<TR>");

                //second header
                sb.Append("<Td align='center'>");
                sb.Append("<B>");
                sb.Append(dtfiler.Rows[y][0].ToString());
                sb.Append("</B>");
                sb.Append("</Td>");

                //second header
                sb.Append("<Td align='center'>");
                sb.Append("<B>");
                sb.Append(dtfiler.Rows[y]["GR"].ToString().ToUpper());
                sb.Append("</B>");
                sb.Append("</Td>");

                //second column
                sb.Append("<Td>");
                sb.Append("<B>");
                sb.Append(dtfiler.Rows[y][1].ToString());
                sb.Append("</B>");
                sb.Append("</Td>");
                try
                {
                    int failCounter = 0; int totalgracereq = 0;

                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    //Int32 aa = Convert.ToInt32(dtfiler.Rows[y][0]);

                    foreach (DataRow rrfail in dvdetails.ToTable().Rows) //TOCheckFailCOunt NK
                    {
                        var percentforfail = "";
                        if (Convert.ToString(rrfail["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(rrfail["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        {
                            //Percentage of Over all Total Marks with all exam type of perticular Subject..
                            percentforfail = Convert.ToString((Convert.ToDouble(rrfail["TotalMarksofSubject"]) / Convert.ToDouble(rrfail["TotalMaxMarks"])) * 100);

                        }

                        if (Convert.ToString(rrfail["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(rrfail["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        {
                            if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 35 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 400)
                            {
                                failCounter += 1;

                                int gracereq = 35 - (int)Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);


                                //totalgracereq += (70 - gracereq);
                                totalgracereq += gracereq;
                                if (gracereq > 10)
                                {
                                    //Adding +10 FailCount to avoid adding GraceMark
                                    failCounter += 10;

                                }
                            }

                            if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 35 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 200)
                            {
                                failCounter += 1;
                                int gracereq = 35 - (int)Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);

                                totalgracereq += gracereq;
                                //totalgracereq += (35 - gracereq);
                                if (gracereq > 10)
                                {
                                    //Adding +10 FailCount to avoid adding GraceMark
                                    failCounter += 10;
                                    //StatusREnark = "PASSED & PROMOTED TO STD. 12th";
                                }

                            }
                        }


                    }



                    decimal GrandTotal = 0;
                    for (var z = 0; z < dvdetails.ToTable().Rows.Count; z++)
                    {
                        string Remarks = "PASS"; Int32 failCount = 0; string Grade = "F";
                        decimal total = 0, outofmarks = 0, GP = 0, CP = 0, SC = 0, SCG = 0, SGPA = 0;

                        for (var p = 0; p < dtsub.Rows.Count; p++)
                        {
                            DataView dv = new DataView(dvdetails.ToTable(), "subjectcode='" + Convert.ToString(dtsub.Rows[p]["subjectcode"]) + "'", "", DataViewRowState.CurrentRows);
                            System.Data.DataTable dtnew = dv.ToTable(true);
                            bool Isrule = Convert.ToBoolean(Convert.ToString(dtsub.Rows[p]["isrule"]) == "" ? 0 : dtsub.Rows[p]["isrule"]);
                            for (int x = 0; x < dtnew.Rows.Count; x++)
                            {
                                total = 0; outofmarks = 0; GP = 0;
                                for (int i = 0; i < 9; i++)
                                {
                                    if (x == 0)
                                    {
                                        sb.Append("<Td align='center'>");

                                        if (i == 0)
                                        {
                                            sb.Append(dtnew.Rows[x]["FU"].ToString().ToUpper());
                                            outofmarks += Convert.ToDecimal(dtnew.Rows[x]["FUMaxMarks"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["FUMaxMarks"].ToString() == "" ? "0" : dtnew.Rows[x]["FUMaxMarks"].ToString() == "null" ? "0" : dtnew.Rows[x]["FUMaxMarks"].ToString());
                                            total += Convert.ToDecimal(dtnew.Rows[x]["FU"].ToString() == "" ? "0" : dtnew.Rows[x]["FU"].ToString() == "null" ? "0" : dtnew.Rows[x]["FU"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["FU"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["FU"].ToString().ToLower() == "c" ? "0" : dtnew.Rows[x]["FU"].ToString());

                                        }
                                        else if (i == 1)
                                        {

                                            sb.Append(dtnew.Rows[x]["FS"].ToString().ToUpper());
                                            outofmarks += Convert.ToDecimal(dtnew.Rows[x]["FSMaxMarks"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["FSMaxMarks"].ToString() == "" ? "0" : dtnew.Rows[x]["FSMaxMarks"].ToString() == "null" ? "0" : dtnew.Rows[x]["FSMaxMarks"].ToString());
                                            total += Convert.ToDecimal(dtnew.Rows[x]["FS"].ToString() == "" ? "0" : dtnew.Rows[x]["FS"].ToString() == "null" ? "0" : dtnew.Rows[x]["FS"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["FS"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["FS"].ToString().ToLower() == "c" ? "0" : dtnew.Rows[x]["FS"].ToString());

                                        }
                                        else if (i == 2)
                                        {
                                            sb.Append(dtnew.Rows[x]["SU"].ToString().ToUpper());

                                            outofmarks += Convert.ToDecimal(dtnew.Rows[x]["SUMaxMarks"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["SUMaxMarks"].ToString() == "" ? "0" : dtnew.Rows[x]["SUMaxMarks"].ToString() == "null" ? "0" : dtnew.Rows[x]["SUMaxMarks"].ToString());
                                            total += Convert.ToDecimal(dtnew.Rows[x]["SU"].ToString() == "" ? "0" : dtnew.Rows[x]["SU"].ToString() == "null" ? "0" : dtnew.Rows[x]["SU"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["SU"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["SU"].ToString().ToLower() == "c" ? "0" : dtnew.Rows[x]["SU"].ToString());

                                        }
                                        else if (i == 3)
                                        {
                                            sb.Append(dtnew.Rows[x]["SS"].ToString().ToUpper());
                                            outofmarks += Convert.ToDecimal(dtnew.Rows[x]["SSMaxMarks"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["SSMaxMarks"].ToString() == "" ? "0" : dtnew.Rows[x]["SSMaxMarks"].ToString() == "null" ? "0" : dtnew.Rows[x]["SSMaxMarks"].ToString());
                                            total += Convert.ToDecimal(dtnew.Rows[x]["SS"].ToString() == "" ? "0" : dtnew.Rows[x]["SS"].ToString() == "null" ? "0" : dtnew.Rows[x]["FS"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["SS"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["SS"].ToString().ToLower() == "c" ? "0" : dtnew.Rows[x]["SS"].ToString());
                                        }
                                        else if (i == 4)
                                        {
                                            sb.Append(total.ToString());
                                        }
                                        else if (i == 5)
                                        {
                                            //sonali
                                            if (outofmarks >= 1)
                                            {
                                                percent = Convert.ToDecimal(total / outofmarks) * 100;
                                            }
                                            else
                                            {
                                                percent = Convert.ToDecimal("0.00");
                                            }
                                            //end sonali
                                            // decimal percent = Convert.ToDecimal(total / outofmarks) * 100;    //comment by sonali.
                                            sb.Append(Math.Round(percent, 2));
                                            if (Isrule)
                                                if (Math.Round(percent) < 35)
                                                    failCount += 1;
                                        }
                                        else if (i == 6)
                                        {
                                            if (dtnew.Rows[x]["PA"].ToString().ToLower() != "na")
                                            {
                                                sb.Append(dtnew.Rows[x]["PA"].ToString().ToUpper());
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["PAMaxMarks"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["PAMaxMarks"].ToString() == "" ? "0" : dtnew.Rows[x]["PAMaxMarks"].ToString() == "null" ? "0" : dtnew.Rows[x]["PAMaxMarks"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["PA"].ToString() == "" ? "0" : dtnew.Rows[x]["PA"].ToString() == "null" ? "0" : dtnew.Rows[x]["PA"].ToString().ToLower() == "c" ? "0" : dtnew.Rows[x]["PA"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["PA"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["PA"].ToString());
                                            }
                                        }

                                        else if (i == 7)
                                        {
                                            sb.Append(total);
                                            //GrandTotal += total;
                                        }
                                        else if (i == 8)
                                        {
                                            //sonali
                                            if (outofmarks >= 1)
                                            {

                                                if (Convert.ToString(dtnew.Rows[0]["subjectcode"]) == "07")
                                                    percent1 = Convert.ToDecimal(total / 100) * 100;
                                                else
                                                    percent1 = Convert.ToDecimal(total / outofmarks) * 100;
                                            }
                                            else
                                            {
                                                percent1 = Convert.ToDecimal("0.00");
                                            }

                                            if (failCounter < 4 && percent1 < 35)
                                            {
                                                percent1 = 35;
                                            }

                                            //end sonali
                                            //decimal percent1 = Convert.ToDecimal(total / outofmarks) * 100;   //comment by sonali.
                                            //GrandTotal += Math.Round(percent1, 2);
                                            if (Convert.ToString(dtnew.Rows[0]["subjectcode"]) == "08")
                                                sb.Append("B");
                                            else
                                                sb.Append(Math.Round(percent1, 2));

                                            if (Convert.ToString(dtnew.Rows[0]["subjectcode"]) == "08")
                                            {
                                                percent1 = 0;
                                            }


                                            GrandTotal += Math.Round(percent1, 2);
                                            if (Math.Round(percent1) < 35)
                                                failCount += 1;
                                        }

                                        sb.Append("</Td>");
                                    }
                                }
                            }
                        }

                        //credit earned column here
                        decimal sanketfinal = 0;
                        for (int t = 0; t < 3; t++)
                        {
                            sb.Append("<Td align='center'>");
                            //Get column headers  and make it as bold in excel columns 
                            sb.Append("<B>");
                            switch (t)
                            {
                                case 0:
                                    sb.Append(GrandTotal);
                                    break;
                                case 1:
                                    //decimal percent1 = Convert.ToDecimal(GrandTotal / outofmarks) * 100;
                                    decimal grandetotaltotal = 0;
                                    grandetotaltotal = GrandTotal;
                                    sb.Append(Math.Round((grandetotaltotal / 650) * 100, 2));

                                    sanketfinal = (Math.Round((grandetotaltotal / 650) * 100, 2));

                                    break;

                                case 2:
                                    if (sanketfinal <= 35)
                                        Remarks = "FAIL";
                                    else
                                        Remarks = "PASS";

                                    sb.Append(Remarks);
                                    break;

                            }
                            sb.Append("</B>");
                            sb.Append("</Td>");
                            // sb.Append("</Td>");
                        }
                        break;
                    }
                    sb.Append("</TR>");//end tr here
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }
        sb.Append("</Table>");
        sb.Append("</font>");
        //using (StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".xls", false))
        //{
        //    sw1.WriteLine(sb);
        //    sw1.Close();
        //    sb=null;
        //}
        // using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false))
        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/") + FileName + ".html", false))
        {
            sw.WriteLine(sb);
            sw.Close();
            sb = null;
        }
        return FileName + ".html";
    }

}