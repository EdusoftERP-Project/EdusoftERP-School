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
public partial class Reports_Elegibilitycasestudentregister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetElegibilitytudentDetails(string batchcode, Int32 IsFilled, Int32 IsGiven)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "";

            if (batchcode != "")
            {
                condition = " rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                condition1 = " and IsFilled=" + IsFilled + " and IsGiven=" + IsGiven;
            }

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct
isnull(a.Roll_Number,0) RN,
convert(varchar,Student_Code) as code,
a.Name +' '+
Father_Name+' '+ Surname as 'Name',
upper('{2}') batchcode,isnull(Self_Moblie_Number,0) Self_Moblie_Number,isnull(Father_Mobile_number,0) Father_Mobile_number,isnull(Mother_Mobile_Number,0) Mother_Mobile_Number,convert(varchar(12),Form_eligibility_Submission_date,103) 'Form Date',Elegibility_Cert_No 'Enrollment Cert. No',convert(varchar(12),Elegibility_Date,103) 'Enrollment Date',isnull(Remark1,'') Remark1,isnull(Remark2,'') Remark2,isnull(Remarks3,'') Remarks3
from tblstudentmaster a,tbleligibilitystudentdetails b where  a.student_code = b.studentcode  and a.acadmic_year={0} and batch_id in(select distinct batch_id from tblbatchmaster where {1} and acadmic_year={0}) {3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, batchcode, condition1));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "PendingExamFeeRegister", "Pending Exam Fee Register");
                //int cnt = 0;
                //decimal grandBalanceFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    // cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.SrNo = cnt;
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);

                    if (Convert.ToString(row["Self_Moblie_Number"]) != "0")
                        bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"]);

                    if (Convert.ToString(row["Father_Mobile_number"]) != "0")
                        bussiness.SelfMobile = bussiness.SelfMobile + "," + Convert.ToString(row["Father_Mobile_number"]);

                    if (Convert.ToString(row["Mother_Mobile_Number"]) != "0")
                        bussiness.SelfMobile = bussiness.SelfMobile + "," + Convert.ToString(row["Mother_Mobile_Number"]);

                    bussiness.FilledDate = Convert.ToString(row["Form Date"]) == "01/01/1900" ? "Not Filled" : Convert.ToString(row["Form Date"]);
                    bussiness.GivenDate = Convert.ToString(row["Enrollment Date"]) == "01/01/1900" ? "Not Given" : Convert.ToString(row["Enrollment Date"]);
                    bussiness.EnrollNo = Convert.ToString(row["Enrollment Cert. No"]);

                    if (Convert.ToString(row["Remark1"]) != "")
                        bussiness.Remarks = "1. " + Convert.ToString(row["Remark1"]);

                    if (Convert.ToString(row["Remark2"]) != "")
                        bussiness.Remarks = bussiness.Remarks + "<br/>2. " + Convert.ToString(row["Remark2"]);

                    if (Convert.ToString(row["Remarks3"]) != "")
                        bussiness.Remarks = bussiness.Remarks + "<br/>3. " + Convert.ToString(row["Remarks3"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Code"]));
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
    public static List<BusinessEntities> GetPrivatestudentDetailsOnBatchcodeEnter(string batchcode, Int32 IsFilled, Int32 IsGiven)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "", condition1 = "";

            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition1 = " and IsFilled=" + IsFilled + " and IsGiven=" + IsGiven;
                    condition = condition + "  rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%'";
                }
                orderClause = " order by BatchCode asc";
            }

            // selectstatment = string.Format(@"select Emp_Id ,Name,convert(varchar,joint_date,103) joint_date ,b.Designation,Mobile_No from employee_master a,designation_master b where a.designation=b.id  {0}", condition);


            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct
isnull(a.Roll_Number,0) RN,
convert(varchar,Student_Code) as code,
a.Name +' '+
Father_Name+' '+ Surname as 'Name',
batchcode,isnull(Self_Moblie_Number,0) Self_Moblie_Number,isnull(Father_Mobile_number,0) Father_Mobile_number,isnull(Mother_Mobile_Number,0) Mother_Mobile_Number,convert(varchar(12),Form_eligibility_Submission_date,103) 'Form Date',Elegibility_Cert_No 'Enrollment Cert. No',convert(varchar(12),Elegibility_Date,103) 'Enrollment Date',isnull(Remark1,'') Remark1,isnull(Remark2,'') Remark2,isnull(Remarks3,'') Remarks3
from tblstudentmaster a,tbleligibilitystudentdetails b,tblbatchmaster c where b.batch_id=c.batch_id and  a.student_code = b.studentcode  and a.acadmic_year={0} and b.batch_id in(select distinct batch_id from tblbatchmaster where {1} and acadmic_year={0}) {3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, batchcode, condition1));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "PendingExamFeeRegister", "Pending Exam Fee Register");
                // int cnt = 0;
                //decimal grandBalanceFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.SrNo = cnt;
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);

                    if (Convert.ToString(row["Self_Moblie_Number"]) != "0")
                        bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"]);

                    if (Convert.ToString(row["Father_Mobile_number"]) != "0")
                        bussiness.SelfMobile = bussiness.SelfMobile + "," + Convert.ToString(row["Father_Mobile_number"]);

                    if (Convert.ToString(row["Mother_Mobile_Number"]) != "0")
                        bussiness.SelfMobile = bussiness.SelfMobile + "," + Convert.ToString(row["Mother_Mobile_Number"]);

                    bussiness.FilledDate = Convert.ToString(row["Form Date"]) == "01/01/1900" ? "Not Filled" : Convert.ToString(row["Form Date"]);
                    bussiness.GivenDate = Convert.ToString(row["Enrollment Date"]) == "01/01/1900" ? "Not Given" : Convert.ToString(row["Enrollment Date"]);
                    bussiness.EnrollNo = Convert.ToString(row["Enrollment Cert. No"]);

                    if (Convert.ToString(row["Remark1"]) != "")
                        bussiness.Remarks = "1. " + Convert.ToString(row["Remark1"]);

                    if (Convert.ToString(row["Remark2"]) != "")
                        bussiness.Remarks = bussiness.Remarks + "<br/>2. " + Convert.ToString(row["Remark2"]);

                    if (Convert.ToString(row["Remarks3"]) != "")
                        bussiness.Remarks = bussiness.Remarks + "<br/>3. " + Convert.ToString(row["Remarks3"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Code"]));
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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtml(dtadmission, "ElegibilitystudentRegister", "Elegibility Student Register", 0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }
    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");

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
