using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
//using System.Data;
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

         string strResult = "", statement = "" ,su_c="";
        OperationClass operation = new OperationClass();
   try{

       //if( Convert.ToString(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[4])=="1"){

       //su_c = operation.ExecuteScalar4Command(string.Format(@"select MAX(convert(int,isnull(form_number,0))) + 1 from tbladmissionfeemaster", Convert.ToInt32(HttpContext.Current.Session["year"])));
       //}
                if (ilist[3] == "1")
                {
                    statement = string.Format(@"if not exists (Select * from tblmcqmaster where sbjectname='{0}')
            begin insert into tblmcqmaster
                (sbjectname,semester,batch_code,class_name,created_on,created_by,acadmic_year) values ('{0}',{1},'{2}','{3}',getDate(),'{4}','{5}') select 100 end else begin select -100 end", 
                                                                                                                    
                                                                                                                    
                                                  Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4].ToUpper()), 
                                                   Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),//sem
                                                   Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),///bta
                                                   Convert.ToString(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),//class
                                                  HttpContext.Current.Session["UserID"],
                                                  HttpContext.Current.Session["year"]);
                }
                else
                {
                    statement = string.Format(@"if not exists (Select * from tblmcqmaster where sbjectname='{0}')begin update tblmcqmaster set 
        sbjectname='{0}',modifie_on=getDate(),modified_by='{1}' where subj_id='{2}' select 200 end else begin select -200 end", Convert.ToString(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5].ToUpper()), HttpContext.Current.Session["UserID"], Convert.ToInt32(ilist[6] == "" ? "0" : ilist[6] == "null" ? "0" : ilist[6]));
                }
                strResult = operation.ExecuteScalar4Command(statement);
                
                
     }catch(Exception e){

         Console.WriteLine(e);

        }

   return strResult;
    }

     [WebMethod]
     public static List<BusinessEntities> GetExistingMCQDetails(List<string> ilist)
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
             if (Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]) != 0)
             {
                 sql = string.Format(@"select subj_id,sbjectname,semester,batch_code,class_name from tblmcqmaster where  acadmic_year={0} and subj_id={1}    order by subj_id",
                                                       Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]));
             }
             else
             {

                 sql = string.Format(@"select subj_id,sbjectname,semester,batch_code,class_name from tblmcqmaster where  acadmic_year={0}   order by subj_id",
                                                       Convert.ToInt32(HttpContext.Current.Session["Year"]));
             }
             DataTable dt = opration.GetTable4Command(sql);
             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow row in dt.Rows)
                 {
                     BusinessEntities bussiness = new BusinessEntities();
                     bussiness.McqSubject = Convert.ToString(row["sbjectname"]);

                     int mcqmast = 0;
                     mcqmast = Convert.ToInt32(row["semester"]);
                     if (mcqmast == 1) {
                         bussiness.McqSemester = "First Semester";
                     
                     }
                     else if (mcqmast == 2) {

                         bussiness.McqSemester = "Second Semester";
                     }
                     else if (mcqmast == 3)
                     {
                         bussiness.McqSemester = "First Unit Test";
                     }
                     else {

                         bussiness.McqSemester = "Second Unit Test";
                     }
                     bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                     bussiness.strClass = Convert.ToString(row["class_name"]);
                     bussiness.BatchID = Convert.ToInt32(row["subj_id"]);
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
     public static List<BusinessEntities> GetMCQDetailsReport(string BatchCode, string ClassID, int Semester)
     {
         List<BusinessEntities> ilist2 = new List<BusinessEntities>();
         OperationClass opration = new OperationClass();
         if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
             opration.AcadmicYear();
         try
         {
             string sql = "";
             if (BatchCode == "YYY")
             {
                 sql = string.Format(@"select subj_id,sbjectname,semester,batch_code,class_name from tblmcqmaster where  acadmic_year={0} ",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                   BatchCode,
                  ClassID,
                  Semester
                   );
             }
             else
             {


                 sql = string.Format(@"select subj_id,sbjectname,semester,batch_code,class_name from tblmcqmaster where  acadmic_year={0} 
and batch_code='{1}'
and class_name='{2}'
and semester={3}",
                     Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    BatchCode,
                   ClassID,
                   Semester
                    );
             }
             DataTable dt = opration.GetTable4Command(sql);
             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow row in dt.Rows)
                 {
                     BusinessEntities bussiness = new BusinessEntities();
                     bussiness.McqSubject = Convert.ToString(row["sbjectname"]);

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
                     bussiness.BatchID = Convert.ToInt32(row["subj_id"]);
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

        qry = string.Format(@"begin delete from tblmcqmaster where subj_id={0} select 100 end", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}