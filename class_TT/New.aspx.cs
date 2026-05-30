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
                      
                        string batchid = Convert.ToString(Request.QueryString["batchid"]);
                        string classid = Convert.ToString(Request.QueryString["ClassID"]);
                        string division = Convert.ToString(Request.QueryString["Division"]);


                        if(Session["SubjectNew"]!=null && Session["SubjectNew"] != "")
                        {
                            // selectstatment = string.Format("SELECT distinct id 'SubjectCode',subject_name 'title' FROM tblsubjectmaster  order by id");
                            #region Old
                            //selectstatment = string.Format("SELECT distinct id 'SubjectCode',subject_name 'title' FROM tblsubjectmaster left join tblteachersubjectentry on id=SubjectCode and Acadmic_Year=Acadamic_Year where BatchCode='" + batchid + "' and Class_Name='" + classid + "' and Division='" + division + "' and " +
                            //    " tblsubjectmaster.Acadmic_Year="+Convert.ToInt32(HttpContext.Current.Session["Year"])+" and subject_name='"+ Session["SubjectNew"] + "'order by id");

                            //DataTable dt2 = opration.GetTable4Command(selectstatment);
                            //ddlsubject.DataSource = dt2;
                            //ddlsubject.DataValueField = "SubjectCode";
                            //ddlsubject.DataTextField = "title";
                            //ddlsubject.DataBind();
                            #endregion
                            selectstatment = string.Format("SELECT distinct id 'SubjectCode',subject_name 'title' " +
                                "FROM tblsubjectmaster left join tblteachersubjectentry on id=SubjectCode " +
                                "and Acadmic_Year=Acadamic_Year where BatchCode='" + batchid + "' " +
                                "and Class_Name='" + classid + "' and Division='" + division + "' and tblsubjectmaster.Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + " order by id");

                            DataTable dt2 = opration.GetTable4Command(selectstatment);
                            ddlsubject.DataSource = dt2;
                            ddlsubject.DataValueField = "SubjectCode";
                            ddlsubject.DataTextField = "title";
                            ddlsubject.DataBind();


                        }
                        else
                        {
                            selectstatment = string.Format("SELECT distinct id 'SubjectCode',subject_name 'title' " +
                                "FROM tblsubjectmaster left join tblteachersubjectentry on id=SubjectCode " +
                                "and Acadmic_Year=Acadamic_Year where BatchCode='" + batchid + "' " +
                                "and Class_Name='" + classid + "' and Division='" + division + "' and tblsubjectmaster.Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + " order by id");

                            DataTable dt2 = opration.GetTable4Command(selectstatment);
                            ddlsubject.DataSource = dt2;
                            ddlsubject.DataValueField = "SubjectCode";
                            ddlsubject.DataTextField = "title";
                            ddlsubject.DataBind();
                        }
                        
                    }
                }
                catch (Exception ex)
                {
                    ddlsubject.Items.Insert(0, new ListItem("--SELECT--", "0"));
                    ddlprofessor.Items.Insert(0, new ListItem("--SELECT--", "0"));
                    ddlsubject.SelectedIndex = 0;
                }
            }
        }
        catch (Exception ex)
        {
        }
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
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
//        string sql = string.Format(@"select distinct a.teacher_code,rtrim(Ltrim(isnull(a.teacher_name,''))) as Professor_Name  
//from tblTeacherMaster a,tblTeacherSubjectEntry b
//where   isnull(a.iscancel,0)=0  and b.acadamic_year={2} and SubjectCode='{3}' and class_name='{0}' and division='{1}'   and a.teacher_code=b.teachercode  ",
//        Convert.ToString(Request.QueryString["ClassID"]), Convert.ToString(Request.QueryString["Division"]),
//        Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(ddlsubject.SelectedValue));

        string sql = string.Format(@"select distinct a.staff_id,rtrim(Ltrim(isnull(a.Name,''))) as Professor_Name  
from tbl_HRStaffnew a,tblTeacherSubjectEntry b
where   isnull(b.iscancel,0)=0  and b.acadamic_year={2} and SubjectCode='{3}'  and a.Staff_id=b.TeacherCode
and BatchCode='{4}' and Class_Name='{0}' and Division='{1}' ",
  Convert.ToString(Request.QueryString["ClassID"]), Convert.ToString(Request.QueryString["Division"]),
  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ddlsubject.SelectedValue),
  Convert.ToString(Request.QueryString["batchid"]));


        DataTable dt = opration.GetTable4Command(sql);
        if(dt.Rows.Count <= 0 )
        {
             
            ddlprofessor.DataSource = dtTable;
            ddlprofessor.DataTextField = "Professor_Name";
            ddlprofessor.DataValueField = "Professor_Id";
            ddlprofessor.DataBind();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Teacher Name of Subject Master');", true);                     
        }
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

                    string sql4 = string.Format(@"if exists (select * from tbltimetabledetails where Professor_Id={0} and batchcode='{6}' and classname='{7}' and division='{8}' and Acadmic_Year={9})
begin
if not exists (select * from tbltimetabledetails where Professor_Id={0} and StartTime between '{1}' and '{2}' and Subject_Code is not null and day={5} and batchcode='{6}' and classname='{7}' and division='{8}' and Acadmic_Year={9})
begin
if not exists(select * from tbltimetabledetails where Professor_Id={0} and EndTime between '{3}' and '{4}' and Subject_Code is not null and day={5} and batchcode='{6}' and classname='{7}' and division='{8}' and Acadmic_Year={9})
select 100
else
select 103
end
else
select 101
end
else
select 100", Convert.ToInt32(dt.Rows[i]["staff_id"]), strtdate, enddate.Subtract(span2), strtdate.Add(span2), enddate, day, Convert.ToString(Request.QueryString["batchid"]), Convert.ToString(Request.QueryString["ClassID"]), Convert.ToString(Request.QueryString["Division"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));


                    string result = opration.ExecuteScalar4Command(sql4);
                  
                    if (result == "100")
                    {
                        DataRow dr = dtTable.NewRow();
                        dr["Professor_Id"] = Convert.ToInt32(dt.Rows[i]["staff_id"]);
                        dr["Professor_Name"] = Convert.ToString(dt.Rows[i]["Professor_Name"]).ToUpper();
                        dtTable.Rows.Add(dr);
                    }
                    else
                    {
                        DataRow dr = dtTable.NewRow();
                        dr["Professor_Id"] = Convert.ToInt32(dt.Rows[i]["staff_id"]);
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
            Session["SubjectNew"] = null;
            int id = Convert.ToInt32(Request.QueryString["id"]);

            
            OperationClass opration = new OperationClass();

            string sql = string.Format("select * from tbltimetabledetails where id=" + id );
            DataTable dt = opration.GetTable4Command(sql);

         //string subjecttitle = opration.ExecuteScalar4Command(string.Format(@"select subject_name from tblsubjectmaster where id={0}", dt.Rows[0]["Subject_Code"]));
            string subjecttitle = opration.ExecuteScalar4Command(string.Format(@"select subject_name from tblsubjectmaster where id={0}", id));
            if(subjecttitle ==null || subjecttitle ==null || subjecttitle =="")
            {
                subjecttitle = opration.ExecuteScalar4Command(string.Format(@"select subject_name from tblsubjectmaster where id={0}", dt.Rows[0]["Subject_Code"]));
                if( subjecttitle.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Subject Master');", true);
                }
                   


            }
            Session["SubjectNew"] = subjecttitle;
            //if (dt.Rows[0]["Subject_Code"] == null || dt.Rows[0]["Subject_Code"] == "" || dt.Rows[0]["Subject_Title"] == null || dt.Rows[0]["Subject_Title"] == System.DBNull.Value)
            if (dt.Rows[0]["Subject_Code"] == null || dt.Rows[0]["Subject_Code"] == "")
            {
                ddlsubject.Items.Insert(0, new ListItem("--SELECT--", "0"));
                ddlprofessor.Items.Insert(0, new ListItem("--SELECT--", "0"));
                ddlsubject.SelectedIndex = 0;
            }
            else
            {
                if (Session["SubjectNew"] != null && Session["SubjectNew"] != "")
                {
                    ddlsubject.Items.Insert(0, new ListItem(dt.Rows[0]["Subject_Title"].ToString(), dt.Rows[0]["Subject_Code"].ToString()));
                }
                else
                {
                    ddlsubject.Items.Insert(0, new ListItem("--SELECT--", "0"));
                }
                //string subtitle = Convert.ToString(dt.Rows[0]["Subject_Title"]).Trim();
                string subtitle = Convert.ToString(subjecttitle).Trim();
                int index = ddlsubject.Items.IndexOf(ddlsubject.Items.FindByText(subtitle));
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
                        //string sql1 = string.Format(@"select Teacher_Name as Professor_Name from tblTeacherMaster where Teacher_Code={0} and Acadamic_Year={1}", professorid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        string sql1 = string.Format(@"select Teacher_Name as Professor_Name from tblTeacherMaster where staff_id={0} and Acadamic_Year={1}", professorid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        DataTable dt1 = opration.GetTable4Command(sql1);
                        if (dt1.Rows.Count <= 0)
                        {
                            sql1 = string.Format(@"select Teacher_Name as Professor_Name from tblTeacherMaster where staff_id={0} and Acadamic_Year={1}", professorid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                            dt1 = opration.GetTable4Command(sql1);
                            if (dt1.Rows.Count <= 0)
                            {
                                sql1 = string.Format(@"select DISTINCT Name as Professor_Name from tbl_HRStaffnew where staff_id={0} and acadmic_year={1}", professorid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                dt1 = opration.GetTable4Command(sql1);
                            }
                        }
                        ddlprofessor.Items.Add(Convert.ToString(dt1.Rows[0]["Professor_Name"]).Trim());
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
        string profeID=string.Format(@"select * from ");
        try
        {
            updatestatement = String.Format(@"update tbltimetabledetails
set 
Subject_Code='{0}',Professor_Name='{1}',Acadmic_Year={3},Modified_By={4},Modifed_On=getdate() ,Subject_Title='{2}',
Professor_Id=(select distinct Staff_id from tbl_HRStaffnew where name='{1}'  and acadmic_year={3})
where classname='{5}' and division='{7}' and id={6}",
            Convert.ToString(ddlsubject.SelectedValue), Convert.ToString(ddlprofessor.SelectedItem.Text),
            Convert.ToString(ddlsubject.SelectedItem.Text), Convert.ToInt32(HttpContext.Current.Session["Year"]),
            Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(Request.QueryString["ClassID"]),
            Convert.ToInt32(Request.QueryString["id"]),  Convert.ToString(Request.QueryString["Division"]));

            strResult = operationclass.ExecuteScalar4Command(updatestatement);
            Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["ClassID"]) + "|" + Convert.ToString(Request.QueryString["Division"]) + "|" + Convert.ToString(Request.QueryString["semester"]);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "fnonclose('" + Session["Reload"] + "');", true);
        }
        catch (Exception ex)
        { }
    }

    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        string strResult = "", updatestatement = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            updatestatement = String.Format(@"update tbltimetabledetails
set Professor_Id=null,Subject_Title=null,Subject_Code=null,Professor_Name=null,Modifed_On=getdate(),Modified_By={2} where Batch_Id={0} and id={1}", Convert.ToInt32(Request.QueryString["batchid"]), Convert.ToInt32(Request.QueryString["id"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            strResult = operationclass.ExecuteScalar4Command(updatestatement);
            Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["batchcode"]) + "|" + Convert.ToString(Request.QueryString["semester"]);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "fnonclose();", true);
        }
        catch (Exception ex)
        {

        }
    }
}
