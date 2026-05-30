using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;

public partial class Document_BoardResult : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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

    //Commented NK
//    [WebMethod]
//    public static List<BusinessEntities> GetResult(string Standard)
//    {
//        OperationClass opra = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        string Statement = "", P = "", F = "", A = "", T = "";
//        DataTable dtadmin = new DataTable();
//        DataTable dtResult = new DataTable();
//        try
//        {
////            Statement = string.Format(@"select distinct  Title,subjectCode,c.division from tblcoursemaster a,tblSSSCStudentEntry b,tblclassmaster c
////where b.class_name='{1}' and a.subjectCode=b.subjectid and a.class_name=b.Class_name and a.class_name=c.Class_Name and b.Division=c.division and a.acadmic_year=c.Acadmic_year and
////a.acadmic_year=b.Acadmic_year and Semester=3 and a.acadmic_year={0} group by c.Division,subjectCode,Title,subjectCode,Title", Convert.ToInt32(HttpContext.Current.Session["year"]), Standard);

//            Statement = string.Format(@"select Student_Code,Class_name,Division,Remark from tblSSSCStudentEntry where Acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]), Standard);

//            dtadmin = opra.GetTable4Command(Statement);
//            DataView dtv = new DataView(dtadmin);
//            dtResult.Columns.AddRange(new DataColumn[]
//                {
//                   new DataColumn("Div"),new DataColumn("Total_Stu"),
//                   new DataColumn("Paper1"),new DataColumn("Paper1P"),new DataColumn("Paper1F"),new DataColumn("Paper1A"),new DataColumn("Paper1T"),//6
//                   //new DataColumn("Paper2"),new DataColumn("Paper2P"),new DataColumn("Paper2F"),new DataColumn("Paper2A"),new DataColumn("Paper2T"),//11
//                   //new DataColumn("Paper3"),new DataColumn("Paper3P"),new DataColumn("Paper3F"),new DataColumn("Paper3A"),new DataColumn("Paper3T"),//16
//                   //new DataColumn("Paper4"),new DataColumn("Paper4P"),new DataColumn("Paper4F"),new DataColumn("Paper4A"),new DataColumn("Paper4T"),//21
//                   //new DataColumn("Paper5"),new DataColumn("Paper5P"),new DataColumn("Paper5F"),new DataColumn("Paper5A"),new DataColumn("Paper5T"),//26
//                   //new DataColumn("Paper6"),new DataColumn("Paper6P"),new DataColumn("Paper6F"),new DataColumn("Paper6A"),new DataColumn("Paper6T"),//31
//                   new DataColumn("Total_Pass"),new DataColumn("Percent"),new DataColumn("Sign"),//34
//                   //new DataColumn("Staff1"),new DataColumn("Staff2"),//36
//                   //new DataColumn("Staff3"),new DataColumn("Staff4"),//38
//                   //new DataColumn("Staff5"),new DataColumn("Staff6"),//40
//                });
//            DataTable dtdivision = dtv.ToTable(true, "division", "Remark", "Student_Code");
//            //DataTable dtsubject = dtv.ToTable(true, "Title", "subjectCode");
          
//            string cnts = "", status = "";
//            for (int y = 0; y < dtdivision.Rows.Count; y++)
//            {
//                int x = 0, Pass = 0 ,Fail = 0 , Absent = 0 , Total = 0 ;
//                DataRow row1 = dtResult.NewRow();

//                foreach (DataRow rows in dtdivision.Rows)
//                {
//                    row1[0] = "X" + " " + Convert.ToString(dtdivision.Rows[y]["division"]).ToUpper();

//                    cnts = opra.ExecuteScalar4Command(string.Format(@"select distinct counts=(select COUNT(c.Student_Code) 
//from tblSSSCStudentEntry b ,tblstudentmaster c
//where b.Student_Code=c.Student_Code) 
//from tblSSSCStudentEntry a where Acadmic_year={0} and Division='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dtdivision.Rows[y]["division"])));

//                    row1[1] = Convert.ToInt32(cnts == "" ? "0" : cnts);

//                    if (x < 2)
//                        x++;
//                    if (dtdivision.Rows.Count > 0)
//                        //  status = Convert.ToString(Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "1" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "1" ? "Mr." : Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "2" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "2" ? "Mrs." : Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "2" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "1" ? "Mr." : Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "1" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "2" ? "Ms." : staff.Rows[0]["status"]).ToString();

//                        if (x == 1)
//                        {
//                            row1[3] = Convert.ToString(rows["Remark"]);
//                            if (dtdivision.Rows.Count > 0)
//                                row1[0] = status + " " + dtdivision.Rows[0]["Remark"];
//                            else
//                                row1[0] = "";
//                        }
//                        else if (x == 2)
//                        {
//                            row1[7] = Convert.ToString(rows["Remark"]);
//                            if (dtdivision.Rows.Count > 0)
//                                row1[36] = status + " " + dtdivision.Rows[0]["Remark"];
//                            else
//                                row1[36] = "";
//                        }
//                        else if (x == 3)
//                        {
//                            row1[12] = Convert.ToString(rows["division"]);
//                            if (dtdivision.Rows.Count > 0)
//                                row1[37] = status + " " + dtdivision.Rows[0]["division"];
//                            else
//                                row1[37] = "";
//                        }
//                        else if (x == 4)
//                        {
//                            row1[17] = Convert.ToString(rows["division"]);
//                            if (dtdivision.Rows.Count > 0)
//                                row1[38] = status + " " + dtdivision.Rows[0]["division"];
//                            else
//                                row1[38] = "";
//                        }
//                        else if (x == 5)
//                        {
//                            row1[22] = Convert.ToString(rows["division"]);
//                            if (dtdivision.Rows.Count > 0)
//                                row1[39] = status + " " + dtdivision.Rows[0]["division"];
//                            else
//                                row1[39] = "";
//                        }
//                        else if (x == 6)
//                        {
//                            row1[27] = Convert.ToString(rows["division"]);
//                            if (dtdivision.Rows.Count > 0)
//                                row1[40] = status + " " + dtdivision.Rows[0]["division"];
//                            else
//                                row1[40] = "";
//                        }    

//                //  old
//               // foreach (DataRow rows in dtsubject.Rows)
//              //  {
//                    //DataView dvsubjectwise = new DataView(dtadmin, "Title='" + Convert.ToString(rows[0]) + "'", "subjectCode", DataViewRowState.CurrentRows);
//                    //DataTable dtsubwisemew = dvsubjectwise.ToTable();

//                    //row1[0] = "X" + " " + Convert.ToString(dtdivision.Rows[y]["division"]).ToUpper();

////                    cnts = opra.ExecuteScalar4Command(string.Format(@"select distinct counts=(select COUNT(c.Student_Code) from tblSSSCStudentEntry b ,tblstudentmaster c
////where b.Student_Code=c.Student_Code and a.SubjectId=b.SubjectId and b.Division=a.Division) 
////from tblSSSCStudentEntry a where Acadmic_year={0} and Division='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dtdivision.Rows[y]["division"])));
////                    cnts = opra.ExecuteScalar4Command(string.Format(@"select distinct counts=(select COUNT(c.Student_Code) 
////from tblSSSCStudentEntry b ,tblstudentmaster c
////where b.Student_Code=c.Student_Code) 
////from tblSSSCStudentEntry a where Acadmic_year={0} and Division='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dtdivision.Rows[y]["division"])));

////                    row1[1] = Convert.ToInt32(cnts == "" ? "0" : cnts);

////   old                 DataTable staff = opra.GetTable4Command(string.Format(@"select distinct upper(ltrim(rtrim(Surname))+' '+ltrim(rtrim(Teacher_Name))) 'Name',status,Gender
////from tblTeacherSubjectEntry a,tblTeacherMaster b,tblcoursemaster c
////where a.TeacherCode=b.Teacher_Code and c.subjectCode=a.SubjectCode and a.SubjectCode={2} and a.Acadamic_Year=c.acadmic_year and Division='{3}' and c.acadmic_year={1} and a.Class_Name=c.class_name and
////a.Class_Name='{0}'", Standard, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));

//                    //                    DataTable staff = opra.GetTable4Command(string.Format(@"select distinct upper(ltrim(rtrim(b.Teacher_Name))) 'Name',b.maritalstatus ,Gender
////from tblTeacherSubjectEntry a,tblTeacherMaster b,tblcoursemaster c
////where a.TeacherCode=b.Teacher_Code and a.SubjectCode={2} and a.Acadamic_Year=c.acadmic_year and Division='{3}' and c.acadmic_year={1} and a.Class_Name=c.class_name and
////a.Class_Name='{0}'", Standard, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                    //if (x < 6)
//                    //    x++;
//                    //if (staff.Rows.Count > 0)
//                    //  //  status = Convert.ToString(Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "1" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "1" ? "Mr." : Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "2" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "2" ? "Mrs." : Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "2" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "1" ? "Mr." : Convert.ToInt32(staff.Rows[0]["status"]).ToString() == "1" && Convert.ToInt32(staff.Rows[0]["Gender"]).ToString() == "2" ? "Ms." : staff.Rows[0]["status"]).ToString();

//                    //if (x == 1)
//                    //{
//                    //    row1[2] = Convert.ToString(rows["Title"]);
//                    //    if (staff.Rows.Count > 0)
//                    //        row1[35] = status + " " + staff.Rows[0]["Name"];
//                    //    else
//                    //        row1[35] = "";
//                    //}
//                    //else if (x == 2)
//                    //{
//                    //    row1[7] = Convert.ToString(rows["Title"]);
//                    //    if (staff.Rows.Count > 0)
//                    //        row1[36] = status + " " + staff.Rows[0]["Name"];
//                    //    else
//                    //        row1[36] = "";
//                    //}
//                    //else if (x == 3)
//                    //{
//                    //    row1[12] = Convert.ToString(rows["Title"]);
//                    //    if (staff.Rows.Count > 0)
//                    //        row1[37] = status + " " + staff.Rows[0]["Name"];
//                    //    else
//                    //        row1[37] = "";
//                    //}
//                    //else if (x == 4)
//                    //{
//                    //    row1[17] = Convert.ToString(rows["Title"]);
//                    //    if (staff.Rows.Count > 0)
//                    //        row1[38] = status + " " + staff.Rows[0]["Name"];
//                    //    else
//                    //        row1[38] = "";
//                    //}
//                    //else if (x == 5)
//                    //{
//                    //    row1[22] = Convert.ToString(rows["Title"]);
//                    //    if (staff.Rows.Count > 0)
//                    //        row1[39] = status + " " + staff.Rows[0]["Name"];
//                    //    else
//                    //        row1[39] = "";
//                    //}
//                    //else if (x == 6)
//                    //{
//                    //    row1[27] = Convert.ToString(rows["Title"]);
//                    //    if (staff.Rows.Count > 0)
//                    //        row1[40] = status + " " + staff.Rows[0]["Name"];
//                    //    else
//                    //        row1[40] = "";
//                    //}    
//                    //for (int j = 1; j < 5; j++)
//                    for (int j = 0; j < dtdivision.Rows.Count; j++)
//                    {
//                        switch (j)
//                        {
//                            case 0:
//                                //P = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where SubjectId={1} and Acadmic_year={0} and lower(Remark)='p' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                P = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where Acadmic_year={0} and lower(Remark)='p' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                Pass += Convert.ToInt32(P);
//                                //if (x == 1)
//                                //    row1[3] = P;
//                                //else if (x == 2)
//                                //    row1[8] = P;
//                                //else if (x == 3)
//                                //    row1[13] = P;
//                                //else if (x == 4)
//                                //    row1[18] = P;
//                                //else if (x == 5)
//                                //    row1[23] = P;
//                                //else if (x == 6)
//                                //    row1[28] = P;
//                                break;
//                            case 1:
//                                //F = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where SubjectId={1} and Acadmic_year={0} and lower(Remark)='f' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                F = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where  Acadmic_year={0} and lower(Remark)='f' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                Fail += Convert.ToInt32(F);    
//                            //if (x == 1)
//                                //    row1[4] = F;
//                                //else if (x == 2)
//                                //    row1[9] = F;
//                                //else if (x == 3)
//                                //    row1[14] = F;
//                                //else if (x == 4)
//                                //    row1[19] = F;
//                                //else if (x == 5)
//                                //    row1[24] = F;
//                                //else if (x == 6)
//                                //    row1[29] = F;
//                                break;
//                            case 2:
//                                //A = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where SubjectId={1} and Acadmic_year={0} and lower(Remark)='a' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                A = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where Acadmic_year={0} and lower(Remark)='a' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                Absent += Convert.ToInt32(A);   
//                            //if (x == 1)
//                                //    row1[5] = A;
//                                //else if (x == 2)
//                                //    row1[10] = A;
//                                //else if (x == 3)
//                                //    row1[15] = A;
//                                //else if (x == 4)
//                                //    row1[20] = A;
//                                //else if (x == 5)
//                                //    row1[25] = A;
//                                //else if (x == 6)
//                                //    row1[30] = A;
//                                break;
//                            case 3:
//                                T = opra.ExecuteScalar4Command(string.Format(@"select COUNT(Student_Code) from tblSSSCStudentEntry where SubjectId={1} and Acadmic_year={0} and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rows["subjectCode"]), Convert.ToString(dtdivision.Rows[y]["division"])));
//                                Total += Convert.ToInt32(T);   
//                            //if (x == 1)
//                                //    row1[6] = T;
//                                //else if (x == 2)
//                                //    row1[11] = T;
//                                //else if (x == 3)
//                                //    row1[16] = T;
//                                //else if (x == 4)
//                                //    row1[21] = T;
//                                //else if (x == 5)
//                                //    row1[26] = T;
//                                //else if (x == 6)
//                                //    row1[31] = T;
//                                break;
//                        }
//                    }
//            }
//                    //decimal TotalPass=
//               //  old }
//                double asd = Convert.ToInt32(cnts);
//                double Avg = Pass / 6;
//                double Cnt = (Avg / asd) * 100;
//                row1[32] = Avg + "/" + asd;
//                row1[33] = Math.Round(Cnt, 2, MidpointRounding.AwayFromZero);

//                dtResult.Rows.Add(row1);
//            }
//            if (dtResult.Rows.Count > 0)
//            {
//                foreach (DataRow row in dtResult.Rows)
//                {
//                    BusinessEntities business = new BusinessEntities();

//                    business.strClass = Convert.ToString(row["Div"]);
//                    business.Total1 = Convert.ToInt32(row["Total_Stu"]);

//                    business.Paper1 = Convert.ToString(row["Paper1"] == DBNull.Value ? "" : row["Paper1"]);

//                    business.Paper1P = Convert.ToInt32(row["Paper1P"] == DBNull.Value ? "" : row["Paper1P"]);
//                    business.Paper1F = Convert.ToInt32(row["Paper1F"] == DBNull.Value ? "" : row["Paper1F"]);
//                    business.Paper1A = Convert.ToInt32(row["Paper1A"] == DBNull.Value ? "" : row["Paper1A"]);
//                    business.Paper1T = Convert.ToInt32(row["Paper1T"] == DBNull.Value ? "" : row["Paper1T"]);

//                    //business.Paper2 = Convert.ToString(row["Paper2"] == DBNull.Value ? "" : row["Paper2"]);

//                    //business.Paper2P = Convert.ToInt32(row["Paper2P"] == DBNull.Value ? "" : row["Paper2P"]);
//                    //business.Paper2F = Convert.ToInt32(row["Paper2F"] == DBNull.Value ? "" : row["Paper2F"]);
//                    //business.Paper2A = Convert.ToInt32(row["Paper2A"] == DBNull.Value ? "" : row["Paper2A"]);
//                    //business.Paper2T = Convert.ToInt32(row["Paper2T"] == DBNull.Value ? "" : row["Paper2T"]);

//                    //business.Paper3 = Convert.ToString(row["Paper3"] == DBNull.Value ? "" : row["Paper3"]);

//                    //business.Paper3P = Convert.ToInt32(row["Paper3P"] == DBNull.Value ? "" : row["Paper3P"]);
//                    //business.Paper3F = Convert.ToInt32(row["Paper3F"] == DBNull.Value ? "" : row["Paper3F"]);
//                    //business.Paper3A = Convert.ToInt32(row["Paper3A"] == DBNull.Value ? "" : row["Paper3A"]);
//                    //business.Paper3T = Convert.ToInt32(row["Paper3T"] == DBNull.Value ? "" : row["Paper3T"]);

//                    //business.Paper4 = Convert.ToString(row["Paper4"] == DBNull.Value ? "" : row["Paper4"]);

//                    //business.Paper4P = Convert.ToInt32(row["Paper4P"] == DBNull.Value ? "" : row["Paper4P"]);
//                    //business.Paper4F = Convert.ToInt32(row["Paper4F"] == DBNull.Value ? "" : row["Paper4F"]);
//                    //business.Paper4A = Convert.ToInt32(row["Paper4A"] == DBNull.Value ? "" : row["Paper4A"]);
//                    //business.Paper4T = Convert.ToInt32(row["Paper4T"] == DBNull.Value ? "" : row["Paper4T"]);

//                    //business.Paper5 = Convert.ToString(row["Paper5"] == DBNull.Value ? "" : row["Paper5"]);

//                    //business.Paper5P = Convert.ToInt32(row["Paper5P"] == DBNull.Value ? "" : row["Paper5P"]);
//                    //business.Paper5F = Convert.ToInt32(row["Paper5F"] == DBNull.Value ? "" : row["Paper5F"]);
//                    //business.Paper5A = Convert.ToInt32(row["Paper5A"] == DBNull.Value ? "" : row["Paper5A"]);
//                    //business.Paper5T = Convert.ToInt32(row["Paper5T"] == DBNull.Value ? "" : row["Paper5T"]);

//                    //business.Paper6 = Convert.ToString(row["Paper6"] == DBNull.Value ? "" : row["Paper6"]);

//                    //business.Paper6P = Convert.ToInt32(row["Paper6P"] == DBNull.Value ? "" : row["Paper6P"]);
//                    //business.Paper6F = Convert.ToInt32(row["Paper6F"] == DBNull.Value ? "" : row["Paper6F"]);
//                    //business.Paper6A = Convert.ToInt32(row["Paper6A"] == DBNull.Value ? "" : row["Paper6A"]);
//                    //business.Paper6T = Convert.ToInt32(row["Paper6T"] == DBNull.Value ? "" : row["Paper6T"]);

//                    business.Source = Convert.ToString(row["Total_Pass"]);
//                    business.GrandAdmission = Convert.ToDecimal(row["Percent"]);

//                    ilist.Add(business);
//                }
//                HttpContext.Current.Session["dts"] = dtResult;
//            }
//        }
//        catch (Exception es)
//        {

//        }
//        return ilist;
//    }


   
    [WebMethod]
    public static List<BusinessEntities> GetResult(string Standard)
    {
        OperationClass opra = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string Statement = "", P = "", F = "", A = "", T = "";
        DataTable dtadmin = new DataTable();
        DataTable dtResult = new DataTable();
        DataTable dtmain = new DataTable();
        string cnts = "";
        int Tpass = 0;

        try
        {
            Statement = string.Format(@"Select distinct Division from tblSSSCStudentEntry where Acadmic_year={0}",HttpContext.Current.Session["Year"]);
            DataTable dt = opra.GetTable4Command(Statement);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string selectStatement = string.Format(@"Select Division,
(Select Count(*) from  tblSSSCStudentEntry where Remark='P' and Division='{0}' and Acadmic_year='{1}')'Pass',
(Select Count(*) from  tblSSSCStudentEntry where Remark='F' and Division='{0}' and Acadmic_year='{1}')'Fail',
(Select Count(*) from  tblSSSCStudentEntry where Remark='A' and Division='{0}' and Acadmic_year='{1}')'Ab',
(select COUNT(*) from tblSSSCStudentEntry where Division='{0}' and Acadmic_year='{1}') 'Total',
(select COUNT(*) FROM tblSSSCStudentEntry where Acadmic_year='{1}' ) 'TOtalS'
from tblSSSCStudentEntry where Division='{0}' and Acadmic_year='{1}' group by division",
dt.Rows[i]["Division"],HttpContext.Current.Session["Year"]);

                    dtResult = opra.GetTable4Command(selectStatement);
                    dtmain.Merge(dtResult);

                }
            }
            Int32 tot1 = 0;
          

           

            if (dtmain.Rows.Count > 0)
            {
                for(int i=0;i<dtmain.Rows.Count;i++)
                {
                    tot1 += Convert.ToInt32(dtmain.Rows[i]["Pass"]);
                }
            }
         
            if (dtmain.Rows.Count > 0)
            {
                foreach (DataRow row in dtmain.Rows)

                {

                    string per = ""; string sign = ""; string TOT = "";
                    BusinessEntities buss = new BusinessEntities();
                    buss.Paper1 = Convert.ToString(row["Division"]);
                    buss.Paper1T = Convert.ToInt32(row["TOtalS"]);

                    buss.Paper1P = Convert.ToInt32(row["Pass"]);
                    buss.Paper1F = Convert.ToInt32(row["Fail"]);
                    buss.Paper1A = Convert.ToInt32(row["Ab"]);

                    buss.Paper3A = Convert.ToInt32(row["Total"]);

                    //buss.Paper3 = tot1;
                    buss.Grade4 = per;
                   buss.TotalCheque =sign;
                    buss.Paper3P = tot1;

                    ilist.Add(buss);
                }
            }
            HttpContext.Current.Session["dt"] = dtmain;
        }
        catch(Exception acc)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string CreateCategorywiseinHtml(string Division)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["dt"];
           // operation.createBoardResultinHtml(dta, "BoardResult");
            createBoardResultinHtml(dta, "BoardResult");
           
            

        }
        catch (Exception es)
        {

        }
        return strmsg;
    }



    public static void  createBoardResultinHtml(DataTable dt, string FileName)
    {
        try
        {
            Int32 i = 0;

            Int32 MRP = 0, MRA = 0, MRF = 0, MRT = 0, HNP = 0, HNA = 0, HNF = 0, HNT = 0,
                ENP = 01, ENA = 01, ENF = 01, ENT = 01;

            OperationClass operation = new OperationClass();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            int column = dt.Columns.Count;
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            string Acadmic = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where isselected=1"));
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfiler = dvV.ToTable(true, "Category", "Total_A");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");

            sb.Append(@" .app-pagefooter  {  margin: 20px 20px 0 20px; padding-left: 18cm; font-size: 90%; 
    font-weight: bold; font-size: 15px; text-align: right; bottom: 0; margin-bottom: 0px; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            //   sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append(@"<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
<span style='font-size:15.5pt;font-weight:bold;'>" + name + "<span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>" + address + "</span></span></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>S.S.C MARCH (" + Convert.ToString(Acadmic) + ") DIV WISE RESULT</font></center>");
            sb.Append("<div>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

            sb.Append("<tr>");
            sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>SrNo</td>") ;
            sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:5%;' class='righttopborder'>Std<br>Div</td>");
            sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:5%;' class='righttopborder'>Total<br>Student</td>"); 
            sb.Append("<td align='center' colspan='4' style='font-weight: bold;width:10%;' class='righttopborder'>A</td>"); 
            sb.Append("<td align='center' colspan='4' style='font-weight: bold;width:10%;' class='righttopborder'>B</td>"); 
            sb.Append("<td align='center' rowspan='2' style='font-weight: bold;width:10%;' class='righttopborder'>Total <br>Pass</td>"); 
            sb.Append("<td align='center' rowspan='2' style='font-weight: bold;width:10%;' class='righttopborder'>Per <br>%</td>"); 
            sb.Append("<td align='center' rowspan='2' style='font-weight: bold;width:10%;' class='righttopborder'>Sign</td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>P</td>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>F</td>"); 
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>A</td>"); 
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>T</td>"); 

            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>P</td>"); 
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>F</td>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>A</td>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>T</td>"); 
             sb.Append("</tr>");
           
               sb.Append("<tr>");
               sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>1</td>");
               sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>TENTH</td>");
               sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[0]["TOtalS"]) + "</td>");
               var n = 2; 
               var z=1;
               Int32 sds = 0,dsds=0;
                 
                   for (var k = 0; k < n; k++)
                   {
                       sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[k]["Pass"]) + "</td>");

                   sds += Convert.ToInt32(Convert.ToString(dt.Rows[k]["Pass"]));

                   sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[k]["Fail"]) + "</td>");
                   sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[k]["Ab"]) + "</td>");
                   sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[k]["Total"]) + "</td>");
                   dsds += Convert.ToInt32(Convert.ToString(dt.Rows[k]["Total"]));

                   }
                   if (z == 1)
                   {
                       sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + sds + "</td>");
                       Int32 finalper = 0;
                       finalper = sds / dsds;
                       Int32 percenterahe = 0;
                       int percentComplete = (int)Math.Round((double)(100 * sds) / dsds);
                       percenterahe = finalper * 100;


                       sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + percentComplete + "</td>");

                   }
                   sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'></td>");
              
           
            
                   
            //for (var z = 0; z < msg.d.length; z++)    run kr
            //{



            //    sb.Append("<tr>");
            //    if (z == 0)
            //    {
            //        sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'></td>");


            //        //tds += "<td style='width:5%;'align='center'>1</td>";
            //        //tds += "<td style='width:5%;'align='center'>TENTH</td>";
            //        //tds += "<td style='width:5%;'align='center' >";
            //        //tds += msg.d[z].Paper1T;       // Totalstudent
            //        //tds += "</td>";
            //    }


            //    for (var i = 0; i < n; i++)
            //    {

            //        switch (i)
            //        {


            //            case 1:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper1P;

            //                totalsp += msg.d[z].Paper1P;
            //                // Pass
            //                tds += "</td>";
            //                break;
            //            case 2:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper1F; //p
            //                tds += "</td>";
            //                break;
            //            case 3:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper1A;      //
            //                tds += "</td>";
            //                break;
            //            case 4:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper3A;
            //                totalsp11 += msg.d[z].Paper3A;    // Division total
            //                tds += "</td>";
            //                break;


            //        }
            //    }
            //    if (z == 1)
            //    {
            //        tds += "<td style='width:5%;'align='center' >";
            //        tds += totalsp;     //
            //        tds += "</td>";
            //        var firnalpercentage = 0;
            //        firnalpercentage = (totalsp / totalsp11) * 100;

            //        tds += "<td style='width:5%;'align='center' >";
            //        tds += firnalpercentage.toFixed(2);     //
            //        tds += "</td>";
            //        tds += "<td style='width:5%;'align='center' >";
            //        tds += "";     //
            //        tds += "</td>";
            //    }

              



           

            //for (int v = 0; v < dt.Rows.Count; v++)
            //{
            //    sb.Append("<tr>");

            //    sb.Append("</tr>");

            //}

            sb.Append("</table>");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append(@"<p><h1><span style='padding-left: 40px; font-weight: bold; font-size: 90%;font-size: 15px;'><b>SUPERVISER</b> <span class='app-pagefooter' style='display: inline-block'>
                PRINCIPAL </span></span></h1></p>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception es)
        {

        }
    }
}