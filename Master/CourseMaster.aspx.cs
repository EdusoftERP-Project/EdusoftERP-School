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
using System.IO;
using System.Text;
public partial class Master_CourseMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie.Values["UName"].ToString();
            string Ay = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            string Yr = myCookie.Values["Year"].ToString();
            string tr = myCookie.Values["trust"].ToString();
            string Ac = myCookie.Values["Access"].ToString();
            string sn = myCookie.Values["Sname"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();



            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;

        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1} -- and Batch_for!='X'
order by case 
when Batch_for='V' then '1'
when Batch_for='VI' then '2'
when Batch_for='VII' then '3'
when Batch_for='VIII' then '4'
when Batch_for='IX' then '5' 
when Batch_for='X' then '6' end", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
    public static string getsubject(string batch, string standard)
    {
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        string str = "";
        try
        {
            str = op.ExecuteScalar4Command(string.Format(@"select semester from tblcoursemaster where acadmic_year={0} and batchcode='{1}' and class_name='{2}' and semester=3", Convert.ToInt32(HttpContext.Current.Session["year"]), batch, standard));

        }
        catch (Exception ex)
        {
            return null;

        }
        return str;
    }

    [WebMethod]
    public static string InsertupdateCourseDetails(List<string> ilist)
    {
        string strResult = ""; Int32 sem = 0; Int32 countmin = 0;
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(ilist[1]) == 1)
            sem = 1;
        else if (Convert.ToInt32(ilist[1]) == 2)
            sem = 2;
        else if (Convert.ToInt32(ilist[1]) == 3)
            sem = 3;
        else if (Convert.ToInt32(ilist[1]) == 4)
            sem = 4;
        if (Convert.ToInt32(ilist[1]) == 1 || Convert.ToInt32(ilist[1]) == 2)
        {
            ilist[3] = "NAA";
            ilist[4] = "NAA";
            ilist[5] = "NAA";
            ilist[6] = "NAA";
            ilist[7] = "NAA";
            ilist[8] = "NAA";
            ilist[9] = "NAA";
            ilist[10] = "NAA";
        }
        if (Convert.ToInt32(ilist[1]) == 4)
        {
            ilist[11] = "NAA";
            ilist[12] = "NAA";
            ilist[13] = "NAA";
        }
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string batchID = operationclass.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}  and batch_for=(rtrim(ltrim('{2}')))", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[15]));
            string insertstatement = ""; int Exam = 0;
            int z = 3, x = 4;
            for (int i = 0; i < 12; i++)
            {
                if (i != 10)
                {
                    string code = ilist[16].ToUpper().Trim();
                    string title = ilist[2].ToUpper().Trim();
                    string Min = "0", Max = "0";
                    string Minimummarksunit = "0", Minimummarkssem = "0";
                    Minimummarksunit = Convert.ToString(ilist[17] == "" ? "0" : ilist[17] == "null" ? "0" : ilist[17]);
                    Minimummarkssem = Convert.ToString(ilist[18] == "" ? "0" : ilist[18] == "null" ? "0" : ilist[18]);
                    if (i == 0)
                    {
                        if (sem == 1 || sem == 2)
                        {
                            if (Minimummarkssem != "0" || Minimummarkssem != "" || Minimummarkssem != "NULL")
                            {
                                Min = Minimummarkssem;
                            }
                            else
                            {
                                Min = Minimummarkssem;
                            }
                        }
                        else
                        {
                            if (Minimummarksunit != "0" || Minimummarksunit != "" || Minimummarksunit != "NULL")
                            {
                                Min = Minimummarksunit;
                            }
                            else
                            {
                                Min = Minimummarksunit;
                            }
                        }
                    }
                    if (Min == "0")
                    { 
                        Min = "NAA"; 
                    }
                    if (i != 11)
                        Exam = (i + 8);
                    else
                        Exam = (i + 7);
                    if (i == 11)
                    {
                        Max = Convert.ToString(ilist[13] == "" ? "0" : ilist[13] == "null" ? "0" : ilist[13]);
                    }
                    else
                        Max = Convert.ToString(ilist[i + z] == "" ? "0" : ilist[i + z] == "null" ? "0" : ilist[i + z]);
//                    if (ilist[14] == "2")
//                    {

//                        insertstatement = string.Format(@"if not exists(select * from tblcoursemaster 
//where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
//and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
//begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
//MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
//values('{0}',{1},'{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},'{9}')
//select @@IDENTITY
//end else begin 
//update tblcoursemaster set MinMarks='{4}' where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} 
//and Semester={1} and upper(BatchCode)='{0}' 
//and exam={6} and class_name=lower(ltrim(rtrim('{9}')))  end  begin select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
//                                      Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                                      Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]);
//                    }
//                    else
//                    {
//                        insertstatement = string.Format(@"if not exists(select * from tblcoursemaster 
//where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
//and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
//begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
//MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
//values('{0}',{1},'{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},'{9}')
//select @@IDENTITY
//end else begin select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
//                                      Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                                      Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]);
                       
//                    }
//                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

//                    if (Convert.ToInt32(ilist[14]) == 1 && Convert.ToString(strResult) != "-2")
//                    {
//                        for (int ii = 1; ii < 5; ii++)
//                        {
//                            if (ii != 3)
//                                operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblcoursemaster 
//                    where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={5} and Semester={1} and upper(BatchCode)='{0}' 
//                    and exam={4} and class_name=lower(ltrim(rtrim('{7}'))))
//                    begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
//                    MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
//                    values('{0}',{1},'{2}','{3}','NAA','NAA',{4},{5},getdate(),{6},'{7}')
//                    select @@IDENTITY
//                    end else begin select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ii), code, title,
//                                          Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                                         Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));
//                        }
//                    }
                    if (Convert.ToInt32(ilist[14]) == 1)
                    {
                        insertstatement = string.Format(@"if not exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
values('{0}',{1},'{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},'{9}')
select @@IDENTITY
end else begin UPDATE tblcoursemaster SET MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    }
                    if (Convert.ToInt32(ilist[14]) == 1 && Convert.ToString(strResult) != "-2")
                    {
                        for (int ii = 1; ii < 5; ii++)
                        {
                            if (ii != 3)
                                operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
values('{0}',{1},'{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},'{9}')
select @@IDENTITY
end else begin UPDATE tblcoursemaster SET MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ii), code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));
                        }
                    }
                    //z++;
                    //x++;
                    int sm;
                    if (Convert.ToInt32(ilist[1]) == 3)
                    {
                         sm = 1;
                    }
                    else if (Convert.ToInt32(ilist[1]) == 4)
                    {
                         sm = 2;
                    }
                    else if (Convert.ToInt32(ilist[1]) == 1)
                    {
                         sm = 1;
                    }
                    else { sm = 2; }

                    string s1 = operationclass.ExecuteScalar4Command(string.Format(@" select (MaxMarks) from tblcoursemaster where  (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and class_name=lower(ltrim(rtrim('{9}'))) and Exam=16 ", ilist[0].ToString().Trim().ToUpper(), sm, code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));

                    string s2 = operationclass.ExecuteScalar4Command(string.Format(@" select (MaxMarks) from tblcoursemaster where  (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and class_name=lower(ltrim(rtrim('{9}'))) and Exam=17 ", ilist[0].ToString().Trim().ToUpper(), sm, code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));
                    string s3 = operationclass.ExecuteScalar4Command(string.Format(@" select (MaxMarks) from tblcoursemaster where  (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and class_name=lower(ltrim(rtrim('{9}'))) and Exam=18 ", ilist[0].ToString().Trim().ToUpper(), sm, code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));
                    if (Convert.ToInt32(ilist[14]) == 2 && ((s1 == "NAA" && s2 == "NAA" && s3 == "NAA" && Convert.ToInt32(ilist[1]) == 3 )|| (Convert.ToInt32(ilist[1]) == 1)))
                    {
                        insertstatement = string.Format(@"if exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
 begin UPDATE tblcoursemaster SET title='{3}', MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        
                        if (Convert.ToString(strResult) == "-2" && Convert.ToInt32(ilist[1])!=1)
                        {
                            for (int ii = 1; ii < 5; ii++)
                            {
                                if (ii != 3 )
                                {
                                    operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
 begin UPDATE tblcoursemaster SET title='{3}',MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ii), code, title,
                        Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                        Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));

                                  


                                }
                            }
                        }
                    }
                    if (Convert.ToInt32(ilist[14]) == 2 && ((s1 == "NAA" && s2 == "NAA" && s3 == "NAA" && Convert.ToInt32(ilist[1]) == 4) || (Convert.ToInt32(ilist[1]) == 2)))
                    {
                        insertstatement = string.Format(@"if exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}'  ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
 begin UPDATE tblcoursemaster SET MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}'  ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
                Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);

                        if (Convert.ToString(strResult) == "-2") {
                            int ii = 2;
                                
                            operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblcoursemaster 
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
 begin UPDATE tblcoursemaster SET title='{3}',MinMarks='{4}',
MaxMarks='{5}',Exam='{6}',modified_on= GETDATE(),modified_by='{8}'
where (rtrim(ltrim(LOWER(subjectCode)))='{2}' ) and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
and exam={6} and class_name=lower(ltrim(rtrim('{9}')))
 select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ii), code, title,
          Min, Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
          Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));

                        }
                    }

                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

//    [WebMethod]
//    public static string InsertupdateCourseDetails(List<string> ilist)
//    {
//        string strResult = ""; Int32 sem = 0;
//        OperationClass operationclass = new OperationClass();
//        if (Convert.ToInt32(ilist[1]) == 1)
//            sem = 1;
//        else if (Convert.ToInt32(ilist[1]) == 2)
//            sem = 2;
//        else if (Convert.ToInt32(ilist[1]) == 3)
//            sem = 3;
//        else if (Convert.ToInt32(ilist[1]) == 4)
//            sem = 4;
//        if (Convert.ToInt32(ilist[1]) == 1 || Convert.ToInt32(ilist[1]) == 2)
//        {
//            ilist[3] = "NAA";
//            ilist[4] = "NAA";
//            ilist[5] = "NAA";
//            ilist[6] = "NAA";
//            ilist[7] = "NAA";
//            ilist[8] = "NAA";
//            ilist[9] = "NAA";
//            ilist[10] = "NAA";
//        }
//        if (Convert.ToInt32(ilist[1]) == 4)
//        {
//            ilist[11] = "NAA";
//            ilist[12] = "NAA";
//            ilist[13] = "NAA";
//        }
//        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
//            operationclass.AcadmicYear();
//        try
//        {
//            string batchID = operationclass.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}  and batch_for=(rtrim(ltrim('{2}')))", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[15]));
//            string insertstatement = ""; int Exam = 0;
//            int z = 3, x = 4;
//            for (int i = 0; i < 12; i++)
//            {
//                if (i != 10)
//                {
//                    string code = ilist[16].ToUpper().Trim();
//                    string title = ilist[2].ToUpper().Trim();
//                    string Min = "0", Max = "0";
//                    string Minimummarksunit = "0", Minimummarkssem = "0";
//                    Minimummarksunit = Convert.ToString(ilist[17] == "" ? "0" : ilist[17] == "null" ? "0" : ilist[17]);
//                    Minimummarkssem = Convert.ToString(ilist[18] == "" ? "0" : ilist[18] == "null" ? "0" : ilist[18]);
//                    if (sem == 1 || sem == 2)
//                    {
//                        if (Minimummarkssem != "0" || Minimummarkssem != "" || Minimummarkssem != "NULL")
//                        {
//                            Min = Minimummarkssem;
//                        }
//                        else
//                        {
//                            Min = Minimummarkssem;
//                        }
//                    }
//                    else
//                    {
//                        if (Minimummarksunit != "0" || Minimummarksunit != "" || Minimummarksunit != "NULL")
//                        {
//                            Min = Minimummarksunit;
//                        }
//                        else
//                        {
//                            Min = Minimummarksunit;
//                        }
//                    }
//                    //Min = "0";
//                    if (i != 11)
//                        Exam = (i + 8);
//                    else
//                        Exam = (i + 7);
//                    if (i == 11)
//                    {
//                        Max = Convert.ToString(ilist[13] == "" ? "0" : ilist[13] == "null" ? "0" : ilist[13]);
//                    }
//                    else
//                    Max = Convert.ToString(ilist[i + z] == "" ? "0" : ilist[i + z] == "null" ? "0" : ilist[i + z]);

//                    insertstatement = string.Format(@"if not exists(select * from tblcoursemaster 
//where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
//and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
//begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
//MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
//values('{0}',{1},'{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},'{9}')
//select @@IDENTITY
//end else begin 
//update tblcoursemaster set
//BatchCode='{0}',
//Semester={1},
//subjectCode='{2}',
//Title='{3}',
//MinMarks='{4}',
//MaxMarks='{5}',
//Exam={6},
//acadmic_year={7},
//Modified_on=getdate(),
//Modified_by={8},class_name='{9}'
//where  Exam={6} and Semester={1} and upper(SubjectCode)='{2}' and acadmic_year={7} 
//select -2
//end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), code, title,
//                             Min,Convert.ToString(Max=="NAA" ? ilist[11] : Max), Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                                  Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]);
//                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

//                    if (Convert.ToInt32(ilist[14]) == 1 && Convert.ToString(strResult) != "-2")
//                    {
//                        for (int ii = 1; ii < 5; ii++)
//                        {
//                            if (ii != 3)
//                                operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblcoursemaster 
//                    where (rtrim(ltrim(LOWER(subjectCode)))='{2}' or title='{3}') and rtrim(ltrim(LOWER(acadmic_year)))={7} and Semester={1} and upper(BatchCode)='{0}' 
//                    and exam={6} and class_name=lower(ltrim(rtrim('{9}'))))
//                    begin insert into tblcoursemaster(BatchCode,Semester,subjectCode,Title,MinMarks,
//                    MaxMarks,Exam,acadmic_year,created_on,created_by,class_name)
//                    values('{0}',{1},'{2}','{3}','{4}','{5}','{6}','{7}',getdate(),{8},'{9}')
//                    select @@IDENTITY
//                    end else begin select -2 end", ilist[0].ToString().Trim().ToUpper(), Convert.ToInt32(ii), code, title,//3
//                                          Min,Max, Exam, Convert.ToInt32(HttpContext.Current.Session["Year"]),//6
//                                         Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]));
//                        }
//                    }
//                    //z++;
//                    //x++;
//                }
//            }
//        }
//        catch (Exception)
//        {
//            return null;
//        }
//        return strResult;
//    }

    [WebMethod]
    public static Int32 FunctionDelete(string BatchCode, string Semester, string strclass)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct batch_id from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1} and batch_for='{2}'", BatchCode.Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass));

            string sql = string.Format("delete from tblcoursemaster where upper(BatchCode)='{0}' and semester={1} and acadmic_year={3} and class_name=lower(ltrim(rtrim('{2}')))", BatchCode.ToUpper().Trim(), Semester, strclass, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            return (opration.Insert4Command(sql));
        }
        catch (Exception) { return -1; }
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingCourseDetails(string BatchCode, string Semester, string strclass, Int32 radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataTable dt3 = new DataTable();
        DataTable dt4 = new DataTable();
        string TotalA = "", TotalB = "", Min1 = "", Min2 = "", Min3 = "", Min4 = "", Min5 = "";
        try
        {
            string sql = string.Format("select * from tblcoursemaster where upper(BatchCode)='{0}' and semester={1} and Acadmic_Year={2} and class_name=(rtrim(ltrim('{3}')))", BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);
            DataTable dtsubject = opration.GetTable4Command(sql);
            DataView dvsubjectcode = new DataView(dtsubject);

            foreach (DataRow row in dvsubjectcode.ToTable(true, "subjectcode").Rows)
            {
                BusinessEntities bussiness = new BusinessEntities(); decimal amtA = 0, amtB = 0;
                for (int i = 8; i < 19; i++)
                {

                    if (i < 16)
                                            {
                        if (Semester == "2")
                        {
                           // dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=4 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                            dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=4 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                        }
                        else
                        {
                            if (Semester == "4")
                            {
                               // dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester in(4,3) and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}'))) ", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                                dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester in(4) and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}'))) ", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                            }
                            else
                            {
                                dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=3 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                            }
                        }
                    }
                    else
                    {
                        if (Semester == "2")
                        {

                            dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester in(1) and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}'))) ", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                        }
                        else
                        dt = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester={1} and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                    }
                    if (dt.Rows.Count > 0)
                    {
                        bussiness.SubjectCode = Convert.ToString(dt.Rows[0]["subjectCode"]);
                        bussiness.Title = Convert.ToString(dt.Rows[0]["Title"]);

                        if (Semester == "3")
                        {
                            TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam<=15 and Semester =3 and acadmic_year={2}",
                                   BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                        }
                         if(Semester=="4")
                        {
                            TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam<=15 and Semester=4 and acadmic_year={2}",
                                  BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                        }
                         if (Semester == "1")
                         {
                             TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam<=15 and Semester =3 and acadmic_year={2}",
                                   BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                         }
                         if (Semester == "2")
                         {
                             TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam<=15 and Semester =4 and acadmic_year={2}",
                                   BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                         }
                         if (Semester == "1")
                         {
                              TotalB = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam>=16 and Semester=1 and acadmic_year={2}",
                                     BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                         }
                         if (Semester == "2")
                         {
                              TotalB = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{3}' and Title='{4}' and Exam>=16 and Semester=2 and acadmic_year={2}",
                                     BatchCode.Trim().ToUpper(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, Convert.ToString(dt.Rows[0]["Title"])));
                         }
                        bussiness.UniformFee = Convert.ToDecimal(TotalA==""?"0":TotalA);
                        if (Semester == "1" || Semester == "2")
                            bussiness.UniformFee2 = Convert.ToDecimal(TotalB==""?"0":TotalB);
                        else
                            bussiness.UniformFee2 = 0;
                        bussiness.uniform = Convert.ToString(bussiness.UniformFee2 + bussiness.UniformFee);
                        if (Semester == "1" || Semester == "3")
                        {
                            dt1 = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=1 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                            dt3 = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=3 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                        }
                        if (Semester == "2" || Semester == "4")
                        {
                            dt2 = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=2 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));

                            dt4 = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=4 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                       }
                       //if (Semester == "3")
                       // {
                       //     dt3 = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=3 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                       // }
                       // if (Semester == "4")
                       // {
                       //     dt4 = opration.GetTable4Command(string.Format("select distinct a.* from tblcoursemaster a,tblbatchmaster b where a.BatchCode=b.BatchCode and a.BatchCode='{0}' and (rtrim(ltrim(a.class_name)))=(rtrim(ltrim(b.batch_for))) and semester=4 and exam={3} and a.Acadmic_Year={2} and lower(subjectcode)=lower('{4}') and class_name=(rtrim(ltrim('{5}')))", BatchCode.ToUpper().Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), i, Convert.ToString(row[0]), strclass));
                       // }

                        if (Semester == "1")
                        {
                            string firstsem = Convert.ToString(dt1.Rows.Count);
                            string firstunit = Convert.ToString(dt3.Rows.Count);
                           string sem1= Convert.ToString(dt1.Rows[0]["MinMarks"].ToString());
                           string unit1 = Convert.ToString(dt3.Rows[0]["MinMarks"].ToString());
                            if (firstsem != null || firstunit != null)
                            {
                                if (firstunit != "0" && unit1 != "NAA" && firstsem != "0" && sem1 != "NAA")
                                {
                                     bussiness.FirstSemesterMin = Convert.ToString(dt1.Rows[0]["MinMarks"]);
                                    
                                   
                                    bussiness.FirstUnitMin = Convert.ToString(dt3.Rows[0]["MinMarks"]);
                                 
                                   
                                }
                                else if (firstsem != "0" && firstunit=="1")
                                {
                                    if (unit1 == "NAA" || sem1 == "NAA")
                                    {
                                        //if (i == 17 || i == 18 || i == 19 || i == 20)
                                        //{
                                        //    bussiness.FirstUnitMin = "NAA";
                                        //}
                                    }
                                    else
                                    {
                                        bussiness.FirstUnitMin = Convert.ToString(dt3.Rows[0]["MinMarks"]);
                                    }
                                    //bussiness.FirstSemesterMin = "NAA";
                                    if (sem1 == "NAA")
                                    { }
                                    else
                                    {
                                        bussiness.FirstSemesterMin = Convert.ToString(dt1.Rows[0]["MinMarks"]);
                                    }
                                }
                                else
                                {
                                    bussiness.FirstUnitMin = "NAA";
                                    bussiness.FirstSemesterMin = "NAA";
                                }

                            }
                            else
                            {
                                bussiness.FirstUnitMin = "NAA";
                                bussiness.FirstSemesterMin = "NAA";
                            }
                       
                        }
                        if (Semester == "2")
                        {
                            string firstsem = Convert.ToString(dt2.Rows.Count);
                            string firstunit = Convert.ToString(dt4.Rows.Count);
                            string sem1 = Convert.ToString(dt2.Rows[0]["MinMarks"].ToString());
                            string unit1 = Convert.ToString(dt4.Rows[0]["MinMarks"].ToString());
                            if (firstsem != null || firstunit != null)
                            {
                                if (firstunit != "0" && unit1 != "NAA" && firstsem != "0" && sem1 != "NAA")
                                {
                                    bussiness.FirstSemesterMin = Convert.ToString(dt2.Rows[0]["MinMarks"]);


                                    bussiness.FirstUnitMin = Convert.ToString(dt4.Rows[0]["MinMarks"]);


                                }
                                else if (firstsem != "0" && firstunit == "1")
                                {
                                    if (unit1 == "NAA" || sem1 == "NAA")
                                    {
                                        //if (i == 17 || i == 18 || i == 19 || i == 20)
                                        //{
                                        //    bussiness.FirstUnitMin = "NAA";
                                        //}
                                    }
                                    else
                                    {
                                        bussiness.FirstUnitMin = Convert.ToString(dt4.Rows[0]["MinMarks"]);
                                    }
                                    //bussiness.FirstSemesterMin = "NAA";
                                    if (sem1 == "NAA")
                                    { }
                                    else
                                    {
                                        bussiness.FirstSemesterMin = Convert.ToString(dt2.Rows[0]["MinMarks"]);
                                    }
                                }
                                else
                                {
                                    bussiness.FirstUnitMin = "NAA";
                                    bussiness.FirstSemesterMin = "NAA";
                                }

                            }
                            else
                            {
                                bussiness.FirstUnitMin = "NAA";
                                bussiness.FirstSemesterMin = "NAA";
                            }
                       
                        }
                        if (Semester == "3")
                        {
                            string firstsem = Convert.ToString(dt1.Rows.Count);
                            string firstunit = Convert.ToString(dt3.Rows.Count);
                            string sem1 = Convert.ToString(dt1.Rows[0]["MinMarks"].ToString());
                            string unit1 = Convert.ToString(dt3.Rows[0]["MinMarks"].ToString());
                            if (firstsem != null || firstunit != null)
                            {
                                if (firstunit != "0" && unit1 != "NAA" && firstsem != "0" && sem1 != "NAA")
                                {
                                    bussiness.FirstSemesterMin = Convert.ToString(dt1.Rows[0]["MinMarks"]);


                                    bussiness.FirstUnitMin = Convert.ToString(dt3.Rows[0]["MinMarks"]);


                                }
                                else if (firstsem != "0" && firstunit == "1")
                                {
                                    if (unit1 == "NAA" || sem1 == "NAA")
                                    {
                                        //if (i == 17 || i == 18 || i == 19 || i == 20)
                                        //{
                                        //    bussiness.FirstUnitMin = "NAA";
                                        //}
                                    }
                                    else
                                    {
                                        bussiness.FirstUnitMin = Convert.ToString(dt3.Rows[0]["MinMarks"]);
                                    }
                                    //bussiness.FirstSemesterMin = "NAA";
                                    if (sem1 == "NAA")
                                    { }
                                    else
                                    {
                                        bussiness.FirstSemesterMin = Convert.ToString(dt1.Rows[0]["MinMarks"]);
                                    }
                                }
                                else
                                {
                                    bussiness.FirstUnitMin = "NAA";
                                    bussiness.FirstSemesterMin = "NAA";
                                }

                            }
                            else
                            {
                                bussiness.FirstUnitMin = "NAA";
                                bussiness.FirstSemesterMin = "NAA";
                            }
                       
                        }
                        if (Semester == "4")
                        {
                            string firstsem = Convert.ToString(dt2.Rows.Count);
                            string firstunit = Convert.ToString(dt4.Rows.Count);
                            string sem1 = Convert.ToString(dt2.Rows[0]["MinMarks"].ToString());
                            string unit1 = Convert.ToString(dt4.Rows[0]["MinMarks"].ToString());
                            if (firstsem != null || firstunit != null)
                            {
                                if (firstunit != "0" && unit1 != "NAA" && firstsem != "0" && sem1 != "NAA")
                                {
                                    bussiness.FirstSemesterMin = Convert.ToString(dt2.Rows[0]["MinMarks"]);


                                    bussiness.FirstUnitMin = Convert.ToString(dt4.Rows[0]["MinMarks"]);


                                }
                                else if (firstsem != "0" && firstunit == "1")
                                {
                                    if (unit1 == "NAA" || sem1 == "NAA")
                                    {
                                        //if (i == 17 || i == 18 || i == 19 || i == 20)
                                        //{
                                        //    bussiness.FirstUnitMin = "NAA";
                                        //}
                                    }
                                    else
                                    {
                                        bussiness.FirstUnitMin = Convert.ToString(dt4.Rows[0]["MinMarks"]);
                                    }
                                    //bussiness.FirstSemesterMin = "NAA";
                                    if (sem1 == "NAA")
                                    { }
                                    else
                                    {
                                        bussiness.FirstSemesterMin = Convert.ToString(dt2.Rows[0]["MinMarks"]);
                                    }
                                }
                                else
                                {
                                    bussiness.FirstUnitMin = "NAA";
                                    bussiness.FirstSemesterMin = "NAA";
                                }

                            }
                            else
                            {
                                bussiness.FirstUnitMin = "NAA";
                                bussiness.FirstSemesterMin = "NAA";
                            }
                       
                        }
                        
  
                        switch (i)
                        {
                            case 8:
                                bussiness.DDOMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 9:
                                //bussiness.OWMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.OWMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 10:
                                // bussiness.PRACMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.PRACMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 11:
                                // bussiness.ACMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.ACMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 12:
                                //  bussiness.PROMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.PROMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 13:
                                //  bussiness.TOBMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.TOBMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 14:
                                //  bussiness.HCWMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.HCWMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 15:
                                //  bussiness.OTHMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.OTHMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                                break;
                            case 16:
                                
                                //  bussiness.THEMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                bussiness.THEMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();

                                break;
                            case 17:
                            
                                    bussiness.OPMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]).ToUpper();
                                    bussiness.OPMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                           
                              
                                break;
                            case 18:
                             
                                    //  bussiness.THEMinMarks = Convert.ToString(dt.Rows[0]["minmarks"]);
                                    bussiness.PRAMaxMarks = Convert.ToString(dt.Rows[0]["maxmarks"]).ToUpper();
                              
                                break;
                        }
                    }
                }
                ilist.Add(bussiness);
            }
        }
        catch (Exception)
        {

        }
        HttpContext.Current.Session["ilist"] = ilist;
        return ilist;
    }

    [WebMethod]
    public static void DownloadFile(int strclass, string BatchCode)
    {

        List<BusinessEntities> ilist = (List<BusinessEntities>)(HttpContext.Current.Session["ilist"]);
        CreateWordFile(ilist, strclass, BatchCode);
    }

    public static void CreateWordFile(List<BusinessEntities> ilist, int ClassID, string BatchCode)
    {

        OperationClass operation = new OperationClass();
        try
        {
            int ilistCount = ilist.Count();

            decimal bookrate = 0, noterate = 0, rate;
            DataTable dtmarks = new DataTable();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/bharatmata_hs.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana ;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"\par\fs26 \b");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab\tab");

            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            string class_name = operation.ExecuteScalar4Command("select upper(Roman_Keyword) from tblclassmaster where class_name='" + ClassID + "'");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);

            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0\cf0\qj");

            strmomreport.Append(@"\par\fs22  " + Address.ToUpper() + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            strmomreport.Append(@"\par\fs22\b EXAM MARKS DETAILS \b0\cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs20 Section: " + BatchCode + @"  \tab\tab\tab    STD: " + class_name + @"\tab\tab\tab\tab   Date:" + SendDate + @" \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            //strmomreport.Append(@"{");
            //strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            Int32 i = 0;
            Int32 width = 0;

            //DataTable dtExamKeyword = operation.GetTable4Command("select exam_id,keyword from tblexammaster where exam_ID=2");

            strmomreport.Append(@"{");//stard header column

            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Subject \b0\cell \qc");

            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  DDO  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  O W \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  PRACT \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  ACT \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  PROJ  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  TOB \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  HCW  \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  OTHR \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  THEO \b0\cell \qc");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  OP  \b0\cell \qc");
            //for (i = 0; i < dtExamKeyword.Rows.Count; i++)
            //{
            //    strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + Convert.ToString(dtExamKeyword.Rows[i]["keyword"]) + @" \b0\cell \qc");
            //}

            strmomreport.Append(@"}");

            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            for (i = 1; i < 13; i++)
            {
                switch (i)
                {
                    case 1:
                        width = 500;
                        break;
                    case 2:
                        width = 2000;
                        break;
                    default:
                        width = 700;
                        break;

                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }
            strmomreport.Append(@"\row }");

            ///creating rows with value

            for (var z = 0; z < ilistCount; z++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 11; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 2:
                            width = 2000;
                            break;
                        default:
                            width = 700;
                            break;

                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                for (i = 1; i < 13; i++)
                {
                    //  DDOMaxMarks,OWMaxMarks,PRACMaxMarks,ACMaxMarks,PROMaxMarks,TOBMaxMarks,HCWMaxMarks,OTHMaxMarks,THEMaxMarks
                    int count = z + 1;
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18   " + count + @"\cell\qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].SubjectCode) + @"\cell\qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].DDOMaxMarks) + @"\cell\qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].OWMaxMarks) + @"\cell\qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].PRACMaxMarks) + @"\cell\qc");
                            break;
                        case 6:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].ACMaxMarks) + @"\cell\qc");
                            break;
                        case 7:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].PROMaxMarks) + @"\cell\qc");
                            break;
                        case 8:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].TOBMaxMarks) + @"\cell\qc");
                            break;
                        case 9:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].HCWMaxMarks) + @"\cell\qc");
                            break;
                        case 10:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].OTHMaxMarks) + @"\cell\qc");
                            break;
                        case 11:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].THEMaxMarks) + @"\cell\qc");
                            break;
                        case 12:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(ilist[z].OPMaxMarks) + @"\cell\qc");
                            break;
                    }
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 13; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 2:
                            width = 2000;
                            break;
                        default:
                            width = 700;
                            break;

                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"\row }");
            }
            rate = noterate + bookrate;
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append("}");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/primaryMarksDetails.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception)
        {

        }
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'pre%' and ltrim(rtrim(batchcode)) not like 'pri%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

}
