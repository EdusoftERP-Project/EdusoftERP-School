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

public partial class DeleteStudent : System.Web.UI.Page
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
    public static void deleteConfirm(string code, string reason)
       {

           getstudentinsert(code, reason);
           DeleteStudentdata(code);
       }


       [WebMethod]
       public static void DeleteStudentdata(string code)
       {
           string strreturn2="";
           string sql2 = "";
           OperationClass opration = new OperationClass();

           string msg = "";
           string condition = "";
           try
           {
               if (code.ToLower() != "new" && code != "")
               {
                   //   condition += "Applicant_type ="+code;
                   condition = condition + code;
               }

           


               sql2 = string.Format("delete from tbladmissionfeemaster  where Applicant_type='{0}' and Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tbladditionfee  where Applicant_No='{0}' and Acadamic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblBeneficiarystudent  where studentcode='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentmaster  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblBoardExamSeatEntry  where StudentCode='{0}' and  acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tbladmissioncancellationdetails  where Applicant_type='{0}' and  Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tbladmissioncancellationdetails  where Applicant_type='{0}' and  Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tbladmissionfeemastercollege  where Applicant_type='{0}' and  Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblAttemptCertdetails  where Student_Code='{0}' and  acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblBoarding_FeeEntry  where StudentCode='{0}' and Academic_yea={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblBoarding_HostelRegister  where StudentCode='{0}' and Academic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblStudentRegisterforDance  where applicant_type='{0}' and  Academic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudenttransferdetails  where Applicant_type='{0}' and Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tbltranfercertificatedetails  where studentCode='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblbonafieddetails  where studentCode='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblbusfeemasterclg  where Applicant_No='{0}' and Acadmic_Year={1} ", code, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblCharitableEntry  where Applicanttype='{0}' and Acadmicyear={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblchequebouncedetails  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblchequebouncedetailscollege  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblfeemaster  where Applicant_No='{0}' and Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblfeemastercollege  where Applicant_No'{0}' and Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblgreensheet  where studentCode='{0}' and AcadmicYear={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblHallticket  where Applicant_no='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblIdCard  where student_code='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblleavingcertificatedetails  where studentCode={0} and acadmic_year={1}  ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblleavingcertificatedetailscollege  where studentCode='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblliabrarydetails  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblnocdetails  where Student_Code='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblnocdetailscollege  where Student_Code='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblotherfee  where Applicant_No='{0}' and Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblprivatestudentdetails  where StudentCode='{0}' and acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblResult_grace  where studentcode='{0}'and Acadamic_yer={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblSSSCStudentEntry  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentAttendancecollege  where StudentCode='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentattendencedetails  where StudentCode='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentMarksDetails  where StudentCode='{0}'and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentMarksDetailscollege  where StudentCode='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentmaster  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblstudentmasterforcollege  where Student_Code='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblStudentRegisterforBus  where applicant_type='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);

               strreturn2 = ""; sql2 = "";
               sql2 = string.Format("delete from tblStudentRegisterforBusClg  where applicant_type='{0}' and Acadmic_year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
               strreturn2 = opration.ExecuteScalar4Command(sql2);
           }
           catch { 
           }
       }


    [WebMethod]
    public static List<BusinessEntities> InsertStudent(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strreturn = "";

         string msg = "";
            string condition = "";

            if (code.ToLower() != "new" && code!="")
                {
                //   condition += "Applicant_type ="+code;
                   condition = condition + "Applicant_type ='" + code + "'";
                }


            string sql = string.Format("select Applicant_type,surname +' '+name+' '+father_name as 'name',Batch_Code, Class_name,Division  from tbladmissionfeemaster where {0} and Acadmic_year={1}  ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
                DataTable dt = opration.GetTable4Command(sql);



                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dt;
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Applicant = Convert.ToString(row["Applicant_type"]);
                        business.Name = Convert.ToString(row["name"]);
                        business.BatchCode = Convert.ToString(row["Batch_Code"]);
                        business.strClass = Convert.ToString(row["Class_name"]);
                        business.Division = Convert.ToString(row["Division"]);


                        ilist.Add(business);
                    }
                }
            
        return ilist;
    }
    [WebMethod]
    private static void getstudentinsert(string code, string reason)
    {
        string insert = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
       
        string strreturn1= "";
      string insertstatement = string.Format(@"insert into tbladmissiondeletedstudent 
(Receipt_no,Acadmic_Year,Roll_Number,Applicant_type,Surname,Name,Father_Name,Batch_Code,
Class_name,Division,GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date,Bank_Name,Branch,
Created_on,Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard, IsTransfer,IsCancelled,Refund_amount,Admission_Date,Addmission_Fee,formfee,
Tuition_Fees,Term_Fee_I,Term_Fee_II,SchoolActivities,Sportsfee,Bookfee,ITLabfee,Other_Fee,No_Month_Fees,Schoolfund,Book_fee,Book_type,noofbookset,
uniform_fee,noofuniformset,uniform_type,Admission_type,Ispassed,IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,ITLabfee1,month_fee,
MaterialCharge,IDCard,TrustDiscount,penalty_amount,noofcomputermonth,Isbounced,Exam,BMC,chkBMC,comment,LateFees,admissiondate,
AddressProofPhoto,AadharCardPhoto,Currency,charityfee,computer_fee,AdmissionForm,LeavingCertificate,BirthCertificate,SecurityDeposite,contact_no,
email_id,CreatedOn,CreatedBy,reason)
select 
Receipt_no,Acadmic_Year,Roll_Number,Applicant_type,Surname,Name,Father_Name,Batch_Code,
Class_Name,Division,GR_Number,
Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date,Bank_Name,Branch,
Created_on,Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard, IsTransfer,IsCancelled,Refund_amount,
Admission_Date,Addmission_Fee,formfee,
Tuition_Fees,Term_Fee_I,Term_Fee_II,SchoolActivities,Sportsfee,Bookfee,ITLabfee,Other_Fee,No_Month_Fees,Schoolfund,Book_fee,Book_type,noofbookset,
uniform_fee,noofuniformset,uniform_type,Admission_type,Ispassed,IsRenewed,IsUpdated,Isdiscount,Discount_Month,
Discount_type,size,ITLabfee1,month_fee,
MaterialCharge,IDCard,TrustDiscount,penalty_amount,noofcomputermonth,Isbounced,Exam,BMC,chkBMC,comment,LateFees,admissiondate,
AddressProofPhoto,AadharCardPhoto,Currency,charityfee,computer_fee,AdmissionForm,LeavingCertificate,BirthCertificate,SecurityDeposite,contact_no,
email_id,getDate(),{2},'{3}'
from tbladmissionfeemaster  where Applicant_type='{0}'
and Acadmic_Year={1}", code, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), reason);

strreturn1 = opration.ExecuteScalar4Command(insertstatement);

    }
}
