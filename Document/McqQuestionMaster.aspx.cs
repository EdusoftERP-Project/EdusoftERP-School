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
                  //  business.GRNumber = Convert.ToString(dt["Gr_Number"]);

            // business.Date= ((Convert.ToString(dt["AadharCard"])) == "NULL"? "": (Convert.ToString(dt["AadharCard"])));
                    business.Date = ((Convert.ToString(dt["Per_Address"])) == "NULL" ? "" : (Convert.ToString(dt["Per_Address"])));


            ilist.Add(business);
        }
        }
    }  
     

                


                
            catch(Exception ex)
              {

                  
                }
    return ilist;
}

     [WebMethod]
     public static string InsertupdateMarkDetails(List<string> ilist)
     {
     string strResult = "", statement = "", su_c = "";
     OperationClass operation = new OperationClass();
     try
     {

         //if( Convert.ToString(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[4])=="1"){

         //su_c = operation.ExecuteScalar4Command(string.Format(@"select MAX(convert(int,isnull(form_number,0))) + 1 from tbladmissionfeemaster", Convert.ToInt32(HttpContext.Current.Session["year"])));
         //}

         if (ilist[6] == "Option-A")
             ilist[6] = ilist[7];
         if (ilist[6] == "Option-B")
             ilist[6] = ilist[8];
         if (ilist[6] == "Option-C")
             ilist[6] = ilist[9];
         if (ilist[6] == "Option-D")
             ilist[6] = ilist[10];


         if (ilist[3] == "1")
         {
             statement = string.Format(@"if not exists (Select * from tblmcqQuestionMster where Question='{4}')
            begin insert into tblmcqQuestionMster
       (
subjectname,--0
semester,--1
batch_code,--2
class_name,--3
Question,--4
Answer,--5
option_A,--6
option_B,--7
option_c,--8
option_D, --9
created_on,
created_by,
acadmic_year)        
values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',getDate(),'{10}','{11}') select 100 end else begin select -100 end",


                                           Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4].ToUpper()),//subj
                                            Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2].ToUpper()),//sem
                                            Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),///btach
                                            Convert.ToString(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1].ToUpper()),//class
                                            Convert.ToString(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5].ToUpper()),//ques
                                            Convert.ToString(ilist[6] == "" ? "0" : ilist[6] == "null" ? "0" : ilist[6].ToUpper()),//Ans
                                            Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7].ToUpper()),//op1
                                            Convert.ToString(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8].ToUpper()),//op2
                                            Convert.ToString(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9].ToUpper()),//op3
                                            Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10].ToUpper()),//op4
                                            HttpContext.Current.Session["UserID"],
                                           HttpContext.Current.Session["year"]);
         }
         else
         {
             statement = string.Format(@"if  exists (Select * from tblmcqQuestionMster where q_id='{8}')
        begin update tblmcqQuestionMster 
        set 
Question='{0}',--0
Answer='{1}',--1
option_A='{2}',--2
option_B='{3}',--3
option_c='{4}',--4
option_D='{5}', --5
modified_on=getDate(),
modified_by='{6}',
acadmic_year='{7}' where q_id='{8}'and acadmic_year='{7}'  select 200 end else begin select -200 end",


                                            Convert.ToString(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5].ToUpper()),//ques
                                            Convert.ToString(ilist[6] == "" ? "0" : ilist[6] == "null" ? "0" : ilist[6].ToUpper()),//Ans
                                            Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7].ToUpper()),//op1
                                            Convert.ToString(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8].ToUpper()),//op2
                                            Convert.ToString(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9].ToUpper()),//op3
                                            Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10].ToUpper()),//op4
                                            HttpContext.Current.Session["UserID"],
                                           HttpContext.Current.Session["year"],
                                           Convert.ToString(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11].ToUpper())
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
             if (ilist[1] == "I")
                 ilist[1] = "FIRST";
             else if (ilist[1] == "II")
                 ilist[1] = "SECOND";
             else if (ilist[1] == "III")
                 ilist[1] = "THIRD";
             else if (ilist[1] == "IV")
                 ilist[1] = "FOUR";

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
     public static List<BusinessEntities> GetExistingMCQQuestionDetails(List<string> ilist)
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

             if (Convert.ToInt32(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]) != 0)
             {
                 sql = string.Format(@"Select q_id,subjectname,semester,batch_code,class_name,Question,Answer,option_A,option_B,option_c,option_D from tblmcqQuestionMster  where  acadmic_year={0} and q_id={1}   order by subjectname",
                                                       Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]));
             }
             else
             {

                 sql = string.Format(@"Select q_id,subjectname,semester,batch_code,class_name,Question,Answer,option_A,option_B,option_c,option_D from tblmcqQuestionMster  where  acadmic_year={0}   order by subjectname",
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
                         bussiness.McqSemester = "FIRST SEMESTER";
                     }
                     else if (mcqmast == 2)
                     {
                         bussiness.McqSemester = "SECOND SEMESTER";
                     }
                     else if (mcqmast == 3)
                     {
                         bussiness.McqSemester = "FIRST UNIT TEST";
                     }
                     else
                     {
                         bussiness.McqSemester = "SECOND UNIT TEST";
                     }
                     bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                     bussiness.strClass = Convert.ToString(row["class_name"]);
                     bussiness.Question = Convert.ToString(row["Question"]);
                     bussiness.option_A = Convert.ToString(row["option_A"]);
                     bussiness.option_B = Convert.ToString(row["option_B"]);
                     bussiness.option_c = Convert.ToString(row["option_c"]);
                     bussiness.option_D = Convert.ToString(row["option_D"]);
                     bussiness.Answer = Convert.ToString(row["Answer"]);
                     bussiness.BatchID = Convert.ToInt32(row["q_id"]);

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

         qry = string.Format(@"begin delete from tblmcqQuestionMster where q_id={0} select 100 end", Id);
         dt = operation.GetTable4Command(qry);
         strResult = operation.ConvertDataTableTojSonString(dt);

         return strResult;
     }
       
}