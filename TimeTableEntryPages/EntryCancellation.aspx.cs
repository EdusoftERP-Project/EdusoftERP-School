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

public partial class TimeTableEntryPages_New : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                try
                {
                    if (Page.IsPostBack == false)
                    {
                        OperationClass opration = new OperationClass();
                        string selectstatment = "";
                        string semester = Convert.ToString(Request.QueryString["semester"]);
                        string batchid = Convert.ToString(Request.QueryString["batchid"]);
                        string classid = Convert.ToString(Request.QueryString["classid"]);
                        string division = Convert.ToString(Request.QueryString["division"]);

                        if (semester != "")
                            selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster 
where acadmic_year=1 and batchcode='{1}' and class_name='{3}' and acadmic_year={0} and semester={2} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, semester, classid);
                        else
                        {
                            selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster 
where batchcode='{1}' and class_name='{2}' and acadmic_year={0} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, classid);
                        }

                        DataTable dt2 = opration.GetTable4Command(selectstatment);
                        ddlsubject.DataSource = dt2;
                        ddlsubject.DataValueField = "SubjectCode";
                        ddlsubject.DataTextField = "title";
                        ddlsubject.DataBind();

                    }


                }
                catch (Exception ex)
                {

                }
                try
                {

                }
                catch (Exception ex)
                {
                }

            }
        }
        catch (Exception ex)
        { }
    }

    protected void ddlsubject_SelectedIndexChanged(object sender, EventArgs e)
    {

        List<string> ilist = new List<string>();
        string strResult = "", strresult1 = "";
        OperationClass opration = new OperationClass();

        DataTable dtTable = new DataTable();
        dtTable.Clear();
        dtTable.Columns.Add("Professor_Id", typeof(int));
        dtTable.Columns.Add("Professor_Name", typeof(string));

        #region old logic

        //        //Start
        //        string sql1 = string.Format("select StartTime,EndTime,day from tbltimetabledetails");

        //        DataTable dt1 = opration.GetTable4Command(sql1);

        //        int id = Convert.ToInt32(Request.QueryString["id"]);
        //        string sql3 = string.Format("select * from tbltimetabledetails where id=" + id);
        //        DataTable dt3 = opration.GetTable4Command(sql3);
        //        //   string sql2 = string.Format("select * from tblProfessordetails where lower(ltrim(rtrim(Professor_Name))) like '{0}%'", ilist1[0], Convert.ToInt32(HttpContext.Current.Session["Year"]));

        //        // DataTable dt = opration.GetTable4Command(sql2);


        //        for (int i = 0; i < dt1.Rows.Count; i++)
        //        {
        //            try
        //            {
        //                string sql = string.Format(@"if exists (select * from tbltimetabledetails t,tblProfessordetails p
        //where t.StartTime='{0}' and t.EndTime='{1}' and t.day={2} and id!={3} and t.Professor_Id=p.Professor_Id )
        //begin
        //select 110
        //end
        //else
        //begin
        //select 111
        //end", System.TimeSpan.Parse("" + dt1.Rows[i]["StartTime"]), System.TimeSpan.Parse("" + dt1.Rows[i]["EndTime"]),  Convert.ToInt32(Request.QueryString["day"]), Convert.ToInt32(Request.QueryString["id"]));
        //                strResult = opration.ExecuteScalar4Command(sql);
        //                if (strResult == "111")
        //                {

        //                    int temp = 0, temp1 = 0;
        //                    string sql2 = string.Format("select * from tblProfessordetails", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        //                    //string sql2 = string.Format("select * from tblProfessordetails where Subject_Code='{0}' and Batch_Id={1}", Convert.ToString(ddlsubject.SelectedValue), Convert.ToInt32(Request.QueryString["batchid"]));
        //                    DataTable dt = opration.GetTable4Command(sql2);
        //                    if (dt != null)
        //                    {


        //                        if (dt.Rows.Count > 0)
        //                        {
        //                            foreach (DataRow row in dt.Rows)
        //                            {

        //                                DataRow dr = dtTable.NewRow();
        //                                dr["Professor_Id"] = Convert.ToInt32(row["Professor_Id"]);
        //                                dr["Professor_Name"] = Convert.ToString(row["Professor_Name"]);
        //                                dtTable.Rows.Add(dr);

        //                                //if (dtTable.Rows.Count > 0)
        //                                //{
        //                                //    for (int j = 0; j < dtTable.Rows.Count; j++)
        //                                //    {
        //                                //        if (Convert.ToString(dtTable.Rows[j]["Professor_Id"]) == Convert.ToString(row["Professor_Id"]))
        //                                //        {

        //                                //        }
        //                                //        else
        //                                //        {
        //                                //            DataRow dr = dtTable.NewRow();
        //                                //            dr["Professor_Id"] = Convert.ToInt32(row["Professor_Id"]);
        //                                //            dr["Professor_Name"] = Convert.ToString(row["Professor_Name"]);
        //                                //            dtTable.Rows.Add(dr);
        //                                //        }
        //                                //    }
        //                                //}
        //                                //else
        //                                //{
        //                                //    DataRow dr = dtTable.NewRow();
        //                                //    dr["Professor_Id"] = Convert.ToInt32(row["Professor_Id"]);
        //                                //    dr["Professor_Name"] = Convert.ToString(row["Professor_Name"]);
        //                                //    dtTable.Rows.Add(dr);
        //                                //}
        //                            }
        //                            strresult1 = "110";
        //                        }
        //                    }

        //                }
        //            }
        //            catch (Exception ex)
        //            {

        //            }

        //        }



        //        DataView dv = dtTable.DefaultView;
        //        DataTable dtTable1 = dv.ToTable(true, "Professor_Id", "Professor_Name");

        //ddlprofessor.DataSource = dtTable1;
        //ddlprofessor.DataTextField = "Professor_Name";
        //ddlprofessor.DataValueField = "Professor_Id";
        //ddlprofessor.DataBind();
        //        //End Block

        #endregion


        string sql = string.Format(@"select ltrim(rtrim(isnull(Surname,'')))+' '+ltrim(rtrim(isnull(teacher_name,''))) as Professor_Name ,teacher_code 'Professor_Id'
from tblTeacherMaster p,tblTeacherSubjectEntry s
where p.teacher_code=s.teachercode and s.class_name='{0}' and isnull(p.iscancel,0)=0 and division='{2}' and s.SubjectCode='{1}'", Convert.ToString(Request.QueryString["classid"]), Convert.ToString(ddlsubject.SelectedValue),Convert.ToString(Request.QueryString["division"]));
        DataTable dt = opration.GetTable4Command(sql);

        string sql1 = string.Format(@"select StartTime,EndTime,t.day from dbo.tbltimetabledetails t where t.ID={0}", Convert.ToInt32(Request.QueryString["id"]));
        DataTable dt1 = opration.GetTable4Command(sql1);
        if (dt1.Rows.Count > 0)
        {

            DateTime time = DateTime.Parse(Convert.ToString(dt1.Rows[0]["StartTime"]));
            DateTime time1 = DateTime.Parse(Convert.ToString(dt1.Rows[0]["EndTime"]));

            TimeSpan strtdate = System.TimeSpan.Parse("" + time.ToString("H:mm:ss"));
            TimeSpan enddate = System.TimeSpan.Parse("" + time1.ToString("H:mm:ss"));
            int day = Convert.ToInt32(dt1.Rows[0]["day"]);
            TimeSpan span2 = TimeSpan.FromSeconds(1);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                try
                {
                    string sql4 = string.Format(@"if exists (select * from tbltimetabledetails where Professor_Id={0})
begin
if not exists (select * from tbltimetabledetails where Professor_Id={0} and StartTime between '{1}' and '{2}' and Subject_Code is not null and day={5})
begin
if not exists(select * from tbltimetabledetails where Professor_Id={0} and EndTime between '{3}' and '{4}' and Subject_Code is not null and day={5})
select 100
else
select 103
end
else
select 101
end
else
select 100", Convert.ToInt32(dt.Rows[i]["Professor_Id"]), strtdate, enddate.Subtract(span2), strtdate.Add(span2), enddate, day);

                    string result = opration.ExecuteScalar4Command(sql4);
                    if (result == "100")
                    {
                        DataRow dr = dtTable.NewRow();
                        dr["Professor_Id"] = Convert.ToInt32(dt.Rows[i]["Professor_Id"]);
                        dr["Professor_Name"] = Convert.ToString(dt.Rows[i]["Professor_Name"]).ToUpper();
                        dtTable.Rows.Add(dr);
                    }
                }
                catch (Exception ex)
                { }
            }
        }
        ddlprofessor.DataSource = dtTable;
        ddlprofessor.DataTextField = "Professor_Name";
        ddlprofessor.DataValueField = "Professor_Id";
        ddlprofessor.DataBind();
    }

    protected void ddlsubject_DataBound(object sender, EventArgs e)
    {

        if (Page.IsPostBack)
        { }
        else
        {
            int id = Convert.ToInt32(Request.QueryString["id"]);
            OperationClass opration = new OperationClass();
            // string sql = string.Format("select * from tbltimetabledetails where id=" + id);
            string sql = string.Format(@"
if exists(select * from tbltimetable_Replacement where EntryId={0} and convert(varchar,Lec_Date,103)='{1}')
begin
select * from tbltimetable_Replacement where EntryId={0} and convert(varchar,Lec_Date,103)='{1}'
end
else
select * from tbltimetabledetails where id={0}", id, Convert.ToString(Request.QueryString["LecDate"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows[0]["Subject_Code"] == null || dt.Rows[0]["Subject_Code"] == "" || dt.Rows[0]["Subject_Title"] == null || dt.Rows[0]["Subject_Title"] == System.DBNull.Value)
            {
                ddlsubject.Items.Insert(0, new ListItem("--SELECT--", "0"));
                ddlprofessor.Items.Insert(0, new ListItem("--SELECT--", "0"));
                ddlsubject.SelectedIndex = 0;
            }
            else
            {
                ddlsubject.Items.Insert(0, new ListItem("--SELECT--", "0"));

                // ddlprofessor.Items.Insert(0, new ListItem("--SELECT--", "0"));

                string subtitle = Convert.ToString(dt.Rows[0]["Subject_Title"]).Trim();

                int index = ddlsubject.Items.IndexOf(ddlsubject.Items.FindByText(subtitle));
                //int index=
                ddlsubject.SelectedIndex = index;




                string professorid = "0";

                if (dt.Rows[0]["Professor_Id"] == "" || dt.Rows[0]["Professor_Id"] == System.DBNull.Value)
                    professorid = "-1";
                else
                    professorid = Convert.ToString(dt.Rows[0]["Professor_Id"]);

                if (professorid != "-1")
                {
                    if (professorid == "0" || professorid.Equals("0") || professorid.Equals("O"))
                    {

                    }
                    else
                    {
                        string sql1 = string.Format(@"select ltrim(rtrim(isnull(Surname,'')))+' '+ltrim(rtrim(isnull(teacher_name,'')))+' '+ltrim(rtrim(isnull(fathername,''))) 
as Professor_Name ,teacher_code 'Professor_Id'
from  tblTeacherMaster where teacher_code={0} and isnull(iscancel,0)=0", professorid);
                        DataTable dt1 = opration.GetTable4Command(sql1);
                        ddlprofessor.Items.Add(new ListItem(Convert.ToString(dt1.Rows[0]["Professor_Name"]).Trim().ToUpper(), Convert.ToString(dt1.Rows[0]["Professor_Id"]).Trim()));


                    }
                }
            }
        }
    }

    protected void btnInsert_Click(object sender, EventArgs e)
    {
        string strResult = "a";
        string insertstatement = "", updatestatement = "";

        OperationClass operationclass = new OperationClass();
        int id = Convert.ToInt32(Request.QueryString["id"]);
        string sql = string.Format("select * from tbltimetabledetails where id={0}", id);
        DataTable dt = operationclass.GetTable4Command(sql);
        DateTime date = new DateTime();
        string lec_date = "";
        date = DateTime.ParseExact(Convert.ToString(Request.QueryString["LecDate"]), "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        lec_date = date.ToString("MM/dd/yyyy");

        try
        {
            updatestatement = String.Format(@"
            if exists(select * from tbltimetable_Replacement where EntryId={0} and convert(varchar,Lec_Date,103)='{12}')
            update tbltimetable_Replacement set Subject_Code='{1}',Professor_Id={2}, Subject_Title='{3}',Modified_By={7},
            Modifed_On=getDate() where EntryId={0} and Lec_Date='{5}'
            else
            insert into 
            tbltimetable_Replacement(EntryId,Subject_Code,Professor_Id,Subject_Title,Cancelled_Lec,
Lec_Date,Acadmic_Year,Created_on,Created_by,batchcode,classname,division,semester)
            values({0},'{1}',{2},'{3}',{4},
'{5}',{6},getDate(),{7},'{8}','{9}','{10}','{11}')", 
                          id, Convert.ToString(ddlsubject.SelectedValue), Convert.ToInt32(ddlprofessor.SelectedValue), 
                          Convert.ToString(ddlsubject.SelectedItem.Text), 0,
lec_date, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
Convert.ToString(Request.QueryString["batchid"]), Convert.ToString(Request.QueryString["classid"]),
Convert.ToString(Request.QueryString["division"]), Convert.ToString(Request.QueryString["semester"]), 
Convert.ToString(Request.QueryString["LecDate"]));


            strResult = operationclass.ExecuteScalar4Command(updatestatement);
            Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["batchcode"]) + "|" + Convert.ToString(Request.QueryString["LecDate"]) + "|" + Convert.ToString(Request.QueryString["semester"]) + "|" + Convert.ToString(Request.QueryString["startdate1"]) + "|" + Convert.ToString(Request.QueryString["classid"]) + "|" + Convert.ToString(Request.QueryString["division"]);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "fnonclose();", true);
            //Response.Redirect("../Entry/TimeTableEntry_JQ.aspx");
        }
        catch (Exception ex)
        { }
        //   return strResult;
    }

    protected void lnkCancelled_Click(object sender, EventArgs e)
    {
        string strResult = "a";
        string insertstatement = "", updatestatement = "";

        OperationClass operationclass = new OperationClass();
        int id = Convert.ToInt32(Request.QueryString["id"]);
        string sql = string.Format("select * from tbltimetabledetails where id={0}", id);
        DataTable dt = operationclass.GetTable4Command(sql);
        DateTime date = new DateTime();
        string lec_date = "";
        date = DateTime.ParseExact(Convert.ToString(Request.QueryString["LecDate"]), "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        lec_date = date.ToString("MM/dd/yyyy");

        try
        {
            updatestatement = String.Format(@"
            if exists(select * from tbltimetable_Replacement where EntryId={0} and convert(varchar,Lec_Date,103)='{10}')
            update tbltimetable_Replacement set Subject_Code='{1}',Professor_Id={2}, Subject_Title='{3}',Modified_By={7},Modifed_On=getDate() where EntryId={0} and Lec_Date='{5}'
            else
            insert into 
            tbltimetable_Replacement(EntryId,Subject_Code,Professor_Id,Subject_Title,Cancelled_Lec,
Lec_Date,Acadamic_Year,Created_on,Created_by,batch_id,semester)
            values({0},'{1}',{2},'{3}',{4},
'{5}',{6},getDate(),{7},{8},{9})", id, Convert.ToString(ddlsubject.SelectedValue), Convert.ToInt32(ddlprofessor.SelectedValue), Convert.ToString(ddlsubject.SelectedItem.Text), 0,
lec_date, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
Convert.ToInt32(Request.QueryString["batchid"]), Convert.ToString(Request.QueryString["semester"]), Convert.ToString(Request.QueryString["LecDate"]));

            strResult = operationclass.ExecuteScalar4Command(updatestatement);
            Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["batchcode"]) + "|" + Convert.ToString(Request.QueryString["LecDate"]) + "|" + Convert.ToString(Request.QueryString["semester"]) + "|" + Convert.ToString(Request.QueryString["startdate1"]);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "fnonclose();", true);
            //Response.Redirect("../Entry/TimeTableEntry_JQ.aspx");
        }
        catch (Exception ex)
        { }
        //   return strResult;
    }
    
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        string strResult = "", updatestatement = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            updatestatement = String.Format(@"delete from tbltimetable_Replacement where EntryId={0} and convert(varchar,Lec_Date,103)='{1}'", Convert.ToInt32(Request.QueryString["id"]), Convert.ToString(Request.QueryString["LecDate"]));
            strResult = operationclass.ExecuteScalar4Command(updatestatement);
            Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["batchcode"]) + "|" + Convert.ToString(Request.QueryString["LecDate"]) + "|" + Convert.ToString(Request.QueryString["semester"]) + "|" + Convert.ToString(Request.QueryString["startdate1"]);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "fnonclose();", true);

        }
        catch (Exception ex)
        {

        }
    }
}
