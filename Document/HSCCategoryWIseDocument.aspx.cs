using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;

public partial class Document_HSCCategoryWIseDocument : System.Web.UI.Page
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
            if (Standard.ToLower() != "select" && Standard != "0")
            {
                Condition += " and class_name='" + Standard + "'";
                Condition1 += " and f.class_name='" + Standard + "'";
            }
            //if (Division.ToLower() != "select" && Division != "0")
            //{
            //    Condition += " and Division='" + Division + "'";
            //    Condition1 += " and f.Division='" + Division + "'";
            //}
            Statement = string.Format(@"Select distinct upper(Category) Category,Gender,case when Gender='male' then COUNT(Gender) when Gender='female' 
then COUNT(Gender) end 'CountGender',case when Gender='male' then '1' when Gender='female' then '2' end 'Gendertype',
TotalGender=(select COUNT(gender) from tblstudentmaster c,tbladmissionfeemaster f where a.Category=c.Category and a.Acadmic_year=c.Acadmic_year and ISNULL(c.Category,'')!='' and f.Applicant_type=CONVERT(varchar,c.Student_Code) and f.acadmic_year={0} {2})
From tblstudentmaster a,tbladmissionfeemaster b where Applicant_type=CONVERT(varchar,Student_Code) and b.Acadmic_Year={0} and ISNULL(a.Category,'')!='' {1}
Group by Category,a.Acadmic_year,gender", Convert.ToInt32(HttpContext.Current.Session["year"]), Condition, Condition1);

            DataTable dta = operation.GetTable4Command(Statement);
            DataView dtv = new DataView(dta);
            dtaclo.Columns.AddRange(new DataColumn[]
    {
    new DataColumn("Sr No"),new DataColumn("Category"),new DataColumn("Boys_A"),new DataColumn("Girls_A"),new DataColumn("Total_A"),
                            new DataColumn("Boys_P"),new DataColumn("Girls_P"),new DataColumn("Total_P"),
    });
            DataTable dt = dtv.ToTable(true, "Category", "TotalGender");

            DataTable dtgen = dtv.ToTable(true, "Gendertype");
            int i = 1;
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    DataView dvcategorywise = new DataView(dta, "Category='" + Convert.ToString(row["Category"]) + "'", "TotalGender", DataViewRowState.OriginalRows);
                    DataRow row1 = dtaclo.NewRow();
                    row1[5] = 0; row1[6] = 0;
                    foreach (DataRow rows in dvcategorywise.ToTable().Rows)
                    {
                        row1[0] = i++;
                        row1[1] = row["Category"];
                        row1[4] = row["TotalGender"];

                        if (Convert.ToInt32(rows["Gendertype"]) == 1)
                            row1[2] = rows["CountGender"];
                        else if (Convert.ToInt32(rows["Gendertype"]) == 2)
                            row1[3] = rows["CountGender"];

                        DataTable dttotal = operation.GetTable4Command(string.Format(@"select distinct a.Student_Code from tblHSCStudentEntry a,tblstudentmaster b 
where a.Student_Code=b.Student_Code and ltrim(rtrim(Remark))='f' and Category='{0}' and a.acadmic_year={1} and gender='{2}'", Convert.ToString(rows["Category"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["Gender"])));

                        if (dttotal.Rows.Count > 0)
                        {
                            Int32 total = Convert.ToInt32(dttotal.Rows.Count);
                            if (Convert.ToInt32(rows["Gendertype"]) == 1)
                                row1[5] = Convert.ToInt32(rows["CountGender"]) - Convert.ToInt32(total);
                            else if (Convert.ToInt32(rows["Gendertype"]) == 2)
                                row1[6] = Convert.ToInt32(rows["CountGender"]) - Convert.ToInt32(total);
                        }
                        else
                        {
                            if (Convert.ToInt32(rows["Gendertype"]) == 1)
                                row1[5] = rows["CountGender"];
                            else if (Convert.ToInt32(rows["Gendertype"]) == 2)
                                row1[6] = rows["CountGender"];
                        }
                        row1[7] = Convert.ToInt32(row1[5]) + Convert.ToInt32(row1[6]);
                    }
                    dtaclo.Rows.Add(row1);
                }
                if (dtaclo.Rows.Count > 0)
                {
                    foreach (DataRow rqw in dtaclo.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();

                        business.num = Convert.ToInt32(rqw["Sr No"]);
                        business.Category = Convert.ToString(rqw["Category"]);

                        business.GirlCategory1 = Convert.ToInt32(rqw["Girls_A"] == DBNull.Value ? 0 : rqw["Girls_A"]);
                        business.BoyCategory1 = Convert.ToInt32(rqw["Boys_A"] == DBNull.Value ? 0 : rqw["Boys_A"]);
                        business.RollNumber = Convert.ToInt32(rqw["Total_A"] == DBNull.Value ? 0 : rqw["Total_A"]);

                        business.GirlCategory2 = Convert.ToInt32(rqw["Girls_P"] == DBNull.Value ? 0 : rqw["Girls_P"]);
                        business.BoyCategory2 = Convert.ToInt32(rqw["Boys_P"] == DBNull.Value ? 0 : rqw["Boys_P"]);
                        business.RollNumber1 = Convert.ToInt32(rqw["Total_P"] == DBNull.Value ? 0 : rqw["Total_P"]);

                        ilist.Add(business);
                    }
                }
                HttpContext.Current.Session["dt"] = dtaclo;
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