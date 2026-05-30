using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Document_HSCTopperDocument : System.Web.UI.Page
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
    public static List<BusinessEntities> GetHSCDetails(string Standard)
    {
        OperationClass operation = new OperationClass(); DataTable dtaclo = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string Statement = "", Condition1 = "", Condition = "";
            DataTable dtadmin = new DataTable(); DataTable data = new DataTable();
            DataTable ddt1 = new DataTable();
            DataTable dtmain = new DataTable();
            DataView dvstudentwise = new DataView();
            if (Standard.ToLower() != "select" && Standard != "0")
            {
                Condition += " and a.class_name='" + Standard + "'";
                Condition1 += " and f.class_name='" + Standard + "'";
            }

            //            select distinct a.student_code,a.outof,a.Total,a.Division,a.student_Name,
            //b.res_address, isnull(b.Self_Moblie_Number,0) 'Self_Mobile',isnull(b.Mother_Mobile_Number,0) 'Mother_Mobile',isnull(b.Father_Mobile_number,0) 'Father_Mobile',
            //cnt=round((convert(float,a.Total)/convert(float,a.outof))*100,2 )
            //from tblsscmarksentry a,tblstudentmaster b,tbladmissionfeemaster c
            //where a.Acadmic_year=6 and a.student_code=b.Student_Code and CONVERT(varchar,a.student_code)=Applicant_type  and a.Acadmic_year=c.Acadmic_Year and 
            //((convert(float,a.Total)/convert(float,a.outof))*100)>60 order by a.total desc


            Statement = string.Format(@"select distinct a.student_code,a.outof,a.Total,a.Division,a.student_name,
b.res_address, isnull(b.Self_Moblie_Number,0) 'Self_Mobile',isnull(b.Mother_Mobile_Number,0) 'Mother_Mobile',isnull(b.Father_Mobile_number,0) 'Father_Mobile',
percentage=round((convert(float,a.Total)/convert(float,a.outof))*100,2)
from tblhscmarksentry a,tblstudentmaster b,tbladmissionfeemaster c
where a.Acadmic_year={0} and a.student_code=b.Student_Code and CONVERT(varchar,a.student_code)=Applicant_type {1} and a.Acadmic_year=c.Acadmic_Year and 
((convert(float,a.Total)/convert(float,a.outof))*100) > 60 order by a.total desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Condition);


            //            Statement = string.Format(@"select distinct Applicant_no,TotalMarks,StudentTotalMrks,c.Division,UPPER(LTRIM(rtrim(b.SurName))+' '+LTRIM(rtrim(b.Name))+' '+LTRIM(rtrim(b.Father_Name))) Name,
            //res_address, isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father_Mobile',
            //cnt=(convert(float,StudentTotalMrks)/convert(float,TotalMarks))*100 
            //from tblssctopper a,tblstudentmaster b,tbladmissionfeemaster c
            //where a.Acadmic_year={0} and a.Applicant_no=b.Student_Code and CONVERT(varchar,Applicant_no)=Applicant_type {1} and a.Acadmic_year=c.Acadmic_Year and class=class_name and
            //((convert(float,StudentTotalMrks)/convert(float,TotalMarks))*100) > 90", Convert.ToInt32(HttpContext.Current.Session["year"]), Condition);
            DataTable dta = operation.GetTable4Command(Statement);
            //HttpContext.Current.Session["dt"] = dta.DefaultView.ToTable(true, "Applicant_no", "Name", "Division", "TotalMarks", "StudentTotalMrks", "cnt", "res_address", "Self_Mobile", "Mother_Mobile", "Father_Mobile");
            if (dta.Rows.Count > 0)
            {
                dtadmin.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("SR No."),new DataColumn("Name"),new DataColumn("Division"),//2
                    new DataColumn("TotalMarks"),new DataColumn("StudentTotalMrks"),//4
                    new DataColumn("cnt"),new DataColumn("res_address"),//6
                    new DataColumn("Father_Mobile"),new DataColumn("Applicant_no"),//8
                   new DataColumn("Self_Mobile"),new DataColumn("Mother_Mobile"),//10
                });

                DataView dvfilter = new DataView(dta);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "student_code", "Division", "student_name");
                foreach (DataRow rows in dt.Rows)
                {
                    dvstudentwise = new DataView(dta, " student_code='" + Convert.ToString(rows["student_code"]) + "' ", "Division", DataViewRowState.OriginalRows);

                    DataTable dtmks = operation.GetTable4Command(string.Format(@"select distinct Student_Code from tblHSCStudentEntry 
                                where (Remark='f' or Remark='A') and Student_Code={0} and acadmic_year={1}",
                                                         Convert.ToString(rows["student_code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                    DataRow row1 = dtadmin.NewRow();
                    if (dtmks.Rows.Count == 0)
                    {
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row1[0] = counts++; row1[1] = rr["student_Name"];
                            row1[2] = rr["Division"]; row1[3] = rr["outof"]; row1[4] = rr["Total"];
                            row1[5] = rr["percentage"]; row1[6] = rr["res_address"]; row1[7] = rr["Father_Mobile"];
                            row1[8] = rr["student_code"]; row1[9] = rr["Self_Mobile"]; row1[10] = rr["Mother_Mobile"];
                        }
                        dtadmin.Rows.Add(row1);
                    }
                    HttpContext.Current.Session["dt"] = dtadmin;
                }

                foreach (DataRow row in dtadmin.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Applicant_no"]);
                    business.Division = Convert.ToString(row["Division"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.Total1 = Convert.ToInt32(row["TotalMarks"]);
                    business.Total2 = Convert.ToInt32(row["StudentTotalMrks"]);
                    business.LateFee = decimal.Round(Convert.ToDecimal(row["cnt"]), 2, MidpointRounding.AwayFromZero);
                    business.Address = Convert.ToString(row["res_address"]);
                    string sph = "", fph = "", mph = "", call = "";
                    if (row["Self_Mobile"] != null || row["Self_Mobile"] != "0")
                        if (Convert.ToString(row["Self_Mobile"]).Length > 9)
                            sph = Convert.ToString(row["Self_Mobile"]);
                    if (row["Father_Mobile"] != null || row["Father_Mobile"] != "0")
                        if (Convert.ToString(row["Father_Mobile"]).Length > 9)
                            fph = Convert.ToString(row["Father_Mobile"]);
                    if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
                        if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
                            mph = Convert.ToString(row["Mother_Mobile"]);
                    if (sph != "")
                        call = (sph).Trim();
                    else if (sph == "" && fph != "")
                        call = fph.Trim();
                    else if (fph == "" && mph != "" && sph == "")
                        call = mph.Trim();

                    business.FatherMobile = call;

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
    public static List<BusinessEntities> getstandard(string section)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Class_Name from tblclassmaster where batchcode='{0}' and acadmic_year={1} and class_name like '12%'", section, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    //business.Class = Convert.ToInt32(rows["class_id"]);
                    //business.Division = Convert.ToString(rows["division"]).ToUpper();
                    //business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetDivision(string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where Class_Name='{0}' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
}