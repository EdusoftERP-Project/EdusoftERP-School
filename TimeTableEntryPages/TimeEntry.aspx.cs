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

public partial class TimeTableEntryPages_TimeEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["batchid"] != "")
            {
                try
                {
                    Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["ClassID"]) + "|" + Convert.ToString(Request.QueryString["Division"]) + "|" + Convert.ToString(Request.QueryString["semester"]);
                    txtsrttime.Value = Convert.ToString(Request.QueryString["starttime"]);
                    txtendtime.Value = Convert.ToString(Request.QueryString["endtime"]);
                    hiddenBatchID.Value = Convert.ToString(Request.QueryString["batchid"]);
                    hiddenclass.Value = Convert.ToString(Request.QueryString["ClassID"]);
                    hiddendivision.Value = Convert.ToString(Request.QueryString["Division"]);
                    DateTime timestrt = Convert.ToDateTime(Request.QueryString["starttime"]);
                    DateTime timeend = Convert.ToDateTime(Request.QueryString["endtime"]);

                    hiddenstrttime.Value = Convert.ToString(timestrt.ToString("HH:mm:ss"));
                    hiddenendtime.Value = Convert.ToString(timeend.ToString("HH:mm:ss"));
                    hiddensemester.Value = Convert.ToString(HttpContext.Current.Request.QueryString["semester"]);

                }
                catch (Exception ex)
                { }
            }
        }
        catch (Exception ex) { }

    }

    [WebMethod]
    public static string UpdateTimeDetails(List<string> ilist)
    {
        string strResult = "", updatestatement = "";
        OperationClass opration = new OperationClass();
        TimeSpan t1 = TimeSpan.Parse(ilist[3]);
        TimeSpan t2 = TimeSpan.Parse(ilist[4]);
        string sqlcnt;
        if (ilist[5].Trim() == "" || ilist[5] == null || ilist[5].Trim().ToLower() == "null")
        {
            sqlcnt = string.Format(@"select count(id) from tbltimetabledetails 
where classname='{0}' and StartTime='{1}' and EndTime='{2}' and division='{3}' and Subject_Title is not null and Subject_Code is not null
and Acadmic_Year={4}", 
              Convert.ToString(ilist[6]), t1, t2,ilist[7],Convert.ToInt32(HttpContext.Current.Session["Year"]));
        }
        else
        {
            sqlcnt = string.Format(@"select count(id) from tbltimetabledetails 
where classname='{0}' and semister={3} and StartTime='{1}' and EndTime='{2}' and division='{4}' and Subject_Title is not null and Subject_Code is not null",
              Convert.ToString(ilist[6]), t1, t2, ilist[5], ilist[7]);
        }
        string cnt = opration.ExecuteScalar4Command(sqlcnt);
        if (Convert.ToInt16(cnt) == 0)
        {

            if (t1 < t2)
            {
                string sql1;
                if (ilist[5].Trim() == "" || ilist[5] == null || ilist[5].Trim().ToLower() == "null")
                {
                    sql1 = string.Format(@"select StartTime as StartTime, EndTime from tbltimetabledetails where classname='{0}' and division='{1}' and acadmic_year={2} ", Convert.ToString(ilist[6]), ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"]));
                }
                else
                    sql1 = string.Format(@"select distinct StartTime, EndTime from tbltimetabledetails where classname='{0}' and division='{2}' and semister={1} and acadmic_year={3}", Convert.ToString(ilist[6]), ilist[5], ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"]));

                DataTable dt = opration.GetTable4Command(sql1);
                TimeSpan span2 = TimeSpan.FromSeconds(1);
                int j;
                //DataTable dt = opration.GetTable4Command(sql);
                string strresult1 = "";
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        try
                        {
                            DateTime time1 = Convert.ToDateTime(dt.Rows[i]["StartTime"]);
                            DateTime time2 = Convert.ToDateTime(dt.Rows[i]["EndTime"]);
                            //TimeSpan t = time1.TimeOfDay;
                            TimeSpan strtdate = time1.TimeOfDay;// System.TimeSpan.Parse("" + Convert.ToDateTime(dt.Rows[i]["StartTime"]).ToString("HH:mm:ss"));
                            TimeSpan enddate = time2.TimeOfDay;//System.TimeSpan.Parse("" + dt.Rows[i]["EndTime"]);

                            DateTime time3 = DateTime.Parse(ilist[1]);
                            DateTime time4 = DateTime.Parse(ilist[2]);


                            ilist[1] = time3.ToString("HH:mm:ss");
                            ilist[2] = time4.ToString("HH:mm:ss");

                            DateTime ogstrtdatetime = DateTime.Parse(ilist[3]);
                            DateTime ogenddatetime = DateTime.Parse(ilist[4]);
                            TimeSpan ogstrttime = ogstrtdatetime.TimeOfDay;
                            TimeSpan ogendtime = ogenddatetime.TimeOfDay;
                            if (strtdate == ogstrttime && enddate == ogendtime)
                            {

                            }
                            else
                            {
                                string sql = string.Format(@"if exists (select * from tbltimetabledetails 
where ('{0}' between '{2}' 
and '{3}' )or ('{1}' between '{4}' and '{5}') and classname='{6}' and semister={7})
begin
select 110
end
else
begin
select 111
end", System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), strtdate, enddate.Subtract(span2), strtdate.Add(span2),
    enddate, Convert.ToString(ilist[6]), ilist[5],ilist[7], ilist[3], ilist[4]);
                                strResult = opration.ExecuteScalar4Command(sql);
                            }
                            if (strResult == "110")
                            {
                                strresult1 = "110";

                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                if (strresult1 == "110")
                {
                    strResult = "110";
                }
                else
                {
                    try
                    {
                        strResult = "111";
                        if (ilist[5].Trim() == "" || ilist[5] == null || ilist[5].Trim().ToLower() == "null")
                        {
                            updatestatement = String.Format(@"update tbltimetabledetails
set 
StartTime='{0}',EndTime='{1}' where classname='{2}' and StartTime='{3}' and EndTime='{4}' and division='{5}' ", 
                        System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToString(ilist[6]), System.TimeSpan.Parse(ilist[3]), System.TimeSpan.Parse(ilist[4]), ilist[7]);
                        }
                        else
                        {
                            updatestatement = String.Format(@"update tbltimetabledetails
set 
StartTime='{0}',EndTime='{1}' where classname='{2}' and semister='{5}' and StartTime='{3}' and EndTime='{4}' and division='{6}' ",
                        System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToString(ilist[6]), 
                        System.TimeSpan.Parse(ilist[3]), System.TimeSpan.Parse(ilist[4]), ilist[5], ilist[7]);
                        }
                    }
                    catch (Exception ex)
                    { 

                    }
                    strResult = opration.ExecuteScalar4Command(updatestatement);
                }
            }
            else
            {
                strResult = "112";
            }
        }
        else
            strResult = "113";
        return strResult;


    }
}
