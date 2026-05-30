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

public partial class Entry_ReceiptDelete : System.Web.UI.Page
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
    public static List<BusinessEntities> ViewReceipt(string code, string receiptType, string reason)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strreturn = "";


        string sql = string.Format(@"  select Convert(varchar(10),Created_On,105)Created_On, Receipt_No, Applicant_No,Batch_Code +'- '+Class_ID+'- '+Division as 'Standard',
Fee_Type ,Receipt_Amount  from tblfeemaster where Receipt_No='{0}'  and Acadmic_Year={1} and Fee_Type={2} ", code, Convert.ToInt32(HttpContext.Current.Session["year"]), receiptType);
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
                    business.Applicant = Convert.ToString(row["Applicant_No"]);
                    business.strClass = Convert.ToString(row["Standard"]);
                    business.FeeType = Convert.ToString(row["Fee_Type"]);
                    business.Amount = Convert.ToInt32(row["Receipt_Amount"]);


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
    public static void deleteConfirm(string code, string type, string reason)
    {

        getstudentinsert(code, type, reason);
        DeleteStudentdata(code,type);
    }

    [WebMethod]
    private static void getstudentinsert(string code, string type, string reason)
    {
        string insert = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string strreturn1 = "";
        string insertstatement = string.Format(@"insert into tblinstallmentfeedelete 
(Receipt_No,Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,tuition_fee,
computer_fee,term_fee_I,term_fee_II,balance_Amount,Particulars,Fee_Type,uniform_type,
Uniform_size,Book_type,No_Of_set,Due_Date,
Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Modified_On,Modified_By,
ispaid,AdditionFee_ID,
Additional_type,Additional_Fee,size,month_fee,BookTypeID,Noof_month_DanceFee,dance_fee,penalty_amount,
isbounced,Dance_Type,
bus_fee,source,destination,other_fee,other_fee_type,Exams,IsCancelled,Discount,IsDiscount,installmentfee,
ExamFee,uniform_fee,book_fee,latefee,fivehundred,onethousand,twothousand,currency,Discount_Note,deleteby,reason,orginaldatefordelete)
select 
Receipt_No,Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,tuition_fee,
computer_fee,term_fee_I,term_fee_II,balance_Amount,Particulars,Fee_Type,uniform_type,
Uniform_size,Book_type,No_Of_set,Due_Date,
Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Modified_On,Modified_By,
ispaid,AdditionFee_ID,
Additional_type,Additional_Fee,size,month_fee,BookTypeID,Noof_month_DanceFee,dance_fee,penalty_amount,
isbounced,Dance_Type,
bus_fee,source,destination,other_fee,other_fee_type,Exams,IsCancelled,Discount,IsDiscount,installmentfee,
ExamFee,uniform_fee,book_fee,latefee,fivehundred,onethousand,twothousand,currency,Discount_Note,{2},'{4}',getdate()
from tblfeemaster  where Receipt_No='{0}'
and Acadmic_Year={1} and Fee_Type={3}", code, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), type, reason);
        //, code, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        strreturn1 = opration.ExecuteScalar4Command(insertstatement);

        

    }  

  

    [WebMethod]
    public static void DeleteStudentdata(string code, string type)
    {
        string strreturn = "";
        string sql = "";
        OperationClass opration = new OperationClass();

        sql = string.Format("delete from tblfeemaster  where Receipt_No='{0}' and Acadmic_Year={1}and Fee_Type='{2}' ", code, Convert.ToInt32(HttpContext.Current.Session["year"]),type);
        strreturn = opration.ExecuteScalar4Command(sql);
        if (type == "6")
        {
            opration.ExecuteScalar4Command(string.Format("delete from tblbookfee  where Receipt_No='{0}' and Acadmic_Year={1}and Other_Fee_Type='{2}' ", code, Convert.ToInt32(HttpContext.Current.Session["year"]), type));
        }
    }

}