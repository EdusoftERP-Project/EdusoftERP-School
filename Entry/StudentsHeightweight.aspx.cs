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

public partial class Entry_StudentsHeightweight : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudents(string batchcode, string standard, string Division, string IsUpdate )
    {
        OperationClass operation = new OperationClass();
        string insertstatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {
            if (batchcode != "Select" && batchcode != "" && batchcode != "YYY")
            {
                condition += "and b.batch_Code='" + batchcode + "'";
            }
            if (standard != "Select" && standard != "")
            {
                condition += "and b.class_name='" + standard + "'";
            }
            if (Division != "Select" && Division != "")
            {
                condition += "and b.division='" + Division + "'";
            }

            if (IsUpdate == "1")
            {
                insertstatement = string.Format(@"select distinct Student_Code,b.Roll_Number,ISNULL(a.SurName,'')+ ''+ISNULL(a.name,'') +' '+ISNULL(a.Father_Name,'') as name,
c.BatchCode,c.Class_Name,upper(c.Division) 'Division',a.Weight,a.Height,b.Batch_Code,c.Roman_Keyword 'standard' from tblstudentmaster a,tbladmissionfeemaster b
,tblclassmaster c where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Batch_Code=c.BatchCode and b.acadmic_year=c.Acadmic_year and b.Division=c.division
and b.Class_Name=c.Class_Name and b.Batch_Code='{0}' and b.acadmic_year={1} {2} order by b.roll_number", batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            }
            else
            {
                insertstatement = string.Format(@"select distinct Student_Code,b.Roll_Number,ISNULL(a.SurName,'')+ ''+ISNULL(a.name,'') +' '+ISNULL(a.Father_Name,'') as name,
                   c.BatchCode,c.Class_Name,upper(c.Division) 'Division',a.Weight,a.Height,b.Batch_Code,c.Roman_Keyword 'standard' from tblstudentmaster a,tbladmissionfeemaster b
                   ,tblclassmaster c where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Batch_Code=c.BatchCode and b.acadmic_year=c.Acadmic_year and b.Division=c.division
                   and b.Class_Name=c.Class_Name and b.Batch_Code='{0}' and b.acadmic_year={1} {2} order by b.roll_number", batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);


            }
            DataTable dtadmission = operation.GetTable4Command(insertstatement);
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() + "/" + Convert.ToInt32(row["Roll_Number"]);
                    //if (IsUpdate == "2")
                    //{
                        bussiness.Height = Convert.ToString(row["Height"]) == "null" ? "" : Convert.ToString(row["Height"]);
                        bussiness.Weight = Convert.ToString(row["Weight"]) == "null" ? "" : Convert.ToString(row["Weight"]) == "NULL" ? "" : Convert.ToString(row["Weight"]);
                    //}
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
    public static string UpdateStudentMobile(string studentcode, string Height, string weight)  
    {
        OperationClass operation = new OperationClass();
        string insertstatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {
            string UpdateQuery = "";
        
                UpdateQuery = string.Format(@"update tblstudentmaster set Height='{0}', Weight='{1}'  where student_code={2} select 100", Height,weight, studentcode);

                insertstatement = operation.ExecuteScalar4Command(UpdateQuery);

        }
        catch
        { 

        }
        return insertstatement;
    }



}