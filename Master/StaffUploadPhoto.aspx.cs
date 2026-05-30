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
using System.Collections.Generic;
using System.Drawing;
using System.Web.Script.Serialization;
using System.IO;

public partial class HR_StaffUploadPhoto : System.Web.UI.Page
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
        }
    }
    [WebMethod]
    public static List<BusinessEntities> Postdetailsdrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            //  dt = operation.GetTable4Command(string.Format(@"select distinct()post from tblTeacherMaster"));
            dt = operation.GetTable4Command(string.Format(@"select distinct(post) post,ROW_NUMBER() over(order by post) as Id  from tblteachermaster group by post order by post"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["Id"]);
                    buss.Destination = Convert.ToString(dr["post"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentdetails(string type, string Radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string condition = "";
        try
        {
            if (type.ToUpper().Trim() != "YYY")
                condition += "and type='" + type + "'";
           //if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
           //   condition += "and a.batch_code='" + batchcode + "'";
            //if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            //    condition += "and a.class_name='" + ClassID + "'";
            //if (Division != "" && Division != "0" && Division.ToLower() != "select")
            //    condition += "and a.division='" + Division + "'";
            //if (student != "" && student != "0" && student.ToLower() != "yyy")
            //    condition += "and applicant_type='" + student + "'";

            //if (Radio == "1")
            //    condition += "and imagepath='../Images/Student/NoPhoto.jpg";
            //else
            if (Radio == "1")
                condition += "and imagepath!='../Images/Student/NoPhoto.jpg";

//            string sqlstatement = string.Format(@"select distinct Teacher_Code,post,UPPER(Teacher_Name) Name,Email_ID,imagepath
//from tblteachermaster 
//where Acadamic_Year={0} and isnull(iscancel,0)=0 {1}'", Convert.ToInt32(HttpContext.Current.Session["year"]),condition);

            string sqlstatement = string.Format(@"select distinct Teacher_Code,post,UPPER(Teacher_Name) Name,Email_ID,imagepath
from tblteachermaster 
where isnull(iscancel,0)=0  {1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
          
            DataTable dta = opration.GetTable4Command(sqlstatement);

            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Teacher_Code"]);
                    business.DanceType = Convert.ToString(row["post"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.Email = Convert.ToString(row["Email_ID"]);
                    //business.strClass = Convert.ToString(row["Std"]);
                    business.Imagepath = Convert.ToString(row["imagepath"] == DBNull.Value ? "../Images/Student/NoPhoto.jpg" : row["imagepath"]);

                    ilist.Add(business);
                }
            }

        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        System.Threading.Thread.Sleep(300);
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";

            insertstatement = string.Format(@"if exists(select distinct teacher_code from tblteachermaster where 
teacher_code='{0}' and IsCancel=0) begin update tblteachermaster set imagepath='{1}' where
teacher_code='{0}' and IsCancel=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }
}