using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.IO;
using System.Text;

public partial class HOSTEL_FeeEntry : System.Web.UI.Page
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
    public static List<string> GetstudentCodeByClass(string StudentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();

        try
        {
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,c.RoomNo ,b.Total,c.ID from tbladmissionfeemaster a ,tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and b.RoomNo=c.ID   and
(Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%') and a.Acadmic_Year={1};", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + " | " +
                        Convert.ToString(rows["RoomNo"]).ToUpper() + "|" +
                        Convert.ToString(rows["Total"]).ToUpper() + "|" +
                        Convert.ToString(rows["ID"]));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    

    #region Previous Code
    [WebMethod]
    public static List<BusinessEntities> GetBankList1(int ID, string Val2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        HOSTEL_FeeEntry fs = new HOSTEL_FeeEntry();
        string qry = ""; string qry1 = "";
        if (Val2 == "3")
        {
            qry = string.Format(@"select distinct a.Applicant_type, d.AmountPay, d.RemainingAmt
      from tbladmissionfeemaster a, tblhostelregistration b, tblBoarding_RoomMaster c, tblBoarding_FeeEntry d
     where upper(a.Applicant_type)!='new' and a.Applicant_type=b.StudentCode and 
      a.Acadmic_Year={0} and lower(a.Applicant_type)!='new' and Applicant_type={1} and ISNULL(IsCancelled,0)=0 and d.StudentCode=b.StudentCode ",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
            DataTable dt = opration.GetTable4Command(qry);


            string previousfee = operation.ExecuteScalar4Command(string.Format(@"select AmountPay from tblBoarding_FeeEntry where Academic_year={1} and lower(StudentCode)!='new' 
and StudentCode={0} and ReceiptNo=(select MAX(ReceiptNo) from tblBoarding_FeeEntry where Academic_year={1} and lower(StudentCode)!='new' 
and StudentCode={0})", ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {


                    //qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) from  tblBoarding_FeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                    qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) from  tblBoarding_FeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                    string PreviousTotalPaidFee = opration.ExecuteScalar4Command(qry1);

                    if (PreviousTotalPaidFee == "" || PreviousTotalPaidFee.ToUpper() == "NULL")
                        PreviousTotalPaidFee = "0";
                    BusinessEntities bs = new BusinessEntities();
                    // bs.NoofUniformSet = Convert.ToInt32(dr["RemainingAmt"]); 
                    bs.NoofUniformSet = Convert.ToInt32(dr["RemainingAmt"]);
                    bs.TotalFee = Convert.ToDecimal(PreviousTotalPaidFee);
                    bs.PaidFee = Convert.ToDecimal(previousfee);
                    ilist.Add(bs);

                }
            }
        }
        else 
        {


            qry = string.Format(@"select distinct a.Applicant_type, d.AmountPay, d.RemainingAmt
      from tbladmissionfeemaster a, tblhostelregistration b, tblBoarding_RoomMaster c, tblBoarding_MessFeeEntry d
     where upper(a.Applicant_type)!='new' and a.Applicant_type=b.StudentCode and 
      a.Acadmic_Year={0} and lower(a.Applicant_type)!='new' and Applicant_type={1} and ISNULL(IsCancelled,0)=0 and d.StudentCode=b.StudentCode ",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
            DataTable dt = opration.GetTable4Command(qry);


            string previousfee = operation.ExecuteScalar4Command(string.Format(@"select AmountPay from tblBoarding_MessFeeEntry where Academic_year={1} and lower(StudentCode)!='new' 
and StudentCode={0} and ReceiptNo=(select MAX(ReceiptNo) from tblBoarding_MessFeeEntry where Academic_year={1} and lower(StudentCode)!='new' 
and StudentCode={0})", ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {


                    //qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) from  tblBoarding_FeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                    qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) from  tblBoarding_MessFeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                    string PreviousTotalPaidFee = opration.ExecuteScalar4Command(qry1);

                    if (PreviousTotalPaidFee == "" || PreviousTotalPaidFee.ToUpper() == "NULL")
                        PreviousTotalPaidFee = "0";
                    BusinessEntities bs = new BusinessEntities();
                    // bs.NoofUniformSet = Convert.ToInt32(dr["RemainingAmt"]); 
                    bs.NoofUniformSet = Convert.ToInt32(dr["RemainingAmt"]);
                    bs.TotalFee = Convert.ToDecimal(PreviousTotalPaidFee);
                    bs.PaidFee = Convert.ToDecimal(previousfee);
                    ilist.Add(bs);

                }
            }

        }

        return ilist;
    }


    #endregion Previous Code





    [WebMethod]
    public static string GetDetailsOnStudentCode(string ID, string Val2)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
 
        string qry = "";
        string qry1 = "";
        if (Val2 == "3")
        {
            qry1 = string.Format(@"select distinct * from tblhostelregistration where Acadmic_year={0} and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

            DataTable dt1 = opration.GetTable4Command(qry1);

            Int32 ch =  dt1.Rows.Count;
            HttpContext.Current.Session["counting"] = ch;
            if (ch == 0 || dt1 == null)
            {
                


                qry = string.Format(@"select distinct StudentCode, Surname,Name,FatherName,RoomNo,HostelFees,MessFees,TotalFees 
from tblhostelregistration where Acadmic_Year={0} and StudentCode={1}",
        Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                DataTable dt = opration.GetTable4Command(qry);

                strResult = operation.ConvertDataTableTojSonString(dt);
            }
            else
            {
                qry = string.Format(@"select distinct StudentCode, Surname,Name,FatherName,RoomNo,HostelFees,MessFees,TotalFees 
from tblhostelregistration where Acadmic_Year={0} and StudentCode={1}",
       Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                DataTable dt = opration.GetTable4Command(qry);

                strResult = operation.ConvertDataTableTojSonString(dt);
            }
            
        }


        else 
        {
            qry1 = string.Format(@"select distinct * from tblBoarding_MessFeeEntry where Academic_year={0} and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

            DataTable dt1 = opration.GetTable4Command(qry1);

            Int32 ch = dt1.Rows.Count;
            HttpContext.Current.Session["counting"] = ch;
            if (ch == 0 || dt1 == null)
            {
                qry = string.Format(@"select distinct StudentCode, Surname,Name,FatherName,RoomNo,MessFees,TotalFees 
from tblMessregistration where Acadmic_Year={0} and StudentCode={1}",
        Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                DataTable dt = opration.GetTable4Command(qry);

                strResult = operation.ConvertDataTableTojSonString(dt);

            }
            else
            {
                qry = string.Format(@"select distinct StudentCode, Surname,Name,FatherName,RoomNo,MessFees,TotalFees 
from tblMessregistration where Acadmic_Year={0} and StudentCode={1}",
       Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                DataTable dt = opration.GetTable4Command(qry);

                strResult = operation.ConvertDataTableTojSonString(dt);
            }
            
        }
        return strResult;
    }

   
    [WebMethod]
                                        // Date,        StudentCode        ,RoomNo ,       Total ,       Concession,       PaymentType       ,  BankName ,       BranchName ,       ChequeNo ,      ChequeDate         ,AmountPay ,     Remaining ,         Remark      ,Val
    public static string InsertData(string Date, string StudentCode, string RoomNo, string Total, string Concession, string PaymentType, string BankName, string BranchName, string ChequeNo, string ChequeDate, string AmountPay, string Balance, string Remark, string Val, string Val1)
    {
        string strResult = string.Empty;
        string strResult1 = string.Empty;
        string qry = "";
        string qry1 = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        DateTime Date1 = DateTime.Now;
        DateTime Date2 = DateTime.Now;
        OperationClass operation = new OperationClass();
        Int32 ReceiptNo = 0;
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        if (Val == "1")
        {
            if (Val1 == "3")
            {

                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Date = Date1.ToString("MM/dd/yyyy");
                Date2 = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ChequeDate = Date2.ToString("MM/dd/yyyy");

                ReceiptNo = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"select isnull(max(ReceiptNo),0)+1
from tblBoarding_FeeEntry where Academic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                qry = string.Format(@"insert into tblBoarding_FeeEntry 
       (date,StudentCode,RoomNo,Total,Concession,PaymentMode,BankName,BranchName,ChequeNo,ChequeDate,AmountPay,RemainingAmt,Remark,Academic_year,Created_by,Created_On,ReceiptNo)
VALUES('{0}',   '{1}',    '{2}','{3}',  '{4}',      '{5}',      '{6}',  '{7}',     '{8}',   '{9}',      '{10}',    '{11}',   '{12}',    {13},      {14},    GETDATE(),{15});
SELECT {15}", Date, StudentCode, RoomNo, Total, Concession, PaymentType, BankName, BranchName, ChequeNo, ChequeDate, AmountPay, Balance, Remark,
                                                                                                            Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                                                            Convert.ToInt32(HttpContext.Current.Session["UserId"]), ReceiptNo
                        );


                //dt = op.GetTable4Command(qry);
                //strResult = op.ConvertDataTableTojSonString(dt);
                strResult = operation.ExecuteScalar4Command(qry);
                if (strResult != null || strResult == "")
                {
                    string qry11 = string.Format("update tblBoarding_FeeEntry set count1=isnull(count1,0)+1 where StudentCode={1} and  Academic_year={0}  and ReceiptNo={2}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, strResult);
                    DataTable d1t = op.GetTable4Command(qry11);
                    strResult1 = op.ConvertDataTableTojSonString(d1t);

                    //Int32 ReceiptNo1 = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"update tblBoarding_FeeEntry set count1=isnull(count1,0)+1 where StudentCode={1} and  Academic_year={0}  and ReceiptNo={2}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, strResult)));
                }
            }

            else
            {
                if (Val1 == "4")
                {
                    Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Date = Date1.ToString("dd/MM/yyyy");
                    Date2 = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    ChequeDate = Date2.ToString("dd/MM/yyyy");
                    qry = string.Format(@"insert into tblBoarding_MessFeeEntry 
       (date,StudentCode,RoomNo,Total,Concession,PaymentMode,BankName,BranchName,ChequeNo,ChequeDate,AmountPay,RemainingAmt,Remark,Academic_year,Created_by,Created_On)
VALUES('{0}',   '{1}',    '{2}','{3}',  '{4}',      '{5}',      '{6}',  '{7}',     '{8}',   '{9}',      '{10}',    '{11}',   '{12}',    {13},      {14},    GETDATE());
SELECT @@IDENTITY;", Date, StudentCode, RoomNo, Total, Concession, PaymentType, BankName, BranchName, ChequeNo, ChequeDate, AmountPay, Balance, Remark,
                                                                                                                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                                                                Convert.ToInt32(HttpContext.Current.Session["UserId"])
                            );


                    //dt = op.GetTable4Command(qry);
                    //strResult = op.ConvertDataTableTojSonString(dt);
                    strResult = operation.ExecuteScalar4Command(qry);
                    if (strResult != null || strResult == "")
                    {
                        string qry11 = string.Format("update tblBoarding_MessFeeEntry set count1=isnull(count1,0)+1 where StudentCode={1} and  Academic_year={0}  and ReceiptNo={2}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, strResult);
                        DataTable d1t = op.GetTable4Command(qry11);
                        strResult1 = op.ConvertDataTableTojSonString(d1t);

                        //Int32 ReceiptNo1 = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"update tblBoarding_FeeEntry set count1=isnull(count1,0)+1 where StudentCode={1} and  Academic_year={0}  and ReceiptNo={2}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, strResult)));
                    }
                }
            }
        }


     
         return strResult;
    }

    [WebMethod]
    public static string DisplayFeesRegistration( string val,string val1)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        if (val == "2")
        {
            if (val1 == "3")
            {
                //qry = string.Format(@"select c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,b.RoomNo,c.AmountPay,c.RemainingAmt from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b,tblBoarding_FeeEntry c where c.Academic_year={0} and a.StudentCode=c.StudentCode and b.ID=c.RoomNo", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                qry = string.Format(@"select c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,b.RoomNo,c.AmountPay,c.RemainingAmt 
from tblhostelregistration a,tblBoarding_RoomMaster b, tblBoarding_FeeEntry c
where c.Academic_year={0} and a.StudentCode=c.StudentCode",
        Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(qry);
                strResult = operation.ConvertDataTableTojSonString(dt);
            }

            else
            {
                if (val1 == "4")
                {
                    //qry = string.Format(@"select c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,b.RoomNo,c.AmountPay,c.RemainingAmt from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b,tblBoarding_FeeEntry c where c.Academic_year={0} and a.StudentCode=c.StudentCode and b.ID=c.RoomNo", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    qry = string.Format(@"select c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,b.RoomNo,c.AmountPay,c.RemainingAmt 
from tblMessregistration a,tblBoarding_RoomMaster b,tblBoarding_MessFeeEntry c
where c.Academic_year={0} and a.StudentCode=c.StudentCode ",
            Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    dt = operation.GetTable4Command(qry);
                    strResult = operation.ConvertDataTableTojSonString(dt);
                }
            }
        }
 
      
        return strResult;
    }

    [WebMethod]
    public static string EditFeeInfo3(string ID,string val,string val1)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        if (val == "2")
        {
            if (val1 == "3")
            {

                qry = string.Format(@"select distinct b.ReceiptNo,ISNULL(CONVERT(varchar,b.date,103),'')as Date, b.StudentCode as 'Student_Code',a.SurName,a.Name,a.Father_Name,
f.RoomNo,b.Total,  b.Concession , b.PaymentMode,b.AmountPay,b.RemainingAmt,b.Remark,B.RoomNo as'RoomNumber',b.BankName,b.BranchName,b.ChequeNo,ISNULL(CONVERT(varchar,b.ChequeDate,103),'')as ChequeDate ,e.HostelFees
from tbladmissionfeemaster a,tblBoarding_FeeEntry b,tblhostelregistration e,tblBoarding_RoomMaster f 
where 
b.Academic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=b.StudentCode and b.StudentCode=e.StudentCode and e.RoomNo=f.RoomNo and b.RoomNo=f.RoomNo and b.ReceiptNo={0}",
        ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(qry);
                strResult = operation.ConvertDataTableTojSonString(dt);
            }
            else
            {
                if (val1 == "4")
                {
                    qry = string.Format(@"select distinct b.ReceiptNo,ISNULL(CONVERT(varchar,b.date,103),'')as Date, b.StudentCode as 'Student_Code',a.SurName,a.Name,a.Father_Name,
f.RoomNo,b.Total,  b.Concession , b.PaymentMode,b.AmountPay,b.RemainingAmt,b.Remark,B.RoomNo as'RoomNumber',b.BankName,b.BranchName,b.ChequeNo,ISNULL(CONVERT(varchar,b.ChequeDate,103),'')as ChequeDate ,e.MessFees
from tbladmissionfeemaster a,tblBoarding_MessFeeEntry b,tblMessregistration e,tblBoarding_RoomMaster f 
where 
b.Academic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=b.StudentCode and b.StudentCode=e.StudentCode and e.RoomNo=f.RoomNo and b.RoomNo=f.RoomNo and b.ReceiptNo={0}",
           ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    dt = operation.GetTable4Command(qry);
                    strResult = operation.ConvertDataTableTojSonString(dt);
                }
            }
        }

        return strResult;
    }
    [WebMethod]

    public static string getremainingamt(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select max(RemainingAmt) 'Remainingamount' from tblBoarding_FeeEntry where StudentCode={0} AND Academic_year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    //[WebMethod]
    //public static string GetBankList1(string StudentCode)
    //{
    //    string strResult = string.Empty;
    //    OperationClass operation = new OperationClass();
    //    DataTable dt = new DataTable();

    //    string qry = string.Format(@"SELECT sum(RemainingAmt) as RemainingAmt, max(AmountPay) as PreviousAmount  FROM tblBoarding_FeeEntry where StudentCode={0} and Academic_year={1}", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //    dt = operation.GetTable4Command(qry);
    //    strResult = operation.ConvertDataTableTojSonString(dt);

    //    return strResult;
    //}


    [WebMethod]
    public static string GetBankList112(string StudentCode)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"SELECT sum(RemainingAmt) as Amounttopay FROM tblBoarding_FeeEntry  where StudentCode={0} and Academic_year={1}", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetBankList11(string StudentCode, string Val2)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        if (Val2 == "3")
        {
            string qry = string.Format(@"SELECT isnull(Concession,0) as concession  FROM tblBoarding_FeeEntry where StudentCode={0} and Academic_year={1}", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = operation.GetTable4Command(qry);
            strResult = operation.ConvertDataTableTojSonString(dt);
        }

        else {
            string qry = string.Format(@"SELECT isnull(Concession,0) as concession  FROM tblBoarding_MessFeeEntry where StudentCode={0} and Academic_year={1}", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = operation.GetTable4Command(qry);
            strResult = operation.ConvertDataTableTojSonString(dt);
        }
        return strResult;
    }

    [WebMethod]
    public static string UpdateFeesInfo(string Date, string StudentCode, string RoomNo, string Total, string Concession, string PaymentType, string BankName, string BranchName, string ChequeNo, string ChequeDate, string AmountPay, string Remaining, string Remark, string Val, string ReceiptNo, string val1)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        DateTime Date2 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {
            if (val1 == "3")
            {
                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Date2 = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                qry = string.Format(@"update tblBoarding_FeeEntry set date='{0}',StudentCode='{1}',RoomNo='{2}',Total={3}, Concession={4} ,PaymentMode='{5}',BankName='{6}',BranchName='{7}',ChequeNo='{8}',ChequeDate='{9}',AmountPay={10},RemainingAmt={11},Remark='{12}',  Academic_year={13}, Modified_by={14},Modified_on=GETDATE() where ReceiptNo={15};
	SELECT '200';", Date1, StudentCode, RoomNo, Total, Concession, PaymentType, BankName, BranchName, ChequeNo, Date2, AmountPay, Remaining, Remark, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"]), ReceiptNo);
                dt = operation.GetTable4Command(qry);
            }
            else {

                if (val1 == "4")
                {
                    Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Date2 = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    qry = string.Format(@"update tblBoarding_MessFeeEntry set date='{0}',StudentCode='{1}',RoomNo='{2}',Total={3}, Concession={4} ,PaymentMode='{5}',BankName='{6}',BranchName='{7}',ChequeNo='{8}',ChequeDate='{9}',AmountPay={10},RemainingAmt={11},Remark='{12}',Academic_year={13}, Modified_by={14},Modified_on=GETDATE() where ReceiptNo={15};
	SELECT '200';", Date1, StudentCode, RoomNo, Total, Concession, PaymentType, BankName, BranchName, ChequeNo, Date2, AmountPay, Remaining, Remark, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"]), ReceiptNo);
                    dt = operation.GetTable4Command(qry);
                }
            }

        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();

 
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct d.ReceiptNo ,e.RollNo,upper(e.Name+' '+e.FatherName+' '+e.SurName) as 'Name',
upper(d.StudentCode) 'code',e.TotalFees,
d.AmountPay,d.RemainingAmt,d.PaymentMode,
d.BankName,d.BranchName,d.ChequeDate,d.ChequeNo,convert(varchar,d.date,103)Date,
upper(c.Companyname)Collegename,
c.Address,b.Batch_for 'Class',
isnull(upper(b.Divison),'') Divison,b.Class 'Std',a.Batch_ID
 from tblhostelregistration e ,tblBoarding_FeeEntry d,tblcompanymaster c,dbo.tblbatchmaster_new b,
 tbladmissionfeemaster a where
 a.Batch_ID=b.batch_Id and d.StudentCode=e.StudentCode and d.RoomNo=e.RoomNo and  d.ReceiptNo={0} and 
d.Academic_year={1} and c.companycode={1} ", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),
 Convert.ToInt32(HttpContext.Current.Session["UserID"])));

            createHtmlFeeReceipt(dt, "FeeReceipt", "Fee Receipt");
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static string createHtmlFeeReceipt(DataTable dt, string FileName, string HeaderName)
    {
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
        if (ff.Exists)
            ff.Delete();

        StringBuilder sb = new StringBuilder();

        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<BR>");
        if (dt.Rows.Count <= 65536)
        {
            OperationClass operation = new OperationClass();
            sb.Append("<header valign='top'>");
            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<Tr><Td align='right' style='margin-top:0px;'>");
            //sb.Append("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/logo.gif")) + "\"/></td><td>");
            sb.Append("<td>");
            sb.Append("<Td align='center'><font style='font-size:10.0pt;'><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Maitreya Bahuuddeshiya Sevabhavi Santha's</i></font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["Collegename"]) + "</font></br><font>" + Convert.ToString(dt.Rows[0]["Address"]).Substring(0, 46) + "</br>" + Convert.ToString(dt.Rows[0]["Address"]).Substring(46) + "</font></td>");
            sb.Append("</TABLE>");
            sb.Append("</header>");
            sb.Append("<table align='center'><tr><td align='center'><font style='font-size:12.0pt; font-family:Times New Roman; font-weight:bold;'> RECEIPT(" + HeaderName.ToUpper() + ")</font></td></tr></table>");

            sb.Append("<table align='center' cellSpacing='0' cellPadding='0'><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Acadmic Year&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font>");
            sb.Append("</td></tr><tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font>");
            sb.Append("</td><td style='width:30%'></td><td style='width:30%' >");

            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Date"]) + "</font>");
            sb.Append("</td></tr><tr><td colspan='3'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Student Name&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]).ToUpper() + "</font>");
            sb.Append("</td>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Code&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Code"]).ToUpper() + "</font>");
            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
            //sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Stream&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["stream"]).ToUpper() + "</font>");
            //sb.Append("</td></tr>");
            // sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >GR Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["GRNumber"]).ToUpper() + "</font>");

            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Class&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Class"]).ToUpper() + "</font>");
            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Roll No&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["RollNo"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Division&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Divison"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Total Fee</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["TotalFees"]).PadLeft(10, ' ') + "");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Amount Pay</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["AmountPay"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Balance Amt</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["RemainingAmt"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr>");

            if (Convert.ToInt32(dt.Rows[0]["PaymentMode"]) == 2)
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td  style='width:30%'>");
                sb.Append("<tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Bank Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["BankName"]).ToUpper() + " </font>");
                sb.Append("</td></tr> ");

                sb.Append("<tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Branch Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["BranchName"]).ToUpper() + "</font>");
                sb.Append("</td></tr> ");

                sb.Append("<tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Cheque No &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ChequeNo"]).ToUpper() + "</font>");
                sb.Append("</td></tr> ");

                sb.Append("<tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Cheque Date &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ChequeDate"]).ToUpper() + "</font>");
                sb.Append("</td></tr> ");
                sb.Append("</td></tr>");
            }

            //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
            //sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Next Installment Amount </font>");
            sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");


            sb.Append("<tr><td height='60px' colspan='3'></td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>User ID:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</font>");
            sb.Append("</td><td style='width:10%'></td><td>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receiver's Signature</font>");

            sb.Append("</td></tr></table>");

            sb.Append("<footer style='margin-down:0px'>");
            sb.Append("<table>");
            sb.Append("<tr><td height='40px' colspan='3'></td></tr>");
            sb.Append("</table>");
            sb.Append("</footer>");
        }
        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/") + FileName + ".html", false))
        {
            sw.WriteLine(sb);
            sw.Close();
            sb = null;
        }
        return FileName + ".html";
    }

}