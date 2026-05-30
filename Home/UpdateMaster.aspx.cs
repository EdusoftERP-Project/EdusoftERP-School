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
public partial class Home_UpdateMaster : System.Web.UI.Page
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
    public static string UpdateMaster(string Year)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            operationclass.ExecuteScalar4Command(
            string.Format(@"IF NOT EXISTS(SELECT * FROM tblbatchmaster WHERE Acadmic_Year={0})
BEGIN
INSERT INTO tblbatchmaster(BatchCode,Batch_for,Stream,Stream_code,Class,Division,Class_Group,Class_Group_Code,
Last_Roll_No,Max_student_Class,Subjects,Admission_Fee,Tution_Fee,Term_Fee,Examination_Fee,Gymkhana_Fee,
ID_Card_Fee,IT_Fee,Library_Fee,Science_Lab_Fee,Computer_Science_Fee,Electronic_Fee,Current_Strength,Total_Fee,
Acadmic_Year,Created_On,Created_By)
SELECT BatchCode,Batch_for,Stream,Stream_code,Class,Division,Class_Group,Class_Group_Code,Last_Roll_No,Max_student_Class,
Subjects,Admission_Fee,Tution_Fee,Term_Fee,Examination_Fee,Gymkhana_Fee,ID_Card_Fee,IT_Fee,Library_Fee,Science_Lab_Fee,
Computer_Science_Fee,Electronic_Fee,0,Total_Fee,{0},GETDATE(),Created_By
FROM tblbatchmaster WHERE Acadmic_Year IN(select CompanyCode from tblcompanymaster where isselected=1 )
END
IF NOT EXISTS(SELECT * FROM tblcoursemaster WHERE Acadmic_Year={0})
BEGIN
	INSERT INTO tblcoursemaster(Batch_Id,Semester,subjectCode,Title,Exam,MinMarks,MaxMarks,acadmic_year,
created_on,created_by)
SELECT Batch_Id,Semester,subjectCode,Title,Exam,MinMarks,MaxMarks,{0},GETDATE(),created_by 
FROM tblcoursemaster WHERE Acadmic_Year IN(select CompanyCode from tblcompanymaster where isselected=1 )
END", Year));
        }
        catch (Exception)
        {
            return null;
        }
      return strResult;
    }

}
