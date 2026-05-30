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
using System.Globalization;
using System.Web.Services;

public partial class Entry_Elegibilitycases : System.Web.UI.Page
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
    public static string InsertupdateElegibilitystudentDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            DateTime dateFormsubmission = new DateTime();

            if (ilist[7] != "" && ilist[7] != "null" && ilist[7] != "dd/mm/yyyy")
            {
                dateFormsubmission = DateTime.ParseExact(ilist[7], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[7] = dateFormsubmission.ToString("MM/dd/yyyy");
            }
            else
                ilist[7] = null;

            if (ilist[9] != "" && ilist[9] != "null" && ilist[9] != "dd/mm/yyyy")
            {
                dateFormsubmission = DateTime.ParseExact(ilist[9], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[9] = dateFormsubmission.ToString("MM/dd/yyyy");
            }
            else
                ilist[9] = null;

            string insertstatement = "";
            if (ilist[15] == "1")
            {
                                                                //select * from tbleligibilitystudentdetails where Batch_Code='PRIMARY' and StudentCode='2184' and Class_Name='FIRST'  and Division='A' and acadmic_year=7
                insertstatement = string.Format(@"if not exists(select * from tbleligibilitystudentdetails where Batch_Code='{0}' and StudentCode={1} and Class_Name='{5}'  and Division='{5}' and acadmic_year={15} )
begin
insert into tbleligibilitystudentdetails(Batch_Code,StudentCode,Name,Gr_Number,Roll_Number,Class_Name,Division,Form_eligibility_Submission_date,Elegibility_Cert_No,Elegibility_Date,Remark1,Remark2,Remarks3,IsFilled,IsGiven,acadmic_year,Created_By,Created_On)
                                        values('{0}',      {1},  '{2}',  '{3}',    '{4}',       '{5}',       '{6}',                '{7}',               '{8}',               '{9}',     '{10}', '{11}', '{12}',    {13},   {14},      {15},       {16},  GETDATE()    )
                                         

select @@IDENTITY
end else begin select -2 end",
                             Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),
                             ilist[1], ilist[2], ilist[3], ilist[4], ilist[5],
                              Convert.ToString(ilist[6] == "" ? "0" : ilist[6] == "null" ? "0" : ilist[6]),
                             ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], 
                             Convert.ToInt32(HttpContext.Current.Session["Year"]),
                             Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                            // Convert.ToInt32(HttpContext.Current.Session["Year"]),
                            // Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            }
            else
            {
                 insertstatement = string.Format(@"if exists(select * from tbleligibilitystudentdetails where Batch_Code='{10}' and StudentCode={11} and Class_Name='{12}' and acadmic_year={9} )
begin
update tbleligibilitystudentdetails
set 
       Form_eligibility_Submission_date='{0}',Elegibility_Cert_No='{1}',
Elegibility_Date='{2}',Remark1='{3}',Remark2='{4}',Remarks3='{5}',IsFilled={6},IsGiven={7},modified_by={8},modified_on= GETDATE()
where acadmic_year={9} and Batch_Code='{10}' and StudentCode='{11}' and Class_Name='{12}'  select 50 end  ",
                   ilist[7] ,  //0
                   ilist[8],   //1
                   ilist[9] ,//2
                   ilist[10],//3
                   ilist[11], ilist[12], ilist[13], ilist[14],  //7
                    Convert.ToInt32(HttpContext.Current.Session["UserID"]),//8
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),//9
                    ilist[0],
                    ilist[1],
                   ilist[5]);

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingPrivateDetails(string BatchID, string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string sql = "";

            sql = string.Format(@"select distinct    a.*,a.ID as  Batch_ID,a.Batch_Code,a.Batch_Code,a.Class_Name as strclass,a.Division,convert(varchar,a.created_on,103)
 createdon,convert(varchar,Elegibility_Date,103) Givendate,convert(varchar,Form_eligibility_Submission_date,103) FilledDate,
 upper(b.name) +' '+upper(b.father_name)+' '+upper(b.surname) as'strname',Self_Moblie_Number,Father_Mobile_number,
 Mother_Mobile_Number from  tbleligibilitystudentdetails a,tblstudentmaster b
 ,tbladmissionfeemaster c where 
a.StudentCode=b.Student_Code and a.Batch_Code=c.Batch_Code
 and a.Acadmic_Year=c.Acadmic_Year and c.Acadmic_Year=c.Acadmic_year 

  and a.Acadmic_year={2} and StudentCode='{0}' and c.Batch_Code in( select BatchCode from tblbatchmaster where Batch_ID='{1}')
 and lower(c.Applicant_type) != 'new'", StudentCode, BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.StudentCode = Convert.ToString(row["StudentCode"]);
                    bussiness.Name = Convert.ToString(row["strname"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["strname"]).ToUpper();
                    bussiness.ClassGroup = Convert.ToString(row["strclass"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper(); //Batch_Code
                    bussiness.BatchFor = Convert.ToString(row["Batch_Code"]).ToUpper();

                    bussiness.Date = Convert.ToString(row["createdon"]);
                    bussiness.Isfilled = Convert.ToBoolean(row["Isfilled"]);
                    bussiness.Isgiven = Convert.ToBoolean(row["Isgiven"]);
                    bussiness.GivenDate = Convert.ToString(row["Givendate"]) == "01/01/1900" ? "" : Convert.ToString(row["Givendate"]);
                    bussiness.FilledDate = Convert.ToString(row["FilledDate"]) == "01/01/1900" ? "" : Convert.ToString(row["FilledDate"]);
                    bussiness.EnrollNo = Convert.ToString(row["Elegibility_Cert_No"]);
                    bussiness.Remark1 = Convert.ToString(row["Remark1"]) == "null" ? "" : Convert.ToString(row["Remark1"]).ToUpper();
                    bussiness.Remark2 = Convert.ToString(row["Remark2"]) == "null" ? "" : Convert.ToString(row["Remark2"]).ToUpper();
                    bussiness.Remark3 = Convert.ToString(row["Remarks3"]) == "null" ? "" : Convert.ToString(row["Remarks3"]).ToUpper();

                    bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"]);
                    bussiness.FatherMobile = Convert.ToString(row["Father_Mobile_number"]);
                    bussiness.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"]);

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
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select Batch_ID,c.student_code,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name)
 as'name',a.gr_number,a.roll_number,Class_Name,Division,case when isnull(Father_Mobile_number,0) != 0  
  then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)    
   when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,
   Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact',Board from 
   tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c
    where applicant_type = convert(varchar,c.student_code) and a.Batch_Code=b.BatchCode and a.Batch_Code in(select distinct BatchCode from 
    tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and Acadmic_Year={1}) 
    and c.student_code not in (select StudentCode from tbleligibilitystudentdetails where Acadmic_Year={1}) and a.Applicant_type=c.Student_Code
    and a.Acadmic_Year=b.Acadmic_Year and b.Acadmic_Year=c.Acadmic_year and a.Acadmic_Year=c.Acadmic_year and a.Class_Name=b.Batch_for
    and a.Roll_Number=c.Roll_Number and a.Form_Number=c.Form_Number
and lower(Board) not like 'maha%' order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]); 
                    bussiness.Board = Convert.ToString(row["Board"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    HttpContext.Current.Session["000"] = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.ClassGroup = Convert.ToString(row["Class_Name"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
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
    public static string GetBatchCode(string BatchID, string BatchID1)
    {
        OperationClass operation = new OperationClass();
        return operation.ExecuteScalar4Command(string.Format(@"select BatchCode from tblbatchmaster where BatchCode='{0}'", BatchID1));
    }



    //exact batchcode enter in update
    [WebMethod]
    public static List<BusinessEntities> GetstudentDetailsDetailsOnUpdation(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Batch_ID,Board,isnull(isboard,0) isboard,b.Class_Name,Batch_for,BatchCode,b.Batch_Code,b.Division,Student_Code,
a.Name +' ' +a.Father_Name+' '+a.SurName as 'name',
a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number 
from tblstudentmaster a,tbleligibilitystudentdetails b,tblbatchmaster c,tbladmissionfeemaster d
where a.student_code = StudentCode and b.Batch_Code=c.BatchCode and b.acadmic_year={1} and
 b.Batch_Code in(select distinct BatchCode from tblbatchmaster where 
 lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) 
 and acadmic_year={1}) and 
  convert(varchar,a.student_code) = applicant_type and lower(applicant_type) != 'new'  and 
 b.StudentCode in(select distinct StudentCode from tbleligibilitystudentdetails where 
 lower(ltrim(rtrim(Batch_Code)))=lower(ltrim(rtrim('{0}'))) 
 and acadmic_year={1})
  
and b.Acadmic_Year=c.Acadmic_year 
 and b.Batch_Code=c.BatchCode and b.StudentCode=a.Student_Code and a.Student_Code=d.Applicant_type
 and c.BatchCode=d.Batch_Code and d.Class_Name=c.Batch_for
order by Roll_Number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Board = Convert.ToString(row["Board"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.ClassGroup = Convert.ToString(row["Class_Name"]);
                    //bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                    //bussiness.SurName = Convert.ToString(row["SurName"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["SurName"]);
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"]);
                    bussiness.FatherMobile = Convert.ToString(row["Father_Mobile_number"]);
                    bussiness.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //on enter starting word fo batchcode in addition
    [WebMethod]
    public static List<BusinessEntities> GetstudentDetailsOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
         //   string sql = string.Format("select Board_Code,c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(BatchCode) like lower('{0}%') and Acadmic_Year={1}) and c.student_code not in (select StudentCode from tbleligibilitystudentdetails where Acadmic_Year={1}) and lower(Board_Code) not like 'mah%' order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select Board_Code,c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(BatchCode) like lower('{0}%') and Acadmic_Year={1}) and c.student_code not in (select StudentCode from tbleligibilitystudentdetails where Acadmic_Year={1}) and ISNULL(iscancelled,0)=0
and LTRIM(RTRIM(Board_Code)) not like ltrim(rtrim('maharashtra%'))  order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Board = Convert.ToString(row["Board_Code"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Class = Convert.ToInt32(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Divison"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Divison"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //exact batchcode enter in addition
    [WebMethod]
    public static List<BusinessEntities> GetstudentDetailsDetailsOnEnter(string StudentCode, string BatchID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Batch_ID,batch_for,BatchCode,b.Batch_Code,Division,Class_Name,Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,
Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c 
where b.Batch_Code=c.BatchCode and convert(varchar,a.student_code) = applicant_type and lower(applicant_type) != 'new' 
and b.Batch_Code='{1}' and a.acadmic_year={2} and applicant_type='{0}'
 and a.student_code not in (select StudentCode from tbleligibilitystudentdetails where Acadmic_Year={2}) 
 
 and a.Acadmic_Year=b.Acadmic_Year and b.Acadmic_Year=c.Acadmic_year and a.Acadmic_Year=c.Acadmic_year and b.Class_Name=c.Batch_for
    and a.Roll_Number=b.Roll_Number and a.Form_Number=b.Form_Number
    
    order by student_code", StudentCode, BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchFor = Convert.ToString(row["batch_for"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                    bussiness.SurName = Convert.ToString(row["SurName"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["SurName"]);
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"]);
                    bussiness.FatherMobile = Convert.ToString(row["Father_Mobile_number"]);
                    bussiness.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"]);
                    bussiness.ClassGroup = Convert.ToString(row["Class_Name"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    //on enter starting word fo batchcode in updation
    [WebMethod]
    public static List<BusinessEntities> GetstudentDetailsForUpdationOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Board_Code,BatchCode,b.batch_Id,b.Division,b.class,Student_Code,b.Name,b.Gr_Number,b.roll_number,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' 
from tblstudentmaster a,tbleligibilitystudentdetails b,tblbatchmaster c
where a.student_code = StudentCode and b.batch_id=c.batch_id and a.acadmic_year={1} and b.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(BatchCode)like lower('{0}%') and acadmic_year={1})
order by student_code", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Board = Convert.ToString(row["Board_Code"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.ID = Convert.ToInt32(row["batch_id"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();
                    bussiness.Class = Convert.ToInt32(row["class"]);
                    //bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                    //bussiness.SurName = Convert.ToString(row["SurName"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["SurName"]);
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

}
