using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
public partial class Entry_MissExpEntry : System.Web.UI.Page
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
    public static string InsertupdateExamFee(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            DateTime datecheque = new DateTime();

            if (ilist[7] != "null" && ilist[7] != "" && ilist[7] != "dd/MM/yyyy")
            {
                datecheque = DateTime.ParseExact(ilist[7], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[7] = datecheque.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[7] = null;
            }
            string insertstatement = "";
            if (ilist[12] == "1")
            {
                Int32 ReceiptNo =
Convert.ToInt32(
operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(isnull(receipt_no,0)),0)+1 from tblfeemaster where acadmic_year={0} and fee_type=7", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                insertstatement = string.Format(@"insert into tblfeemaster(
Acadmic_Year,
Applicant_No,
GR_Number,
Batch_Id,
Roll_Number,
Receipt_Amount,
Particulars,
Fee_Type,
Cheque_Date,
Cheque_DD_No,
Bank_Name,
Branch,
Created_On,
Created_By,receipt_no,LastName,Student_Name,Middle_Name,class_id,division,AdditionFee_ID)
values(
{0},'{1}','{2}',{3},{4},{5},'{6}',{7},'{8}',{9},'{10}','{11}',getdate(),{12},{13},'{14}','{15}','{16}',{17},'{18}',{19}
) select {13}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3],
                 ilist[4], ilist[5], ilist[6],
                       ilist[7], Convert.ToInt32(ilist[8] == "null" ? "0" : ilist[8] == "" ? "0" : ilist[8]), ilist[9], ilist[10],
                       Convert.ToInt32(HttpContext.Current.Session["UserID"]), ReceiptNo, ilist[15].ToUpper(), ilist[16].ToUpper(), ilist[17].ToUpper(), ilist[18], ilist[19], ilist[20]);
            }
            else
            {
                insertstatement = string.Format(@"update tblfeemaster set
Acadmic_Year={0},
Applicant_No='{1}',
GR_Number='{2}',
Batch_Id={3},
Roll_Number={4},
Receipt_Amount={5},
Particulars='{6}',
Fee_Type={7},
Cheque_Date='{8}',
Cheque_DD_No={9},
Bank_Name='{10}',
Branch='{11}',
Modified_On=getdate(),
Created_By={12},
LastName='{14}',
Student_Name='{15}',
Middle_Name='{16}',
class_id={17},
division='{18}',
AdditionFee_ID={19}
where receipt_no={13} and acadmic_year={0} and fee_type=7
 select {13} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4],
 ilist[5], ilist[6],
 ilist[7], Convert.ToInt32(ilist[8] == "null" ? "0" : ilist[8] == "" ? "0" : ilist[8]), ilist[9], ilist[10],
      Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11], ilist[15].ToUpper(), ilist[16].ToUpper(), ilist[17].ToUpper(),ilist[18],ilist[19],ilist[20]);
            }

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingFeeEntryDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string sql = string.Format(@"select a.Receipt_No,
a.Acadmic_Year,
isnull(a.Roll_Number,0) Roll_Number,
Applicant_no,
isnull(Surname,'')Surname,
isnull(Name,'') Name,
isnull(Father_Name,'') Father_Name,
a.Batch_ID,
isnull(a.GR_Number,0) GR_Number,
Receipt_Amount Fee_Paid,
balance_Amount,
isnull(a.Cheque_DD_No,0) Cheque_DD_No,
isnull(a.Bank_Name,'') Bank_Name,
isnull(a.Branch,'') Branch
,BatchCode,Batch_for,particulars
,convert(varchar,a.Cheque_date,103) Chequedate,convert(varchar,a.Due_Date,103) DueDate,convert(varchar,a.Created_On,106) CreatedOn,convert(varchar,a.Created_On,101) Created_On,convert(varchar,c.Due_Date,103) PreviousDueDate,a.class_id,a.division,AdditionFee_ID from tblfeemaster a,tblbatchmaster b,tbladmissionfeemaster c where a.batch_id =b.Batch_ID 
and c.Applicant_type in (select convert(varchar,Applicant_No) from tblfeemaster where Receipt_No={0} and fee_type=7  and Acadmic_Year={1})
 and  a.Receipt_No={0} and fee_type=7 and a.Acadmic_Year={1}", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                    bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["CreatedOn"]);
                    bussiness.Applicant = Convert.ToString(row["Applicant_No"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                    bussiness.Particulars = Convert.ToString(row["particulars"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["particulars"]).ToUpper();
                    bussiness.Class = Convert.ToInt32(row["class_ID"]);
                    bussiness.NO = Convert.ToInt32(row["AdditionFee_ID"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select Receipt_no Receiptno,isnull(Roll_Number,0) Rollnumber,upper(LastName+' '+Middle_Name+' '+Student_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',upper(Applicant_no) 'code', balance_amount 'TotalFee',receipt_amount 'PaidFee',(balance_amount - receipt_amount ) 'Balance',convert(varchar,a.created_on,103) date,Batch_for 'Class',b.Stream,Class_Group, case when isnull(upper(Subjects),'')= 'null' then '' end subjects,particulars,isnull(upper(Division),'') division,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,semester,Regular_Fees,Late_Fees,Processing_Fees,subjectcode,Board_Exam,Junior_Degree,
isnull(LastName,'') LastName,
isnull(Student_Name,'') Student_Name,
isnull(Middle_Name,'') Middle_Name from tblbatchmaster b,tblfeemaster a where a.batch_id=b.batch_Id and fee_type= 4 and a.receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            HttpContext.Current.Session["FileName"] = HttpContext.Current.Session["FileName"] = operationclass.createExamReceiptTextFile(dt, "misfeereceipt.txt", "MIS fee");

        }
        catch (Exception)
        {

            throw;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> GetAdditionalFeesType(string BatchID, string Class_ID)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select b.ID, Additional_Type,Fee_Amount From tbladditionalfeemaster a,tbladditionaltypemaster b Where a.Additional_Type_ID = b.ID and Batch_Id={0} and Class_Id={1} and Acadmic_Year={2}", BatchID, Class_ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Remark1 = Convert.ToString(row["Additional_Type"]);
                    bussiness.Remark2 = Convert.ToString(row["Fee_Amount"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }

    [WebMethod]
    public static string GetAdditionalFees(string ID)
    {
        OperationClass operation = new OperationClass();
        string Additional = "0.00";
        try
        {

            Additional = operation.ExecuteScalar4Command(
                    string.Format(@"select isnull(Fee_Amount,0) From tbladditionalfeemaster a,tbladditionaltypemaster b 
Where a.Additional_Type_ID = b.ID and a.id={0} and Acadmic_Year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            
        }
        catch (Exception)
        {
            return "0.00";
        }
        return Additional;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }


                DataTable dtadmission = operation.GetTable4Command(
                        string.Format(@"select student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,Class_ID,batchcode,b.batch_Id,b.division,isnull(c.Term_FeeII,0) Term_FeeII,b.Roll_Number,batch_for
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and isnull(iscancelled,0)=0 {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.Class = Convert.ToInt32(row["class_ID"]);
                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                        ilist.Add(bussiness);
                    }
                }
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }
}
