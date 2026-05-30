using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Globalization;

public partial class Entry_StudentRegisterforDanceEntry : System.Web.UI.Page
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
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }

    [WebMethod]
    public static string InsertupdateDance(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[8] != "null" && ilist[8] != "" && ilist[8] != "dd/MM/yyyy" && ilist[8] != null)
            {
                date = DateTime.ParseExact(ilist[8], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[8] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[8] = null;
            }

            string insertstatement = "";
            
            if (ilist[9] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblStudentRegisterforDance where applicant_type='{1}' and acadmic_year={0})
begin insert into tblStudentRegisterforDance(Acadmic_Year,applicant_type,
Batch_Code,Class_name,Division,Roll_Number,GR_Number,dancetype,dancefee,registrationdate,Created_By,Created_On)
values({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}',{8},'{9}',{10},Getdate()) select 100 end else begin select 50 end ", 
                                   Convert.ToInt32(HttpContext.Current.Session["Year"]),ilist[0], ilist[1], ilist[2], 
   ilist[3], ilist[4], ilist[5], ilist[10], ilist[7],ilist[8], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblStudentRegisterforDance where applicant_type='{0}' and acadmic_year={9})
begin update tblStudentRegisterforDance set
applicant_type='{0}',Batch_Code='{1}',Class_name='{2}',Division='{3}',Roll_Number='{4}',GR_Number='{5}',dancetype='{6}',dancefee='{7}', 
Modified_On=Getdate(),modified_By={8},registrationdate='{10}'
where applicant_type={0} and acadmic_year={9}
select 150 end else begin select 50 end 
", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[10], ilist[7],Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                         Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[8]);
                
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDetails(string code )
    {
        OperationClass operation = new OperationClass();        
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sqladmisson = "";
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (code == "0")

                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.gr_number,
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',Roman_Keyword+'/'+upper(a.Division) as 'Std',
isnull(convert(varchar,a.registrationdate,103),'') Date,a.registrationdate,
b.batchcode 'Batch',Dance_Type,a.DanceFee 
from tblStudentRegisterforDance a,tblclassmaster b ,tblstudentmaster c,tbldancefeemaster d
where a.class_name=b.class_name and a.Batch_code=b.BatchCode and applicant_type=student_code 
and a.division=b.division and a.acadmic_year={0} and a.batch_Code in ({1}) and 
Code=DanceType", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
            else
                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.ID,a.gr_number,
isnull(convert(varchar,a.registrationdate,103),'') Date,a.registrationdate,
upper(surname) 'surname',upper(name) 'name',upper(Father_Name) 'Father_Name',a.class_name 'STD',upper(a.Division) as 'DIV',
a.Division Div ,b.batchcode 'Batch',dancetype,dancefee from tblStudentRegisterforDance a,tblclassmaster b ,tblstudentmaster c
where a.class_name=b.class_name and a.Batch_code=b.BatchCode and applicant_type=student_code and a.division=b.division
and a.acadmic_year={0} and a.batch_Code in ({2}) and ID='{1}'
", Convert.ToInt32(HttpContext.Current.Session["Year"]), code, BatchCodeList);
            
            DataTable dtadmission = operation.GetTable4Command(sqladmisson);

            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                if (code == "0")
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                       
                        
                        string StudentID = operation.ExecuteScalar4Command(string.Format(@"select distinct ID from tblstudentregisterfordance  
where applicant_type='{1}' and roll_number='{2}' and acadmic_year={0}",
                               Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["Code"]), Convert.ToInt32(row["roll_number"])));
                        bussiness.ID = Convert.ToInt32(StudentID);
                        bussiness.StudentCode = Convert.ToString(row["Code"]).Trim();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.dancefee = Convert.ToDecimal(row["dancefee"]);
                        bussiness.DanceType = Convert.ToString(row["Dance_Type"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        bussiness.Date = Convert.ToString(row["Date"]);
                        ilist.Add(bussiness);
                    }
                }
                else
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ID = Convert.ToInt32(row["ID"]);
                        bussiness.StudentCode = Convert.ToString(row["Code"]).Trim();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.Division = Convert.ToString(row["DIV"]);
                        bussiness.dancefee = Convert.ToDecimal(row["dancefee"]);

                        string dancetype = operation.ExecuteScalar4Command(string.Format(@"select distinct code from tbldancefeemaster a,tblstudentregisterfordance  b
where a.Code=b.DanceType and  DanceType='{1}' and b.acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["Dancetype"])));

                        bussiness.DanceType = Convert.ToString(dancetype);
                        bussiness.Date = Convert.ToString(row["Date"]);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (student.Trim() != "")
            {
                string sqlgetstudent = string.Format(@"select distinct applicant_type, surname,name,father_name,
batch_code,class_name,gr_number,roll_number,division from tbladmissionfeemaster where lower(applicant_type)!='new' and 
applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0 and batch_code in ({2}) ", 
                       student, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
                DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_name"]);
                        bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    
    [WebMethod]
    public static decimal GetDanceFees(string Dancetype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();

            string sql = "";

            sql = string.Format(@"select isnull(dancefee,'0.00') from tbldancefeemaster where  
                dance_type='{0}' and acadmic_year={1}", Dancetype, Convert.ToInt32(HttpContext.Current.Session["year"]));
            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);

        }
        catch (Exception)
        {
            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDanceType()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            string sqlTution = string.Format(@"select distinct Code,Dance_type,DanceFee from tbldancefeemaster where acadmic_year={0}",
Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = operation.GetTable4Command(sqlTution);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["Code"]);
                    business.DanceType = Convert.ToString(rows["Dance_type"]).ToUpper();
                    business.DanceFee = Convert.ToDecimal(rows["DanceFee"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string DeleteStudentDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string val = "0";
        string sql = "";
        try
        {

            if (code == "0")
                val = "0";
            else
                sql = string.Format("delete from tblstudentregisterfordance where ID={0} and acadmic_year={1} select {0}", code,Convert.ToInt32(HttpContext.Current.Session["year"]));
            val = opration.ExecuteScalar4Command(sql);
        }
        catch (Exception)
        {
        }
        return val;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtmain = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtml_DanceEntry(dtmain, "StudentRegisterforDanceEntry", "Student Register For Dance", 0);

        }
        catch (Exception)
        {
            throw;
        }

    }

}
