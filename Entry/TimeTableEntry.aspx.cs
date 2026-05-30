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

public partial class Entry_TimeTableEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}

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


        if (Session["Reload"] == "" || Session["Reload"] == null)
        {

        }
        else
        {
            try
            {
                if (Session["Reload"] != "NOReload")
                {
                    string data = Convert.ToString(Session["Reload"]);
                    Session["Reload"] = "NOReload";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "AnotherFunction('" + data + "');", true);
                }
            }
            catch (Exception ex)
            { }
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingTimeTableDetails(List<string> ilist1)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string strt1, end1;

            if (ilist1[1] != "null" && ilist1[1] != "" && ilist1[1] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist1[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                strt1 = date.ToString("MM/dd/yyyy");
            }
            else
                strt1 = null;


            if (ilist1[6] != "null" && ilist1[6] != "" && ilist1[6] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist1[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                end1 = date.ToString("MM/dd/yyyy");
            }
            else
                end1 = null;

            string sql;
            string sql2;
            if (ilist1[7].Trim() == "" || ilist1[7].Trim() == null || ilist1[7].Trim() == "null")
                sql = string.Format(@"select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime,EndTime,Day from tbltimetabledetails  
where classname='{0}' and division='{1}' and acadmic_year={2} order by StartTime,Day", Convert.ToString(ilist1[8]), ilist1[9], Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                sql = string.Format(@"select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime,EndTime,Day from tbltimetabledetails  where Batch_ID={0} and semister={1} order by StartTime,Day", Convert.ToInt32(ilist1[0]), ilist1[7]);

            DataTable dt = opration.GetTable4Command(sql);

            if (ilist1[7].Trim() == "")
                sql2 = string.Format(@"select EntryId,Convert(varchar,Lec_Date,103) as Lec_Date,Subject_Title,upper(rtrim(Ltrim(isnull(Surname,'')+' '+isnull(Teacher_Name,'')))) as Professor_Name 
from tbltimetable_Replacement a,dbo.tblTeacherMaster b 
where classname='{0}' and division='{3}' and acadmic_year={4} and a.Professor_Id=b.teacher_code and 
(Lec_Date between '{1}' and '{2}')", Convert.ToString(ilist1[8]), strt1, end1, ilist1[9], Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                sql2 = string.Format(@"select EntryId,Convert(varchar,Lec_Date,103) as Lec_Date,Subject_Title,upper(rtrim(Ltrim(isnull(Surname,'')+' '+isnull(Teacher_Name,'')))) as Professor_Name 
from tbltimetable_Replacement a,dbo.tblProfessordetails b 
where classname='{0}' and division='{4}' and semester={3} and a.Professor_Id=b.Professor_Id and 
(Lec_Date between '{1}' and '{2}')", Convert.ToInt32(ilist1[8]), strt1, end1, ilist1[7], ilist[9]);
            DataTable dt2 = opration.GetTable4Command(sql2);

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
            if (dt.Rows.Count > 0)
            {
                int len = 6, len1 = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (len == 6)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]) + "and Lec_Date='" + ilist1[1] + "'");
                        if (rowsFiltered.Length > 0)
                            row1["Monday"] = Convert.ToString(rowsFiltered[0].ItemArray[2]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[0]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[3]);
                        else
                            row1["Monday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        DateTime time = DateTime.Parse(Convert.ToString(row["StartTime"]));
                        DateTime time1 = DateTime.Parse(Convert.ToString(row["EndTime"]));
                        row1["StartTime"] = Convert.ToString(time.ToString("H:mm:ss"));
                        row1["EndTime"] = Convert.ToString(time1.ToString("H:mm:ss"));
                        len1++;
                        len--;
                    }
                    else if (len == 5)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]) + "and Lec_Date='" + ilist1[2] + "'");
                        if (rowsFiltered.Length > 0)
                            row1["Tuesday"] = Convert.ToString(rowsFiltered[0].ItemArray[2]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[0]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[3]);
                        else
                            row1["Tuesday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 4)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]) + "and Lec_Date='" + ilist1[3] + "'");
                        if (rowsFiltered.Length > 0)
                            row1["Wednesday"] = Convert.ToString(rowsFiltered[0].ItemArray[2]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[0]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[3]);
                        else
                            row1["Wednesday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 3)
                    {

                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]) + "and Lec_Date='" + ilist1[4] + "'");
                        if (rowsFiltered.Length > 0)
                            row1["Thursday"] = Convert.ToString(rowsFiltered[0].ItemArray[2]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[0]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[3]);
                        else
                            row1["Thursday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 2)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]) + "and Lec_Date='" + ilist1[5] + "'");
                        if (rowsFiltered.Length > 0)
                            row1["Friday"] = Convert.ToString(rowsFiltered[0].ItemArray[2]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[0]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[3]);
                        else
                            row1["Friday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 1)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]) + "and Lec_Date='" + ilist1[6] + "'");
                        if (rowsFiltered.Length > 0)
                            row1["Saturday"] = Convert.ToString(rowsFiltered[0].ItemArray[2]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[0]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[3]);
                        else
                            row1["Saturday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len = 6;
                        len1++;
                    }
                    if (len == 6)
                    {
                        table2.Rows.Add(row1);
                        row1 = table2.NewRow();
                    }
                    else if (len1 == dt.Rows.Count)
                    {
                        table2.Rows.Add(row1);
                    }
                }
            }
            if (dt2.Rows.Count > 0)
            {
                foreach (DataRow row in dt2.Rows)
                {

                }
            }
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
    public static string addNewBlankRows(int batchid, string semester)
    {
        String insertstatement = "";
        OperationClass opration = new OperationClass();
        TimeSpan srttime1, endtime1, newendtime;
        string strResult = "a";
        string sql;
        try
        {
            if (semester.Trim() == "")
                sql = string.Format("select distinct StartTime,EndTime from tbltimetabledetails where Batch_Id={0}", batchid, semester);
            else
                sql = string.Format("select distinct StartTime,EndTime from tbltimetabledetails where Batch_Id={0} and semister={1}", batchid, semester);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                int cnt = dt.Rows.Count - 1;
                DateTime time = DateTime.Parse(Convert.ToString(dt.Rows[cnt]["EndTime"]));
                srttime1 = System.TimeSpan.Parse("" + time.ToString("H:mm:ss"));
                newendtime = srttime1 + TimeSpan.Parse("00:40:00");
            }
            else
            {
                srttime1 = TimeSpan.Parse("09:00:00");
                newendtime = TimeSpan.Parse("09:40:00");
            }
            for (int i = 1; i < 7; i++)
            {
                insertstatement = String.Format("begin insert into tbltimetabledetails(Batch_Id,Day,StartTime,EndTime,Acadamic_Year,Semister,Created_on,Created_by) values({0},{1},'{2}','{3}',{4},'{5}',getdate(),{6}) end  select 100", batchid, i, srttime1, newendtime, Convert.ToInt32(HttpContext.Current.Session["Year"]), semester, Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                strResult = opration.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string deleteRows(List<string> ilist)
    {

        OperationClass opration = new OperationClass();
        string strResult = "";
        string sql;
        if (ilist[3].Trim() == "")
        {
            sql = string.Format("delete from tbltimetabledetails where Batch_Id={0} and StartTime='{1}' and EndTime='{2}' and Acadamic_Year={3}", Convert.ToInt32(ilist[0]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3]);
        }
        else
            sql = string.Format("delete from tbltimetabledetails where Batch_Id={0} and semister={4} and StartTime='{1}' and EndTime='{2}' and Acadamic_Year={3}", Convert.ToInt32(ilist[0]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3]);
        strResult = Convert.ToString(opration.Insert4Command(sql));
        string sql1 = string.Format("select count(*) from tbltimetabledetails where Batch_Id={0} and Acadamic_Year={3}", Convert.ToInt32(ilist[0]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult = opration.ExecuteScalar4Command(sql1);
        return strResult;
    }
}
