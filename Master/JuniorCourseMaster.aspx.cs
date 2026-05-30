using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Master_JuniorCourseMaster : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }




    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourse(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'prim%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateCourseDetails(List<string> ilist)
      {
        OperationClass operation=new OperationClass();
        string strResult = "";
        try
        {
            string Section = operation.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblbatchmaster where  Acadmic_Year={1}  and batch_for=(rtrim(ltrim('{0}')))", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string insertstatement = ""; int Exam = 0;
            
            for (int i = 3; i < 12; i++)
            {
                string Min = "0", Max = "0";
                string subjectCode = ilist[1].ToUpper().Trim();
                string title = ilist[2].ToUpper().Trim();
                Int32 Isrule = Convert.ToInt32(ilist[14] == "" ? "0" : ilist[14] == "null" ? "0" : ilist[14]);

                if (i == 3 || i == 5 || i == 7 || i == 9 || i == 11)
                {
                    Min = Convert.ToString(ilist[i] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[i]);
                    Max = Convert.ToString(ilist[i+1] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[i+1]);

                    if (ilist[13] == "1")
                    {

                        insertstatement = string.Format(@"if not exists(select * from tblJRcoursemaster where rtrim(ltrim(LOWER(subjectCode)))='{3}' and rtrim(ltrim(LOWER(acadmic_year)))={8} and Semester={2} and Section='{0}' and exam={5} and BatchCode='{1}')
begin
insert into tblJRcoursemaster(
Section,
BatchCode,
Semester,
subjectCode,
Title,
Exam,
MinMarks,
MaxMarks,
acadmic_year,
created_on,
created_by,isrule)
values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}',{8},getDate(),{9},{10})
select @@IDENTITY
end else begin select -2 end", Section, ilist[0].ToString().Trim().ToUpper(), 0, subjectCode, title, i,
                                     Min, Max, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Isrule);

                        strResult = operation.ExecuteScalar4Command(insertstatement);
                    }
                    else if (ilist[13] == "2")
                    {
//                        insertstatement = string.Format(@"if exists(select * from tblJRcoursemaster where rtrim(ltrim(LOWER(subjectCode)))='{3}' and rtrim(ltrim(LOWER(acadmic_year)))={8} and Semester={2} and Section='{0}' and exam={5} and BatchCode='{1}')
//begin
//update tblJRcoursemaster set
//Section='{0}',
//BatchCode='{1}',
//Semester='{2}',
//subjectCode='{3}',
//Title='{4}',
//Exam='{5}',
//MinMarks='{6}',
//MaxMarks='{7}',
//acadmic_year='{8}',
//modified_on=getDate(),
//modified_by='{9}',
//isrule={10}
//where rtrim(ltrim(LOWER(subjectCode)))='{3}' and rtrim(ltrim(LOWER(acadmic_year)))={8} and Semester={2} and Section='{0}' and exam={5} and BatchCode='{1}'
//select 200
//end else begin select -200 end", Section, ilist[0].ToString().Trim().ToUpper(), 0, subjectCode, title, i,
//                               Min, Max, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Isrule);
                        insertstatement = string.Format(@"if not exists(select * from tblJRcoursemaster where rtrim(ltrim(LOWER(subjectCode)))='{3}' and rtrim(ltrim(LOWER(acadmic_year)))={8} and Semester={2} and Section='{0}' and exam={5} and BatchCode='{1}')
begin
insert into tblJRcoursemaster(
Section,
BatchCode,
Semester,
subjectCode,
Title,
Exam,
MinMarks,
MaxMarks,
acadmic_year,
created_on,
created_by,isrule)
values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}',{8},getDate(),{9},{10})
select 200
end else begin UPDATE  tblJRcoursemaster set
Section='{0}',
BatchCode='{1}',
Semester='{2}',
subjectCode='{3}',
Title='{4}',
Exam='{5}',
MinMarks='{6}',
MaxMarks='{7}',
acadmic_year='{8}',
modified_on=getDate(),
modified_by='{9}',
isrule={10}
where rtrim(ltrim(LOWER(subjectCode)))='{3}' and rtrim(ltrim(LOWER(acadmic_year)))={8} and Semester={2} and Section='{0}' and exam={5} and BatchCode='{1}'
 select 200 end", Section, ilist[0].ToString().Trim().ToUpper(), 0, subjectCode, title, i,
                               Min, Max, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Isrule);

                        strResult = operation.ExecuteScalar4Command(insertstatement);
                    }


                }              
            }
        }
        catch (Exception acc)
        { 
        }
        return strResult;
    }




    [WebMethod]
    public static List<BusinessEntities> GetExistingCourseDetails(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            //string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct batch_id from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}", strclass.Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));

            //string sql = "";
            //sql = string.Format("select a.*,batchCode from tblcoursemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.batch_id={0}  and exam=5 and a.Acadmic_Year={1} select a.*,batchCode from tblcoursemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.batch_id={0}  and exam=6  and a.Acadmic_Year={1} select a.*,batchCode from tblcoursemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.batch_id={0}  and exam=7  and a.Acadmic_Year={1} select a.*,batchCode from tblcoursemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.batch_id={0}  and exam=8  and a.Acadmic_Year={1} select a.*,batchCode from tblcoursemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.batch_id={0}  and exam=9  and a.Acadmic_Year={1}", batchID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select * from tblJRcoursemaster where BatchCode='{0}' and exam=3 and Acadmic_Year={1}
            select * from tblJRcoursemaster where BatchCode='{0}' and exam=5 and Acadmic_Year={1}
            select * from tblJRcoursemaster where BatchCode='{0}' and exam=7 and Acadmic_Year={1}
            select * from tblJRcoursemaster where BatchCode='{0}' and exam=9 and Acadmic_Year={1}
            select * from tblJRcoursemaster where BatchCode='{0}' and exam=11 and Acadmic_Year={1}", strclass, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataSet ds = opration.GetDataSet4Command(sql);
            if (ds.Tables.Count > 0)
            {
                DataTable dtColumns = new DataTable();
                dtColumns.Columns.AddRange(new DataColumn[] { 
                    new DataColumn("subjectCode"), 
                    new DataColumn("Title"), 
                    new DataColumn("FirstUnitMin"), 
                    new DataColumn("FirstUnitMax"), 
                    new DataColumn("FirstSemesterMin"), 
                    new DataColumn("FirstSemesterMax"),
                    new DataColumn("SecondUnitMin"), 
                    new DataColumn("SecondUnitMax"), 
                    new DataColumn("SecondSemesterMin"), 
                    new DataColumn("SecondSemesterMax"),
                    new DataColumn("PracticalMin"),
                    new DataColumn("PracticalMax"),
                    new DataColumn("Isrule")});

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dtrow = dtColumns.NewRow();

                    dtrow[0] = Convert.ToString(ds.Tables[0].Rows[i]["subjectCode"]);
                    dtrow[1] = Convert.ToString(ds.Tables[0].Rows[i]["Title"]);

                    dtrow[2] = Convert.ToString(ds.Tables[0].Rows[i]["minmarks"]);
                    dtrow[3] = Convert.ToString(ds.Tables[0].Rows[i]["maxmarks"]);


                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        DataView dvsemester = new DataView(ds.Tables[1], "subjectcode='" + Convert.ToString(ds.Tables[0].Rows[i]["subjectCode"]) + "'", "", DataViewRowState.CurrentRows);
                        if (dvsemester.Count > 0)
                        {
                            dtrow[4] = Convert.ToString(dvsemester[0]["minmarks"]);
                            dtrow[5] = Convert.ToString(dvsemester[0]["maxmarks"]);
                        }
                        else
                        {
                            dtrow[4] = 0;
                            dtrow[5] = 0;
                        }
                    }
                    else
                    {
                        dtrow[4] = 0;
                        dtrow[5] = 0;
                    }
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        DataView dvpractical = new DataView(ds.Tables[2], "subjectcode='" + Convert.ToString(ds.Tables[0].Rows[i]["subjectCode"]) + "'", "", DataViewRowState.CurrentRows);
                        if (dvpractical.Count > 0)
                        {
                            dtrow[6] = Convert.ToString(dvpractical[0]["minmarks"]);
                            dtrow[7] = Convert.ToString(dvpractical[0]["maxmarks"]);
                        }
                        else
                        {
                            dtrow[6] = 0;
                            dtrow[7] = 0;
                        }
                    }
                    else
                    {
                        dtrow[6] = 0;
                        dtrow[7] = 0;
                    }
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        DataView dvpractical = new DataView(ds.Tables[3], "subjectcode='" + Convert.ToString(ds.Tables[0].Rows[i]["subjectCode"]) + "'", "", DataViewRowState.CurrentRows);
                        if (dvpractical.Count > 0)
                        {
                            dtrow[8] = Convert.ToString(dvpractical[0]["minmarks"]);
                            dtrow[9] = Convert.ToString(dvpractical[0]["maxmarks"]);
                        }
                        else
                        {
                            dtrow[8] = 0;
                            dtrow[9] = 0;
                        }
                    }
                    else
                    {
                        dtrow[8] = 0;
                        dtrow[9] = 0;
                    }
                    if (ds.Tables[4].Rows.Count > 0)
                    {
                        DataView dvpractical = new DataView(ds.Tables[4], "subjectcode='" + Convert.ToString(ds.Tables[0].Rows[i]["subjectCode"]) + "'", "", DataViewRowState.CurrentRows);
                        if (dvpractical.Count > 0)
                        {
                            dtrow[10] = Convert.ToString(dvpractical[0]["minmarks"]);
                            dtrow[11] = Convert.ToString(dvpractical[0]["maxmarks"]);
                        }
                        else
                        {
                            dtrow[10] = 0;
                            dtrow[11] = 0;
                        }
                    }
                    else
                    {
                        dtrow[10] = 0;
                        dtrow[11] = 0;
                    }
                 
                  
                    dtrow[12] = Convert.ToBoolean(Convert.ToString(ds.Tables[0].Rows[i]["isrule"]) == "" ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i]["isrule"]));
                    dtColumns.Rows.Add(dtrow);
                  
                }
                foreach (DataRow row in dtColumns.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.SubjectCode = Convert.ToString(row["subjectCode"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["subjectCode"]).ToUpper();
                    bussiness.Title = Convert.ToString(row["Title"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Title"]).ToUpper();
                   
                    bussiness.FirstUnitMin = Convert.ToString(row["FirstUnitMin"]).ToUpper();
                    bussiness.FirstUnitMax = Convert.ToString(row["FirstUnitMax"]).ToUpper();

                    bussiness.FirstSemesterMin = Convert.ToString(row["FirstSemesterMin"]).ToUpper();
                    bussiness.FirstSemesterMax = Convert.ToString(row["FirstSemesterMax"]).ToUpper();

                    bussiness.SecondUnitMin = Convert.ToString(row["SecondUnitMin"]).ToUpper();
                    bussiness.SecondUnitMax = Convert.ToString(row["SecondUnitMax"]).ToUpper();

                    bussiness.SecondSemesterMin = Convert.ToString(row["SecondSemesterMin"]).ToUpper();
                    bussiness.SecondSemesterMax = Convert.ToString(row["SecondSemesterMax"]).ToUpper();

                    bussiness.PracticalMin = Convert.ToString(row["PracticalMin"]).ToUpper();
                    bussiness.PracticalMax = Convert.ToString(row["PracticalMax"]).ToUpper();
                    bussiness.Isrule = Convert.ToBoolean(row["isrule"]);
                   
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
    public static string CheckForNew(string strclass)
    {
        OperationClass operation=new OperationClass();
        string strResult = "True";
        try
        {
            string sql = string.Format(@"select * from tblJRcoursemaster where BatchCode='{0}' and Acadmic_Year={1}",
            strclass, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                strResult="False";
            }
        }
        catch(Exception acc)
        {
        }
        return strResult;
    }
    





}