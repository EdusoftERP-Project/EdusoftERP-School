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
using System.Text;
using System.IO;
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;

public partial class Students_Login_PaidFees : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static List<BusinessEntities> GetPersonal(string StudentCode, string AcadmicYearCode)
    {
        HttpContext.Current.Session["SelectedAY"] = AcadmicYearCode;
        HttpContext.Current.Session["SelectedStudent"] = StudentCode;

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string select = @"SELECT DISTINCT Student_Code, a.Name + ' ' + a.Father_Name + ' ' + a.SurName AS 'Name', Res_Address, Per_Address, Caste, Sub_Caste, Category, CONVERT(VARCHAR, Birth_date, 103) AS 'Birth_date', Birth_Place, Gender, Self_Moblie_Number, Father_Mobile_number, Mother_Mobile_Number, Student_Email, Father_Email, Mother_Email, a.Gr_Number, PRN_No, a.Stream, Mother_Name,convert(varchar,b.Admission_Date,103)as Admission_Date,b.Roll_Number,c.BatchCode, Board_Code, School_Name, ISNULL(b.IsCancelled,0) AS 'Status'
FROM tblstudentmaster a, tbladmissionfeemaster b, tblbatchmaster c WHERE Student_Code = '" + StudentCode + "' AND CONVERT(VARCHAR, a.Student_Code) = b.Applicant_type AND b.Acadmic_Year = (SELECT MAX(Acadmic_Year) FROM tbladmissionfeemaster WHERE b.Batch_ID=c.Batch_ID and Applicant_type = '" + StudentCode + "')";
            DataTable dtpersonal = oc.GetTable4Command(select);

            DataSet ds = new DataSet();
            ds = new dsPersonal();

            if (dtpersonal.Rows.Count > 0)
            {
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(rows["Student_Code"]).Trim();
                    business.Name = Convert.ToString(rows["Name"]).Trim();
                    business.MotherName = Convert.ToString(rows["Mother_Name"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Name"]) == "null" ? "-" : Convert.ToString(rows["Mother_Name"]).Trim();
                    business.LocalAddress = Convert.ToString(rows["Res_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Res_Address"]) == "null" ? "-" : Convert.ToString(rows["Res_Address"]).Trim();
                    business.Address = Convert.ToString(rows["Per_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Per_Address"]) == "null" ? "-" : Convert.ToString(rows["Per_Address"]).Trim();
                    business.Caste = Convert.ToString(rows["Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Caste"]) == "N/A" ? "-" : Convert.ToString(rows["Caste"]) == "0" ? "-" : Convert.ToString(rows["Caste"]).Trim();
                    business.SubCaste = Convert.ToString(rows["Sub_Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Sub_Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub_Caste"]) == "0" ? "-" : Convert.ToString(rows["Sub_Caste"]).Trim();
                    business.Category = Convert.ToString(rows["Category"]) == string.Empty ? "-" : Convert.ToString(rows["Category"]) == "null" ? "-" : Convert.ToString(rows["Category"]).Trim();
                    business.BirthDate = Convert.ToString(rows["Birth_date"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_date"]) == "01/01/1990" ? "-" : Convert.ToString(rows["Birth_date"]).Trim();
                    business.BirthPlace = Convert.ToString(rows["Birth_Place"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_Place"]) == "null" ? "-" : Convert.ToString(rows["Birth_Place"]).Trim();
                    business.Gender = Convert.ToString(rows["Gender"]) == string.Empty ? "-" : Convert.ToString(rows["Gender"]) == "N/A" ? "-" : Convert.ToString(rows["Gender"]).Trim();
                    business.SelfMobile = Convert.ToString(rows["Self_Moblie_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Self_Moblie_Number"]) == "0" ? "-" : Convert.ToString(rows["Self_Moblie_Number"]).Trim();
                    business.FatherMobile = Convert.ToString(rows["Father_Mobile_number"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Mobile_number"]) == "0" ? "-" : Convert.ToString(rows["Father_Mobile_number"]).Trim();
                    business.MotherMobile = Convert.ToString(rows["Mother_Mobile_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]) == "0" ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]).Trim();
                    business.SelfMail = Convert.ToString(rows["Student_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Student_Email"]) == "null" ? "-" : Convert.ToString(rows["Student_Email"]) == "0" ? "-" : Convert.ToString(rows["Student_Email"]).Trim().ToLower();
                    business.FatherMail = Convert.ToString(rows["Father_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Email"]) == "null" ? "-" : Convert.ToString(rows["Father_Email"]) == "0" ? "-" : Convert.ToString(rows["Father_Email"]).Trim().ToLower();
                    business.MotherMail = Convert.ToString(rows["Mother_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Email"]) == "null" ? "-" : Convert.ToString(rows["Mother_Email"]) == "0" ? "-" : Convert.ToString(rows["Mother_Email"]).Trim().ToLower();
                    business.gr_number = Convert.ToString(rows["Gr_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Gr_Number"]) == "0" ? "-" : Convert.ToString(rows["Gr_Number"]).Trim();
                    business.PRNNumber = Convert.ToString(rows["PRN_No"]) == string.Empty ? "-" : Convert.ToString(rows["PRN_No"]) == "0" ? "-" : Convert.ToString(rows["PRN_No"]).Trim();
                    business.Stream = Convert.ToString(rows["Stream"]) == string.Empty ? "-" : Convert.ToString(rows["Stream"]).Trim();


                    business.Remarks = Convert.ToString(rows["BatchCode"]) == string.Empty ? "-" : Convert.ToString(rows["BatchCode"]) == "null" ? "-" : Convert.ToString(rows["BatchCode"]).Trim();
                    business.LeaveReason = Convert.ToString(rows["Roll_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Roll_Number"]) == "null" ? "-" : Convert.ToString(rows["Roll_Number"]);
                    business.MSTDate = Convert.ToString(rows["Admission_Date"]) == string.Empty ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]);



                    business.Board = Convert.ToString(rows["Board_Code"]) == string.Empty ? "-" : Convert.ToString(rows["Board_Code"]) == "null" ? "-" : Convert.ToString(rows["Board_Code"]).Trim();
                    business.School = Convert.ToString(rows["School_Name"]) == string.Empty ? "-" : Convert.ToString(rows["School_Name"]) == "null" ? "-" : Convert.ToString(rows["School_Name"]).Trim();
                    business.Status = Convert.ToInt32(rows["Status"]) == 0 ? "ACTIVE" : "INACTIVE";
                    business.YY = AcadmicYearCode.ToString();

                    ilist.Add(business);

                    DataRow dr1 = ds.Tables["StudentPersonal"].NewRow();
                    dr1["Student Code"] = Convert.ToString(rows["Student_Code"]).Trim().ToUpper();
                    dr1["Name"] = Convert.ToString(rows["Name"]).Trim().ToUpper();
                    dr1["Mother Name"] = Convert.ToString(rows["Mother_Name"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Name"]) == "null" ? "-" : Convert.ToString(rows["Mother_Name"]).Trim().ToUpper();
                    dr1["Local Address"] = Convert.ToString(rows["Res_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Res_Address"]) == "null" ? "-" : Convert.ToString(rows["Res_Address"]).Trim().ToUpper();
                    dr1["Native Address"] = Convert.ToString(rows["Per_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Per_Address"]) == "null" ? "-" : Convert.ToString(rows["Per_Address"]).Trim().ToUpper();
                    dr1["Caste"] = Convert.ToString(rows["Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Caste"]) == "N/A" ? "-" : Convert.ToString(rows["Caste"]) == "0" ? "-" : Convert.ToString(rows["Caste"]).Trim().ToUpper();
                    dr1["Sub Caste"] = Convert.ToString(rows["Sub_Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Sub_Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub_Caste"]) == "0" ? "-" : Convert.ToString(rows["Sub_Caste"]).Trim().ToUpper();
                    dr1["Category"] = Convert.ToString(rows["Category"]) == string.Empty ? "-" : Convert.ToString(rows["Category"]) == "null" ? "-" : Convert.ToString(rows["Category"]).Trim().ToUpper();
                    dr1["Date of Birth"] = Convert.ToString(rows["Birth_date"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_date"]) == "01/01/1990" ? "-" : Convert.ToString(rows["Birth_date"]).Trim().ToUpper();
                    dr1["Place of Birth"] = Convert.ToString(rows["Birth_Place"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_Place"]) == "null" ? "-" : Convert.ToString(rows["Birth_Place"]).Trim().ToUpper();
                    dr1["Gender"] = Convert.ToString(rows["Gender"]) == string.Empty ? "-" : Convert.ToString(rows["Gender"]) == "N/A" ? "-" : Convert.ToString(rows["Gender"]).Trim().ToUpper();
                    dr1["Student Mobile"] = Convert.ToString(rows["Self_Moblie_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Self_Moblie_Number"]) == "0" ? "-" : Convert.ToString(rows["Self_Moblie_Number"]).Trim().ToUpper();
                    dr1["Father Mobile"] = Convert.ToString(rows["Father_Mobile_number"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Mobile_number"]) == "0" ? "-" : Convert.ToString(rows["Father_Mobile_number"]).Trim().ToUpper();
                    dr1["Residence Mobile"] = Convert.ToString(rows["Mother_Mobile_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]) == "0" ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]).Trim().ToUpper();
                    dr1["Student Email"] = Convert.ToString(rows["Student_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Student_Email"]) == "null" ? "-" : Convert.ToString(rows["Student_Email"]) == "0" ? "-" : Convert.ToString(rows["Student_Email"]).Trim().ToLower();
                    dr1["Father Email"] = Convert.ToString(rows["Father_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Email"]) == "null" ? "-" : Convert.ToString(rows["Father_Email"]) == "0" ? "-" : Convert.ToString(rows["Father_Email"]).Trim().ToLower();
                    dr1["Mother Email"] = Convert.ToString(rows["Mother_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Email"]) == "null" ? "-" : Convert.ToString(rows["Mother_Email"]) == "0" ? "-" : Convert.ToString(rows["Mother_Email"]).Trim().ToLower();
                    dr1["GR Number"] = Convert.ToString(rows["Gr_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Gr_Number"]) == "0" ? "-" : Convert.ToString(rows["Gr_Number"]).Trim().ToUpper();
                    dr1["PRN Number"] = Convert.ToString(rows["PRN_No"]) == string.Empty ? "-" : Convert.ToString(rows["PRN_No"]) == "0" ? "-" : Convert.ToString(rows["PRN_No"]).Trim().ToUpper();
                    dr1["Stream"] = Convert.ToString(rows["Stream"]) == string.Empty ? "-" : Convert.ToString(rows["Stream"]).Trim().ToUpper();

                    dr1["BatchCode"] = Convert.ToString(rows["BatchCode"]) == string.Empty ? "-" : Convert.ToString(rows["BatchCode"]) == "null" ? "-" : Convert.ToString(rows["BatchCode"]).Trim().ToUpper();
                    dr1["Roll_Number"] = Convert.ToString(rows["Roll_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Roll_Number"]) == "null" ? "-" : Convert.ToString(rows["Roll_Number"]);
                    dr1["Admission_Date"] = Convert.ToString(rows["Admission_Date"]) == string.Empty ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]);


                    dr1["Board"] = Convert.ToString(rows["Board_Code"]) == string.Empty ? "-" : Convert.ToString(rows["Board_Code"]) == "null" ? "-" : Convert.ToString(rows["Board_Code"]).Trim().ToUpper();
                    dr1["School"] = Convert.ToString(rows["School_Name"]) == string.Empty ? "-" : Convert.ToString(rows["School_Name"]) == "null" ? "-" : Convert.ToString(rows["School_Name"]).Trim().ToUpper();
                    dr1["Status"] = Convert.ToInt32(rows["Status"]) == 0 ? "ACTIVE" : "INACTIVE";
                    ds.Tables["StudentPersonal"].Rows.Add(dr1);
                }
            }
            HttpContext.Current.Session["StudentPersonal"] = ds;
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetFeesDetails(string StudentCode, string AcadmicYearCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string condition = "", condition1 = "", condition2 = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            Int32 total_chk_bounced = 0;

            if (StudentCode != "")
            {
                if (StudentCode.ToLower() != "yyy")
                {
                    condition1 = condition1 + " and applicant_no='" + StudentCode.Trim() + "'";
                    condition2 = condition2 + " and  rtrim(ltrim(lower(applicant_type))) ='" + StudentCode.ToLower().Trim() + "'";
                }
            }

            /*
             * Get Batchcode based on studentCode and academicyear
             */

            string queryBatch = string.Format(@"SELECT DISTINCT Batch_ID FROM tbladmissionfeemaster WHERE Acadmic_Year = {0} AND Applicant_type = '{1}' AND ISNULL(IsCancelled, 0)=0", AcadmicYearCode, StudentCode);
            string batchcode = operation.ExecuteScalar4Command(queryBatch);

            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_ID = " + batchcode;
                }
            }

            #region suhas
            string sqladmission = string.Format(@"select Receipt_No,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Applicant_type) as code,
a.Surname+' '+a.Father_Name+' '+a.Name as 'Name',b.BatchCode,a.GR_Number,a.Discount_Fee,'Cheque_Amount'=(CASE 
     WHEN isnull(a.IsBounced,0) = 1 THEN (select Amount from tblchequebouncedetails where Convert(varchar,student_code)=a.Applicant_type and cheque_dd_no=a.Cheque_DD_No and fee_type_cheque=1)
     ELSE a.Fee_Paid
  END),Fee_Paid,(a.Total_fee-a.Discount_Fee-a.fee_paid) Balance_fee,
convert(varchar,a.created_on,103) date,
a.Total_Fee,a.Total_Fee 'Batch Fee',case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)     
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+
convert(varchar,Mother_Mobile_Number) 
else convert(varchar,Self_Moblie_Number) end 'contact',c.Student_Code,isnull(IsCancelled,0) IsCancelled ,
 case when isnull(IsBounced,0) != 1 then 0 else 1 end 'IsBounced',b.batch_id,1 tables,a.applicant_type code
from tbladmissionfeemaster a inner join tblbatchmaster b 
on a.batch_id = b.batch_id left outer join tblstudentmaster c 
on a.Applicant_type= convert(varchar,c.Student_Code)
where a.applicant_type!='new' --and isnull(a.iscancelled,0)!=1 
and a.acadmic_year={0} {1} {3}

union all


select distinct a.Receipt_No,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Applicant_No) as code,
c.Surname+' '+c.Father_Name+' '+c.Name as 'Name',b.BatchCode,a.GR_Number,00.00,'Cheque_Amount'= (CASE 
     WHEN isnull(a.IsBounced,0) = 1 THEN 
     (select Amount from tblchequebouncedetails where Convert(varchar,student_code)=a.Applicant_No and cheque_dd_no=a.Cheque_DD_No and fee_type_cheque=2)
     ELSE a.Receipt_Amount
  END),receipt_amount Fee_Paid,(balance_Amount) Balance_fee,
convert(varchar,a.created_on,103) date,d.Total_Fee,d.Total_Fee 'Batch Fee',case when isnull(Father_Mobile_number,0) != 0 then 
convert(varchar,Self_Moblie_Number)+',
'+convert(varchar,Father_Mobile_number) when ISNULL(Mother_Mobile_Number,0)!=0 then convert(varchar,Self_Moblie_Number)+',
'+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else 
convert(varchar,Self_Moblie_Number) end  'contact',
c.Student_Code,0 IsCancelled,  case when isnull(a.IsBounced,0) != 1 then 0 else 1 end 'IsBounced',b.batch_id ,2 tables,
c.student_code code
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,
tbladmissionfeemaster d
where applicant_no!='new' and fee_type=2 and a.Roll_Number=d.Roll_Number and  a.batch_id = b.batch_id and a.Applicant_No=c.Student_Code
and a.acadmic_year={0} {1} {2} 
and d.applicant_type in (select w.applicant_no from tblfeemaster w) and a.balance_amount=d.balance_fee
order by Applicant_type,tables,Receipt_No,BatchCode,Roll_Number asc",
AcadmicYearCode, condition, condition1, condition2);
            #endregion

            DataTable dtadmission = operation.GetTable4Command(sqladmission);
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                decimal GrandTotal = 0, GrandPaidFee = 0, totalbounce = 0;
                for (int i = 0; i < dtadmission.Rows.Count; i++)
                {
                    DataRow row = dtadmission.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.UserCount = Convert.ToInt32(row["Discount_Fee"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    if (Convert.ToString(row["Tables"]) == "1")
                    {

                        if (Convert.ToInt32(row["IsBounced"]) == 1)
                        {

                            bussiness.TotalFee = Convert.ToDecimal(row["Batch Fee"]);

                            bussiness.BalanceFee = Convert.ToDecimal(row["Batch Fee"]) - Convert.ToInt32(row["Discount_Fee"]);
                            string chk_bounce_admi = string.Format(@"select  isnull(IsBounced,0) IsBounced from tbladmissionfeemaster where applicant_type='{0}' and roll_number={1}
and batch_id=(select batch_id from tblbatchmaster where batchcode='{2}' and acadmic_year={3}) and acadmic_year={3} ",
row["Code"], row["Roll_Number"], row["BatchCode"], AcadmicYearCode);
                            string chkbounc_admi = operation.ExecuteScalar4Command(chk_bounce_admi);
                            bussiness.installmment_isbounced = Convert.ToString(chkbounc_admi);
                            bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                            bussiness.PaidFeeNEW = Convert.ToDecimal(row["Total_Fee"]);
                            bussiness.MenuID = Convert.ToString(row["Tables"]);
                        }
                        else
                        {
                            bussiness.TotalFee = Convert.ToDecimal(row["Batch Fee"]);
                            bussiness.BalanceFee = (Convert.ToDecimal(row["Batch Fee"]) - Convert.ToInt32(row["Discount_Fee"])) - Convert.ToDecimal(row["Fee_Paid"]);

                            string chk_bounce_admi = string.Format(@"select  isnull(IsBounced,0) IsBounced from tbladmissionfeemaster where applicant_type='{0}' and roll_number={1}
and batch_id=(select batch_id from tblbatchmaster where batchcode='{2}' and acadmic_year={3}) and acadmic_year={3} ",
    row["Code"], row["Roll_Number"], row["BatchCode"], AcadmicYearCode);
                            string chkbounc_admi = operation.ExecuteScalar4Command(chk_bounce_admi);
                            bussiness.installmment_isbounced = Convert.ToString(chkbounc_admi);
                            bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                            bussiness.MenuID = Convert.ToString(row["Tables"]);
                        }
                    }

                    else if (Convert.ToString(row["Tables"]) == "2")
                    {
                        if (Convert.ToInt32(row["IsBounced"]) == 1)
                        {
                            bussiness.TotalFee = Convert.ToDecimal(dtadmission.Rows[i]["Batch Fee"]);
                            string chk_bounce_feemaster = string.Format(@"select isnull(IsBounced,0)  isbounced from tblfeemaster where applicant_no='{0}' and roll_number={1}
and batch_id=(select batch_id from tblbatchmaster where batchcode='{2}' and acadmic_year={3}) and acadmic_year={3} and receipt_no={4} ",
    row["Code"], row["Roll_Number"], row["BatchCode"], AcadmicYearCode, row["Receipt_No"]);
                            string chkbounc_feemaster = operation.ExecuteScalar4Command(chk_bounce_feemaster);
                            bussiness.installmment_isbounced = Convert.ToString(chkbounc_feemaster);

                            bussiness.BalanceFee = ((Convert.ToDecimal(row["Balance_Fee"]) - Convert.ToDecimal(row["Cheque_amount"])) - 500) + Convert.ToDecimal(row["Cheque_amount"]);
                            bussiness.PaidFeeNEW = Convert.ToDecimal(row["fee_Paid"]);
                            bussiness.MenuID = Convert.ToString(row["Tables"]);
                        }
                        else
                        {
                            bussiness.TotalFee = Convert.ToDecimal(dtadmission.Rows[i]["Total_Fee"]);
                            string chk_bounce_feemaster = string.Format(@"select isnull(IsBounced,0)  isbounced from tblfeemaster where applicant_no='{0}' and roll_number={1}
and batch_id=(select batch_id from tblbatchmaster where batchcode='{2}' and acadmic_year={3}) and acadmic_year={3} and receipt_no={4} ",
    row["Code"], row["Roll_Number"], row["BatchCode"], AcadmicYearCode, row["Receipt_No"]);
                            string chkbounc_feemaster = operation.ExecuteScalar4Command(chk_bounce_feemaster);
                            bussiness.installmment_isbounced = Convert.ToString(chkbounc_feemaster);
                            bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                            bussiness.MenuID = Convert.ToString(row["Tables"]);
                        }

                        if (Convert.ToString(row["Cheque_amount"]) != "")
                        {
                            bussiness.TotalFee = Convert.ToDecimal(dtadmission.Rows[i]["Total_Fee"]) + 500;
                        }
                    }

                    else
                    {
                        bussiness.installmment_isbounced = "";
                    }
                    if (Convert.ToInt32(row["IsBounced"]) == 0)
                        bussiness.isbounced = 0;
                    else
                        bussiness.isbounced = 1;
                    if (Convert.ToInt32(row["IsBounced"]) == 1)
                    {
                        bussiness.GrandTotalFee = Convert.ToDecimal(row["Batch Fee"]);
                        bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                        GrandPaidFee += Convert.ToDecimal(row["Fee_Paid"]);
                    }
                    else
                    {
                        bussiness.GrandTotalFee = Convert.ToDecimal(row["Total_Fee"]);
                        bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                        GrandPaidFee += Convert.ToDecimal(row["Fee_Paid"]);
                    }
                    if ((bussiness.installmment_isbounced).ToString().ToUpper() != "1")
                    {
                        GrandPaidFee += Convert.ToDecimal(row["Fee_Paid"]);
                        bussiness.GrandTotalPaidFee = GrandPaidFee;
                        bussiness.totalbounce = totalbounce;
                    }
                    else
                    {
                        GrandPaidFee += 500;
                        totalbounce += 1;
                        bussiness.GrandTotalPaidFee = GrandPaidFee;
                    }
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Student_Code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Student_Email"] != null || dt1.Rows[0]["Student_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Student_Email"]).Length > 5)
                                sm = Convert.ToString(dt1.Rows[0]["Student_Email"]);
                        if (dt1.Rows[0]["Father_Email"] != null || dt1.Rows[0]["Father_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email"]);
                        if (dt1.Rows[0]["Mother_Email"] != null || dt1.Rows[0]["Mother_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email"]);
                        bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }
                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> GetAddnlFeesDetails(string StudentCode, string AcadmicYearCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            string select = @"SELECT b.BatchCode, Roll_Number, Receipt_No, 
CONVERT(VARCHAR, a.Created_On, 103)'Receipt_Date', Receipt_Amount,Particulars,
case 
	when ISNULL(cheque_dd_no, 0) != 0
	then 'Cheque'
	else 'Cash' end 'Mode', Cheque_DD_No
FROM tblfeemaster a,tblbatchmaster b 
WHERE Applicant_No = '" + StudentCode + "' AND a.Acadmic_Year = '" + AcadmicYearCode + "' and Fee_Type != 2 AND a.Batch_ID=b.Batch_ID;";
            DataTable dtpersonal = operation.GetTable4Command(select);
            if (dtpersonal.Rows.Count > 0)
            {
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BatchCode = Convert.ToString(rows["BatchCode"]).ToUpper();
                    business.RollNumber = Convert.ToInt32(rows["Roll_Number"]);
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt_No"]);
                    business.Date = Convert.ToString(rows["Receipt_Date"]).ToUpper();
                    business.Amount = Convert.ToDecimal(rows["Receipt_Amount"]);
                    business.Particulars = Convert.ToString(rows["Particulars"]) == string.Empty ? "-" : Convert.ToString(rows["Particulars"]).ToUpper();
                    business.Status = Convert.ToString(rows["Mode"]).ToUpper();
                    business.BankName = Convert.ToString(rows["Cheque_DD_No"]) == null ? "-" : Convert.ToString(rows["Cheque_DD_No"]) == "0" ? "-" : Convert.ToString(rows["Cheque_DD_No"]) == "" ? "-" : Convert.ToString(rows["Cheque_DD_No"]).ToUpper();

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

}