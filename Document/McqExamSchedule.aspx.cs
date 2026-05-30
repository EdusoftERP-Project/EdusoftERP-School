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


public partial class Master_AadharCard : System.Web.UI.Page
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

    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No={0})
begin Select Student_Code from tblstudentmaster where Ref_No={0} end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode)
   {
    OperationClass operation =new OperationClass();
    string insertstatement=" ";
       
    List<BusinessEntities>ilist = new List<BusinessEntities>();
    string condition="";
    try
    {
        if (batch != "Select" && batch != "" && batch != "YYY")
        {
            condition += "and b.batch_code='" + batch + "'";
        }
        if (standard != "Select" && standard != "")
        {
            condition += "and b.Class_name='" + standard + "'";
        }
        if (division != "Select" && division != "")
        {
            condition += "and b.division='" + division + "'";
        }
        if(studentcode !="Select" && studentcode !="YYY")
        {
            condition += "and a.student_Code ='" + studentcode +"'";
        }
        if (division != "")
        {
            insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,
b.Roll_Number,a.Gr_Number,isnull(a.AadharCard,'') AadharCard,isnull(a.Per_Address,'') Per_Address
from tblstudentmaster a,tbladmissionfeemaster b where  b.Acadmic_Year={0}{1}
 and convert(varchar,a.Student_Code)=b.Applicant_type and b.iscancelled=0  order by b.roll_number", HttpContext.Current.Session["year"], condition);
        }
        else
        {
            //                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,AadharCard
            //from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} {1} and  convert(varchar,a.Student_Code)=b.Applicant_type  and (AadharCard !='null' and AadharCard!='') order by b.roll_number", HttpContext.Current.Session["year"], condition);
            //            }

//            insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,
//b.Roll_Number,a.Gr_Number,isnull(a.AadharCard,'') AadharCard,isnull(a.Per_Address,'') Per_Address
//from tblstudentmaster a,tbladmissionfeemaster b where  b.Acadmic_Year={0}{1}
// and convert(varchar,a.Student_Code)=b.Applicant_type and 
//   (Per_Address !='') order by b.roll_number", HttpContext.Current.Session["year"], condition);
        }

         DataTable datamission= operation.GetTable4Command(insertstatement);
        if(datamission.Rows.Count >0)
        {
        
          foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Name = Convert.ToString(dt["name"]);
                    business.StudentCode = Convert.ToString(dt["student_Code"]);
                    business.Status = Convert.ToString(dt["Standard"]);
                    business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);
                    business.studPerAddress = Convert.ToString(dt["Per_Address"]);
                  //business.GRNumber = Convert.ToString(dt["Gr_Number"]);

                  //business.Date= ((Convert.ToString(dt["AadharCard"])) == "NULL"? "": (Convert.ToString(dt["AadharCard"])));
                    business.Date = ((Convert.ToString(dt["Per_Address"])) == "NULL" ? "" : (Convert.ToString(dt["Per_Address"])));

            ilist.Add(business);
        }
        }
    }  
        catch(Exception ex)
              {
                  throw ex;
              }
    return ilist;
}

     [WebMethod]
     public static string InsertupdateMarkDetails(List<string> ilist)
     {
         string strResult = "", statement = "", su_c = "";
         OperationClass operation = new OperationClass();
         DateTime datestart = new DateTime();
         DataTable dtadmission1 = new DataTable();
         DateTime dateend = new DateTime();
     try
     {
         if (ilist[6] != "" && ilist[6] != "")
         {
             datestart = DateTime.ParseExact(ilist[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
             ilist[6] = datestart.ToString("MM/dd/yyyy");
         }
         //if( Convert.ToString(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[4])=="1"){

         //su_c = operation.ExecuteScalar4Command(string.Format(@"select MAX(convert(int,isnull(form_number,0))) + 1 from tbladmissionfeemaster", Convert.ToInt32(HttpContext.Current.Session["year"])));
         //}
         if (ilist[4] == "1")
         {
             statement = string.Format(@"if not exists (Select * from tblExamScheduleMaster where subjectname='{0}')
            begin insert into tblExamScheduleMaster
       (
subjectname,--0
semester,--1
batch_code,--2
class_name,--3
totalmarks,--4
shed_Date,--5
start_time,--6
end_time, --7
created_on,--
created_by,--8
acadmic_year,--9
AM,--10
PM,--11
totalQuestions--12
)        
values ('{0}',{1},'{2}','{3}',{4},'{5}','{6}','{7}',getDate(),{8},{9},'{10}','{11}',{12}) select 100 end else begin select -100 end",
                                           Convert.ToString(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3].ToUpper()),//subj
                                            Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),//sem
                                            Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),///btach
                                            Convert.ToString(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),//class
                                            Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]),//totmarks
                                            Convert.ToString(ilist[6] == "" ? "0" : ilist[6] == "null" ? "0" : ilist[6]),//shed_dt
                                            Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]),//start_time
                                            Convert.ToString(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]),//end_time
                                            HttpContext.Current.Session["UserID"],
                                            HttpContext.Current.Session["year"],
                                            Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),//am
                                            Convert.ToString(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11]),//pm
                                            Convert.ToInt32(ilist[12] == "" ? "0" : ilist[12] == "null" ? "0" : ilist[12])//totquestion
                                           );
         }
         else
         {
             statement = string.Format(@"if  exists (Select * from tblExamScheduleMaster where Exam_id={6})
        begin update tblExamScheduleMaster 
        set 
totalmarks={0},--5
shed_Date='{1}',--6
start_time='{2}',--7
end_time='{3}', --8
modified_on=getDate(),
modified_by={4},
AM='{7}',
PM='{8}',
totalQuestions={9}
        where Exam_id={6} and acadmic_year={5}  select 200 end else begin select -200 end",

                                            Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]),//totmarks
                                            Convert.ToString(ilist[6] == "" ? "0" : ilist[6] == "null" ? "0" : ilist[6]),//shed_dt
                                            Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]),//start_time
                                            Convert.ToString(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]),//end_time
                                            HttpContext.Current.Session["UserID"],
                                           HttpContext.Current.Session["year"],
                                           Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]),
                                            Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),//am
                                            Convert.ToString(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11]),
                                            Convert.ToInt32(ilist[12] == "" ? "0" : ilist[12] == "null" ? "0" : ilist[12])
                                           );
         }
         strResult = operation.ExecuteScalar4Command(statement);
     }
     catch (Exception e)
     {
         Console.WriteLine(e);
     }
     return strResult;
 }

     [WebMethod]
     public static List<BusinessEntities> GetMcqSubject(List<string> ilist)
     {
         List<BusinessEntities> ilist2 = new List<BusinessEntities>();
         OperationClass operation = new OperationClass();
         try
         {
             string sql = string.Format("Select sbjectname from tblmcqmaster where batch_code='{0}'and class_name='{1}'and semester={2}and acadmic_year={3}  ",
                                                                                           Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()), 
                                                                                           Convert.ToString(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1].ToUpper()),
                                                                                           Convert.ToInt16(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                                                                                           Convert.ToInt32(HttpContext.Current.Session["Year"]));
             DataTable dtstandard = operation.GetTable4Command(sql);
             for (int i = 0; i < dtstandard.Rows.Count; i++)
             {
                 BusinessEntities business = new BusinessEntities();
                 business.ClassFor = Convert.ToString(dtstandard.Rows[i]["sbjectname"]);
                 ilist2.Add(business);
             }
         }
         catch (Exception ex)
         {
         }
         return ilist2;


     }

     [WebMethod]
     public static List<BusinessEntities> GetExistingMCQExamScheduleDetails(List<string> ilist)
     {
         List<BusinessEntities> ilist2 = new List<BusinessEntities>();
         OperationClass opration = new OperationClass();
         if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
             opration.AcadmicYear();
         try
         {
             string sql = "";

             //             sql = string.Format(@"select sbjectname,semester,batch_code,class_name from tblmcqmaster where batch_code='{0}' and  class_name='{1}' and  semester={2} 
             //                and  acadmic_year={3}   order by subj_id", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),
             //                                                         Convert.ToString(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
             //                                                         Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
             //                                                    Convert.ToInt32(HttpContext.Current.Session["Year"]));

             if (Convert.ToInt32(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[4]) != 0)
             {
                 sql = string.Format(@"select * from tblExamScheduleMaster   where  acadmic_year={0} and Exam_id={1}   order by subjectname",
                                                       Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]));
             }
             else
             {
                 sql = string.Format(@"select * from tblExamScheduleMaster  where  acadmic_year={0}   order by subjectname",
                                           Convert.ToInt32(HttpContext.Current.Session["Year"]));
             }

             DataTable dt = opration.GetTable4Command(sql);
             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow row in dt.Rows)
                 {
                     BusinessEntities bussiness = new BusinessEntities();
                     bussiness.McqSubject = Convert.ToString(row["subjectname"]);

                     int mcqmast = 0;
                     mcqmast = Convert.ToInt32(row["semester"]);
                     if (mcqmast == 1)
                     {
                         bussiness.McqSemester = "First Semester";
                     }
                     else if (mcqmast == 2)
                     {
                         bussiness.McqSemester = "Second Semester";
                     }
                     else if (mcqmast == 3)
                     {
                         bussiness.McqSemester = "First Unit Test";
                     }
                     else
                     {
                         bussiness.McqSemester = "Second Unit Test";
                     }
                     bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                     bussiness.strClass = Convert.ToString(row["class_name"]);

                    //bussiness.Question = Convert.ToString(row["Question"]);

                     bussiness.option_A = Convert.ToString(row["totalmarks"]);

                      DateTime d = new DateTime();                 
                      d = Convert.ToDateTime(row["shed_Date"]);
                      var    d2= d.ToShortDateString();

                     // DateTime shed_Date2 = new DateTime();
                     //shed_Date2 = DateTime.ParseExact(d2, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                     //d2 = shed_Date2.ToString("MM/dd/yyyy");

                     bussiness.option_B = d2;

                   //  TimeSpan t1 = new TimeSpan();
                     
                   ////  DateTime t1 = new DateTime();
                   //  t1 = (TimeSpan) (row["start_time"]);
                   //  // var a = ""; var b = "";var c = "";
                   //  var h = t1.Hours;// TotalMinutes;
                   //  var m = t1.Minutes;// Minutes;
                   //  var start_time = h + ":" + m;

                    //  a= t1.Add(
                    //  b=  t1.ToLongTimeString();
                   //   c=  t1.ToLocalTime();

                     var t1 = Convert.ToString(row["start_time"]);
                    
                     string[] t11 = t1.Split(':');
                     var h = t11[0];
                     var m = t11[1];
                     var start_time = h + ":" + m;

                     bussiness.AM =Convert.ToString( (row["AM"]));
                    
                     bussiness.option_c = start_time + " " + bussiness.AM;

                     //TimeSpan t2 = new TimeSpan();                    
                     //t2 = (TimeSpan)(row["end_time"]);
                     //// var a = ""; var b = "";var c = "";
                     //var h1 = t2.Hours;// TotalMinutes;
                     //var m2 = t2.Minutes;// Minutes;
                     //var end_time = h1 + ":" + m2;

                     var t2 = Convert.ToString(row["end_time"]);
                     string[] t22 = t2.Split(':');
                     var h1 = t22[0];
                     var m2 = t22[1];
                     var end_time = h1 + ":" + m2;

                     bussiness.PM = Convert.ToString((row["PM"]));
                     bussiness.option_D = end_time + " " + bussiness.PM;
                         
                     //Convert.ToString(row["end_time"]);
                     //bussiness.Answer = Convert.ToString(row["Answer"]);

                     bussiness.BatchID = Convert.ToInt32(row["Exam_id"]);

                     bussiness._StuAge = Convert.ToInt32(row["totalQuestions"]);

                     ilist2.Add(bussiness);
                 }
             }
         }
         catch (Exception ex)
         {
             return null;
         }
         return ilist2;
     }

     [WebMethod]
     public static string Delete2(int Id)
     {
         string strResult = string.Empty;
         DataTable dt = new DataTable();
         string qry = string.Empty;
         OperationClass operation = new OperationClass();

         qry = string.Format(@"begin delete from tblExamschedulemaster where Exam_id={0} select 100 end", Id);
         dt = operation.GetTable4Command(qry);
         strResult = operation.ConvertDataTableTojSonString(dt);

         return strResult;
     }
       
}