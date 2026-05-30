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

public partial class Home_deleteStudentByReceiptAndForm : System.Web.UI.Page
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
    public static void deleteConfirm(string ReceiptNo, string reason)
    {

        getstudentinsert(ReceiptNo, reason);
        DeleteStudentdata( ReceiptNo);
    }


    [WebMethod]
    public static void DeleteStudentdata( string ReceiptNo)
    {
        string strreturn2 = "";
        string sql2 = "";
        OperationClass opration = new OperationClass();

        string msg = "";
        string condition = "";
        try
        {
          
            if (ReceiptNo != "0" && ReceiptNo != "")
            {
                condition += "Receipt_No =" + ReceiptNo.Trim();
            }



            sql2 = string.Format("delete from tbladmissionfeemaster  where {0} and Acadmic_Year={1}", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
            strreturn2 = opration.ExecuteScalar4Command(sql2);

           
        }
        catch
        {
        }
    }


    [WebMethod]
    public static List<BusinessEntities> InsertStudent(string ReceiptNo)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strreturn = "";

        string msg = "";
        string condition = "";

     

        if (ReceiptNo != "0" && ReceiptNo != "")
        {
            condition += "Receipt_No =" + ReceiptNo.Trim();
        }


        string sql = string.Format("select Applicant_type,surname +' '+name+' '+father_name as 'name',Batch_Code, Class_name,Division  from tbladmissionfeemaster where {0} and Acadmic_Year={1} ", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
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
    private static void getstudentinsert(string ReceiptNo, string reason)
    {
        string insert = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string condition = "";
        string strreturn1 = "";

        if (ReceiptNo != "0" && ReceiptNo != "")
        {
            condition += "Receipt_No =" + ReceiptNo.Trim();
        }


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
from tbladmissionfeemaster  where {0}
and Acadmic_Year={1}", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), reason);

        strreturn1 = opration.ExecuteScalar4Command(insertstatement);

    }
}