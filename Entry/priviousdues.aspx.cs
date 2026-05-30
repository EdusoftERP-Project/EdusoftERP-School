using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.Data;
using System.Globalization;

public partial class Entry_priviousdues : System.Web.UI.Page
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
    public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode, string isupdate)
    {
        OperationClass operation = new OperationClass();
        string insertstatement = " ";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {

            if (batch != "SELECT" && batch != "Select")
            {
                condition += "and b.batch_code='" + batch + "'";
            }
            if (batch != "Select" && standard != "YYY" && division != "Select" && studentcode == "YYY")
            {
                condition += "and b.Class_name='" + standard + "'";
            }
            if (division != "Select" && division != "SELECT")
            {
                condition += "and b.division='" + division + "'";
            }
            if (studentcode != "YYY" && studentcode != "yyy")
            {
                condition += "and a.student_Code ='" + studentcode + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (isupdate == "1")
            {
                insertstatement = string.Format(@"SELECT 
  Applicant_type as StudentCode,
    (b.SurName + ' ' + b.name + ' ' + b.Father_Name) AS name, 
    b.Class_name,
    b.Division,
    b.Roll_Number,
    ISNULL(a.dues_amount, 0) AS dues_amount
FROM 
    tbladmissionfeemaster b
 left JOIN 
    tblpriviousdues a ON CONVERT(VARCHAR, a.Student_Code) = b.Applicant_type
WHERE  
    ISNULL(b.IsCancelled, 0) != 1
    AND b.Acadmic_Year = {0}
    AND b.batch_code = '{1}'
    AND b.Class_name = '{2}'
    AND b.division = '{3}'
    and b.Batch_Code in ({4})
    AND (
        a.student_Code IS NULL OR 
        a.student_Code NOT IN (
            SELECT student_Code 
            FROM tblpriviousdues 
            WHERE dues_amount IS NOT NULL
            AND student_Code IS NOT NULL
        )
    )
ORDER BY 
    b.Roll_Number;", HttpContext.Current.Session["year"], batch, standard, division, BatchCodeList);
            }
            else

            {
                insertstatement = string.Format(@"SELECT 
  Applicant_type as StudentCode,
    (b.SurName + ' ' + b.name + ' ' + b.Father_Name) AS name, 
    b.Class_name,
    b.Division,
    b.Roll_Number,
    ISNULL(a.dues_amount, 0) AS dues_amount
FROM 
    tbladmissionfeemaster b
 JOIN 
    tblpriviousdues a ON CONVERT(VARCHAR, a.Student_Code) = b.Applicant_type 
AND b.Acadmic_Year = {0}
    AND b.batch_code = '{1}'
    AND b.Class_name = '{2}'
    AND b.division = '{3}'
  and b.Batch_Code in ({4})
and student_code in (select student_code  from tblpriviousdues where dues_amount is not null ) order by b.roll_number;", HttpContext.Current.Session["year"], batch, standard, division,BatchCodeList);


            }
            DataTable datamission = operation.GetTable4Command(insertstatement);
            if (datamission.Rows.Count > 0)
            {


                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.Status = Convert.ToString(dt["Class_name"]);
                    business.Division = Convert.ToString(dt["Division"]);
                    business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);
                    business.StudentCode = Convert.ToString(dt["StudentCode"]);
                    business.Name = Convert.ToString(dt["name"]);
                    business.Date = ((Convert.ToString(dt["dues_amount"])) == "NULL" ? "" : (Convert.ToString(dt["dues_amount"])));

                    ilist.Add(business);
                }
            }
        }

        catch (Exception ex)
        {


        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "";
        if (ilist == null || ilist.Count < 6)
            return "Invalid input list";

        try
        {
            string date = ilist[3].Trim();
            string duesAmount;
    

            OperationClass operationclass = new OperationClass();
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operationclass.AcadmicYear();

            int studentCode = Convert.ToInt32(ilist[5]);
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            string query;

            query = string.Format(@"if exists (select * from tblpriviousdues where student_Code={0})
Begin
update tblpriviousdues set dues_amount='{1}' select 'Data Updated' msss
End
else
begin
INSERT INTO tblpriviousdues (student_Code,dues_amount) VALUES ({0},'{1}')
Select 'Data Updated' mss
end
", ilist[5],ilist[3]);
            string result = operationclass.ExecuteScalar4Command(query); 

            
        }
        catch (Exception ex)
        {
            strResult = null;
        }

        return strResult;
    }
}
