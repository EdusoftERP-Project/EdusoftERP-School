using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;

public partial class Reports_JrCollegegsht : System.Web.UI.Page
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
    public static List<BusinessEntities> GetResultDetailsJunior(string ClassID, string Division, string studentCode, string Date) 
    {
        string grno = "";
        string str = "";
        string stream = "";
        string classof = "";
        string batchcode = "";
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (studentCode == "YYY" || studentCode == "" || studentCode.ToLower() == "yyy")
                studentCode = "";
            else
                studentCode = " and Student_Code=" + studentCode;

            string sqlaaa = string.Format(@"SELECT Student_Code,upper(a.Batch_Code) BatchCode,a.roll_number,upper(Batch_for) Batch_for,upper(a.subjectcode) subjectcode,
UPPER(b.SURNAME)+' '+upper(b.Name)+' '+UPPER(b.FATHER_NAME) as 'name',upper(a.Marks) Marks,a.exam,upper(a.division) as Divison,upper(title) title,acadmicyear,
upper(address) address,g.gr_number,upper(CompanyName) CompanyName 
FROM tblJRstudentMarksDetails A, tblstudentmaster B,tbladmissionfeemaster g,tblbatchmaster C,tblJRcoursemaster D,tblcompanymaster E 
WHERE a.class_id=c.Batch_for and a.studentcode=b.student_code and a.subjectcode = d.subjectcode 
and b.student_code=a.studentcode and a.Acadmic_year = CompanyCode and d.Exam=a.Exam and  e.companycode ='{2}' and  e.companycode=a.Acadmic_year
and g.Applicant_type=convert(varchar,b.Student_Code) and g.applicant_type!='new' and g.applicant_type!='NEW' and a.class_id=d.BatchCode and a.class_id ='{0}' 
and  a.Acadmic_year ='{2}' and  d.Acadmic_year ='{2}' {3} 
group by Student_Code ,convert(int,a.exam),a.Batch_Code,Batch_for ,a.subjectcode,b.Name,a.Marks,a.exam,
title,acadmicyear ,Address,b.FATHER_NAME,b.SURNAME,CompanyName,g.gr_number,a.roll_number,a.division
order by Student_Code,a.subjectcode", ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), studentCode);
            DataTable dtgreensheet = opration.GetTable4Command(sqlaaa);

       
            string CalssName = opration.ExecuteScalar4Command(string.Format(@"select Roman_Keyword from tblclassmaster where BatchCode='JR.College' and Class_Name='{0}' 
and Division='{1}' and Acadmic_year={2}", ClassID,Division, HttpContext.Current.Session["Year"]));

           string[] StreamVal=CalssName.Split('-');
           if (StreamVal[1].ToUpper() == "COMMERCE")
           {
               stream = "COMMERCE";
           }
           else if (StreamVal[1].ToUpper() == "SCIENCE")
           {
               stream = "SCIENCE";
           }
           else
           {
               stream = "COMMERCE";
           }

           if (StreamVal[0].ToUpper() == "XI")
           {
               classof = "FYJC";
           }
           else
           {
               classof = "SYJC";
           }

            if (dtgreensheet.Rows.Count > 0)
            {

                dtmain.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("Student_Code"),
                    new DataColumn("BatchCode"),
                    new DataColumn("Batch_for"),
                    new DataColumn("Stream"),
                    new DataColumn("subjectcode"),
                    new DataColumn("Name"),
                    new DataColumn("FUMinMarks"),new DataColumn("FUMaxMarks"),
                    new DataColumn("FSMinMarks"),new DataColumn("FSMaxMarks"),
                    new DataColumn("SUMinMarks"),new DataColumn("SUMaxMarks"),
                    new DataColumn("SSMinMarks"),new DataColumn("SSMaxMarks"),
                    new DataColumn("PAMinMarks"),new DataColumn("PAMaxMarks"),
                    new DataColumn("FU"),new DataColumn("FS"),
                    new DataColumn("SU"),new DataColumn("SS"),
                    new DataColumn("PA"),
                    new DataColumn("PE"),
                    new DataColumn("acadmicyear"),
                    new DataColumn("title"),
                    new DataColumn("CR"),
                    new DataColumn("MAX"),
                    new DataColumn("MIN"),
                    new DataColumn("grn"),new DataColumn("Path"),
                    new DataColumn("roll_number"),
                    new DataColumn("TotalMarksofSubject"),
                    new DataColumn("TotalMaxMarks"),
                    new DataColumn("Division"),
                    new DataColumn("Batch_id"),
                    new DataColumn("TotalMinMarks")
                });
                ////add to temp database
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    decimal MAX = 0, MIN = 0;
                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "exam", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Student_Code"];
                        row[1] = rr["BatchCode"];
                        row[2] = rr["Batch_for"];
                        
                        //row[3] = rr["stream"];
                        row[3] = stream;
                        
                        row[32] = rr["Divison"];
                        
                        //row[33] = rr["Batch_id"];
                        row[33] = "0";

                        row[4] = rr["subjectcode"];
                        row[5] = rr["Name"];


                        if (Convert.ToString(rr["Exam"]) == "3")
                        {
                            DataTable dtia = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=3  and BatchCode='{0}' and subjectcode='{1}' and acadmic_year={2} ", ClassID, Convert.ToString(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            if (dtia != null && dtia.Rows.Count > 0)
                            {
                                row[6] = dtia.Rows[0]["MinMarks"];
                                row[7] = dtia.Rows[0]["MaxMarks"];
                            }
                            else
                            {
                                row[6] = 0;
                                row[7] = 0;
                            }
                            if (Convert.ToString(row[6]) == "")
                            {
                                row[6] = 0;

                            }
                            if (Convert.ToString(row[7]) == "")
                            {
                                row[7] = 0;

                            }
                            MAX += Convert.ToDecimal(dtia.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dtia.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dtia.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtia.Rows[0]["MaxMarks"].ToString());
                            MIN = Convert.ToDecimal(dtia.Rows[0]["MinMarks"].ToString() == "" ? "0" : dtia.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dtia.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtia.Rows[0]["MinMarks"].ToString());

                            int num;
                            bool isNum = Int32.TryParse(Convert.ToString(rr["Marks"]), out num);
                            if (!isNum)
                                row[16] = 0;
                            else
                                row[16] = rr["Marks"];


                        }
                        else if (Convert.ToString(rr["Exam"]) == "5")
                        {
                            string sql = string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=5 and BatchCode='{0}' and subjectcode='{1}' and acadmic_year={2} ", ClassID, Convert.ToString(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));
                            DataTable dtse = opration.GetTable4Command(sql);
                            if (dtse != null && dtse.Rows.Count > 0)
                            {
                                row[8] = dtse.Rows[0]["MinMarks"];
                                row[9] = dtse.Rows[0]["MaxMarks"];
                            }
                            else
                            {
                                row[8] = 0;
                                row[9] = 0;
                            }
                            MIN = Convert.ToDecimal(dtse.Rows[0]["MinMarks"].ToString() == "" ? "0" : dtse.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dtse.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtse.Rows[0]["MinMarks"].ToString());

                            MAX += Convert.ToDecimal(dtse.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dtse.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dtse.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtse.Rows[0]["MaxMarks"].ToString());

                            int num;
                            bool isNum = Int32.TryParse(Convert.ToString(rr["Marks"]), out num);
                            if (!isNum)
                                row[17] = 0;
                            else
                                row[17] = rr["Marks"];
                        }
                        else if (Convert.ToString(rr["Exam"]) == "7")
                        {
                            DataTable dtpa = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=7 and BatchCode='{0}' and subjectcode='{1}' and acadmic_year={2} ", ClassID, Convert.ToString(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            if (dtpa != null && dtpa.Rows.Count > 0)
                            {
                                row[10] = dtpa.Rows[0]["MinMarks"];
                                row[11] = dtpa.Rows[0]["MaxMarks"];
                            }
                            else
                            {
                                row[10] = 0;
                                row[11] = 0;
                            }
                            MAX += Convert.ToDecimal(dtpa.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dtpa.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dtpa.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dtpa.Rows[0]["MaxMarks"].ToString());

                            MIN = Convert.ToDecimal(dtpa.Rows[0]["MinMarks"].ToString() == "" ? "0" : dtpa.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dtpa.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dtpa.Rows[0]["MinMarks"].ToString());

                            int num;
                            bool isNum = Int32.TryParse(Convert.ToString(rr["Marks"]), out num);
                            if (!isNum)
                                row[18] = 0;
                            else

                                row[18] = rr["Marks"];
                        }
                        else if (Convert.ToString(rr["Exam"]) == "9")
                        {
                            DataTable dt8 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=9 and BatchCode='{0}' and subjectcode='{1}' and acadmic_year={2} ", ClassID, Convert.ToString(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            if (dt8 != null && dt8.Rows.Count > 0)
                            {
                                row[12] = dt8.Rows[0]["MinMarks"];
                                row[13] = dt8.Rows[0]["MaxMarks"];
                            }
                            else
                            {
                                row[12] = 0;
                                row[13] = 0;
                            }
                            // if (Convert.ToString(rr["subjectcode"]) == "31")
                            MAX += Convert.ToDecimal(dt8.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt8.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt8.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt8.Rows[0]["MaxMarks"].ToString());
                            MIN = Convert.ToDecimal(dt8.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt8.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt8.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt8.Rows[0]["MinMarks"].ToString());



                            int num;
                            bool isNum = Int32.TryParse(Convert.ToString(rr["Marks"]), out num);
                            if (!isNum)
                                row[19] = 0;
                            else
                                row[19] = rr["Marks"];
                        }
                        else if (Convert.ToString(rr["Exam"]) == "11")
                        {
                            DataTable dt9 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=11 and BatchCode='{0}' and subjectcode='{1}' and acadmic_year={2} ", ClassID, Convert.ToString(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            if (dt9 != null && dt9.Rows.Count > 0)
                            {
                                row[14] = dt9.Rows[0]["MinMarks"];
                                row[15] = dt9.Rows[0]["MaxMarks"];
                            }
                            else
                            {
                                row[14] = 0;
                                row[15] = 0;
                            }

                            MIN = Convert.ToDecimal(dt9.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt9.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt9.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt9.Rows[0]["MinMarks"].ToString());

                            int num;
                            bool isNum = Int32.TryParse(Convert.ToString(rr["Marks"]), out num);
                            if (!isNum)
                                row[20] = 0;
                            else
                                row[20] = rr["Marks"];
                        }
                        else if (Convert.ToString(rr["Exam"]) == "10")
                        {
                            int num;
                            bool isNum = Int32.TryParse(Convert.ToString(rr["Marks"]), out num);
                            if (!isNum)
                                row[21] = 0;
                            else
                                row[21] = rr["Marks"];
                        }
                        row[22] = rr["acadmicyear"]; //gives an acadamic year 
                        row[23] = rr["title"]; //tital of exam

                        //Comented NK
//                        DataTable dtmax = opration.GetTable4Command(
//                        string.Format(@"select  convert(decimal(10,2),(sum(convert(decimal(10,2),marks))/2)) Marks,studentcode from tblJRstudentmarksDetails where  marks != 'na' and marks !='a' and exam in (5,6,7,8,9) and
//batch_id in (select distinct batch_Id from tblbatchmaster where acadmic_year={0} and class={2} ) and subjectcode='{1}'
//group by studentcode", Convert.ToString(HttpContext.Current.Session["Year"]), Convert.ToString(rr["subjectcode"]), classof));
//                        //get highest marks in class
//                        if (dtmax != null)
//                            if (dtmax.Rows.Count > 0)
//                                row[24] = dtmax.Select("Marks = MAX(MArks)")[0][0];
//                            else
//                                row[24] = 0;
//                        else
//                            row[24] = 0;


                        //Code NK
                        row[24] = 0;

                        row[25] = Convert.ToString(MAX / 2);
                        row[26] = Convert.ToString(MIN);
                        //row[27] = rr["gr_number"];
                        row[27] = Convert.ToString(rr["gr_number"]);
                        row[28] = opration.ExecuteScalar4Command(string.Format(@"select isnull(imagepath,'') from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(rr["Student_Code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        row[29] = rr["roll_number"];
                        row[30] = Convert.ToInt32(Convert.ToString(row[16]) == "" ? "0" : Convert.ToString(row[16]).ToLower() == "na" ? "0" : Convert.ToString(row[16])) +
                            Convert.ToInt32(Convert.ToString(row[17]) == "" ? "0" : Convert.ToString(row[17]).ToLower() == "na" ? "0" : Convert.ToString(row[17])) +
                            Convert.ToInt32(Convert.ToString(row[18]) == "" ? "0" : Convert.ToString(row[18]).ToLower() == "na" ? "0" : Convert.ToString(row[18])) +
                            Convert.ToInt32(Convert.ToString(row[19]) == "" ? "0" : Convert.ToString(row[19]).ToLower() == "na" ? "0" : Convert.ToString(row[19])) +
                            Convert.ToInt32(Convert.ToString(row[20]) == "" ? "0" : Convert.ToString(row[20]).ToLower() == "na" ? "0" : Convert.ToString(row[20])); ;
                        row[31] = Convert.ToInt32(Convert.ToString(row[7]) == "" ? "0" : Convert.ToString(row[7]).ToLower() == "na" ? "0" : Convert.ToString(row[7])) +
                            Convert.ToInt32(Convert.ToString(row[9]) == "" ? "0" : Convert.ToString(row[9]).ToLower() == "na" ? "0" : Convert.ToString(row[9])) +
                            Convert.ToInt32(Convert.ToString(row[11]) == "" ? "0" : Convert.ToString(row[11]).ToLower() == "na" ? "0" : Convert.ToString(row[11])) +
                            Convert.ToInt32(Convert.ToString(row[13]) == "" ? "0" : Convert.ToString(row[13]).ToLower() == "na" ? "0" : Convert.ToString(row[13])) +
                            Convert.ToInt32(Convert.ToString(row[15]) == "" ? "0" : Convert.ToString(row[15]).ToLower() == "na" ? "0" : Convert.ToString(row[15]));
                        //For TotalMin NK
                        row[34] = Convert.ToInt32(Convert.ToString(row[8]) == "" ? "0" : Convert.ToString(row[8]).ToLower() == "na" ? "0" : Convert.ToString(row[8])) +
                            Convert.ToInt32(Convert.ToString(row[10]) == "" ? "0" : Convert.ToString(row[10]).ToLower() == "na" ? "0" : Convert.ToString(row[10])) +
                            Convert.ToInt32(Convert.ToString(row[12]) == "" ? "0" : Convert.ToString(row[12]).ToLower() == "na" ? "0" : Convert.ToString(row[12])) +
                            Convert.ToInt32(Convert.ToString(row[14]) == "" ? "0" : Convert.ToString(row[14]).ToLower() == "na" ? "0" : Convert.ToString(row[14])) +
                            Convert.ToInt32(Convert.ToString(row[6]) == "" ? "0" : Convert.ToString(row[6]).ToLower() == "na" ? "0" : Convert.ToString(row[6]));
                    }

                    dtmain.Rows.Add(row);
                }
                HttpContext.Current.Session["dtGrsheet"] = dtmain;
                string batch_code = ""; string Acadamic_yer = ""; string subjectcode = "";

                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]).Trim();
                    subjectcode = Convert.ToString(row["Student_Code"]).Trim();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).Trim();
                    batch_code = Convert.ToString(row["BatchCode"]).Trim();
                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]).Trim();
                    bussiness.Name = Convert.ToString(row["Name"]).Trim();
                    bussiness.Title = Convert.ToString(row["title"]).Trim();

                    bussiness.FirstUnitMarks = Convert.ToString(row["FU"]).Trim();
                    bussiness.FirstSemMarks = Convert.ToString(row["FS"]).Trim();
                    bussiness.SecondUnitMarks = Convert.ToString(row["SU"]).Trim();
                    bussiness.SecondSemMarks = Convert.ToString(row["SS"]).Trim();
                    bussiness.PracticalMarks = Convert.ToString(row["PA"]).Trim();
                    bussiness.PE = Convert.ToString(row["PE"]).Trim();
                    bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]).Trim();
                    Acadamic_yer = Convert.ToString(row["acadmicyear"]).Trim();
                    //bussiness.gr_number = Convert.ToString(row["grn"]).Trim();
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    // bussiness.BatchID = Convert.ToInt32(BatchId);
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).Trim();
                    if (Convert.ToString(row["Stream"]) == "COMMERCE")
                    {
                        str = "C";
                    }
                    else
                    {
                        str = "S";
                    }
                   // bussiness.streaml = str.ToString();
                    ilist.Add(bussiness);

                     batchcode = bussiness.BatchCode;
                }

            }

            //  CreateWordFile(dtmain, "Result", BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]));
           // GetResult(ClassID, Division, studentCode, Date, batchcode);
        }

        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetResult(string ClassID, string Division, string studentCode, string Date, string BAtchcode)
    {
        DataTable dtmain = (DataTable)HttpContext.Current.Session["dtGrsheet"];
        int Check = Convert.ToInt32(HttpContext.Current.Session["dtCheck"]);
        OperationClass opration = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (studentCode == "YYY" || studentCode == "" || studentCode == "yyy")
                studentCode = "";
            else
                studentCode = " and STUDENTCODE=" + studentCode;

          //  DataTable dtstudentCode = opration.GetTable4Command(string.Format(@"select distinct applicant_type,roll_number from tbladmissionfeemaster where class_name='{0}' and acadmic_year='{1}' and applicant_type!='new' {2} order by roll_number", ClassID, Convert.ToString(HttpContext.Current.Session["Year"]), studentCode));

            DataTable dtstudentCode = opration.GetTable4Command(string.Format(@"select distinct STUDENTCODE AS 'applicant_type',roll_number from tblJRstudentMarksDetails where class_ID='{0}' and acadmic_year='{1}' {2}  order by roll_number", ClassID, Convert.ToString(HttpContext.Current.Session["Year"]), studentCode));

            DataView dvV = null;
            var reqMark = 0;
            string batchid = "";
            string division = "";
            DataTable dtpersub = new DataTable();

            DataTable dtfinal = new DataTable();  //Used to merge data for Status NK

            dtpersub.Columns.AddRange(new DataColumn[] //ADDING COLUMNS IN NEW DATATABLE..
                        {
                        new DataColumn("Student_Code"),new DataColumn("BatchCode"),new DataColumn("Batch_for"),new DataColumn("subjectcode"),
                        new DataColumn("Name"),new DataColumn("FSMaxMarks"),new DataColumn("SSMaxMarks"),
                        new DataColumn("FU"),new DataColumn("FS"), new DataColumn("SU"),new DataColumn("SS"),new DataColumn("PA"),
                        new DataColumn("acadmicyear"),
                        new DataColumn("title"),
                        new DataColumn("GR"),
                        new DataColumn("STREAM"),
                        new DataColumn("PE"),new DataColumn("TotalMarksofSubject"),
                        new DataColumn("RN"),new DataColumn("TotalMaxMarks"),new DataColumn("Marks"),
                        new DataColumn("TotalMarks"),new DataColumn("Counter"),new DataColumn("OriginalMarks")
                        });
            DataView filter = new DataView(dtmain);
            DataRow row1 = dtpersub.NewRow();  //ADDING ROW IN NEW DATATABLE..
            DataTable dt1 = filter.ToTable(true, "student_code", "subjectcode"); //take only StudentCode and SubjectCode from dtmain
            DataView dv = dt1.DefaultView;
            dv.Sort = "student_code asc";
            dt1 = dv.ToTable();

            DataTable dt12 = filter.ToTable(true, "subjectcode");  //all eight subject code only in this new data table for looping..

            foreach (DataRow rows in dtstudentCode.Rows)
            {
                
                dvV = new DataView(dtmain, "student_code='" + Convert.ToString(rows["applicant_type"]) + "'", "", DataViewRowState.CurrentRows);//, "", DataViewRowState.OriginalRows);                    
                int failCounter = 0;  //assign data from old datatable to new datatable..
                int totalgracereq = 0;
                //For GraceMark
                int gracemarksval = 15;
                string StatusREnark = "PASSED & PROMOTED TO STD. 12th";

                #region Old Grace NK
                //foreach (DataRow rrfail in dvV.ToTable().Rows) //TOCheckFailCOunt NK
                //{
                //    var percentforfail = "";
                //    if (Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                //    {
                //        //Percentage of Over all Total Marks with all exam type of perticular Subject..
                //        percentforfail = Convert.ToString((Convert.ToDouble(rrfail["TotalMarksofSubject"]) / Convert.ToDouble(rrfail["TotalMaxMarks"])) * 100);
                //        // row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);
                //    }

                //    //if (Math.Round(Convert.ToDecimal(percentforfail)) < 35)
                //    if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 70 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 400)
                //    {
                //        failCounter += 1;
                //        int gracereq = 70 - (int)Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);


                //        if (gracereq > 5)
                //        {
                //            //Adding +10 FailCount to avoid adding GraceMark
                //            failCounter += 10;
                //            //StatusREnark = "PASSED & PROMOTED TO STD. 12th";
                //        }

                //        totalgracereq += gracereq;

                //    }

                //    if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 35 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 200)
                //    {
                //        failCounter += 1;
                //        int gracereq = 35 - (int)Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);
                //        if (gracereq > 5)
                //        {
                //            //Adding +10 FailCount to avoid adding GraceMark
                //            failCounter += 10;
                //            //StatusREnark = "PASSED & PROMOTED TO STD. 12th";
                //        }
                //        totalgracereq += gracereq;

                //    }

                //    //fOR EVS
                //    if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 18 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 50)
                //    {
                //        failCounter += 1;
                //        int gracereq = 18 - (int)Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);
                //        if (gracereq > 5)
                //        {
                //            //Adding +10 FailCount to avoid adding GraceMark
                //            failCounter += 10;
                //            //StatusREnark = "PASSED & PROMOTED TO STD. 12th";
                //        }
                //        totalgracereq += gracereq;

                //    }

                //}  

#endregion Old Grace

                foreach (DataRow rrfail in dvV.ToTable().Rows) //TOCheckFailCOunt NK
                {
                    var percentforfail = "";
                    if (Convert.ToString(rrfail["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(rrfail["title"]).ToUpper() != "PHYSICAL EDUCATION" )
                    {
                        //Percentage of Over all Total Marks with all exam type of perticular Subject..
                        percentforfail = Convert.ToString((Convert.ToDouble(rrfail["TotalMarksofSubject"]) / Convert.ToDouble(rrfail["TotalMaxMarks"])) * 100);
                        // row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);
                    }
                    //else if (Convert.ToString(rrfail["title"]).ToUpper() == "COMPUTER SCIENCE")
                    //{
                    //    percentforfail = Convert.ToString((Convert.ToDouble(rrfail["TotalMarksofSubject"]) / (Convert.ToDouble(rrfail["TotalMaxMarks"]) / 2)) * 100);
                    //}
                    else {
                        percentforfail = Convert.ToString((Convert.ToDouble(rrfail["TotalMarksofSubject"]) / Convert.ToDouble(rrfail["TotalMaxMarks"])) * 100);
                    }

                    //if (Math.Round(Convert.ToDecimal(percentforfail)) < 35)
                    if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 35 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 200)
                    {
                        failCounter += 1;
                        int gracereq = 35 - (int)Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero);

                        //totalgracereq += (70 - gracereq);
                        totalgracereq += gracereq;
                        if (gracereq > 10)
                        {
                            //Adding +10 FailCount to avoid adding GraceMark
                            failCounter += 10;
                            //StatusREnark = "PASSED & PROMOTED TO STD. 12th";
                        }
                    }

                    if (Math.Round(Convert.ToDecimal(percentforfail), MidpointRounding.AwayFromZero) < 70 && Convert.ToDouble(rrfail["TotalMaxMarks"]) == 200)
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


                }  //Fail Copunter Closed ON 1631

                foreach (DataRow rr in dvV.ToTable().Rows) //individual subject code details of marks in exam..
                {
                    // int failCounter = 0;  //assign data from old datatable to new datatable..
                    var PE = 0;
                    int graceMark = 0;
                    row1["Student_Code"] = rr["Student_Code"];   //0
                    row1["BatchCode"] = rr["BatchCode"];
                    row1["Batch_for"] = rr["Batch_for"];
                    row1["subjectcode"] = rr["subjectcode"];
                    row1["Name"] = rr["Name"];
                    batchid = Convert.ToString(rr["Batch_id"]);
                    division = Convert.ToString(rr["Division"]);
                    row1["FU"] = rr["FU"];
                    row1["FSMaxMarks"] = rr["FSMaxMarks"];
                    row1["SSMaxMarks"] = rr["SSMaxMarks"];
                    row1["FS"] = rr["FS"];
                    row1["SU"] = rr["SU"];
                    row1["SS"] = rr["SS"];
                    row1["PA"] = rr["PA"];
                    row1["acadmicyear"] = rr["acadmicyear"];
                    row1["title"] = rr["title"];
                    row1["GR"] = rr["grn"];
                    row1["STREAM"] = rr["STREAM"];
                    //row1["companyname"] = rr["companyname"];
                    row1["PE"] = rr["PE"];
                    row1["TotalMarksofSubject"] = rr["TotalMarksofSubject"];
                    //row1["address"] = rr["address"];
                    row1["RN"] = rr["roll_number"];
                    row1["TotalMaxMarks"] = rr["TotalMaxMarks"];
                    if (Convert.ToString(row1["STREAM"]).ToUpper() == "SCIENCE")
                    {
                        string isRule = "";
                        string Title = "";
                        string subcode = "";
                        //dtrule hamesha null aana chahiye...
                        DataTable dtrule = opration.GetTable4Command("select distinct Title,Isrule,subjectCode from dbo.tblJRcoursemaster where Isrule =1 and upper(title) not like 'PHYSICAL%' and upper(title) not like 'ENVIRONMENTAL%' and BatchCode='" + ClassID + "' and subjectCode='" + row1["subjectcode"] + "'");
                        
                        //DataTable dtrule = opration.GetTable4Command("select distinct Title,Isrule,subjectCode from dbo.tblJRcoursemaster where Isrule =1 and upper(title) not like 'PHYSICAL%' and upper(title) not like 'ENVIRONMENTAL%'   and Class_name="+ batchid +" and subjectCode='" + row1["subjectcode"] + "'");
                        //DataTable dtrule = opration.GetTable4Command("select distinct Title,Isrule,subjectCode from dbo.tblJRcoursemaster where Isrule =1 and upper(title) not like 'PHYSICAL%' and upper(title) not like 'ENVIRONMENTAL%' and Section='" + BAtchcode + "'   and subjectCode='" + row1["subjectcode"] + "'");
                        if (dtrule.Rows.Count > 0)
                        {
                            foreach (DataRow dtrule1 in dtrule.Rows)
                            {
                                isRule = Convert.ToString(dtrule1["Isrule"]);
                                if (Title == "")
                                    Title = Convert.ToString(dtrule1["Title"]);
                                else
                                    Title += "," + Convert.ToString(dtrule1["Title"]);
                                if (subcode == "")
                                    subcode = Convert.ToString(dtrule1["subjectCode"]);
                                else
                                    subcode += "," + Convert.ToString(dtrule1["subjectCode"]);
                            }

                            var marks = row1["FS"]; var outOf = 0.0; var outof1 = 0.0;
                            if (Convert.ToString(row1["FSMaxMarks"]).ToUpper() == "NA" || Convert.ToString(row1["FSMaxMarks"]).ToUpper() == "")
                            {
                                outOf = 0;
                            }
                            else
                            {
                                outOf = Math.Round(Convert.ToDouble(row1["FSMaxMarks"]));
                            }
                            if (Convert.ToString(row1["SSMaxMarks"]).ToUpper() == "NA" || Convert.ToString(row1["FSMaxMarks"]).ToUpper() == "")
                            {
                                outof1 = 0;
                            }
                            else
                            {
                                outof1 = Math.Round(Convert.ToDouble(row1["SSMaxMarks"]));
                            }
                            var gracing = Math.Round(0.25 * Convert.ToInt16(outOf));
                            var marks2 = row1["SS"];
                            var gracing1 = Math.Round(0.25 * Convert.ToInt16(outof1));
                            string[] strTitle = Title.Split(',');
                            for (int i = 0; i < strTitle.Count(); i++)
                            {
                                if (strTitle[i] == Convert.ToString(row1["title"]).ToUpper())
                                {
                                    if (Convert.ToInt16(row1["FS"].ToString() == "" ? "0" : row1["FS"]) < gracing)
                                    {
                                        failCounter = failCounter + 1;
                                        row1["Counter"] = failCounter;
                                    }
                                    else if (Convert.ToInt16(row1["SS"].ToString() == "" ? "0" : row1["SS"]) < gracing1)
                                    {
                                        failCounter = failCounter + 1;
                                        row1["Counter"] = failCounter;
                                    }

                                    if (failCounter == 1)
                                    {
                                        var percent = "";
                                        percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);
                                        row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        int a = (int)Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        //changes for gracing calculation
                                        if (a < 35)
                                        {
                                            reqMark = (35 - a);
                                            graceMark = graceMark + reqMark;
                                            if (Check <= 3)
                                            {
                                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark;
                                            }
                                            else
                                            {
                                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark;
                                            }

                                            // //Original Code below
                                            // else
                                            // {
                                            //     row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            // }
                                            row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent) + reqMark), MidpointRounding.AwayFromZero);
                                            if (graceMark > 30)
                                                failCounter = failCounter + 1;
                                            row1["Counter"] = failCounter;
                                        }
                                        //
                                    }
                                    else
                                    {
                                        var percent = "";
                                        if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                                        {
                                            percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);
                                            row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        }
                                        else if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" ))
                                        {
                                            percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / (Convert.ToDouble(rr["TotalMaxMarks"]) / 2)) * 100);
                                            row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        }
                                        else
                                        {
                                            //percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / 2));
                                            percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"])));
                                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            if (Convert.ToInt16(row1["Marks"]) < 18)
                                            {
                                                failCounter = failCounter + 1;
                                            }
                                            row1["Counter"] = failCounter;
                                        }
                                        if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) >= 35 && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                                        {
                                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            row1["Counter"] = failCounter;

                                        }
                                        // else if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) >= 25 && Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < 35 && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" || Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                                        else if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < 35 && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                                        {
                                            int a = (int)Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            reqMark = (35 - a);
                                            graceMark = graceMark + reqMark;
                                            if (Check <= 3)
                                            {
                                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark;
                                            }
                                            else
                                            {
                                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark;
                                            }

                                            row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent) + reqMark), MidpointRounding.AwayFromZero);
                                            if (graceMark > 30)
                                                failCounter = failCounter + 1;
                                            row1["Counter"] = failCounter;
                                        }
                                        // else if (((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" || Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") || Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToDouble(percent) < 25)
                                        else if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToDouble(percent) < 25)
                                        {
                                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            failCounter = failCounter + 1;
                                            row1["Counter"] = failCounter;
                                        }
                                    }
                                }
                            }
                        }
                        else//if isrule not applicable
                        {
                            #region Code NK Science

                            decimal percent = 0;
                            decimal minpercent = 0;

                            //Saddam
                            if (Convert.ToString(row1["TotalMaxMarks"]) == "200")
                            {
                                percent = Convert.ToDecimal((Convert.ToDouble(rr["TotalMarksofSubject"]) / 2));
                                minpercent = Convert.ToDecimal((Convert.ToDouble(rr["TotalMinMarks"]) / 2));

                                if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < Convert.ToDecimal(minpercent) && totalgracereq <= 15)
                                {
                                    int a = (int)Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                    int b = (int)Math.Round(Convert.ToDecimal(minpercent), MidpointRounding.AwayFromZero);
                                    reqMark = (b - a);

                                    if (failCounter < 4)
                                    {
                                        if (reqMark > 0 && reqMark <= 10 && gracemarksval > 0 && gracemarksval >= reqMark)
                                        {
                                            if (gracemarksval > 0)
                                            {
                                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark;
                                                row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent) + reqMark), MidpointRounding.AwayFromZero);
                                                gracemarksval = gracemarksval - reqMark;
                                                graceMark = graceMark + reqMark;
                                            }
                                            else
                                            {
                                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                                row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                                StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                            }
                                        }
                                        else
                                        {
                                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                            row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                            StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                        }
                                    }
                                    else
                                    {
                                        row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                        StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                    }

                                }
                                else
                                {
                                    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                    row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                    row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);

                                }

                                row1["Counter"] = failCounter;
                            }
                            //Saddam

                            else if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                            {
                                percent = Convert.ToDecimal((Convert.ToDouble(rr["TotalMarksofSubject"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);
                                minpercent = Convert.ToDecimal((Convert.ToDouble(rr["TotalMinMarks"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);
                                row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            }
                            else
                            {
                                //percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / 2));
                                percent = Convert.ToDecimal((Convert.ToDouble(rr["TotalMarksofSubject"])));
                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);

                               

                                row1["Counter"] = failCounter;
                            }


                            if (Math.Round(Convert.ToDecimal(Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero) >= Convert.ToDecimal(Convert.ToDecimal(minpercent)) && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToString(row1["TotalMaxMarks"]) != "200")
                            {
                                row1["Marks"] = Math.Round(Convert.ToDecimal(Convert.ToInt32(percent)), MidpointRounding.AwayFromZero);
                                row1["TotalMarks"] = Math.Round(Convert.ToDecimal(Convert.ToInt32(percent)), MidpointRounding.AwayFromZero);
                                row1["Counter"] = failCounter;

                            }

                            else if (Math.Round(Convert.ToDecimal(Convert.ToDouble(percent)), MidpointRounding.AwayFromZero) < Convert.ToDecimal(Convert.ToDouble(minpercent)) && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToString(row1["TotalMaxMarks"]) != "200")
                            {
                                int a = (int)Math.Round(Convert.ToDecimal(Convert.ToInt32(percent)), MidpointRounding.AwayFromZero);
                                int b = (int)Math.Round(Convert.ToDecimal(Convert.ToInt32(minpercent)), MidpointRounding.AwayFromZero);
                                reqMark = (b - a);

                                if (failCounter < 4 && totalgracereq <= 15)
                                {
                                    if (reqMark > 0 && reqMark <= 5 && gracemarksval > 0 && gracemarksval >= reqMark)
                                    {
                                        if (gracemarksval > 0)
                                        {
                                            row1["Marks"] = Math.Round(Convert.ToDecimal(Convert.ToInt32(percent)), MidpointRounding.AwayFromZero) + "+" + reqMark;
                                            row1["TotalMarks"] = Math.Round((Convert.ToDecimal(Convert.ToInt32(percent)) + reqMark), MidpointRounding.AwayFromZero);
                                            gracemarksval = gracemarksval - reqMark;
                                            graceMark = graceMark + reqMark;
                                        }
                                        else
                                        {
                                            row1["Marks"] = Math.Round(Convert.ToDecimal(Convert.ToInt32(percent)), MidpointRounding.AwayFromZero);
                                            row1["TotalMarks"] = Math.Round((Convert.ToDecimal(Convert.ToInt32(percent))), MidpointRounding.AwayFromZero);
                                            StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                        }
                                    }
                                    else
                                    {
                                        row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                        StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                    }
                                }
                                else
                                {
                                    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                    row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                    StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                }
                                row1["Counter"] = failCounter;

                            }
                            else if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToDouble(percent) < Convert.ToDouble(minpercent))
                            {
                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                //   failCounter = failCounter + 1; //CommentedNK
                                row1["Counter"] = failCounter;
                            }


                            #endregion of NK Code Science

                            
                        }
                    }//end of science
                    else
                    {
                        #region NK OldComerce
                        //var percent = "";
                        //var minpercent = "";
                        //// if subject is not ENVIRONMENTAL EDUCATION and not PHYSICAL EDUCATION then continue....
                        //if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        //{
                        //    //Percentage of Over all Total Marks with all exam type of perticular Subject..
                        //    percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);
                        //    minpercent = Convert.ToString((Convert.ToDouble(rr["TotalMinMarks"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);

                        //    row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);

                        //}
                        //else
                        //{
                        //    //percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / 2));
                        //    percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"])));
                        //    minpercent = Convert.ToString((Convert.ToDouble(rr["TotalMinMarks"])));
                        //    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["Counter"] = failCounter;
                        //}
                        //// Check for Percentage condition..
                        //if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) >= Convert.ToDecimal(minpercent) && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        //{
                        //    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["Counter"] = failCounter;

                        //}

                        ////  else if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) >= 25 && Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < 35 && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" || Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        //else if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < Convert.ToDecimal(minpercent) && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        //{
                        //    int a = (int)Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    int b = (int)Math.Round(Convert.ToDecimal(minpercent), MidpointRounding.AwayFromZero);

                        //    reqMark = (b - a);

                        //    if (failCounter < 4 && totalgracereq <= 15)
                        //    {
                        //        if (reqMark > 0 && reqMark <= 5 && gracemarksval > 0 && gracemarksval >= reqMark)
                        //        {
                        //            if (gracemarksval > 0)
                        //            {
                        //                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark; //Given Grace Marks..
                        //                row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent) + reqMark), MidpointRounding.AwayFromZero);
                        //                gracemarksval = gracemarksval - reqMark;
                        //                graceMark = graceMark + reqMark;
                        //            }
                        //            else
                        //            {
                        //                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //                row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                        //                StatusREnark = "FAILED & DETAINED IN STD. 11th";
                        //            }

                        //        }
                        //        else
                        //        {
                        //            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //            row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                        //            StatusREnark = "FAILED & DETAINED IN STD. 11th";
                        //        }
                        //    }
                        //    else
                        //    {
                        //        row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //        row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                        //        StatusREnark = "FAILED & DETAINED IN STD. 11th";
                        //    }

                        //    row1["Counter"] = failCounter;
                        //}
                        //else if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToDouble(percent) < 25)
                        //{
                        //    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                        //    // failCounter = failCounter + 1;
                        //    //  row1["Counter"] = failCounter;
                        //}

                        #endregion NK OldComerce



                        #region NK NewCommerce
                        var percent = "";
                        var minpercent = "";
                        // if subject is not ENVIRONMENTAL EDUCATION and not PHYSICAL EDUCATION then continue....
                        if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        {
                            double ww = 0,ww1=0;
                            if (Convert.ToString(rr["subjectcode"]) == "30" || Convert.ToString(rr["subjectcode"]) == "31")
                            {
                                ww = Math.Ceiling(Convert.ToDouble(rr["TotalMinMarks"]) / 2);
                                ww1 = Convert.ToDouble((Convert.ToDouble(rr["TotalMarksofSubject"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);
                                percent =Convert.ToString(ww1 / 2);
                                minpercent = Convert.ToString((ww / Convert.ToDouble(rr["TotalMaxMarks"])) * 100);

                            }
                            else
                            {

                                //Percentage of Over all Total Marks with all exam type of perticular Subject..
                                percent = Convert.ToString(Math.Ceiling((Convert.ToDouble(rr["TotalMarksofSubject"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100));
                                minpercent = Convert.ToString(Math.Floor((Convert.ToDouble(rr["TotalMinMarks"]) / Convert.ToDouble(rr["TotalMaxMarks"])) * 100));

                                row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            }

                        }
                        else
                        {
                            //percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"]) / 2));
                            percent = Convert.ToString((Convert.ToDouble(rr["TotalMarksofSubject"])));
                            minpercent = Convert.ToString((Convert.ToDouble(rr["TotalMinMarks"])));
                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["OriginalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["Counter"] = failCounter;
                        }
                        // Check for Percentage condition..
                        if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) >= Convert.ToDecimal(minpercent) && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        {
                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["Counter"] = failCounter;

                        }

                        //  else if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) >= 25 && Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < 35 && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" || Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        else if (Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) < Convert.ToDecimal(minpercent) && (Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION")
                        {
                            int a = (int)Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            int b = (int)Math.Round(Convert.ToDecimal(minpercent), MidpointRounding.AwayFromZero);

                            reqMark = (b - a);

                            if (failCounter < 4 && totalgracereq <= 15)
                            {
                                if (reqMark > 0 && reqMark <= 10 && gracemarksval > 0 && gracemarksval >= reqMark)
                                {
                                    if (gracemarksval > 0)
                                    {
                                        row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero) + "+" + reqMark; //Given Grace Marks..
                                        row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent) + reqMark), MidpointRounding.AwayFromZero);
                                        gracemarksval = gracemarksval - reqMark;
                                        graceMark = graceMark + reqMark;
                                    }
                                    else
                                    {
                                        row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                        row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                        StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                    }

                                }
                                else
                                {
                                    row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                    row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                    StatusREnark = "FAILED & DETAINED IN STD. 11th";
                                }
                            }
                            else
                            {
                                row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                                row1["TotalMarks"] = Math.Round((Convert.ToDecimal(percent)), MidpointRounding.AwayFromZero);
                                StatusREnark = "FAILED & DETAINED IN STD. 11th";
                            }

                            row1["Counter"] = failCounter;
                        }
                        else if ((Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL EDUCATION" && Convert.ToString(row1["title"]).ToUpper() != "ENVIRONMENTAL STUDIES") && Convert.ToString(row1["title"]).ToUpper() != "PHYSICAL EDUCATION" && Convert.ToDouble(percent) < Convert.ToDouble(minpercent))
                        {
                            row1["Marks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            row1["TotalMarks"] = Math.Round(Convert.ToDecimal(percent), MidpointRounding.AwayFromZero);
                            // failCounter = failCounter + 1;
                            //  row1["Counter"] = failCounter;
                        }

                        #endregion NK NewCommerce


                    }

                    dtpersub.Rows.Add(row1);
                    row1 = dtpersub.NewRow();


                }

          
                DataTable dtresult = new DataTable();
                dtresult.Columns.Add("Student_Code", typeof(string));
                dtresult.Columns.Add("BatchCode", typeof(string));
                dtresult.Columns.Add("Batch_for", typeof(string));
                dtresult.Columns.Add("Name", typeof(string));
                dtresult.Columns.Add("acadmicyear", typeof(string));
                dtresult.Columns.Add("GR", typeof(string));
                dtresult.Columns.Add("RN", typeof(string));
                dtresult.Columns.Add("Stream", typeof(string));
                dtresult.Columns.Add("PE", typeof(string));
                //dtresult.Columns.Add("address", typeof(string));
                //dtresult.Columns.Add("Companyname", typeof(string));
                dtresult.Columns.Add("Percentage", typeof(string));
                dtresult.Columns.Add("Status", typeof(string));
                //After Grace Marks
                dtresult.Columns.Add("subj1", typeof(string));
                dtresult.Columns.Add("subj2", typeof(string));
                dtresult.Columns.Add("subj3", typeof(string));
                dtresult.Columns.Add("subj4", typeof(string));
                dtresult.Columns.Add("subj5", typeof(string));
                dtresult.Columns.Add("subj6", typeof(string));
                dtresult.Columns.Add("subj7", typeof(string));
                dtresult.Columns.Add("subj8", typeof(string));
                dtresult.Columns.Add("subj9", typeof(string));
                dtresult.Columns.Add("subj10", typeof(string));
                dtresult.Columns.Add("Total", typeof(string));
                dtresult.Columns.Add("TotalMarks", typeof(string));

                //Grace Marks(34+1)
                dtresult.Columns.Add("subj11", typeof(string));
                dtresult.Columns.Add("subj12", typeof(string));
                dtresult.Columns.Add("subj13", typeof(string));
                dtresult.Columns.Add("subj14", typeof(string));
                dtresult.Columns.Add("subj15", typeof(string));
                dtresult.Columns.Add("subj16", typeof(string));
                dtresult.Columns.Add("subj17", typeof(string));
                dtresult.Columns.Add("subj18", typeof(string));
                dtresult.Columns.Add("subj19", typeof(string));
                dtresult.Columns.Add("subj20", typeof(string));
                //Original Marks
                dtresult.Columns.Add("subj21", typeof(string));
                dtresult.Columns.Add("subj22", typeof(string));
                dtresult.Columns.Add("subj23", typeof(string));
                dtresult.Columns.Add("subj24", typeof(string));
                dtresult.Columns.Add("subj25", typeof(string));
                dtresult.Columns.Add("subj26", typeof(string));
                dtresult.Columns.Add("subj27", typeof(string));
                dtresult.Columns.Add("subj28", typeof(string));
                dtresult.Columns.Add("subj29", typeof(string));
                dtresult.Columns.Add("subj30", typeof(string));
                dtresult.Columns.Add("Counter", typeof(string));

                //DIvision And Batch ID
                dtresult.Columns.Add("Division", typeof(string));
                dtresult.Columns.Add("Batch_id", typeof(string));

                //Subject Title 
                dtresult.Columns.Add("subjt1", typeof(string));
                dtresult.Columns.Add("subjt2", typeof(string));
                dtresult.Columns.Add("subjt3", typeof(string));
                dtresult.Columns.Add("subjt4", typeof(string));
                dtresult.Columns.Add("subjt5", typeof(string));
                dtresult.Columns.Add("subjt6", typeof(string));
                dtresult.Columns.Add("subjt7", typeof(string));
                dtresult.Columns.Add("subjt8", typeof(string));
                dtresult.Columns.Add("subjt9", typeof(string));
                dtresult.Columns.Add("subjt10", typeof(string));

                dtresult.Columns.Add("PhysicalEdu", typeof(string));
                dtresult.Columns.Add("Percentage_og", typeof(string));
                dtresult.Columns.Add("Total_og", typeof(string));

                DataView dvResult = dtpersub.DefaultView;
                DataTable dtResult = dvResult.ToTable(true, "Student_Code");
                DataRow drResult = dtresult.NewRow();

                //for (int i = 0; i < dtResult.Rows.Count; i++)

                int m = dtResult.Rows.Count - 1;
                for (int i = m; i < dtResult.Rows.Count; i++)
                {
                    DataRow[] rowsfiltered = dtpersub.Select("Student_Code='" + dtResult.Rows[i]["Student_Code"].ToString() + "'"); //Individual Student 8 subject all marks details in 8 row..

                    if (rowsfiltered.Count() > 0)
                    {
                        int perc = 0;
                        int perc1 = 0;
                        int grace = 0;
                        int subjectCount = 0;
                        drResult["Student_Code"] = rowsfiltered[0].ItemArray[0];
                        drResult["BatchCode"] = rowsfiltered[0].ItemArray[1];
                        drResult["Batch_for"] = rowsfiltered[0].ItemArray[2];
                        drResult["Name"] = rowsfiltered[0].ItemArray[4];
                        drResult["acadmicyear"] = rowsfiltered[0].ItemArray[12];
                        drResult["GR"] = rowsfiltered[0].ItemArray[14];
                        drResult["Stream"] = rowsfiltered[0].ItemArray[15];
                        drResult["PE"] = rowsfiltered[0].ItemArray[16];
                        drResult["Batch_id"] = batchid;
                        drResult["Division"] = division;
                        //drResult["address"] = rowsfiltered[0].ItemArray[18];
                        //drResult["companyname"] = rowsfiltered[0].ItemArray[19];
                        drResult["RN"] = rowsfiltered[0].ItemArray[18];

                        for (int j = 0; j < rowsfiltered.Count(); j++)
                        {

                            var percentforfail = "";

                            if ((Convert.ToString(rowsfiltered[j].ItemArray[13]).Length < 8 ? Convert.ToString(rowsfiltered[j].ItemArray[13]) : Convert.ToString(rowsfiltered[j].ItemArray[13]).Substring(0, 8)) != "PHYSICAL EDUCATION")
                            {
                                if (j == 0)
                                {

                                    if (Convert.ToString(dtpersub.Rows[j]["title"]) == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj1"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj11"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj21"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt1"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj1"]) * 2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj21"]);
                                    }
                                    else 
                                    {
                                        drResult["subj1"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj11"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj21"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt1"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj1"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj21"]);
                                    }

                                }
                                if (j == 1)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj2"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj12"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj22"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt2"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //  grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj2"]) * 2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj22"]);
                                    }

                                    else
                                    {
                                        drResult["subj2"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj12"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj22"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt2"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //  grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj2"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj22"]);
                                    }
                                    
                                }
                                if (j == 2)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj3"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj13"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj23"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt3"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //  grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj3"]) *2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj23"]);
                                    }

                                    else {
                                        drResult["subj3"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj13"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj23"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt3"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //  grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj3"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj23"]);
                                    }
                                    
                                }

                                if (j == 3)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj4"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj14"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj24"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt4"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[13]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[13]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[13]));
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj4"])*2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj24"]);
                                    }

                                    else {
                                        drResult["subj4"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj14"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj24"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt4"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[13]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[13]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[13]));
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj4"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj24"]);
                                    }

                                    
                                }
                                if (j == 4)
                                {
                                    if (Convert.ToString(dtpersub.Rows[j]["title"]).ToUpper() == "COMPUTER SCIENCE" && Convert.ToString(ClassID).ToUpper() == "11SECOMP" && Convert.ToString(dtpersub.Rows[j]["subjectcode"]).ToUpper() == "05")
                                    {
                                        drResult["subj5"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj15"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj25"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt5"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj5"])*2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj25"]);
                                    }

                                    else {
                                        drResult["subj5"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj15"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj25"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt5"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj5"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj25"]);
                                    }

                                }

                                if (j == 5)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj6"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj16"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj26"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt6"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj6"])*2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj26"]);
                                    }

                                    else {
                                        drResult["subj6"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj16"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj26"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt6"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj6"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj26"]);
                                    }

                                    
                                }


                                if (j == 6)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj7"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj17"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj27"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));


                                        drResult["subjt7"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //  grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj7"])*2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj27"]);
                                    }

                                    else {
                                        drResult["subj7"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj17"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj27"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));


                                        drResult["subjt7"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //  grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj7"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj27"]);
                                    }

                                    //drResult["subj7"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[17]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[17]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[17]));
                                    //drResult["subj17"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[17]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[17]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[17]));
                                    //drResult["subj27"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[17]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[17]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[17]));

                                   
                                }
                                if (j == 7)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj8"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj18"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj28"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt8"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj8"])*2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj28"]);
                                    }

                                    else {
                                        drResult["subj8"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj18"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj28"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt8"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj8"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj28"]);
                                    }

                                    
                                }
                                if (j == 8)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj9"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj19"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj29"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt8"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj9"])*2;
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj29"]);
                                    }

                                    else {
                                        drResult["subj9"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj19"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj29"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt8"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        //grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj9"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj29"]);
                                    }

                                    
                                }
                                if (j == 9)
                                {
                                    if (Convert.ToString(row1["title"]).ToUpper() == "COMPUTER SCIENCE")
                                    {
                                        drResult["subj10"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj20"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj30"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt10"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj10"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj30"]);
                                    }

                                    else {
                                        drResult["subj10"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[21]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[21]));
                                        drResult["subj20"] = Convert.ToString(Convert.ToString(rowsfiltered[j].ItemArray[20]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[20]));
                                        drResult["subj30"] = Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[23]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[23]));
                                        drResult["subjt10"] = Convert.ToString(rowsfiltered[j].ItemArray[13]);
                                        // grace = grace + Convert.ToInt32(rowsfiltered[j].ItemArray[22]);
                                        grace = grace + Convert.ToInt32(Convert.ToString(rowsfiltered[j].ItemArray[22]) == "" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]).ToLower() == "na" ? "0" : Convert.ToString(rowsfiltered[j].ItemArray[22]));
                                        subjectCount = subjectCount + 1;
                                        perc = perc + Convert.ToInt16(drResult["subj10"]);
                                        perc1 = perc1 + Convert.ToInt16(drResult["subj30"]);
                                    }
                                    
                                }
                            }
                            else
                            {
                                //physical Eductn 
                                int num1;
                                bool isNum = Int32.TryParse(Convert.ToString(rowsfiltered[j].ItemArray[23]), out num1);
                                if (isNum)
                                {
                                    decimal phyedumarks = Math.Round(Convert.ToDecimal(rowsfiltered[j].ItemArray[23]), MidpointRounding.AwayFromZero);
                                    if (phyedumarks >= 60)
                                        drResult["PhysicalEdu"] = "A";
                                    else if (phyedumarks >= 45 || phyedumarks <= 59)
                                        drResult["PhysicalEdu"] = "B";
                                    else if (phyedumarks >= 35 || phyedumarks <= 44)
                                        drResult["PhysicalEdu"] = "C";
                                }
                                else
                                    drResult["PhysicalEdu"] = Convert.ToString(rowsfiltered[j].ItemArray[23]);


                            }

                        }
                        drResult["Counter"] = grace;  //Checked weather fail in any subject or not after gracing marks procedure.. eg: if grace=1 then fail in one subject(which is not in range of giving gracing marks.. this marks is less then minimum gracing marks range)



                        //Saddam
                        if (Convert.ToString(drResult["Stream"]).Trim() == "SCIENCE")
                        {

                            int minLavel = Convert.ToInt32(dtpersub.Compute("min(TotalMaxMarks)", string.Empty));

                            if (Convert.ToString(drResult["BatchCode"]).ToUpper() == "11SBELE" || Convert.ToString(drResult["BatchCode"]).ToUpper() == "11SCCOMSCI")
                            {
                                subjectCount = (subjectCount * 100) + 100 - 50;
                            }
                            else
                            {
                                subjectCount = (subjectCount * 100) - 50;
                            }
                        }
                        else
                        {
                            subjectCount = (subjectCount * 100) ;

                        }
                        //Saddam
                        drResult["TotalMarks"] = subjectCount;
                        drResult["Total"] = perc;
                        drResult["Total_og"] = perc1;
                        //var percentage = Math.Round(((Convert.ToDecimal(perc) / Convert.ToDecimal(subjectCount)) * 100), 2, MidpointRounding.AwayFromZero);
                        var percentage = Math.Round(((Convert.ToDecimal(perc) / 650) * 100), 2, MidpointRounding.AwayFromZero);
                        drResult["Percentage"] = percentage;

                        if (failCounter == 0)
                        {
                            drResult["Status"] = "PASSED & PROMOTED TO STD. 12th";
                           // drResult["Status"] = "PASSED";
                        }
                        else if (StatusREnark == "PASSED & PROMOTED TO STD. 12th")
                        {
                            if (percentage < 35)
                            {
                                drResult["Status"] = "FAILED & DETAINED IN STD. 11th";
                            }
                            else
                            {
                               drResult["Status"] = "PASSED & PROMOTED TO STD. 12th";
                               // drResult["Status"] = " PROMOTED";
                            }
                        }
                        else
                        {
                            drResult["Status"] = "FAILED & DETAINED IN STD. 11th";
                        }


                        var percentage1 = Math.Round(((Convert.ToDecimal(perc1) / Convert.ToDecimal(subjectCount)) * 100), 2, MidpointRounding.AwayFromZero);
                        drResult["Percentage_og"] = percentage1;
                        dtresult.Rows.Add(drResult);
                        drResult = dtresult.NewRow();
                    }
                }



                dtfinal.Merge(dtresult); //for Status
                HttpContext.Current.Session["Juniour_Result_Suhas"] = dtfinal;

            } //CLosing of StudentWise 

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;


    }


    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }


    [WebMethod]
    public static string Juniour_Result(string ClassID, string Division, string studentCode, string Date)
    {
        string FileName = "JR_Result";
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
        if (ff.Exists)
            ff.Delete();
        StringBuilder sb = new StringBuilder();
           


        OperationClass op = new OperationClass();

        DataTable dtminmax = (DataTable)HttpContext.Current.Session["dtGrsheet"]; 
        DataTable dt = new DataTable();
        try
        {
            dt = (DataTable)(HttpContext.Current.Session["Juniour_Result_Suhas"]);

            string sql = string.Format("Select CompanyName,Address,acadmicyear from tblcompanymaster where companycode={0}", HttpContext.Current.Session["year"].ToString());
            DataTable acadmic_details = op.GetTable4Command(sql);

            string selectorg = string.Format("select * from tblorgmaster");
            System.Data.DataTable dtorg= op.GetTable4Command(selectorg);

            string batchid = Convert.ToString(dt.Rows[0]["Batch_for"]);

            for (int j = 0; j < dt.Rows.Count; j++)
            {


                string name = Convert.ToString(dt.Rows[j]["Stream"]).ToLower();
                string stream = name.ToUpper();
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<Html><head>");
                sb.Append("<script type='text/javascript' src='../Javascript/jquery-1.7.1.min.js'></script>");
                sb.Append("<style type=\"text/css\">");
                sb.Append(".tdleft { border: solid 1px; border-left: none;}");
                sb.Append(".tdtop { border: solid 1px; border-top: none;}");
                sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
                sb.Append(".tdall{border: solid 1px;}");
                sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div style='margin-top:5px; font-size: 15.0px; font-family:Calibri; border: 1px; border-style: solid'>");
                sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 0px; margin-right:10px;margin-left:10px;'>");
           
                
                
               // sb.Append("<div align='center' style='width:100%;'><Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");

               // sb.Append("<Tr><Td align='right' style='margin-top:0px;' rowspan='6'>");
               // sb.Append("<img style='width:85px;margin-top:0px;height:95px;' src=\"" + op.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                
               // //sb.Append("<Td align='center'><font style='color:#B40404;font-size:10.0pt; font-family:algerian;'>JOGESHWARI EDUCATION SOCIETY'S</font><br/><font style=' color:#B40404;font-size:18.0pt; font-family:Cooper Black;'>JES JUNIOR COLLEGE OF COMMERCE & SCIENCE</font></td>");
               //// sb.Append("<Td align='center'><font style='color:#B40404;font-size:10.0pt; font-family:algerian;'>" + dtorg.Rows[0]["trust"].ToString().ToUpper() + "</font><br/><font style=' color:#B40404;font-size:18.0pt; font-family:Cooper Black;'>" + dtorg.Rows[0]["Orgname"].ToString().ToUpper() + "</font></td>");

               // sb.Append("<Td align='center'><font style='color:#B40404;font-size:10.0pt; font-family:algerian;'>" + dtorg.Rows[0]["trust"].ToString().ToUpper() + "</font><br/><font style=' color:#B40404;font-size:18.0pt; font-family:Cooper Black;'>SAILEE JR. COLLEGE OF COMMERCE</font></td>");
               // sb.Append("<Td rowspan='6'>");
               // //sb.Append("<img style='width:100px;height:80px;' src=\"" +op.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/universityLogo.jpg")) + "\"/></td></tr>");
               // sb.Append("<Tr><Td align='center'><font style='font-size:12.0pt; font-weight: bold; font-family:Calibri;'>");
               //// sb.Append("Degree College : Affiliated to Mumbai University <br>");
               // sb.Append("Junior College : Affiliated to State Board of Secondary & Higher  Secondary Education Pune");
               // sb.Append("</font></td></Tr>");
               // //sb.Append("<Tr><Td align='center'>" + acadmic_details.Rows[0]["Address"] + "</Td></Tr>");
               // sb.Append("<Tr><Td align='center'>M.H.B. COLONY, GORAI ROAD, BORIVALI(W), MUMBAI-400091</Td></Tr>");

                
               // sb.Append("</font></Td></Tr></TABLE></div>");

                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                //  sb.Append("<tr>");
                //  sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
                //sb.Append("<td colspan='3' style='font-family:Times New Roman; font-size:14pt; text-align:right;color:#17365D'><b>Smt.Shymapatidevi Mishra Educational Trust's&nbsp;&nbsp;&nbsp;</b></td>");

                // sb.Append("</tr>");


                string img = string.Format(@"select  batch_code,imagepath,class_name,division,applicant_type,roll_number,gr_number , surname + ''+name + ''+father_name 'Name'
from tbladmissionfeemaster 
where acadmic_year={1} and applicant_type='{2}'", ClassID, HttpContext.Current.Session["Year"], dt.Rows[j]["Student_Code"]);
                DataTable dtimg = op.GetTable4Command(img);



           





                sb.Append("<tr>");
                sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                sb.Append("<img style='width:155px;height:93px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:right;color:#17365D'><b style='    padding-right: 18px;'></b></td>");
              //  sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");


                if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtimg.Rows[0]["imagepath"]))))
                {
                  //  sb.Append("<img style='width:155px;height:93px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;    border: solid 4px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtimg.Rows[0]["imagepath"]))) + "\"/></td>");
                }
             
                else
                {
                //  sb.Append("<img style='width:155px;height:93px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' ></td>");
                }
                
                sb.Append("</tr>");

                sb.Append("<tr><td style='    padding-left: 340px; font-family:Cooper Black; font-size:14pt; text-align:left;color:#F51820'><i>DEMO SCHOOL</i></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:13pt; text-align:left; color:#17365D;'><b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;NEAR MAHAKALI CAVES, ANDHERI (EAST), MUMBAI - 400093.</b></td></tr>");
                //sb.Append("<tr><td style='font-family:Times New Roman; font-size:11pt; text-align:left;color:#17365D'><b>Email:-irisinternationalschool2014@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.: "+ "शिउसं/माध्य-४/स्वयंअशाळा/१४-१५/८४६६-९०२९. दि.२७/०३/२०१४ " +"</b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''></td></tr>");
                //  sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");

                //sb.Append("<tr>");
                //sb.Append("<tr><td style='font-family:Lucida Fax;font-size:10pt; text-align:left;'><b>DHANIV BAUG,NALASOPARA (EAST),PALGHAR-401209.</b></td></tr>");
                //sb.Append("</tr>");



                sb.Append("</table>");

          



                //sb.Append("<div><font style='text-decoration: underline;font-size:16.0pt; font-family:Times New Roman'>STATEMENT OF AVERAGE MARKS</div>");

                sb.Append("<div><font style='text-decoration: underline;font-size:16.0pt;font-family:Times New Roman; font-weight:bold;'> MARKS STATEMENT : " + acadmic_details.Rows[0]["acadmicyear"] + "</div>");
                if (dt.Rows[j]["stream"].ToString().ToUpper() == "COMMERCE")
                {
                    sb.Append("<div style='margin-top:10px'><table style='width:100%'><tr><td  align='left' style='    width: 32%;font-size:14.0pt;font-weight: bold;text-transform:initial;' >FIRST YEAR JUNIOR COLLEGE (FYJC COMMERCE) " +
               "</td><td></td><td colspan='1' align='right' style='font-size:14.0pt;font-weight: bold;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td><td></td><td></td></tr><tr height='10'></tr>");
                }
                else{
                    sb.Append("<div style='margin-top:10px'><table style='width:100%'><tr><td  align='left' style='    width: 32%;font-size:14.0pt;font-weight: bold;text-transform:initial;' >FIRST YEAR JUNIOR COLLEGE (FYJC SCIENCE) " +
               "</td><td></td><td colspan='1' align='left' style='font-size:14.0pt;font-weight: bold;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td><td></td><td></td></tr><tr height='10'></tr>");
                }
                sb.Append("<tr style='font-size:12.0pt;font-weight: bold;'><td align='left' style='       width: 357px;'>STUDENT NAME : " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(dt.Rows[j]["Name"]).ToUpper()) + "</td><td align='left' style='width:96px;'>Div : " + Convert.ToString(dt.Rows[j]["Division"]).ToUpper() + "</td><td align='left'>Roll No : " + dt.Rows[j]["RN"] + "</td><td align='left'>GR No : " + dt.Rows[j]["GR"] + "</td><td align='left'>Student Code : " + dt.Rows[j]["Student_Code"] + "</td></tr>");
                sb.Append("</div>");

                  //UppercaseFirst(Convert.ToString(dt.Rows[j]["Stream"]).ToLower()) 
                string sql1 = string.Format(@"select distinct upper(title) as title,subjectcode as title from tblJRcoursemaster where BatchCode='{0}'  and upper(title) not like 'PHYSICAL%'
                and acadmic_year={1} order by subjectcode", ClassID, HttpContext.Current.Session["Year"]);
                //string sql1 = string.Format("select distinct upper(title) as title,subjectcode as title from tblcoursemaster where batch_id={0}  order by subjectcode", batchid);
                string sql2 = string.Format(@"select distinct upper(title) as title,subjectcode as title from tblJRcoursemaster where BatchCode='{0}'  and acadmic_year={1}
order by subjectcode", ClassID, HttpContext.Current.Session["Year"]);
                DataTable Course_Table = op.GetTable4Command(sql1);
                DataTable Course_Table2 = op.GetTable4Command(sql2);
                sb.Append("<table CELLPADDING=6 style='margin-top:20px;width:100%;border-collapse:collapse;border-bottom-color:black' border='1'>");
                
                //Code NK
                sb.Append("<td  width='5' style='font-weight: bold;' align='center' rowspan='" + Course_Table2.Rows.Count + "'><div style='-ms-transform: rotate(90deg);-webkit-transform: rotate(90deg);transform: rotate(270deg);'>HEADS OF PASSING</div></td>");

                int RowCount = Course_Table2.Rows.Count;
                int RowCount1 = Course_Table2.Rows.Count;
                //if (Course_Table2.Rows.Count % 2==0)
                //{
                //    RowCount = Course_Table2.Rows.Count ;
                //}
                //else{
                //    RowCount = Course_Table2.Rows.Count + 1;
                //}



                //for (int i = 0; i < RowCount+1; i++)
                for (int i = 0; i < RowCount ; i++)
                {
                    if (i != RowCount)
                    {
                        if (Convert.ToString(Course_Table2.Rows[i]["title"]) == "PHYSICAL EDUCATION")
                        {
                            if (dt.Rows[j]["stream"].ToString().ToUpper() == "COMMERCE")
                            {
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                            }
                            else { }
                        }
                        else if ((i + 1) % 2 == 0)
                        {
                            if (i == RowCount)
                            {
                                sb.Append("<td  align='center' ></td>");
                                sb.Append("<td></td>");
                                sb.Append("</tr>");

                            }
                            else
                            {
                                sb.Append("<td  align='center'  style='font-weight: bold;'>" + Course_Table2.Rows[i]["title1"] + "</td>");
                                sb.Append("<td style='font-weight: bold;'>" + Course_Table2.Rows[i]["title"] + "</td>");
                                sb.Append("</tr>");
                            }

                        }
                        else
                        {
                            sb.Append("<tr>");
                            sb.Append("<td  align='center'  style='font-weight: bold;'>" + Course_Table2.Rows[i]["title1"] + "</td>");
                            sb.Append("<td style='font-weight: bold;'>" + Course_Table2.Rows[i]["title"] + "</td>");
                        }
                    }
                    else 
                    {
                        
                            if (i == RowCount)
                            {
                                //sb.Append("<td  align='center' ></td>");
                                //sb.Append("<td></td>");
                                sb.Append("</tr>");

                            }
                            

                        }

                    }
                    

               

                sb.Append("</table>");

                int k = 1;
                sb.Append("<table CELLPADDING=6 style='     margin-top: 35px; width:100%;border-collapse: collapse;' border='1' margin-top:35px;><tr>");
                sb.Append("<td  align='center'  style='font-weight: bold;'>SUBJECT CODE</td>");
                for (int i = 0; i < Course_Table.Rows.Count; i++)
                {
                    if (Course_Table.Rows[i]["title1"].ToString() == "30")
                    {
                   // sb.Append("<td align='center'>" + Course_Table.Rows[i]["title1"] + "</td>");
                    }
                    else{
                        sb.Append("<td align='center' style='font-weight: bold;'>" + Course_Table.Rows[i]["title1"] + "</td>");
                    }
                }
                sb.Append("<td  align='center'  style='font-weight: bold;'>GRAND TOTAL</td>");
                sb.Append("<td  align='center'  style='font-weight: bold;'>PERCENTAGE</td>");
                sb.Append("</tr><tr>");
                sb.Append("<td  align='center' >MAXIMUM MARKS</td>");

                ////Code NK For Max MArks
                //for (int i = 0; i < Course_Table2.Rows.Count; i++)
                //{
                //    if (Convert.ToString(Course_Table2.Rows[i]["title"]) == "PHYSICAL EDUCATION")
                //    {

                //    }
                //    else
                //    {
                //        if ((Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Length < 12 ? Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]) : Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Substring(0, 12)) == "ENVIRONMENTA")
                //            sb.Append("<td  align='center' >50</td>");
                //        else
                //            sb.Append("<td  align='center' >100</td>");
                //    }
                //}


                //Code  For Max MArks
                decimal subjecttotal,totalmax=0;
                for (int i = 0; i < Course_Table2.Rows.Count; i++)  
                {
                    subjecttotal = 0;
                    if (Convert.ToString(dtminmax.Rows[i]["title"].ToString()) == "PHYSICAL EDUCATION")
                    {

                    }
                    else if (Convert.ToString(dtminmax.Rows[i]["title"]) == "ENVIRONMENTAL EDUCATION" || Convert.ToString(dtminmax.Rows[i]["title"]) == "ENVIRONMENTAL STUDIES")
                    {
                        subjecttotal = Math.Ceiling(Convert.ToDecimal(dtminmax.Rows[i]["TotalMaxMarks"]));
                        sb.Append("<td  align='center' >" + subjecttotal + "</td>");
                        totalmax += subjecttotal;
                    }
                    else 
                    {
                        //subjecttotal = Convert.ToInt32(dtminmax.Rows[i]["TotalMaxMarks"])/2;
                        subjecttotal = Math.Ceiling(Convert.ToDecimal(dtminmax.Rows[i]["TotalMaxMarks"]) / 2);
                        sb.Append("<td  align='center' >" + subjecttotal + "</td>");
                        totalmax += subjecttotal;
                    }
                      
                }

               

                //sb.Append("<td style='font-weight:bold' rowspan='2' align='center' >" + dt.Rows[j]["TotalMarks"] + "</td>");
                sb.Append("<td style='font-weight:bold' rowspan='2' align='center' >" + totalmax + "</td>");


              decimal aaa = Convert.ToDecimal((dt.Rows[j]["Total_og"]));
                 decimal bbb=0,bbb1=0;
              if (dt.Rows[j]["stream"].ToString().ToUpper() == "COMMERCE")
              {
                   bbb = Convert.ToDecimal((dt.Rows[j]["subj28"]) == DBNull.Value ? "0" : dt.Rows[j]["subj28"]);
              }
              else if (dt.Rows[j]["stream"].ToString().ToUpper() == "SCIENCE")
              {
                  bbb = Convert.ToDecimal((dt.Rows[j]["subj27"]) == DBNull.Value ? "0" : dt.Rows[j]["subj27"]);
                  if (dt.Rows[j]["Batch_for"].ToString().ToUpper() == "11SECOMP")
                  {
                      bbb1 = Convert.ToDecimal((dt.Rows[j]["subj15"]) == DBNull.Value ? "0" : dt.Rows[j]["subj15"]);
                  }
              }




                // Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);


              decimal perc = 0;
              //if (bbb == 0 || aaa == 0)
              //{
              //     perc = 0;
              //}
              //else
              //{
              if (dt.Rows[j]["Batch_for"].ToString().ToUpper() == "11SECOMP")
              {
                  perc = ((aaa - bbb + bbb1) / totalmax) * 100;
              }
              else {
                  perc = ((aaa - bbb ) / totalmax) * 100;
              }

                if (k == 1)
                {
                    //if (dt.Rows[j]["Status"] == "FAILED & DETAINED IN STD. 11th" || dt.Rows[j]["Status"] == " PROMOTED")
                    //{
                    //sb.Append("<td  align='center' > - </td>");
                    //}
                    //else{
                        sb.Append("<td  align='center' >" + Math.Round(( perc),2) + "%" + "</td>");
                 //   }
                }
                else
                    sb.Append("<td  align='center' >" + Math.Round(perc, 2) + "%" + "</td>");
                sb.Append("</tr><tr>");
                sb.Append("<td   align='center' >MINIMUM MARKS</td>");

             
                ////Code NK For Minimum Marks
                //for (int i = 0; i < Course_Table2.Rows.Count; i++)
                //{
                //    if (Convert.ToString(Course_Table2.Rows[i]["title"]) == "PHYSICAL EDUCATION")
                //    {

                //    }
                //    else
                //    {
                //        if ((Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Length < 12 ? Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]) : Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Substring(0, 12)) == "ENVIRONMENTA")
                //            //sb.Append("<td  align='center' >17</td>"); 
                //            sb.Append("<td  align='center' >18</td>");
                //        else if (((Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Length == 11 && Convert.ToString(dt.Rows[j]["Batchcode"]) == "11SBELE") ? Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Substring(0, 10) : Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""])) == "ELECTRONIC")
                //            sb.Append("<td  align='center' >70</td>");
                //        else if (((Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Length == 16 && Convert.ToString(dt.Rows[j]["Batchcode"]) == "11SCCOMSCI") ? Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""]).Substring(0, 16) : Convert.ToString(dt.Rows[j]["subjt" + (i + 1) + ""])) == "COMPUTER SCIENCE")
                //            sb.Append("<td  align='center' >70</td>");
                //        else
                //            sb.Append("<td  align='center' >35</td>");
                //    }
                //}


                //Code  For min MArks
                decimal subjecttotalMIN = 0;
                string minsubject="";
                for (int i = 0; i < Course_Table2.Rows.Count; i++)
                {
                    subjecttotal = 0;
                    if (Convert.ToString(dtminmax.Rows[i]["title"]) == "PHYSICAL EDUCATION")
                    {
                        subjecttotalMIN = Math.Ceiling(Convert.ToDecimal(dtminmax.Rows[i]["TotalMinMarks"]) );
                        
                     //   sb.Append("<td  align='center' >" + subjecttotalMIN + "</td>");
                    }
                    else if (Convert.ToString(dtminmax.Rows[i]["title"]) == "ENVIRONMENTAL EDUCATION" || Convert.ToString(dtminmax.Rows[i]["title"]) == "ENVIRONMENTAL STUDIES")
                    {
                        subjecttotalMIN = Math.Ceiling(Convert.ToDecimal(dtminmax.Rows[i]["TotalMinMarks"]) );
                        sb.Append("<td  align='center' >" + subjecttotalMIN + "</td>");
                    }
                    else
                    {
                        //subjecttotalMIN = Convert.ToInt32(dtminmax.Rows[i]["TotalMinMarks"]) / 2;
                        //subjecttotalMIN = Math.Ceiling(Convert.ToDecimal(dtminmax.Rows[i]["TotalMinMarks"])/2);
                           subjecttotalMIN = Math.Floor(Convert.ToDecimal(dtminmax.Rows[i]["TotalMinMarks"])/2);
                       
                        sb.Append("<td  align='center' >" + subjecttotalMIN + "</td>");
                    }
                }


                sb.Append("<td align='center' style='font-weight:bold;' rowspan='2'>" + "RESULT <BR/>" + dt.Rows[j]["Status"] + "</td>");
                sb.Append("</tr><tr>");
                sb.Append("<td  align='center' >MARKS OBTAINED</td>");
                
                int femarks = 0;
                //Code  For Marks Obtained
                int xxxz = 0;
                for (int i = 0; i < Course_Table2.Rows.Count; i++)
                {
                    if ((Course_Table2.Rows[i]["title"].ToString()) == "PHYSICAL EDUCATION")
                    {
                      
                       // decimal percentage = (femarks/50)*100;


                        if (Convert.ToInt32(dt.Rows[j]["subj" + k + "" + (i + 1) + ""].ToString().Length) <= 3)
                        {



                            femarks = Convert.ToInt32(dt.Rows[j]["subj" + k + "" + (i + 1) + ""] == DBNull.Value ? "0" : dt.Rows[j]["subj" + k + "" + (i + 1) + ""]);


                            //if (femarks >= 30)
                            //{
                            //    sb.Append("<td class='signborder' align='center'>A</td>");
                            //}
                            //if (femarks < 30 && femarks >= 23)
                            //{
                            //    sb.Append("<td class='signborder' align='center'>B</td>");
                            //}
                            //if (femarks < 23 && femarks >= 19)
                            //{
                            //    sb.Append("<td class='signborder' align='center'>C</td>");
                            //}
                            //if (femarks < 18)
                            //{
                            //    sb.Append("<td class='signborder' align='center'>D</td>");
                            //}

                        }
                        else
                        {
                            string a = dt.Rows[j]["subj" + k + "" + (i + 1) + ""].ToString();

                            string[] d = a.Split('+');

                             femarks = Convert.ToInt32(d[0]) + Convert.ToInt32(d[1]);
                            
                        }

                        

                        //sb.Append("<td  align='center' > A </td>");


                    }
                    else
                    {
                        if (dt.Rows[j]["Batch_for"].ToString().ToUpper() == "11SECOMP" && i== 4)
                        {
                        //sb.Append("<td  align='center' >" +( Convert.ToDecimal(dt.Rows[j]["subj" + k + "" + (i + 1) + ""])*2) + "</td>");
                            sb.Append("<td  align='center' >" + (Convert.ToDecimal(dt.Rows[j]["subj" + k + "" + (i + 1) + ""])*2 ) + "</td>");
                          xxxz= Convert.ToInt32 (dt.Rows[j]["subj" + k + "" + (4 + 1) + ""]);
                         }
                        else{ sb.Append("<td  align='center' >" + dt.Rows[j]["subj" + k + "" + (i + 1) + ""] + "</td>");}
                    }
                }

                if (k == 1)
                        {
                            if (dt.Rows[j]["stream"].ToString().ToUpper() == "COMMERCE")
                            {
                                sb.Append("<td style='font-weight:bold;' align='center'>" + (Convert.ToDecimal(dt.Rows[j]["Total_og"]) - Convert.ToDecimal((dt.Rows[j]["subj18"]) == DBNull.Value ? "0" : dt.Rows[j]["subj18"])) + "</td>");
                              //  sb.Append("<td style='font-weight:bold;' align='center'>" + dt.Rows[j]["Total"] + "</td>");
                            }
                            else if (dt.Rows[j]["stream"].ToString().ToUpper() == "SCIENCE")
                            {
                                sb.Append("<td style='font-weight:bold;' align='center'>" + (Convert.ToDecimal(dt.Rows[j]["Total_og"]) - Convert.ToDecimal((dt.Rows[j]["subj17"]) == DBNull.Value ? "0" : dt.Rows[j]["subj17"]) + +xxxz) + "</td>");
                            }
                }
                else
                    sb.Append("<td style='font-weight:bold;' align='center'>" + dt.Rows[j]["Total_og"] + "</td>");

                sb.Append("</tr></table>");
                sb.Append("<table  width='100%'><tr>");


                string gra = "";


             



                if (femarks >= 30)
                {
                    gra = "A";
                //    sb.Append("<td class='signborder' align='center'>A</td>");
                }
                if (femarks < 30 && femarks >= 23)
                {
                     gra = "B";
                    //sb.Append("<td class='signborder' align='center'>B</td>");
                }
                if (femarks < 23 && femarks >= 19)
                {
                     gra = "C";
                    //sb.Append("<td class='signborder' align='center'>C</td>");
                }
                if (femarks <= 18)
                {
                     gra = "D";
                    //sb.Append("<td class='signborder' align='center'>D</td>");
                }




                



                sb.Append("<td>Physical Education : "+gra+" </td>");
               // sb.Append("<td>Physical Education : " + dt.Rows[j]["physicaledu"] + " </td>");
                sb.Append("<td colspan='5'></td>");

                //sb.Append("</tr><tr height='30px'><td style='font-weight:bold'>Date : " + Date + "</td></tr><tr>");
                sb.Append("</tr><tr height='30px'><td style='font-weight:bold'>Date : 25/04/2019</td></tr><tr>");
               // sb.Append("<td style='font-weight:bold'>Date : " + System.DateTime.Today.ToString("dd/MM/yyyy") + "</td>");
              
                
                sb.Append("<td rowspan='3' >");
                sb.Append("<table  style='width:100%;border-collapse: collapse;    font-size: 12px;' border='1' >");

                sb.Append("<tr><td>F</td><td>HEAD OF FAILURE</td></tr>");
                sb.Append("<tr><td>+</td><td>MARKS CARRIED</td></tr>");
                sb.Append("<tr><td>E</td><td>EXEMPTION IN THE HEAD</td></tr>");
                sb.Append("<tr><td>- -</td><td>NOT APPLICABLE</td></tr>");
                sb.Append("<tr><td>AB</td><td>ABSENT</td></tr>");

                sb.Append("</table>");
                sb.Append(" </td>");

              //  <tr><td colspan='6' align='center'>" + resultStr + "</td></tr>"
                sb.Append("<td rowspan='2' style=' width: 207px;font-weight:bold'>Place : Nalasopara-East</td>");
                sb.Append("<td rowspan='2' style='font-weight:bold'>Checked By</td>");
                sb.Append("<td  rowspan='2'style='font-weight:bold'>Class Teacher</td>");
                //sb.Append("<td style='font-weight:bold'>Authorized Signatory</td>");
                sb.Append("<td rowspan='2' style='font-weight:bold'>Co-ordinator</td>");
                sb.Append("<td rowspan='2' style='font-weight:bold'>Principal</td>");
               
                string myString = "(F-HEAD OF FAILURE   + MARKS CARRIED     E-EXEMPTION IN THE HEAD    -- NOT APPLICABLE     AB-ABSENT)";
                string resultStr = myString.Replace(" ", "&nbsp;");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("</tr>");
                myString = "No change in this statement of marks shall be made except by authority issuing it. Any Infrigement of this requirement will result in<br/> cancellation of the statement in question and may also involve imposition of the appropriate penalty as may be declared by the college";
                resultStr = myString.Replace(" ", "&nbsp;");
              
                //sb.Append("<tr><td align='center' style='font-size:10px; font-weight:bold'  colspan='5'>" + resultStr + "</td><td>&nbsp;</td></tr>");
                sb.Append("<tr><td align='center' style='font-size:10px; font-weight:bold'  colspan='5'>No change in this statement of marks shall be made except by authority issuing it. Any Infrigement of this requirement will result in<br/> cancellation of the statement in question and may also involve imposition of the appropriate penalty as may be declared by the college</td></tr>");

                sb.Append("</table>");
                sb.Append("</div></div></div>");

                if (dt.Rows.Count - 1 > j)
                    sb.Append("<p style='page-break-after:always'>  </p>");


            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {

        }
        return FileName + ".html";

    }


    public static string UppercaseFirst(string s)
    {
        // Check for empty string.
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }
        // Return char and concat substring.
        return char.ToUpper(s[0]) + s.Substring(1);
    }


}