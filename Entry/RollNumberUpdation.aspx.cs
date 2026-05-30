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
using System.Data.SqlClient;

public partial class Entry_RollNumberUpdation : System.Web.UI.Page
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
        }

    }
    
    [WebMethod]
    public static List<BusinessEntities> Getdataforgrnumber(string BatchCode, string ClassID, string Division, Int32 Isupdate,string student)
    {
        HttpCookie myCookie = HttpContext.Current.Request.Cookies["myCookie"];

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            string condition = "", sql = "";

            if (BatchCode != "" && BatchCode != "0" && BatchCode.ToUpper() != "YYY"&& BatchCode.ToUpper()!="SELECT")
                condition += " and convert(varchar,a.batch_code) in (select distinct batch_code from tblbatchmaster where lower(batchCode)=lower('" + BatchCode + "'))";
            
            if (ClassID != "" && ClassID != "0" && ClassID.ToUpper()!="SELECT")
                condition += " and a.class_name='" + ClassID + "'";
          
            if (Division.Trim() != "" && Division != "0" && Division.ToLower() != "null" && Division != null&& Division.ToUpper()!="SELECT")
                condition += " and lower(a.division)='" + Division.Trim().ToLower()+"'";
            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {

                condition += " and a.applicant_type='" + student + "'";

            }


            if (Convert.ToInt32(Isupdate) == 1)
            {
                sql = string.Format(@"select  e.student_Code 'Code',a.roll_number 'RN',Receipt_No 'Receipt No',
upper(e.surname+' '+e.name+' '+e.father_name) as 'Name',isnull(a.Gr_Number,'0') 'GR',b.batchcode,upper(e.Gender) Gender,Roman_Keyword 'STD',
convert(varchar,a.Admission_Date,103) Date,a.Division 
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e where 
a.Applicant_type=CONVERT(varchar,student_code) and a.Batch_Code=b.BatchCode and b.BatchCode=c.BatchCode and
a.Class_name=b.Batch_for and b.Batch_for=c.Class_Name and a.Division=c.division and a.Acadmic_Year=CompanyCode 
and b.Acadmic_Year=d.CompanyCode and c.Acadmic_Year=d.CompanyCode  and
a.Acadmic_Year=b.Acadmic_Year and b.Acadmic_Year=c.Acadmic_year and convert(varchar,e.student_Code)=applicant_type and a.batch_code in 
(select distinct batchcode from tblbatchmaster where acadmic_year={0} {1}) and a.Acadmic_Year={0} and a.Batch_Code in ({3}) and isnull(iscancelled,0)!=1 
order by a.surname,a.name,a.father_name,batchcode,a.roll_number asc", Convert.ToInt32(HttpContext.Current.Session["year"]), condition, Convert.ToInt32(myCookie["Year"]), BatchCodeList);
            }
            else if (Convert.ToInt32(Isupdate) == 2)
            {
                sql = string.Format(@"select e.student_Code 'Code',a.roll_number 'RN',Receipt_No 'Receipt No',
upper(e.name+' '+e.father_name+' '+e.surname) as 'Name',isnull(a.Gr_Number,'0') 'GR',convert(varchar,a.Admission_Date,103) Date,
b.batchcode,upper(e.Gender) Gender,Roman_Keyword 'STD',a.Division from tbladmissionfeemaster a,tblbatchmaster b,
tblclassmaster c,tblcompanymaster d,tblstudentmaster e where a.Applicant_type=CONVERT(varchar,student_code) and a.Batch_Code=b.BatchCode and b.BatchCode=c.BatchCode and
a.Class_name=b.Batch_for and b.Batch_for=c.Class_Name and a.Division=c.division and a.Acadmic_Year=CompanyCode 
and b.Acadmic_Year=d.CompanyCode and c.Acadmic_Year=d.CompanyCode  and
a.Acadmic_Year=b.Acadmic_Year and b.Acadmic_Year=c.Acadmic_year and convert(varchar,e.student_Code)=applicant_type and a.batch_code in (select distinct batchcode from tblbatchmaster where  
acadmic_year={0} {1}) and a.Acadmic_Year={0} and a.Batch_Code in ({3}) and isnull(iscancelled,0)!=1  order by a.Name,a.father_name,a.surname,batchcode,a.roll_number asc",
                            Convert.ToInt32(HttpContext.Current.Session["year"]), condition, Convert.ToInt32(myCookie["Year"]),BatchCodeList);
            }
            else if (Convert.ToInt32(Isupdate) == 3)
            {
                sql = string.Format(@"select distinct e.student_Code 'Code',a.roll_number 'RN',Receipt_No 'Receipt No',
upper(e.surname+' '+e.name+' '+e.father_name) as 'Name',Gender,convert(varchar,a.Admission_Date,103) Date,
isnull(a.Gr_Number,'0')  'GR',b.batchcode,Roman_Keyword 'STD',a.Division
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e where 
a.Applicant_type=CONVERT(varchar,student_code) and a.Batch_Code=b.BatchCode and b.BatchCode=c.BatchCode and
a.Class_name=b.Batch_for and b.Batch_for=c.Class_Name and a.Division=c.division and a.Acadmic_Year=CompanyCode
and b.Acadmic_Year=d.CompanyCode and c.Acadmic_Year=d.CompanyCode and
a.Acadmic_Year=b.Acadmic_Year and b.Acadmic_Year=c.Acadmic_year and convert(varchar,e.student_Code)=applicant_type and a.batch_code in (select distinct batchcode 
from tblbatchmaster where  acadmic_year={0} {1}) and
 a.Acadmic_Year={0} and a.Batch_Code in ({3}) and isnull(iscancelled,0)!=1  order by Gender,name, batchcode,a.roll_number asc", Convert.ToInt32(HttpContext.Current.Session["year"]), condition, Convert.ToInt32(myCookie["Year"]),BatchCodeList);
            }
            else if (Convert.ToInt32(Isupdate) == 4)
            {
                sql = string.Format(@"select distinct isnull(a.Roll_Number,0) RN,applicant_type 'Code',Receipt_No 'Receipt No',
acadmicyear 'Year',a.Surname +' '+a.Name+' '+ a.Father_Name as 'Name',upper(b.BatchCode) BatchCode,upper(e.Gender) Gender,upper(a.GR_Number) GR,
convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'STD',a.Division
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e where 
a.acadmic_year=d.CompanyCode and b.Acadmic_Year=d.CompanyCode and c.Acadmic_Year=d.CompanyCode and a.class_name=c.class_name and a.division=c.division  and convert(varchar,e.student_code)=applicant_type and 
a.batch_code=b.batchcode and a.acadmic_year={0} and a.Batch_Code in ({3}) and isnull(iscancelled,0)!=1 {1} order by RN asc",
                               Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Convert.ToInt32(myCookie["Year"]),BatchCodeList);
            }
            DataTable dtadmission = operation.GetTable4Command(sql);

            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                  
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.Gender = Convert.ToString(row["Gender"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.strClass = Convert.ToString(row["STD"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
            throw;
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateMarkDetailsold(List<string> ilist)
    {
        string strResult = "";
        string condition = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (ilist[0].ToUpper() != "SELECT")
             
            {
                condition += "batch_code='" + ilist[0] + "'";

            }
            if (ilist[6] != "0")
            {
                condition += "and class_name='" + ilist[6] + "'";
            }
            if (ilist[7].ToUpper() != "SELECT")
            {
                condition += "and isnull(division,'')='" + ilist[7] + "' and";
            }
            string insertstatement = "";

                    insertstatement = string.Format(@"if  exists(select * from tbladmissionfeemaster where {9}  applicant_type='{1}'  and roll_number={3} and acadmic_year={5})
                    begin
                        --update tbladmissionfeemaster set roll_number={4},Modified_On=getdate(),Modified_By={8} where receipt_no={2} and acadmic_year={5}                    
                        update tbladmissionfeemaster set roll_number={4},Modified_On=getdate(),Modified_By={8} where applicant_type='{1}' and acadmic_year={5}
                        if '{1}'!='NEW'
                        begin
                            update tblfeemaster set roll_number={4} where applicant_no='{1}' and acadmic_year={5}
                            update tblstudentattendencedetails set roll_number={4} where studentcode={1} and acadmic_year={5}
                            update tblstudentMarksDetails set roll_number={4} where studentcode={1} and acadmic_year={5}		                                           
                            update tblStudentsRemarksDetailsForResult set roll_no={4} where studentcode='{1}' and Acadmic_Year={5}
                            update tblstudentattendencedetailsMonthly set Roll_Number={4} where studentcode='{1}' and Acadmic_Year={5}
                            update tblotherfee set Roll_Number={4} where applicant_no='{1}' and Acadmic_Year={5}
                            update tblbookfee set Roll_Number={4} where applicant_no='{1}' and Acadmic_Year={5}
                            update tblStudentRegisterforDance set Roll_Number={4} where applicant_type='{1}' and Acadmic_Year={5}
                            update tbluniformfee set Roll_Number={4} where applicant_no='{1}' and Acadmic_Year={5}
                            update tblStudentRegisterforBus set Roll_Number={4} where applicant_type='{1}' and Acadmic_Year={5}
                            update tblotherfee set Roll_Number={4} where Applicant_No='{1}' and Acadmic_Year={5}
                            select 1
                        end
                        else begin select -2 end
                    end else begin select -3 end", ilist[0], ilist[1], ilist[2], ilist[3],ilist[4],
                             Convert.ToInt32(HttpContext.Current.Session["Year"]),ilist[6], ilist[7],
                             Convert.ToInt32(HttpContext.Current.Session["UserID"]),condition);

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string InsertupdateMarkDetails(List<RollData> studentList)
    {
        try
        {
            if (studentList == null || studentList.Count == 0)
            {
                return "No Data Found";
            }
            DataTable dt = new DataTable();
            dt.Columns.Add("ApplicantType");
            dt.Columns.Add("NewRollNo");
            foreach (var item in studentList)
            {
                dt.Rows.Add(item.ApplicantType,item.NewRollNo);
            }

            SqlConnection con = new OperationClass().GetConnection(); 
            new SqlCommand(@" CREATE TABLE #TempRoll ( ApplicantType VARCHAR(100), NewRollNo INT ) ", con).ExecuteNonQuery();
            using (SqlBulkCopy bulk = new SqlBulkCopy(con))
            { 
                bulk.DestinationTableName =  "#TempRoll";
                bulk.WriteToServer(dt);
            }
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            int userid = Convert.ToInt32( HttpContext.Current.Session["UserID"]);           
            string updateQuery = string.Format(@"update AF set AF.roll_number = T.NewRollNo, AF.Modified_On = GETDATE(), AF.Modified_By = {0} from tbladmissionfeemaster AF inner join #TempRoll T on AF.applicant_type = T.ApplicantType where AF.acadmic_year = {1};
                                                 update FM set FM.roll_number = T.NewRollNo from tblfeemaster FM inner join #TempRoll T on FM.applicant_no = T.ApplicantType where FM.acadmic_year = {1};
                                                 update SAD set SAD.roll_number = T.NewRollNo from tblstudentattendencedetails SAD inner join #TempRoll T on SAD.studentcode = T.ApplicantType where SAD.acadmic_year = {1};
                                                 update SMD set SMD.roll_number = T.NewRollNo from tblstudentMarksDetails SMD inner join #TempRoll T on SMD.studentcode = T.ApplicantType;
                                                 update SR set SR.roll_no = T.NewRollNo from tblStudentsRemarksDetailsForResult SR inner join #TempRoll T on SR.studentcode = T.ApplicantType where SR.Acadmic_Year = {1};
                                                 update SAM set SAM.Roll_Number = T.NewRollNo from tblstudentattendencedetailsMonthly SAM inner join #TempRoll T on SAM.studentcode = T.ApplicantType where SAM.Acadmic_Year = {1};
                                                 update OFE set OFE.Roll_Number = T.NewRollNo from tblotherfee OFE inner join #TempRoll T on OFE.applicant_no = T.ApplicantType where OFE.Acadmic_Year = {1};
                                                 update BF set BF.Roll_Number = T.NewRollNo from tblbookfee BF inner join #TempRoll T on BF.applicant_no = T.ApplicantType where BF.Acadmic_Year = {1};
                                                 update DNC set DNC.Roll_Number = T.NewRollNo from tblStudentRegisterforDance DNC inner join #TempRoll T on DNC.applicant_type = T.ApplicantType where DNC.Acadmic_Year = {1};
                                                 update UF set UF.Roll_Number = T.NewRollNo from tbluniformfee UF inner join #TempRoll T on UF.applicant_no = T.ApplicantType where UF.Acadmic_Year = {1};
                                                 update BUS set BUS.Roll_Number = T.NewRollNo from tblStudentRegisterforBus BUS inner join #TempRoll T on BUS.applicant_type = T.ApplicantType where BUS.Acadmic_Year = {1};
                                                 update OF2 set OF2.Roll_Number = T.NewRollNo from tblotherfee OF2 inner join #TempRoll T on OF2.Applicant_No = T.ApplicantType where OF2.Acadmic_Year = {1};",userid,year);
            new SqlCommand(updateQuery, con).ExecuteNonQuery();
            con.Close();
            return "1";           
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    public class RollData
    {
        public string ApplicantType { get; set; }

        public string ReceiptNo { get; set; }

        public string OldRollNo { get; set; }

        public string NewRollNo { get; set; }

        public string Batch { get; set; }

        public string ClassID { get; set; }

        public string Division { get; set; }

        public string RadioValue { get; set; }
    }
}

