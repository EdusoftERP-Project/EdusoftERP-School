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

public partial class TimeTableEntryPages_New1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
        //    if (Request.QueryString["id"] != null)
        //    {
        //        //txtsubj.Value = Request.QueryString["id"].ToString();
        //        //?batchcode=" + $('#txtbatchno')[0].value + "
        //        Session["Reload"] = Convert.ToString(Request.QueryString["batchid"]) + "|" + Convert.ToString(Request.QueryString["batchcode"]);

               
                
                
        //        if (professorid != "-1")
        //        {
        //            if (professorid != "0" || professorid.Equals("0") || professorid.Equals("O"))
        //            {

        //            }
        //            else
        //            {
        //                string sql1 = string.Format("select * from tblProfessordetails where Professor_Id={0}", professorid);
        //                DataTable dt1 = opration.GetTable4Command(sql1);
        //                if (dt.Rows.Count > 0)
        //                {
        //                    for (int i = 0; i < dt.Rows.Count; i++)
        //                    {
        //                        txtprofessorname.Value = Convert.ToString(dt1.Rows[i]["Professor_Name"]);
        //                        hiddenprofessorid.Value = Convert.ToString(dt1.Rows[i]["Professor_Id"]);
        //                    }
        //                }
        //            }
        //        }
        //        try
        //        {
        //            string selectstatment = "";
        //            string semester = Convert.ToString(Request.QueryString["semester"]);
        //            string batchid = Convert.ToString(Request.QueryString["batchid"]);

        //            if (semester != "")
        //                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batch_id={1} and semester={2} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, semester);
        //            else
        //                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batch_id={1} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid);

        //            DataTable dt2 = opration.GetTable4Command(selectstatment);
        //            ddlsubject.DataSource = dt2;
        //            ddlsubject.DataValueField = "SubjectCode";
        //            ddlsubject.DataTextField = "title";
        //            ddlsubject.DataBind();




        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //    }
        //}

    }
    protected void ddlsubject_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddlprofessor_DataBound(object sender, EventArgs e)
    {
        ddlprofessor.Items.Insert(0, new ListItem("--SELECT--", "0"));
    }
    protected void lnkDelete_Click(object sender, EventArgs e)
    {

    }
}
