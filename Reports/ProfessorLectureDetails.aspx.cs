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
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_ProfessorLectureDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    // [WebMethod]
    // public static List<string> GetExistingProfessorDetails(string Professor_Name)
    //{
    //     List<string> ilist = new List<string>();
    //     OperationClass opration = new OperationClass();
    //     try
    //     {
    //         string sql = string.Format(@"select * from tbl_HRStaffnew  where department='Teacher' and lower(ltrim(rtrim(Name))) like '%{0}%' and acadmic_year={1}", Professor_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //         DataTable dt = opration.GetTable4Command(sql);
    //         if (dt.Rows.Count > 0)
    //         {
    //             foreach (DataRow row in dt.Rows)
    //             {
    //                 ilist.Add(Convert.ToInt32(row["staff_id"]) + "|" + (Convert.ToString(row["Name"])).ToUpper() + "|" + Convert.ToString(row["contactNo"]) + "|" + Convert.ToString(row["Email"]) + "|" + (Convert.ToString(row["Address"])).ToUpper());
    //             }
    //         }
    //     }
    //     catch (Exception ex)
    //     {
    //     }
    //     return ilist;
    // }

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT Staff_ID,Name FROM tbl_HRStaffnew where department='teacher' ORDER BY name;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingTimeTableDetails(string professorname, string startd, string endd, string tus, string wed, string thr, string fry)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql1 = string.Format(@"select distinct  Convert(varchar,StartTime,108) as StartTime,Convert(varchar,EndTime,108) as EndTime from tbltimetabledetails a 
where a.professor_id={0} or a.id in (select distinct entryid from tbltimetable_Replacement b
where Acadmic_Year={1} and b.Professor_Id={0})  ", professorname, Convert.ToInt32(HttpContext.Current.Session["year"]));
            DataTable dt1 = opration.GetTable4Command(sql1);

            //  var vik = Response.Write(Now.ToString("MMMM dd. yyyy h:mm tt"));

            // DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");

            string sql2 = string.Format(@"
select * from tbltimetable_Replacement 
where  Professor_Id={0} and  
(Convert(varchar,Lec_Date,103) between '{1}' and '{2}')", professorname, startd, endd);
            DataTable dt2 = opration.GetTable4Command(sql2);

            string sql5 = string.Format(@"
select entryid,Convert(varchar,Lec_Date,103) Lec_Date from tbltimetable_Replacement 
where  
(Convert(varchar,Lec_Date,103) between '{1}' and '{2}')", professorname, startd, endd);
            DataTable dt5 = opration.GetTable4Command(sql5);

            DataView view = new DataView();
            DataTable table2 = new DataTable();
            table2.Columns.Add("StartTime", typeof(string));
            table2.Columns.Add("EndTime", typeof(string));
            table2.Columns.Add("Monday", typeof(string));
            table2.Columns.Add("Tuesday", typeof(string));
            table2.Columns.Add("Wednesday", typeof(string));
            table2.Columns.Add("Thursday", typeof(string));
            table2.Columns.Add("Friday", typeof(string));
            table2.Columns.Add("Saturday", typeof(string));
            DataRow row1 = table2.NewRow();

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                string sql = string.Format(@"select distinct ID,Subject_Title,Professor_Id,classname,a.division,isnull(Professor_Name,' ')as Professor_Name,roman_keyword+'/'+a.division 'STD',
StartTime,EndTime,Day from tbltimetabledetails a,tblclassmaster b  where a.acadmic_year=b.acadmic_year and classname=class_name and
a.division=b.division and (Convert(varchar,StartTime,103)='{0}') and (Convert(varchar,EndTime,103)='{1}') and professor_id={2} 
order by StartTime,Day", startd, endd, professorname);


                DataTable dt = opration.GetTable4Command(sql);
                if (dt.Rows.Count == 0)
                {
                    string sql4 = string.Format(@"select distinct ID,Subject_Title,Professor_Id,classname,division,Professor_Name,StartTime,EndTime,classname +'/'+division as Class, day from tbltimetabledetails
where professor_id={0} and StartTime='{1}' and EndTime='{2}'", professorname,
                                      dt1.Rows[i]["StartTime"], dt1.Rows[i]["EndTime"]);
                    dt = opration.GetTable4Command(sql4);
                }

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    string classname = Convert.ToString(dt.Rows[0]["Class"]);

                    if (k == 0)
                    {
                        DateTime time = DateTime.Parse(Convert.ToString(dt.Rows[k]["StartTime"]));
                        DateTime time1 = DateTime.Parse(Convert.ToString(dt.Rows[k]["EndTime"]));
                        row1["StartTime"] = Convert.ToString(time.ToString("H:mm:ss"));
                        row1["EndTime"] = Convert.ToString(time1.ToString("H:mm:ss"));
                    }
                    if (Convert.ToString(dt.Rows[k]["Day"]) == "1")
                    {
                        DataRow[] filteredRow = dt5.Select("Entryid=" + Convert.ToInt32(dt.Rows[k]["ID"]) + "and Lec_date='" + startd + "'");
                        if (filteredRow.Count() == 0)
                            row1["Monday"] = Convert.ToString(dt.Rows[k]["Subject_Title"]) + "|" + Convert.ToInt32(dt.Rows[k]["ID"]) + "|" + classname;
                    }
                    if (Convert.ToString(dt.Rows[k]["Day"]) == "2")
                    {
                        DataRow[] filteredRow = dt5.Select("Entryid=" + Convert.ToInt32(dt.Rows[k]["ID"]) + "and Lec_Date='" + tus + "'");
                        if (filteredRow.Count() == 0)
                            row1["Tuesday"] = Convert.ToString(dt.Rows[k]["Subject_Title"]) + "|" + Convert.ToInt32(dt.Rows[k]["ID"]) + "|" + classname;
                    }
                    if (Convert.ToString(dt.Rows[k]["Day"]) == "3")
                    {
                        DataRow[] filteredRow = dt5.Select("Entryid=" + Convert.ToInt32(dt.Rows[k]["ID"]) + "and Lec_Date='" + wed + "'");
                        if (filteredRow.Count() == 0)
                            row1["Wednesday"] = Convert.ToString(dt.Rows[k]["Subject_Title"]) + "|" + Convert.ToInt32(dt.Rows[k]["ID"]) + "|" + classname;
                    }
                    if (Convert.ToString(dt.Rows[k]["Day"]) == "4")
                    {
                        DataRow[] filteredRow = dt5.Select("Entryid=" + Convert.ToInt32(dt.Rows[k]["ID"]) + "and Lec_Date='" + thr + "'");
                        if (filteredRow.Count() == 0)
                            row1["Thursday"] = Convert.ToString(dt.Rows[k]["Subject_Title"]) + "|" + Convert.ToInt32(dt.Rows[k]["ID"]) + "|" + classname;
                    }
                    if (Convert.ToString(dt.Rows[k]["Day"]) == "5")
                    {
                        DataRow[] filteredRow = dt5.Select("Entryid=" + Convert.ToInt32(dt.Rows[k]["ID"]) + "and Lec_Date='" + fry + "'");
                        if (filteredRow.Count() == 0)
                            row1["Friday"] = Convert.ToString(dt.Rows[k]["Subject_Title"]) + "|" + Convert.ToInt32(dt.Rows[k]["ID"]) + "|" + classname;
                    }
                    if (Convert.ToString(dt.Rows[k]["Day"]) == "6")
                    {
                        DataRow[] filteredRow = dt5.Select("Entryid=" + Convert.ToInt32(dt.Rows[k]["ID"]) + "and Lec_Date='" + endd + "'");
                        if (filteredRow.Count() == 0)
                            row1["Saturday"] = Convert.ToString(dt.Rows[k]["Subject_Title"]) + "|" + Convert.ToInt32(dt.Rows[k]["ID"]) + "|" + classname;
                    }
                    #region old


                    //                    string sql3 = string.Format(@"select distinct a.Subject_Title,a.Professor_Id,a.entryid,b.day,Convert(varchar,Lec_Date,103) as Lec_Date
                    //from tbltimetable_Replacement a, tbltimetabledetails b where a.entryid=b.ID and a.Professor_Id={0} and a.classname=b.classname 
                    //and (Convert(varchar,Lec_Date,103) between '{1}' and '{2}') and  b.StartTime='{3}' and b.EndTime='{4}'", professorname, startd, endd, dt1.Rows[k]["StartTime"], dt1.Rows[k]["EndTime"]);
                    //                    DataTable dt4 = opration.GetTable4Command(sql3);
                    //                    for (int j = 0;  j < dt4.Rows.Count; j++)
                    //                    {
                    //                        if (Convert.ToString(dt4.Rows[j]["Day"]) == "1" && Convert.ToString(dt4.Rows[j]["Lec_Date"]) == startd)
                    //                        {
                    //                            row1["Monday"] = Convert.ToString(dt4.Rows[j]["Subject_Title"]) + "|" + Convert.ToInt32(dt4.Rows[j]["entryid"]) + "|" + classname;
                    //                        }
                    //                        if (Convert.ToString(dt4.Rows[j]["Day"]) == "2" && Convert.ToString(dt4.Rows[j]["Lec_Date"]) == tus)
                    //                        {
                    //                            row1["Tuesday"] = Convert.ToString(dt4.Rows[j]["Subject_Title"]) + "|" + Convert.ToInt32(dt4.Rows[j]["entryid"]) + "|" + classname;
                    //                        }
                    //                        if (Convert.ToString(dt4.Rows[j]["Day"]) == "3" && Convert.ToString(dt4.Rows[j]["Lec_Date"]) == wed)
                    //                        {
                    //                            row1["Wednesday"] = Convert.ToString(dt4.Rows[j]["Subject_Title"]) + "|" + Convert.ToInt32(dt4.Rows[j]["entryid"]) + "|" + classname;
                    //                        }
                    //                        if (Convert.ToString(dt4.Rows[j]["Day"]) == "4" && Convert.ToString(dt4.Rows[j]["Lec_Date"]) == thr)
                    //                        {
                    //                            row1["Thursday"] = Convert.ToString(dt4.Rows[j]["Subject_Title"]) + "|" + Convert.ToInt32(dt4.Rows[j]["entryid"]) + "|" + classname;
                    //                        }
                    //                        if (Convert.ToString(dt4.Rows[j]["Day"]) == "5" && Convert.ToString(dt4.Rows[j]["Lec_Date"]) == fry)
                    //                        {
                    //                            row1["Friday"] = Convert.ToString(dt4.Rows[j]["Subject_Title"]) + "|" + Convert.ToInt32(dt4.Rows[j]["entryid"]) + "|" + classname;
                    //                        }
                    //                        if (Convert.ToString(dt4.Rows[j]["Day"]) == "6" && Convert.ToString(dt4.Rows[j]["Lec_Date"]) == endd)
                    //                        {
                    //                            row1["Saturday"] = Convert.ToString(dt4.Rows[j]["Subject_Title"]) + "|" + Convert.ToInt32(dt4.Rows[j]["entryid"]) + "|" + classname;
                    //                        }
                    //                    }
                    #endregion
                }
                table2.Rows.Add(row1);
                row1 = table2.NewRow();
            }
            DataSet ds = new DataSet();
            ds = new TimeTableDataSet();
            int cunt = 0;
            DataRow dr1 = ds.Tables["Details"].NewRow();
            dr1["professor_name"] = Convert.ToString(professorname);
            ds.Tables["Details"].Rows.Add(dr1);

            if (table2.Rows.Count > 0)
            {
                foreach (DataRow row in table2.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StartTime = Convert.ToString(row["StartTime"]);
                    bussiness.EndTime = Convert.ToString(row["EndTime"]);
                    bussiness.Monday = Convert.ToString(row["Monday"]);
                    bussiness.Tuesday = Convert.ToString(row["Tuesday"]);
                    bussiness.Wednesday = Convert.ToString(row["Wednesday"]);
                    bussiness.Thursday = Convert.ToString(row["Thursday"]);
                    bussiness.Friday = Convert.ToString(row["Friday"]);
                    bussiness.Saturday = Convert.ToString(row["Saturday"]);
                    try
                    {
                        DataRow dr = ds.Tables["ProfessorLecDetails"].NewRow();
                        dr["Sr.No"] = cunt + 1;

                        dr["StartTime"] = Convert.ToString(row["StartTime"]);
                        dr["EndTime"] = Convert.ToString(row["EndTime"]);
                        dr["MondayDate"] = startd;
                        dr["TuesdayDate"] = tus;
                        dr["WednesdayDate"] = wed;
                        dr["ThursdayDate"] = thr;
                        dr["FridayDate"] = fry;
                        dr["SaturdayDate"] = endd;
                        string[] monday = Convert.ToString(row["Monday"]).Split('|');
                        if (monday[0] != "")
                        {
                            dr["Monday"] = monday[0];
                            dr["MondayBatch"] = "( " + monday[2] + " )";
                        }
                        string[] tuesday = Convert.ToString(row["Tuesday"]).Split('|');
                        if (tuesday[0] != "")
                        {
                            dr["Tuesday"] = tuesday[0];
                            dr["TuesdayBatch"] = "( " + tuesday[2] + " )";
                        }
                        string[] wednesday = Convert.ToString(row["Wednesday"]).Split('|');
                        if (wednesday[0] != "")
                        {
                            dr["Wednesday"] = wednesday[0];
                            dr["WednesdayBatch"] = "( " + wednesday[2] + " )";
                        }
                        string[] thursday = Convert.ToString(row["Thursday"]).Split('|');
                        if (thursday[0] != "")
                        {
                            dr["Thursday"] = thursday[0];
                            dr["ThursdayBatch"] = "( " + thursday[2] + " )";
                        }
                        string[] friday = Convert.ToString(row["Friday"]).Split('|');
                        if (friday[0] != "")
                        {
                            dr["Friday"] = friday[0];
                            dr["FridayBatch"] = "( " + friday[2] + " )";
                        }

                        string[] saturday = Convert.ToString(row["Saturday"]).Split('|');
                        if (saturday[0] != "")
                        {
                            dr["Saturday"] = saturday[0];
                            dr["SaturdayBatch"] = "( " + saturday[2] + " )";
                        }
                        ds.Tables["ProfessorLecDetails"].Rows.Add(dr);
                        cunt++;
                    }
                    catch (Exception ex)
                    { }

                    ilist.Add(bussiness);
                }
            }
            HttpContext.Current.Session["ProfessorLecDetails"] = ds;

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string GetPrintData(string professorname, string startd, string endd, string tus, string wed, string thr, string fry)
    {
        OperationClass operation = new OperationClass();
        string strREsult = "";
        string semester = "";


        string BatchFor = operation.ExecuteScalar4Command(string.Format(@"Select distinct batchcode from tblbatchmaster where batch_for='{0}'", professorname));

        //        string sql = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,Upper(DateNAme(dw,(Day-1)))DayName,
        //CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day,isnull(Upper(RoomNO),'-  -')RoomNO 
        //from tbltimetabledetails  where Batch_ID='{0}' and semister='{1}' order by ID,StartTime,Day", batchcode, semester);


        string sql = string.Format(@"select distinct ID,Subject_Title,Professor_Id,classname,division,Professor_Name,StartTime,EndTime,classname +'/'+division as Class, day from tbltimetabledetails
where professor_id={0} order by ID,StartTime,Day", professorname);




        DataTable dt = operation.GetTable4Command(sql);

        createHTMl(dt, professorname, startd, endd, "ProfessorLectureTimeTable");


        return strREsult;
    }

    public static void createHTMl(DataTable dt, string professorname, string startd, string endd, string FileName)
    {
        OperationClass operation = new OperationClass();
        StringBuilder sb = new StringBuilder();
        try
        {
            string SemName = "";//GetSemName(Semester);
            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster"));
            string sql1 = string.Format(@"select distinct  Convert(varchar,StartTime,108) as StartTime,Convert(varchar,EndTime,108) as EndTime from tbltimetabledetails a 
where a.professor_id={0} or a.id in (select distinct entryid from tbltimetable_Replacement b
where Acadmic_Year={1} and b.Professor_Id={0})  ", professorname, Convert.ToInt32(HttpContext.Current.Session["year"]));
            DataTable dt1 = operation.GetTable4Command(sql1);

            //            string timeqry = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime 'InTime',EndTime 'OutTime',
            //CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day,isnull(Upper(RoomNO),'-  -')RoomNO 
            //from tbltimetabledetails  where Batch_ID='{0}' and semister='{1}' and Day=1 order by ID,Day,StartTime", batchid, Semester);


            string timeqry = string.Format(@"select distinct ID,Subject_Title,Professor_Id,classname,division,Professor_Name, Convert(varchar,StartTime,108) as StartTime,Convert(varchar,EndTime,108) as EndTime,classname +'/'+division as Class, day from tbltimetabledetails
                              where  subject_title  is not null and day=1 order by ID,Day,StartTime");

            DataTable timedt = operation.GetTable4Command(timeqry);

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 15.0px; font-family:Book Antiqua; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<div align='center' style='width:100%;'>");

            //sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Calibri;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OEC COLLEGE LOGO.jpg")) + ")'>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt; font-family:Book Antiqua; width:100%; background:white;'>");
            sb.Append("<tr>");
            sb.Append("<td colspan='4' style='align:center;text-align:center;'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            // sb.Append("<td colspan='4' style='align:center;text-align:center;'>" + BatchFor + " - " + batchid + " - " + division + "</td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            sb.Append("<br/>");

            sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt; font-family:Book Antiqua; width:100%; background:white;'>");

            //sb.Append("<tr>");  
            //  sb.Append("<td>Sr.No.</td>"); 
            //    sb.Append("<td>1</td>");
            //    sb.Append("<td>2</td>");
            //    sb.Append("<td>3</td>");
            //    sb.Append("<td>4</td>");
            //    sb.Append("<td>5</td>");
            //    sb.Append("<td>6</td>"); 
            // sb.Append("</TR>");
            sb.Append("<tr>");
            // sb.Append("<td>Sr.No.</td>");
            sb.Append("<td style='font-weight:bold;'>TIME</td>");

            for (int i = 0; i < timedt.Rows.Count; i++)
            {
                sb.Append("<td style='font-weight:bold;text-align:center;'>" + timedt.Rows[i]["StartTime"] + "-" + timedt.Rows[i]["EndTime"] + "</td>");
            }
            sb.Append("</tr>");

            // Int32 count = 1;
            string DayName = "", statement = "";
            DataTable boxdt = new DataTable();
            for (int i = 0; i < 6; i++)
            {
                statement = "";
                DayName = operation.ExecuteScalar4Command(string.Format(@"SELECT Upper(DATENAME(DW,CAST(" + i + " AS INT))) "));
                sb.Append("<tr>");
                //sb.Append("<td style='font-weight:bold; padding-left:20px'>" + count++ + "</td>");
                sb.Append("<td style='font-weight:bold;'>" + DayName + "</td>");
                for (int z = 0; z < timedt.Rows.Count; z++)
                {

                    string startdate = Convert.ToString(timedt.Rows[z]["StartTime"]);

                    startdate = startdate.Replace("a.m.", "");

                    string enddate = Convert.ToString(timedt.Rows[z]["EndTime"]);

                    enddate = enddate.Replace("a.m.", "");



                    //                    statement = string.Format(@"Select Subject_Title,isnull(Professor_Name,' ')as Professor_Name
                    //from tbltimetabledetails  
                    //where StartTime='{0}' and EndTime='{1}' and Batch_ID='{2}'  and Day='{4}' ",
                    //timedt.Rows[z]["InTime"], timedt.Rows[z]["OutTime"], batchid, Semester, (i + 1)
                    //);


                    statement = string.Format(@"Select distinct Subject_Title,isnull(Professor_Name,' ')as Professor_Name,classname +'/'+division as Class
from tbltimetabledetails  
where Professor_Id={0} and StartTime='{1}' and EndTime='{2}' and day={3} ", professorname,
startdate, enddate, (i + 1)
);

                    boxdt = operation.GetTable4Command(statement);

                    if (boxdt.Rows.Count == 0)
                    {
                        sb.Append("<td style='font-weight:bold; padding-left:30px; font-size:24px '>━</td>");
                    }
                    else
                    {
                        //sb.Append("<td>" + boxdt.Rows[0]["Subject_Title"] + "<br/> (" + boxdt.Rows[0]["Professor_Name"] + ") <br/> " + boxdt.Rows[0]["RoomNO"] + " </td>");
                        sb.Append("<td ><span style='font-weight:bold;'>" + boxdt.Rows[0]["Subject_Title"] + "</span><br/><span style='font-size:13px;'> (" + boxdt.Rows[0]["Professor_Name"] + ")</span></td>");
                    }
                }
            }
            sb.Append("</tr>");
            sb.Append("</table>");


            //FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/TimeTable1.html"));
            //if (ff1.Exists)
            //    ff1.Delete();


            //using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/TimeTable1.html"), false))
            //{
            //    sw.Write(sb);
            //    sw.Close();
            //}

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }

        catch (Exception acc)
        {
        }
    }




}
