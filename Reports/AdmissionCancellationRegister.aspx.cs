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
using System.Globalization;
using System.IO;
using System.Text;
public partial class Reports_AdmissionCancellationRegister : System.Web.UI.Page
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
            string New_UserName_forDisplay = myCookie["New_UserName_forDisplay"].ToString().ToUpper();


            HttpContext.Current.Session["New_UserName_forDisplay"] = New_UserName_forDisplay;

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
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
order by  case
when BatchCode= 'PRE-PRIMARY' THEN 1
WHEN BatchCode= 'PRIMARY' THEN 2
WHEN BatchCode= 'SECONDARY' THEN 3
WHEN BatchCode= 'JR.COLLEGE' THEN 4
END ",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                business.BatchCode1 = Convert.ToString(dtstandard.Rows[i]["batchId"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceipt(string startdate, string enddate, string student, string batchcode, string Classname, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //if (startdate != "" && enddate == "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //    orderClause = " order by a.created_on asc";
            //}
            //if (startdate != "" && enddate != "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");
            //    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("MM/dd/yyyy");
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
            //    orderClause = " order by a.created_on asc";
            //}
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_code asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "1")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and c.batch_Code in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by a.created_on asc";
            }
            if (batchcode != "")
            {
                if (Classname.ToLower() != "select" && Classname.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and  (rtrim(ltrim(lower(c.class_name))) ='" + Classname.ToLower().Trim() + "')";
                }
                orderClause = " order by a.created_on asc";
            }

            if (Division != "")
            {
                if (Division.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and c.Division in (select Division from tbladmissionfeemaster where rtrim(ltrim(lower(Division)))='" + Division.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by a.created_on asc";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            //            DataTable dtadmission = operation.GetTable4Command(
            //                    string.Format(@"select  a.Receipt_No 'Receipt No',isnull(Roll_Number,0) 'RN',
            //upper(a.Applicant_type) as 'Student Code',Name +' '+Father_Name+' '+ Surname as 'Name',upper(BatchCode) BatchCode,
            //upper(c.class_name) class,upper(GR_Number) GR,a.Fee_Paid 'Paid Fees',a.fee_refund 'Refund Fee',fee_deduct 'Balance Fees',
            //convert(varchar,a.created_on,103) Date,'{3}' 'Acadmic Year'
            //from tbladmissioncancellationdetails a,tblbatchmaster b,tbladmissionfeemaster c
            //where c.batch_code = b.batchcode and a.acadmic_year=b.acadmic_year and c.class_name=b.batch_for and 
            //a.receipt_no=c.receipt_no and c.acadmic_year={0} {1} {2}", 
            //              Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"])));
            DataTable dtadmission = operation.GetTable4Command(
                  string.Format(@"  select  convert(varchar,a.created_on,103) Date,convert(varchar,a.created_on,108) Time,upper(BatchCode) as Section,upper(c.class_name)+'/'+upper(c.Division) as 'Standard/Division',isnull(Roll_Number,0) 'Roll No',
upper(a.Applicant_type) as 'Student Code',Name +' '+Father_Name+' '+ Surname as 'Student Name',
upper(GR_Number) GR,a.Fee_Paid 'Paid Fees',a.fee_refund 'Refund Fee',fee_deduct 'Balance Fees','{3}' 'Acadmic Year',c.receipt_no 'Receipt No', a.Reason_Cancellation 'Reason For Cancellation', Upper(d.UserName) as 'Refund by'
from tbladmissioncancellationdetails a,tblbatchmaster b,tbladmissionfeemaster c, tblusermaster d
where a.acadmic_year=b.acadmic_year and a.acadmic_year=c.acadmic_year   
and c.batch_code = b.batchcode and c.class_name=b.batch_for 
and a.Applicant_type=c.Applicant_type and  isnull(c.IsCancelled,0)=1 and a.Created_By = d.UserId 
-- and isnull(c.IsCancelled,0)=isnull(a.IsCancelled,0) 
and c.acadmic_year={0} and c.batch_code in ({4})  {1} {2}",
           Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"]), BatchCodeList));
          
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                int cnt = 0;
                decimal GrandTotal = 0, GrandPaidFee = 0,GrandBalanceFee=0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]).ToLower() != "new" ? Convert.ToString(row["Roll No"]) : Convert.ToString(row["Student Code"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Student Name"]);
                    bussiness.BatchCode = Convert.ToString(row["Section"]);
                    bussiness.ClassFor = Convert.ToString(row["Standard/Division"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.AdditionalFee = Convert.ToDecimal(row["Refund Fee"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    //bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                   // bussiness.BalanceFee = Convert.ToDecimal(row["Balance Fees"]);
                    GrandBalanceFee += Convert.ToDecimal(row["Refund Fee"]);
                    bussiness.GrandTotalBalanceFee = GrandBalanceFee;


                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.Time = Convert.ToString(row["Time"]);
                    bussiness.ParentName = Convert.ToString(row["Reason For Cancellation"]);
                    bussiness.StuAddress = Convert.ToString(row["Refund by"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',
isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Father_Email_Address,'') Father_Email_Address,isnull(Mother_Email_Address,'')Mother_Email_Address

                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Student Code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";

                        if (dt1.Rows[0]["Father_Email_Address"] != null || dt1.Rows[0]["Father_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email_Address"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email_Address"]);
                        if (dt1.Rows[0]["Mother_Email_Address"] != null || dt1.Rows[0]["Mother_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]);
                       // bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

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
                        //bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }

                  //  bussiness.IsCencelled = Convert.ToBoolean(row["IsCancelled"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {
            throw;
         
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceiptOnBatchEnter(string startdate, string enddate, string student, string batchcode, string classname)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            //if (student != "")
            //{
            //    if (student.ToLower() != "yyy")
            //    {
            //        condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            //    }
            //    orderClause = "  order by a.batch_id asc";

            //}
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and c.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by BatchCode asc";
            }
            //if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            //{
            //    condition = condition + " and  rtrim(ltrim(lower(applicant_type)))='new'";
            //    orderClause = "  order by a.batch_id asc";

            //}

            // selectstatment = string.Format(@"select Emp_Id ,Name,convert(varchar,joint_date,103) joint_date ,b.Designation,Mobile_No from employee_master a,designation_master b where a.designation=b.id  {0}", condition);
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select a.Receipt_No 'Receipt No',
isnull(Roll_Number,0) 'RN',
upper(Applicant_type) as 'Student Code',
Name +' '+
Father_Name+' '+ Surname as 'Name',

upper(BatchCode) BatchCode,
upper(GR_Number) GR,
a.Fee_Paid 'Paid Fees',
fee_deduct 'Balance Fees',convert(varchar,a.created_on,103) Date,'{3}'  'Acadmic Year'
 from tbladmissioncancellationdetails a,tblbatchmaster b,tbladmissionfeemaster c where c.batch_id = b.batch_id 
and a.receipt_no=c.receipt_no and c.acadmic_year={0}
and c.batch_code in ({4})
{1} {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"]),BatchCodeList));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
               // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
                int cnt = 0;
                decimal GrandTotal = 0, GrandPaidFee = 0, GrandBalanceFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                   bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]).ToLower() != "new" ? Convert.ToString(row["RN"]) : Convert.ToString(row["Student Code"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    //bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance Fees"]);
                    GrandBalanceFee += Convert.ToDecimal(row["Balance Fees"]);
                    bussiness.GrandTotalBalanceFee = GrandBalanceFee;


                    bussiness.Date = Convert.ToString(row["Date"]);

                    string sqlsmsquery = string.Format(@"select Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Student Code"]));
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
                       // bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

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

                   
                   // bussiness.IsCencelled = Convert.ToBoolean(row["IsCancelled"]);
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
    public static List<BusinessEntities> GetAdmissionReceiptOnStudentEnter(string startdate, string enddate, string student, string batchcode, string classname)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            //DateTime datestart = new DateTime();
            //DateTime dateend = new DateTime();
            //if (startdate != "" && enddate == "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");

            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

            //    orderClause = " order by a.created_on asc";
            //}
            //if (startdate != "" && enddate != "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");


            //    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("MM/dd/yyyy");

            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

            //    orderClause = " order by a.created_on asc";
            //}
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by c.batch_id asc";

            }
            //if (batchcode != "")
            //{
            //    if (batchcode.ToLower() != "yyy")
            //    {
            //        //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
            //        condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            //    }
            //    orderClause = " order by a.created_on asc";
            //}
            //if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            //{
            //    condition = condition + " and  rtrim(ltrim(lower(applicant_type)))='new'";
            //    orderClause = "  order by a.batch_id asc";

            //}

            // selectstatment = string.Format(@"select Emp_Id ,Name,convert(varchar,joint_date,103) joint_date ,b.Designation,Mobile_No from employee_master a,designation_master b where a.designation=b.id  {0}", condition);
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select a.Receipt_No 'Receipt No',
isnull(Roll_Number,0) 'RN',
upper(Applicant_type) as 'Student Code',
Name +' '+
Father_Name+' '+ Surname as 'Name',

upper(BatchCode) BatchCode,
upper(GR_Number) GR,
a.Fee_Paid 'Paid Fees',
fee_deduct 'Balance Fees',convert(varchar,a.created_on,103) Date,'{3}'  'Acadmic Year'
 from tbladmissioncancellationdetails a,tblbatchmaster b,tbladmissionfeemaster c where
c.batch_id = b.batch_id and a.receipt_no=c.receipt_no and c.acadmic_year={0} and c.batch_code in ({4})
{1} {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"]),BatchCodeList));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
               HttpContext.Current.Session["dt"] = dtadmission;
               // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0, GrandBalanceFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                   bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]).ToLower() != "new" ? Convert.ToString(row["RN"]) : Convert.ToString(row["Student Code"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    //bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance Fees"]);
                    GrandBalanceFee += Convert.ToDecimal(row["Balance Fees"]);
                    bussiness.GrandTotalBalanceFee = GrandBalanceFee;


                    bussiness.Date = Convert.ToString(row["Date"]);


                    string sqlsmsquery = string.Format(@"select Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Student Code"]));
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
                        //bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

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


                   // bussiness.IsCencelled = Convert.ToBoolean(row["IsCancelled"]);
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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Reports_AdmissionCancellationRegister rac = new Reports_AdmissionCancellationRegister();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            rac.createhtml(dtadmission, "AdmissionCancellationRegister", "Admission Cancellation Report", 0);

        }
        catch (Exception ex)
        {
            
            throw;
        }
       
    }


    public void createhtml(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + SchoolName + "</font></div>");
                //sb.Append("<div align='center' style='width:1200px;'><font size='3px'>" + HearderName + "-" + date1 + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                
                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'>");
                sb.Append("<B>");
                sb.Append("Sr No");
                sb.Append("</B>");
                sb.Append("</Td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    if (dt.Columns[z].ColumnName == "GR" || dt.Columns[z].ColumnName == "Balance Fees" || dt.Columns[z].ColumnName == "Acadmic Year" || dt.Columns[z].ColumnName == "Paid Fees" || dt.Columns[z].ColumnName == "Refund Fee" || dt.Columns[z].ColumnName == "Student Code")
                    {
                    }
                    else
                    {

                        sb.Append("<Td align='center'>");
                        sb.Append("<B>");
                        sb.Append(dt.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                Int32 ss = 1;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(ss);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (dt.Columns[i].ColumnName == "GR" || dt.Columns[i].ColumnName == "Balance Fees" || dt.Columns[i].ColumnName == "Acadmic Year" || dt.Columns[i].ColumnName == "Paid Fees" || dt.Columns[i].ColumnName == "Refund Fee" || dt.Columns[i].ColumnName == "Student Code")
                        { }
                        else
                        {
                            sb.Append("<Td align='center'>");
                            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");
                        }
                    }
                    sb.Append("</TR>");
                    ss += 1;
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }


    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {
            //data.TrimEnd(",","");
            //data = data.Replace(",", "");
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            // char[] MyChar = { ',', ' ' };
            //  string NewString = data1.TrimEnd(MyChar);
            //data1 = data1.TrimEnd(",");
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

}