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

public partial class Master_PhotoUplaodParentMaster : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentdetails(string student, string batchcode, string Radio, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string condition = "";
        try
        {
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                condition += "and a.batch_code='" + batchcode + "'";
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
                condition += "and a.class_name='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division.ToLower() != "select")
                condition += "and a.division='" + Division + "'";
            if (student != "" && student != "0" && student.ToLower() != "yyy")
                condition += "and applicant_type='" + student + "'";

            if (Radio=="1" && student.ToLower() == "yyy")
                condition += " and (isnull(imagepathF,'')='../Images/Student/NoPhoto.jpg' or isnull(imagepathF,'')='' or isnull(imagepathM,'')='../Images/Student/NoPhoto.jpg' or isnull(imagepathM,'')='')  ";
            else if(Radio=="2"&& student.ToLower()=="yyy")
                condition += " and (isnull(imagepathF,'')!='../Images/Student/NoPhoto.jpg' or isnull(imagepathF,'')='' or isnull(imagepathM,'')='../Images/Student/NoPhoto.jpg' or isnull(imagepathM,'')='')  ";

            string sqlstatement = string.Format(@"select distinct Applicant_type,UPPER(c.SurName+' '+c.Name+' '+c.Father_Name) Name,upper(Ltrim(Ltrim(c.SurName))+' '+Ltrim(Ltrim(c.Father_Name))) Father_Name,
isnull(upper(Ltrim(Ltrim(c.SurName))+' '+LTRIM(rtrim(Mother_Name))),'') Mother_Name,a.Roll_Number,Roman_Keyword+'/'+a.Division 'Std',imagepathF,imagepathM
from tbladmissionfeemaster a,tblclassmaster b,tblstudentmaster c
where Applicant_type=CONVERT(varchar,Student_Code) and a.Class_name=b.Class_Name and a.Acadmic_Year=b.Acadmic_year and a.Division=b.division and a.Batch_Code=b.BatchCode and 
a.Acadmic_Year={0} and isnull(iscancelled,0)=0 {1}", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
            DataTable dta = opration.GetTable4Command(sqlstatement);

            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Applicant_type"]);
                    business.FatherName = Convert.ToString(row["Father_Name"]);
                    business.MotherName = Convert.ToString(row["Mother_Name"]);
                    //business.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    business.strClass = Convert.ToString(row["Std"]);

                    business.ImagepathM = Convert.ToString(row["imagepathM"] == "" ? "../Images/Student/NoPhoto.jpg" : row["imagepathM"] == "null" ? "../Images/Student/NoPhoto.jpg" : row["imagepathM"]);
                    business.ImagepathF = Convert.ToString(row["imagepathF"] == "" ? "../Images/Student/NoPhoto.jpg" : row["imagepathF"] == "null" ? "../Images/Student/NoPhoto.jpg" : row["imagepathF"]);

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
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";

            insertstatement = string.Format(@"if exists(select distinct student_code from tbladmissionfeemaster a,tblstudentmaster b where student_code='{0}' and IsCancelled=0 and Applicant_type=CONVERT(varchar,Student_Code)) 
begin update tblstudentmaster set imagepathF='{1}',imagepathM='{2}' from tbladmissionfeemaster a,tblstudentmaster b 
where Applicant_type=CONVERT(varchar,Student_Code) and student_code='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["year"]));

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }

}