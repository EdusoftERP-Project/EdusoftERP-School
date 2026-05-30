using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Security;
using System.Text;
using System.Xml.Linq;
using System.IO;
using System.Data;
using System.Data.SqlClient;

public partial class Reports_PercentageOfStudent : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStandard()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string BatchCode = "JR.COLLEGE";
        try
        {
            string sql = "";
            if (BatchCode == "JR.COLLEGE")
            {
                sql = string.Format(" select batchcode from dbo.tblbatchcodeMaster where acadmic_year={0} and batchcode!='PRE-PRIMARY ' and batchcode!='JR.COLLEGE'", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["batchcode"] == DBNull.Value ? "YYY" : dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }



    [WebMethod]
    public static List<BusinessEntities> getdetails(string batch, string classs,string division)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable newdt = new DataTable();
        DataTable newdt2 = new DataTable();
        DataTable newdt9 = new DataTable(); 
        int per=0;
        int count = 0;
        int stud33 = 0, stud40 = 0, stud50 = 0, stud60 = 0, stud70 = 0, stud80 = 0, stud90 = 0, stud100 = 0;
        string condition = "",condition1="";

        try
        {
            if (batch.ToUpper() != "SELECT" && batch != "0")
            {
                if (batch.ToUpper() != "YYY")
                {
                    condition += "and batch_code='" + batch + "'";
                    condition1 += "and a.batch_code='" + batch + "'";
                }
            }
            if (classs.ToUpper() != "SELECT" && classs != "0")
            {
                if (classs != "")
                {
                    condition += "and class_name='" + classs + "'";
                    condition1 += "and a.class_id='" + classs + "'";
                }
            }
            if (division.ToUpper() != "SELECT" && division != "0")
            {
                condition += "and division='" + division + "'";
                condition1 += "and a.division='" + division + "'";
            }


            #region getstudent

            if (batch.ToUpper() != "YYY")
            {
                if (batch == "PRIMARY")
                {
                    string std = string.Format(@"select applicant_type,class_name,division from tbladmissionfeemaster where acadmic_year={0}
and applicant_type!='NEW'  and isnull(iscancelled,0)=0 {1}    order by CASE class_name
         WHEN 'FIRST' THEN 4
          WHEN 'SECOND' THEN 3
           WHEN 'THIRD' THEN 2
           WHEN 'FOURTH' THEN 1
    ELSE 0
END desc,DIVISION", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                    dt1 = op.GetTable4Command(std);

                }
                else if (batch == "SECONDARY")
                {
                    string std = string.Format(@"select applicant_type,class_name,division from tbladmissionfeemaster where acadmic_year={0}
and applicant_type!='NEW'  and isnull(iscancelled,0)=0 {1}   order by CASE class_name
         WHEN 'FIFTH' THEN 6
          WHEN 'SIXTH' THEN 5
           WHEN 'SEVENTH' THEN 4
           WHEN 'EIGHTH' THEN 3
            WHEN 'NINTH' THEN 2
             WHEN 'TENTH' THEN 1
    ELSE 0
END desc,DIVISION", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                    dt1 = op.GetTable4Command(std);

                }
                else
                {

                    string std = string.Format(@"select applicant_type,class_name,division from tbladmissionfeemaster where acadmic_year={0} and applicant_type!='NEW'  and isnull(iscancelled,0)=0 {1}  order by class_name,division", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                    dt1 = op.GetTable4Command(std);
                }
            }
            else 
            {
                string std = string.Format(@"select applicant_type,class_name,division from tbladmissionfeemaster where acadmic_year={0} and applicant_type!='NEW'  and batch_code!='JR.COLLEGE' and batch_code!='PRE-PRIMARY'
 and isnull(iscancelled,0)=0  order by CASE class_name
         WHEN 'FIRST' THEN 10
          WHEN 'SECOND' THEN 9
           WHEN 'THIRD' THEN 8
           WHEN 'FOURTH' THEN 7
           WHEN 'FIFTH' THEN 6
           WHEN 'SIXTH' THEN 5
           WHEN 'SEVENTH' THEN 4
           WHEN 'EIGHTH' THEN 3
           WHEN 'NINTH' THEN 2
           WHEN 'TENTH' THEN 1
    ELSE 0
END desc,DIVISION",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                dt1 = op.GetTable4Command(std);
            }

            #endregion getstudent


            #region addmaxmarks new dt
            if (dt1.Rows.Count > 0)
            {
                newdt.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Marks"),new DataColumn("Maxmarks"),new DataColumn("Percentage"),new DataColumn("Batch"),new DataColumn("Class"),
                    });


                newdt9.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Sr No"),new DataColumn("Class"),new DataColumn("Batch"),new DataColumn("Lessthen33"),new DataColumn("33-40"),new DataColumn("41-50"),
                        new DataColumn("51-60"),new DataColumn("61-70"),new DataColumn("71-80"),new DataColumn("81-90"),new DataColumn("91-100"),
                    });
            }

           


          

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                DataRow row = newdt.NewRow();

                if (Convert.ToString(dt1.Rows[i][1]) == "NURSERY" || Convert.ToString(dt1.Rows[i][1]) == "JR KG" || Convert.ToString(dt1.Rows[i][1]) == "SR KG" || Convert.ToString(dt1.Rows[i][1]) == "FIRST" || Convert.ToString(dt1.Rows[i][1]) == "SECOND" || Convert.ToString(dt1.Rows[i][1]) == "THIRD" || Convert.ToString(dt1.Rows[i][1]) == "FOURTH")
                {

     
                    string sql = string.Format(@"select distinct (Select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentmarksdetails
 where Acadmic_year={0} and studentcode='{1}' ) as Marks ,
( Select  isnull(sum( convert(int,replace(maxmarks ,'NA',' '))),0) from tblcoursemaster where Acadmic_year={0} and class_name='{3}' )as Maxmarks
from 
tblstudentmarksdetails a,tblcoursemaster b where a.Acadmic_year={0} 
 and  a.Class_Id=b.class_name {2}
 and a.Acadmic_year=b.Acadmic_year and a.batch_code=b.BatchCode  
group by studentcode", Convert.ToInt32(HttpContext.Current.Session["Year"]), dt1.Rows[i][0], condition1, dt1.Rows[i][1]);

                    dt = op.GetTable4Command(sql);

                }
            
           
                else
                {

                    string sql = string.Format(@"select distinct (Select isnull(sum( convert(int,replace(Marks ,'NAA',' '))),0) from tblstudentmarksdetails
 where Acadmic_year={0} and studentcode='{1}' ) as Marks ,
( Select  isnull(sum( convert(int,replace(maxmarks ,'NAA',' '))),0) from tblcoursemaster where Acadmic_year={0} and class_name='{3}' )as Maxmarks
from 
tblstudentmarksdetails a,tblcoursemaster b where a.Acadmic_year={0} 
 and  a.Class_Id=b.class_name {2}
 and a.Acadmic_year=b.Acadmic_year and a.batch_code=b.BatchCode  
group by studentcode", Convert.ToInt32(HttpContext.Current.Session["Year"]), dt1.Rows[i][0], condition1, dt1.Rows[i][1]);

                    dt = op.GetTable4Command(sql);
                }

                foreach( DataRow dr in dt.Rows)
                {
                    if (Convert.ToInt32(dr["Marks"])!=0 && Convert.ToInt32(dr["Maxmarks"])!=0 )
                    {
                    per = Convert.ToInt32(Convert.ToInt32(dr["Marks"]) * 100 / Convert.ToInt32(dr["Maxmarks"]));

                        row[0] = dr["Marks"];
                    row[1] = dr["Maxmarks"];
                    row[2] = per;
                    row[3] = batch;
                    row[4] = dt1.Rows[i][1];

                    newdt.Rows.Add(row);
                    }

                   
                }



            }

            #endregion addmaxmarks new dt

            DataRow row1 = newdt9.NewRow();
            int k = newdt.Rows.Count - 1;


            #region count

            for (int i = 0; i < newdt.Rows.Count; i++)
                    {
                        DataRow row = newdt9.NewRow();

                        if (classs.ToUpper() != "SELECT" && classs != "0")
                        {
                            if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) < 33)
                            {
                                stud33++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 40)
                            {
                                stud40++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 50)
                            {
                                stud50++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 60)
                            {
                                stud60++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 70)
                            {
                                stud70++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 80)
                            {
                                stud80++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 90)
                            {
                                stud90++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 100)
                            {
                                stud100++;
                            }



                        }
                        else if (classs.ToUpper() == "SELECT")
                        {
                           if (i!=newdt.Rows.Count-1)
                            {
                          

                        if (Convert.ToString(newdt.Rows[i]["Class"]) == Convert.ToString(newdt.Rows[i + 1]["Class"]))
                        {
                            count++;

                            if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) < 33)
                            {
                                stud33++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 40)
                            {
                                stud40++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 50)
                            {
                                stud50++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 60)
                            {
                                stud60++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 70)
                            {
                                stud70++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 80)
                            {
                                stud80++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 90)
                            {
                                stud90++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 100)
                            {
                                stud100++;
                            }


                        }
                        else
                        {
                            if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) < 33)
                            {
                                stud33++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 40)
                            {
                                stud40++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 50)
                            {
                                stud50++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 60)
                            {
                                stud60++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 70)
                            {
                                stud70++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 80)
                            {
                                stud80++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 90)
                            {
                                stud90++;
                            }
                            else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 100)
                            {
                                stud100++;
                            }



                            row[0] = count;
                            row[1] = Convert.ToString(newdt.Rows[i]["Class"]);
                            row[2] = 2;
                            row[3] = stud33;
                            row[4] = stud40;
                            row[5] = stud50;
                            row[6] = stud60;
                            row[7] = stud70;
                            row[8] = stud80;
                            row[9] = stud90;
                            row[10] = stud100;
                            newdt9.Rows.Add(row);
                            newdt2 = newdt9;
                            stud33 = 0;
                            stud40 = 0;
                            stud50 = 0;
                            stud60 = 0;
                            stud70 = 0;
                            stud80 = 0;
                            stud90 = 0;
                            stud100 = 0;

                        }
                        }
                             else
                             {
                                 if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) < 33)
                                 {
                                     stud33++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 40)
                                 {
                                     stud40++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 50)
                                 {
                                     stud50++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 60)
                                 {
                                     stud60++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 70)
                                 {
                                     stud70++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 80)
                                 {
                                     stud80++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 90)
                                 {
                                     stud90++;
                                 }
                                 else if (Convert.ToInt32(newdt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(newdt.Rows[i]["Percentage"]) <= 100)
                                 {
                                     stud100++;
                                 }



                                 row[0] = count;
                                 row[1] = Convert.ToString(newdt.Rows[i]["Class"]);
                                 row[2] = 2;
                                 row[3] = stud33;
                                 row[4] = stud40;
                                 row[5] = stud50;
                                 row[6] = stud60;
                                 row[7] = stud70;
                                 row[8] = stud80;
                                 row[9] = stud90;
                                 row[10] = stud100;
                                 newdt9.Rows.Add(row);
                                 newdt2 = newdt9;
                                 stud33 = 0;
                                 stud40 = 0;
                                 stud50 = 0;
                                 stud60 = 0;
                                 stud70 = 0;
                                 stud80 = 0;
                                 stud90 = 0;
                                 stud100 = 0;

                             }



                        }


                      
                        else
                        {
                            row[0] = count;
                            row[1] = Convert.ToString(newdt.Rows[i]["Class"]);
                            row[2] = 2;
                            row[3] = stud33;
                            row[4] = stud40;
                            row[5] = stud50;
                            row[6] = stud60;
                            row[7] = stud70;
                            row[8] = stud80;
                            row[9] = stud90;
                            row[10] = stud100;
                            newdt9.Rows.Add(row);
                            newdt2 = newdt9;
                            stud33 = 0;
                            stud40 = 0;
                            stud50 = 0;
                            stud60 = 0;
                            stud70 = 0;
                            stud80 = 0;
                            stud90 = 0;
                            stud100 = 0;

                        }


                   

                     
                }

                    if (classs.ToUpper() != "SELECT" && classs != "0")
                    {
                        row1[0] = count;
                        row1[1] = classs;
                        row1[2] = 2;
                        row1[3] = stud33;
                        row1[4] = stud40;
                        row1[5] = stud50;
                        row1[6] = stud60;
                        row1[7] = stud70;
                        row1[8] = stud80;
                        row1[9] = stud90;
                        row1[10] = stud100;
                        newdt9.Rows.Add(row1);
                        newdt2 = newdt9;
                        stud33 = 0;
                        stud40 = 0;
                        stud50 = 0;
                        stud60 = 0;
                        stud70 = 0;
                        stud80 = 0;
                        stud90 = 0;
                        stud100 = 0;
                    }

                    #endregion count


                    #region dt&print



                    HttpContext.Current.Session["annual"] = newdt2.DefaultView.ToTable(true, "Class", "Lessthen33", "33-40", "41-50", "51-60", "61-70", "71-80", "81-90", "91-100");

                    foreach (DataRow dr1 in newdt2.Rows)
                    {
                        BusinessEntities bs = new BusinessEntities();
                        // bs.SrNo = Convert.ToInt32(dr1["Sr No"]);
                        bs.ClassFor = Convert.ToString(dr1["Class"]);
                        // bs.BatchCode=Convert.ToString(dr1["Batch"]);
                        bs.BatchCode1 = Convert.ToString(dr1["Lessthen33"]);
                        bs.BankName = Convert.ToString(dr1["33-40"]);
                        bs.BatchCodeNEW = Convert.ToString(dr1["41-50"]);
                        bs.BirthPlace = Convert.ToString(dr1["51-60"]);
                        bs.Board = Convert.ToString(dr1["61-70"]);
                        bs.Blood_Gr = Convert.ToString(dr1["71-80"]);
                        bs.Author = Convert.ToString(dr1["81-90"]);
                        bs.City = Convert.ToString(dr1["91-100"]);
                        ilist.Add(bs);


                    }

            #endregion dt&print






            #region old


            ////            string sql = string.Format(@"select studentcode,isnull(sum( convert(int,replace(Marks ,'NAA',' '))),0)as'Marks',isnull(sum( convert(int,replace(maxmarks ,'NAA',' '))),0)as 'TOTAL',
////a.Class_Id,Roman_Keyword,Batch_Code,
////(isnull(sum( convert(int,replace(Marks ,'NAA',' '))),0)*100/isnull(sum( convert(int,replace(maxmarks ,'NAA',' '))),0)) Percentage
////
////
//// from tblstudentmarksdetails a, tblcoursemaster b,tblclassmaster c
//// where a.Acadmic_year={0} and a.Semester=b.Semester and a.Exam=b.Exam and a.subjectcode=b.subjectCode and 
//// a.Class_Id=b.class_name and a.Class_Id=c.Class_Name {1}
////group by studentcode,a.Class_Id ,Batch_Code,Roman_Keyword
////order by a.Batch_Code
//// ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
//          //  dt = op.GetTable4Command(sql);
//            if (dt.Rows.Count > 0)
//            {
//                newdt.Columns.AddRange(new DataColumn[]
//                    {
//                        new DataColumn("Sr No"),new DataColumn("Class"),new DataColumn("Batch"),new DataColumn("Lessthen33"),new DataColumn("33-40"),new DataColumn("41-50"),
//                        new DataColumn("51-60"),new DataColumn("61-70"),new DataColumn("71-80"),new DataColumn("81-90"),new DataColumn("91-100"),
//                    });                
//                //int stud33 = 0, stud40 = 0, stud50 = 0, stud60 = 0, stud70 = 0, stud80 = 0, stud90 = 0, stud100 = 0;
//                for (int i = 0; i < dt.Rows.Count; i++)
//                {

//                   // int count = 0;
//                    foreach (DataRow dr in dt.Rows)
//                    {
//                        DataRow row = newdt.NewRow();
//                        if (i == 0)
//                        {
//                            count++;

//                            if (Convert.ToInt32(dt.Rows[i]["Percentage"]) < 33)
//                            {
//                                stud33++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 40)
//                            {
//                                stud40++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 50)
//                            {
//                                stud50++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 60)
//                            {
//                                stud60++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 70)
//                            {
//                                stud70++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 80)
//                            {
//                                stud80++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 90)
//                            {
//                                stud90++;
//                            }
//                            else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 100)
//                            {
//                                stud100++;
//                            }
                        
//                            i++;
                          
//                        }
//                        else
//                        {
//                            if (i != dt.Rows.Count - 1)
//                            {
//                                if (Convert.ToString(dr["Roman_Keyword"]) != Convert.ToString(dt.Rows[i + 1]["Roman_Keyword"]))
//                                {
//                                    if (Convert.ToInt32(dt.Rows[i]["Percentage"]) < 33)
//                                    {
//                                        stud33++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 40)
//                                    {
//                                        stud40++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 50)
//                                    {
//                                        stud50++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 60)
//                                    {
//                                        stud60++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 70)
//                                    {
//                                        stud70++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 80)
//                                    {
//                                        stud80++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 90)
//                                    {
//                                        stud90++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 100)
//                                    {
//                                        stud100++;
//                                    }
//                                    i++;
//                                    row[0] = count;
//                                    row[1] = dr["Class_Id"];
//                                    row[2] = dr["Batch_Code"];
//                                    row[3] = stud33;
//                                    row[4] = stud40;
//                                    row[5] = stud50;
//                                    row[6] = stud60;
//                                    row[7] = stud70;
//                                    row[8] = stud80;
//                                    row[9] = stud90;
//                                    row[10] = stud100;
//                                    newdt.Rows.Add(row);
//                                    newdt2 = newdt;
//                                    stud33 = 0;
//                                    stud40 = 0;
//                                    stud50 = 0;
//                                    stud60 = 0;
//                                    stud70 = 0;
//                                    stud80 = 0;
//                                    stud90 = 0;
//                                    stud100 = 0;
//                                }
//                                else
//                                {
//                                    if (Convert.ToInt32(dt.Rows[i]["Percentage"]) < 33)
//                                    {
//                                        stud33++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 33 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 40)
//                                    {
//                                        stud40++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 41 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 50)
//                                    {
//                                        stud50++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 51 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 60)
//                                    {
//                                        stud60++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 61 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 70)
//                                    {
//                                        stud70++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 71 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 80)
//                                    {
//                                        stud80++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 81 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 90)
//                                    {
//                                        stud90++;
//                                    }
//                                    else if (Convert.ToInt32(dt.Rows[i]["Percentage"]) >= 91 && Convert.ToInt32(dt.Rows[i]["Percentage"]) <= 100)
//                                    {
//                                        stud100++;
//                                    }
//                                    i++;
//                                }
//                            }
                         
                                

//                            else
//                            {
//                                if (Convert.ToInt32(dr["Percentage"]) < 33)
//                                {
//                                    stud33++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 33 && Convert.ToInt32(dr["Percentage"]) <= 40)
//                                {
//                                    stud40++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 41 && Convert.ToInt32(dr["Percentage"]) <= 50)
//                                {
//                                    stud50++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 51 && Convert.ToInt32(dr["Percentage"]) <= 60)
//                                {
//                                    stud60++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 61 && Convert.ToInt32(dr["Percentage"]) <= 70)
//                                {
//                                    stud70++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 71 && Convert.ToInt32(dr["Percentage"]) <= 80)
//                                {
//                                    stud80++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 81 && Convert.ToInt32(dr["Percentage"]) <= 90)
//                                {
//                                    stud90++;
//                                }
//                                else if (Convert.ToInt32(dr["Percentage"]) >= 91 && Convert.ToInt32(dr["Percentage"]) <= 100)
//                                {
//                                    stud100++;
//                                }
//                                i++;
//                                row[0] = count;
//                                row[1] = dr["Class_Id"];
//                                row[2] = dr["Batch_Code"];
//                                row[3] = stud33;
//                                row[4] = stud40;
//                                row[5] = stud50;
//                                row[6] = stud60;
//                                row[7] = stud70;
//                                row[8] = stud80;
//                                row[9] = stud90;
//                                row[10] = stud100;
//                                newdt.Rows.Add(row);
//                                newdt2 = newdt;
//                                stud33 = 0;
//                                stud40 = 0;
//                                stud50 = 0;
//                                stud60 = 0;
//                                stud70 = 0;
//                                stud80 = 0;
//                                stud90 = 0;
//                                stud100 = 0;
//                            }
//                        }
//                        //    if (newdt2.Rows.Count > 0)
//                        //    {
//                        //        DataRow newrow = newdt3.NewRow();
//                        //        for (int j = 0; j <= newdt2.Rows.Count - 1; j++)
//                        //        {
//                        //            newrow[0] = Convert.ToString(newdt2.Rows[j]["Sr No"]);
//                        //            newrow[1] = Convert.ToString(newdt2.Rows[j]["Class"]);
//                        //            newrow[2] = Convert.ToString(newdt2.Rows[j]["Batch"]);
//                        //            newrow[3] = Convert.ToString(newdt2.Rows[j]["Lessthen33"]);
//                        //            newrow[4] = Convert.ToString(newdt2.Rows[j]["33-40"]);
//                        //            newrow[5] = Convert.ToString(newdt2.Rows[j]["41-50"]);
//                        //            newrow[6] = Convert.ToString(newdt2.Rows[j]["51-60"]);
//                        //            newrow[7] = Convert.ToString(newdt2.Rows[j]["61-70"]);
//                        //            newrow[8] = Convert.ToString(newdt2.Rows[j]["71-80"]);
//                        //            newrow[9] = Convert.ToString(newdt2.Rows[j]["81-90"]);
//                        //            newrow[10] = Convert.ToString(newdt2.Rows[j]["91-100"]);
//                        //            newdt3.Rows.Add(newrow);
//                        //        }
//                        //    }
//                        if (dt.Rows.Count > 0 && i == 1)
//                        {
//                            if (dt.Rows.Count != 1)
//                            {
//                                if (Convert.ToString(dr["Roman_Keyword"]) != Convert.ToString(dt.Rows[i]["Roman_Keyword"]))
//                                {
//                                    row[0] = count;
//                                    row[1] = dr["Class_Id"];
//                                    row[2] = dr["Batch_Code"];
//                                    row[3] = stud33;
//                                    row[4] = stud40;
//                                    row[5] = stud50;
//                                    row[6] = stud60;
//                                    row[7] = stud70;
//                                    row[8] = stud80;
//                                    row[9] = stud90;
//                                    row[10] = stud100;
//                                    newdt.Rows.Add(row);
//                                    newdt2 = newdt;
//                                    stud33 = 0;
//                                    stud40 = 0;
//                                    stud50 = 0;
//                                    stud60 = 0;
//                                    stud70 = 0;
//                                    stud80 = 0;
//                                    stud90 = 0;
//                                    stud100 = 0;
//                                }
//                            }
//                            else
//                            {
//                                row[0] = count;
//                                row[1] = dr["Class_Id"];
//                                row[2] = dr["Batch_Code"];
//                                row[3] = stud33;
//                                row[4] = stud40;
//                                row[5] = stud50;
//                                row[6] = stud60;
//                                row[7] = stud70;
//                                row[8] = stud80;
//                                row[9] = stud90;
//                                row[10] = stud100;
//                                newdt.Rows.Add(row);
//                                newdt2 = newdt;
//                                stud33 = 0;
//                                stud40 = 0;
//                                stud50 = 0;
//                                stud60 = 0;
//                                stud70 = 0;
//                                stud80 = 0;
//                                stud90 = 0;
//                                stud100 = 0;
//                            }
//                        }
                      
                 
//                    }
                  


                    
  
//                }
//                HttpContext.Current.Session["annual"] = newdt2.DefaultView.ToTable(true, "Class", "Lessthen33", "33-40", "41-50", "51-60", "61-70", "71-80", "81-90", "91-100");
               
//                foreach(DataRow dr1 in newdt2.Rows)
//                {
//                    BusinessEntities bs = new BusinessEntities();
//                   // bs.SrNo = Convert.ToInt32(dr1["Sr No"]);
//                    bs.ClassFor=Convert.ToString(dr1["Class"]);
//                       // bs.BatchCode=Convert.ToString(dr1["Batch"]);
//                        bs.BatchCode1 = Convert.ToString(dr1["Lessthen33"]);
//                        bs.BankName = Convert.ToString(dr1["33-40"]);
//                        bs.BatchCodeNEW = Convert.ToString(dr1["41-50"]);
//                        bs.BirthPlace = Convert.ToString(dr1["51-60"]);
//                        bs.Board = Convert.ToString(dr1["61-70"]);
//                        bs.Blood_Gr = Convert.ToString(dr1["71-80"]);
//                        bs.Author = Convert.ToString(dr1["81-90"]);
//                        bs.City = Convert.ToString(dr1["91-100"]);
//                        ilist.Add(bs);
                        

//                }
//            }

           #endregion old
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static string view()
    {
        try
        {
            Reports_PercentageOfStudent ps = new Reports_PercentageOfStudent();
            DataTable dt = (DataTable)HttpContext.Current.Session["annual"];
            ps.createannualreport(dt,"Annual_reportofStudent","Anuul Report Of Student",0);
        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    public void createannualreport(DataTable dt, string Filename, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            int count = 1;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            OperationClass operation = new OperationClass();
            string CollegeName = string.Format("select upper(CompanyName)CompanyName,acadmicyear from tblcompanymaster where Isselected=1");
            DataTable dt1 = operation.GetTable4Command(CollegeName);
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            sb.Append("<Table align='center' border='0' style='font-size:10.0pt; font-family:Calibri;background:white; width:100%'>");
            sb.Append("<tr><td rowspan='2'><img style='width:80px;height:80px;align:center' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td  style='text-align:center;font-size:24.0pt'><strong>" + dt1.Rows[0]["CompanyName"] + "</strong></td></tr><tr><td style='text-align:center' >" + address + "</td></td></tr><tr><td style='text-align:center;font-size:14.0pt'colspan='2' >&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<strong>Learning Outcomes (Anuual/Cosolidated Reports)</strong></td></tr>");
            sb.Append("<tr><td style='text-align:left;'>Acadmic Year&nbsp;:&nbsp;" + dt1.Rows[0]["acadmicyear"] + "</td><td style='text-align:right;'>Date&nbsp;:&nbsp;" + DateTime.Today.ToString("dd/MM/yyyy") + "</td></tr>");
            sb.Append("</table>");
            sb.Append("<Table border='1' cellSpacing='0' cellPadding='0' style='width:100%'>");
            sb.Append("<tr><td rowspan='2' style='font-size:16.0pt;text-align:center;'><b>Sr No</b></td><td rowspan='2' style='font-size:16.0pt;text-align:center;'><b>Class</b></td><td colspan='8' style='font-size:16.0pt;text-align:center;'><strong>Percentage Of Student who scored in respective percentage range</strong></td></tr>");
            sb.Append("<tr><td style='font-size:16.0pt ;text-align:center;font:bold;'><33%</td><td style='font-size:16.0pt;text-align:center;font:bold;'>33%-40%</td><td style='font-size:16.0pt ;text-align:center;font:bold;'>41%-50%</td><td style='font-size:16.0pt;text-align:center;font:bold;'>51%-60%</td><td style='font-size:16.0pt;text-align:center;font:bold;'>61%-70%</td><td style='font-size:16.0pt;text-align:center;font:bold;'>71%-80%</td><td style='font-size:16.0pt;text-align:center;font:bold;'>81%-90%</td><td style='font-size:16.0pt;text-align:center;font:bold;'>91%-100%</td></tr>");
            foreach (DataRow row in dt.Rows)
            {
                //Write in new row 
                sb.Append("<TR>");
                sb.Append("<td style='text-align:center;'>" + count + "</td>");
                for (int i = 0; i <= columncount - 1; i++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("&emsp;&emsp;" + row[i].ToString() == "" ? "-" : row[i].ToString());
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                count++;
            }
            sb.Append("</Table>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + Filename + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Filename + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Filename + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + Filename + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
    
      
        }
        catch (Exception ex)
        {
        }
        
    }
}