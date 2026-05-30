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

public partial class Home_AdmissionReceiptdelete : System.Web.UI.Page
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
    public static List<BusinessEntities> ViewReceipt(string code, string Studentcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strreturn = "";


        string sql = string.Format("  select Convert(varchar(10),Created_On)Created_On,Receipt_No,Applicant_type,Surname +' '+Name+' '+Father_Name as 'name', Batch_Code +'- '+Class_Name+'- '+Division as 'Standard', Fee_Paid   from tbladmissionfeemaster where Receipt_No='{0}'  and Acadmic_Year={1} and Applicant_type={2} ", code, Convert.ToInt32(HttpContext.Current.Session["year"]), Studentcode);
        DataTable dt = opration.GetTable4Command(sql);


        try
        {
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Date = Convert.ToString(row["Created_On"]);
                    business.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    business.Applicant = Convert.ToString(row["Applicant_type"]);
                    business.Name = Convert.ToString(row["name"]);
                    business.strClass = Convert.ToString(row["Standard"]);
                    business.Amount = Convert.ToInt32(row["Fee_Paid"]);


                    ilist.Add(business);
                }
            }
        }
        catch (Exception acc)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static void deleteConfirm(string code, string Studentcode)
    {

        getstudentinsert(code, Studentcode);
        DeleteStudentdata(code, Studentcode);
    }
    [WebMethod]
    private static void getstudentinsert(string code, string Studentcode)
    {
        string insert = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string strreturn1 = "";
        string insertstatement = string.Format(@"insert into tbladmissionreceiptdelete 
(Receipt_No,Acadmic_Year,Roll_Number,Applicant_type,Surname,Name,Father_Name,Batch_Code,Class_Name,Division,
GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,
Due_Date,Bank_Name,Branch,Created_On,Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard,
IsTransfer,IsCancelled,refund_voucher_No,Refund_amount,Admission_Date,Addmission_Fee,Tuition_Fees,Term_Fee_I,
Term_Fee_II,ITLabfee,Other_Fee,No_Month_Fees,Book_type,noofbookset,uniform_fee,noofuniformset,uniform_type,
Admission_type,Ispassed,IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,audiovisualfees,month_fee,
CalenderFee,IDCard,IsBounced,penalty_amount,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,formfee,
noofcomputermonth,Exam,TrustDiscount,Book_fee,ITLabfee1,BMC,chkBMC,SecurityDeposite,latefees,comment,computer_fee,
AddressProofPhoto,AadharCardPhoto,AdmissionForm,LeavingCertificate,BirthCertificate,admissiondate,charityfee,
Currency,Contact_no,Email_id,Discount_note,card,onlinebankname,Cdate)
select 
Receipt_No,Acadmic_Year,Roll_Number,Applicant_type,Surname,Name,Father_Name,Batch_Code,Class_Name,Division,
GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,
Due_Date,Bank_Name,Branch,Created_On,Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard,
IsTransfer,IsCancelled,refund_voucher_No,Refund_amount,Admission_Date,Addmission_Fee,Tuition_Fees,Term_Fee_I,
Term_Fee_II,ITLabfee,Other_Fee,No_Month_Fees,Book_type,noofbookset,uniform_fee,noofuniformset,uniform_type,
Admission_type,Ispassed,IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,audiovisualfees,month_fee,
CalenderFee,IDCard,IsBounced,penalty_amount,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,formfee,
noofcomputermonth,Exam,TrustDiscount,Book_fee,ITLabfee1,BMC,chkBMC,SecurityDeposite,latefees,comment,computer_fee,
AddressProofPhoto,AadharCardPhoto,AdmissionForm,LeavingCertificate,BirthCertificate,admissiondate,charityfee,
Currency,Contact_no,Email_id,Discount_note,card,onlinebankname,Cdate
from tbladmissionfeemaster  where Receipt_No='{0}'
and Acadmic_Year={1} and Applicant_type={3}", code, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Studentcode);
       
        strreturn1 = opration.ExecuteScalar4Command(insertstatement);
 }

    [WebMethod]
    public static void DeleteStudentdata(string code, string Studentcode)
    {
        string strreturn = "";
        string sql = "";
        OperationClass opration = new OperationClass();

        sql = string.Format("delete from tbladmissionfeemaster  where Receipt_No={0} and Applicant_type='{1}' and Acadmic_Year={2} ", code, Studentcode, Convert.ToInt32(HttpContext.Current.Session["year"]));
        strreturn = opration.ExecuteScalar4Command(sql);
    }
}