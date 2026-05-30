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
public partial class Boarding_feesentry : System.Web.UI.Page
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
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,c.RoomNo ,b.Total,c.ID 
from tbladmissionfeemaster a ,tblBoarding_HostelRegister b,tblBoarding_RefundSecurityDeposite d,tblBoarding_RoomMaster c 
where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and b.RoomNo=c.RoomNo and isnull(d.IsSelected,0)=0 and
(Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%')
and a.Acadmic_Year={1};", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentCodeByClassNew(string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,c.RoomNo ,b.Total,c.ID 
from tbladmissionfeemaster a ,tblBoarding_HostelRegister b,tblBoarding_RefundSecurityDeposite d,tblBoarding_RoomMaster c 
where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and b.RoomNo=c.RoomNo and isnull(d.IsSelected,0)=0 and
(Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%')
and a.Acadmic_Year={1};", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.Code = Convert.ToString(rows["Applicant_type"]);
                    buss.SurName = Convert.ToString(rows["SurName"]).ToUpper();
                    buss.Name = Convert.ToString(rows["Name"]).ToUpper();
                    buss.FatherName = Convert.ToString(rows["Father_Name"]).ToUpper();
                    buss.RollNumber = Convert.ToInt32(rows["RoomNo"]);
                    buss.Total1 = Convert.ToInt32(rows["Total"]);
                    buss.ID = Convert.ToInt32(rows["ID"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
    [WebMethod]
    public static string receiptno(string applicant)
    {
        string strresult = "";
        OperationClass operation = new OperationClass();
        try
        {
            strresult = operation.ExecuteScalar4Command(string.Format(@"select ReceiptNo from tblBoarding_FeeEntry where StudentCode={0}", applicant));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return strresult;
    }

    //    [WebMethod]
    //    public static string GetDetailsOnStudentCode(string ID)
    //    {
    //        OperationClass opration = new OperationClass();
    //        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
    //            opration.AcadmicYear();
    //        string strResult = string.Empty;
    //        OperationClass operation = new OperationClass();
    //        Boarding_feesentry bf = new Boarding_feesentry();
    //        string qry = "";
    //        qry = string.Format(@"select distinct a.Applicant_Type ,a.SurName,a.Name,a.Father_Name ,c.RoomNo ,b.Total,c.ID from tbladmissionfeemaster a,b.Balance_Fees
    //tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
    //b.RoomNo=c.ID and  a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0 ",
    //Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
    //        DataTable dt = opration.GetTable4Command(qry);
    //        strResult = bf.ConvertDataTableTojSonString(dt);
    //        return strResult;
    //    }
    //    [WebMethod]
    //    public static List<BusinessEntities> GetDetailsOnStudentCode(string ID, Int32 Iscondition)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();
    //        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
    //            opration.AcadmicYear();
    //        string strResult = string.Empty;
    //        OperationClass operation = new OperationClass();
    //        Boarding_feesentry bf = new Boarding_feesentry();

    //        try
    //        {
    //            string qry = "";
    //            if(Iscondition==0)
    //                qry = string.Format(@"select distinct a.Applicant_Type ,a.SurName,a.Name,a.Father_Name ,c.RoomNo ,b.Total,c.ID,b.Balance_Fees from tbladmissionfeemaster a,
    //tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
    //b.RoomNo=c.ID and  a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0 ",
    //    Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
    //            else if (Iscondition == 1)
    //            {
    //                qry = string.Format(@"select distinct a.Applicant_Type ,a.SurName,a.Name,a.Father_Name ,c.RoomNo ,b.Total,c.ID,b.Balance_Fees from tbladmissionfeemaster a,
    //tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
    //b.RoomNo=c.ID and  a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0 ",
    //   Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

    //            }
    //            DataTable dtcheque = new DataTable();
    //            DataTable dt = opration.GetTable4Command(qry);
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow dr in dt.Rows)
    //                {
    //                    BusinessEntities bs = new BusinessEntities();
    //                    string previoustotalpaidfee = string.Format(@"select(select isnull((select isnull(sum(RemainingAmt),0) from tblBoarding_FeeEntry
    //where academic_year={1} and fee_type=12 and StudentCode='{0}' and isnull(isbounced,0)!=1 and RemainingAmt is not null and RemainingAmt>0),0))
    //+(select isnull((select isnull(amount_pay,0) from tblBoarding_HostelRegister where academic_Year={1} and StudentCode='{0}'),0))", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                    string sqlprevioustotalpaidfee = operation.ExecuteScalar4Command(previoustotalpaidfee);
    //                    if (sqlprevioustotalpaidfee == "" || sqlprevioustotalpaidfee.ToUpper() == "NULL")
    //                        sqlprevioustotalpaidfee = "0";
    //                    string sqlcheque = string.Format(@"select ChequeNo from tblBoarding_FeeEntry where  StudentCode='{0}' and academic_year={1} and Isbounced=1 and 
    //ChequeNo>0", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                    dtcheque = operation.GetTable4Command(sqlcheque);
    //                    string chequeno = "";
    //                    if (dtcheque != null && dtcheque.Rows.Count > 0)
    //                    {
    //                        foreach(DataRow row in dtcheque.Rows)
    //                        {
    //                            if (chequeno == "")
    //                                chequeno = Convert.ToString(row["ChequeNo"]);
    //                            else
    //                                chequeno = chequeno + "," + Convert.ToString(row["ChequeNo"]);
    //                        }
    //                    }
    //                    bs.cheque = chequeno;
    //                       bs.TotalFee = Convert.ToInt32(dr["Total_fee"]);
    //                    bs.BatchCode = Convert.ToString(dr["BatchCode"]).ToUpper();
    //                    bs.BatchFor = Convert.ToString(dr["Batch_for"]).ToUpper();
    //                    bs.StudentCode = Convert.ToString(dr["StudentCode"]);
    //                    bs.Name = Convert.ToString(dr["Name"])=="NULL"?"":Convert.ToString(dr["Name"]).ToUpper();
    //                    bs.FatherName = Convert.ToString(dr["Father_Name"]) == "NULL" ? "" : Convert.ToString(dr["Father_Name"]).ToUpper();
    //                    bs.SurName = Convert.ToString(dr["SurName"]) == "NULL" ? "" : Convert.ToString(dr["SurName"]).ToUpper();
    //                    bs.BalanceFee = Convert.ToDecimal(dr["Balance_fees"]);
    //                    bs.Date = Convert.ToString(dr["Due_Date"]) == "01/01/1900" ? "" : Convert.ToString(dr["Due_Date"]);
    //                    bs.RollNumber = Convert.ToInt32(dr["RoomNo"].ToString());

    //                    bs.GrandTotalFee=Convert.ToDecimal(sqlprevioustotalpaidfee);

    //                }
    //            }
    //            //strResult = bf.ConvertDataTableTojSonString(dt);

    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //        return ilist;
    //    }


    //    [WebMethod]
    //    public static string InsertData(string Date, string StudentCode, string RoomNo, string Total, string PaymentType, string BankName, string BranchName, string ChequeNo, string ChequeDate, string AmountPay, string Remaining, string Remark, string Val)
    //    {
    //        string strResult = string.Empty;
    //        string qry = "";
    //        DateTime Date1 = DateTime.Now;
    //        DateTime Date2 = DateTime.Now;
    //        DataTable dt = new DataTable();
    //        OperationClass operation = new OperationClass();
    //        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
    //            operation.AcadmicYear();

    //        if (Val == "1")
    //        {
    //            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    //            Date2 = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    //            qry = string.Format(@"insert into tblBoarding_FeeEntry (date,StudentCode,RoomNo,Total,PaymentMode,BankName,BranchName,ChequeNo,ChequeDate,AmountPay,RemainingAmt,Remark,Academic_year,Created_by,Created_On)
    //VALUES('{0}', '{1}', '{2}', '{3}', '{4}', '{5}','{6}', '{7}','{8}','{9}','{10}','{11}','{12}','{13}',GETDATE());
    //SELECT @@IDENTITY;",
    //                    Date1,
    //                    StudentCode,
    //                    RoomNo,
    //                    Total,
    //                    PaymentType,
    //                    BankName,
    //                    BranchName,
    //                    ChequeNo,
    //                    Date2,
    //                    AmountPay,
    //                    Remaining,
    //                    Remark,
    //                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
    //                    Convert.ToInt32(HttpContext.Current.Session["UserId"])
    //                    );
    //        }

    //        strResult = operation.ExecuteScalar4Command(qry);
    //        dt = operation.GetTable4Command(strResult);

    //        return strResult;
    //    }
    //    [WebMethod]
    //    public static string getPreviousFee(string ID)
    //    {
    //        OperationClass opration = new OperationClass();
    //        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
    //            opration.AcadmicYear();
    //        string strResult = string.Empty;
    //        DataTable dt1 = new DataTable();
    //        DataTable dt2 = new DataTable();
    //        OperationClass operation = new OperationClass();
    //        Boarding_feesentry fs = new Boarding_feesentry();
    //        string qry = ""; string qry1 = "";
    //        qry = string.Format(@"if exists(select * from tblBoarding_FeeEntry where StudentCode='{1}' and Academic_year='{0}' ) begin select distinct a.Applicant_Type,d.AmountPay,d.RemainingAmt from tbladmissionfeemaster a,
    //tblBoarding_HostelRegister b,tblBoarding_RoomMaster c ,tblBoarding_FeeEntry d where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
    // a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0  and d.StudentCode=b.StudentCode  end else select -1 as 'Applicant_Type' ",
    //Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
    //        DataTable dt = opration.GetTable4Command(qry);

    //        if (qry != "-1")
    //        {
    //            qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) PreviousTotalPaidFee from  tblBoarding_FeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);


    //            string PreviousTotalPaidFee = opration.ExecuteScalar4Command(qry1);

    //            if (PreviousTotalPaidFee == "" || PreviousTotalPaidFee.ToUpper() == "NULL")
    //                PreviousTotalPaidFee = "0";
    //            dt1 = operation.GetTable4Command(qry1);




    //        }


    //        strResult = fs.ConvertDataTableTojSonString(dt);
    //        return strResult;
    //    }

    [WebMethod]
    public static List<BusinessEntities> getPreviousFee(int ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_feesentry fs = new Boarding_feesentry();
        string qry = ""; string qry1 = "";
        qry = string.Format(@" select distinct a.Applicant_Type,d.AmountPay,d.RemainingAmt,d.date from tbladmissionfeemaster a,
tblBoarding_HostelRegister b,tblBoarding_RoomMaster c ,tblBoarding_FeeEntry d ,tblBoarding_RefundSecurityDeposite e where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
 a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0  and e.IsSelected=0 and d.StudentCode=b.StudentCode  order by d.date desc  ",
Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

        DataTable dt = opration.GetTable4Command(qry);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {


                qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) from  tblBoarding_FeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

                string PreviousTotalPaidFee = opration.ExecuteScalar4Command(qry1);

                if (PreviousTotalPaidFee == "" || PreviousTotalPaidFee.ToUpper() == "NULL")
                    PreviousTotalPaidFee = "0";
                BusinessEntities bs = new BusinessEntities();
                bs.TotalFee = Convert.ToInt32(dr["RemainingAmt"]);
                bs.GrandPaid = Convert.ToDecimal(PreviousTotalPaidFee);
                ilist.Add(bs);

            }
        }

        return ilist;
    }

    [WebMethod]
    public static string InsertData(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime datedue = new DateTime();
            DateTime datecheque = new DateTime();
            if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[1] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[1] = null;
            }
            if (ilist[18] != "null" && ilist[18] != "" && ilist[18] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist[18], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[18] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[18] = null;
            }
            if (ilist[12] == "1")
            {
                ilist[18] = "";
            }


            //get roll number
            Int32 Ispending = Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]) == 0 ? 0 : 1;
            string insertstatement = "", chkinsert = "";

            if (ilist[11] == "1")
            {
                Int32 ReceiptNo =
Convert.ToInt32(
operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(ReceiptNo),0)+1 from tblBoarding_FeeEntry where academic_year={0} ", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                //Convert.ToInt32(dr["ChequeNo"] == "" ? "" : dr["ChequeNo"] == DBNull.Value ? "0" : dr["Cheque"]);



                insertstatement = string.Format(@"insert into tblBoarding_FeeEntry(
Academic_year,
StudentCode,
AmountPay,
Total,
date,
RoomNo,
paymentmode,
Remark,
previousfees,
Created_On,
Created_By,RemainingAmt,fee_type,ReceiptNo,Actualbalance,BankName,BranchName,ChequeNo,ChequeDate)
values(
{0},{1},{2},{3},'{4}',{5},{6},'{7}',{8},getdate(),{9},{10},{11},{12},{13},'{14}','{15}','{16}','{17}'
) select {12}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[3], ilist[2], ilist[1], ilist[8],
ilist[12], ilist[4], ilist[10], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[13], ReceiptNo, ilist[14], ilist[15], ilist[16], ilist[17], ilist[18]);
            }

            else
            {

                chkinsert = string.Format(@"select max(ReceiptNo)  from tblBoarding_FeeEntry where academic_year={0}  ", Convert.ToInt32(HttpContext.Current.Session["Year"]));

                insertstatement = string.Format(@"update tblBoarding_FeeEntry set
Academic_Year={0},
StudentCode={1},
AmountPay={2},
Total={3},
date='{4}',
RoomNo={5},
paymentmode={6},
Remark='{7}',
previousfees={8},
Modified_on=Getdate(),
Modified_by={9},
RemainingAmt={10},

fee_type={11},Actualbalance={12},BankName='{13}',BranchName='{14}',ChequeNo={15},ChequeDate='{16}'
where ReceiptNo={14} and Academic_year={0}
 select {14} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[3], ilist[2], ilist[1], ilist[8],
 ilist[12], ilist[4], ilist[10], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
 ilist[9], ilist[11], ilist[14], ilist[12], ilist[15], ilist[16], ilist[17], ilist[18], ilist[19]);
            }
            //            operationclass.ExecuteScalar4Command(
            //   string.Format(@"update tbladmissionfeemaster set ispending={0},Balance_fee={1},IsBounceAmountReturned={3} where
            //rtrim(ltrim(applicant_type))=ltrim(rtrim({2})) and acadmic_year={4} ", Ispending, ilist[14], ilist[0], ilist[19],
            //Convert.ToInt32(HttpContext.Current.Session["Year"])));
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }



    //[WebMethod]
    //public static string DisplayFeesRegistration()
    //{
    //    string strResult = string.Empty;
    //    DataTable dt = new DataTable();
    //    string qry = string.Empty;
    //    OperationClass operation = new OperationClass();
    //    Boarding_feesentry bf = new Boarding_feesentry();
    //    qry = string.Format(@"select c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,b.RoomNo,c.AmountPay,c.RemainingAmt from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b,tblBoarding_FeeEntry c where c.Academic_year={0} and a.StudentCode=c.StudentCode and b.roomno=a.RoomNo", Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //    dt = operation.GetTable4Command(qry);
    //    strResult = bf.ConvertDataTableTojSonString(dt);
    //    return strResult;
    //}

    //    [WebMethod]
    //    public static string EditFeeInfo3(string ID)
    //     {
    //        string strResult = string.Empty;
    //        DataTable dt = new DataTable();
    //        string qry = string.Empty;
    //        OperationClass operation = new OperationClass();
    //        Boarding_feesentry bf = new Boarding_feesentry();
    //        qry = string.Format(@"select distinct b.ReceiptNo,ISNULL(CONVERT(varchar,b.date,103),'')as Date, b.StudentCode as 'Student_Code',a.SurName,a.Name,a.Father_Name,
    //f.RoomNo,b.Total,b.PaymentMode,b.AmountPay,b.RemainingAmt,b.Remark,B.RoomNo as'RoomNumber',b.BankName,b.BranchName,b.ChequeNo,ISNULL(CONVERT(varchar,b.ChequeDate,103),'')as ChequeDate from tbladmissionfeemaster a,tblBoarding_FeeEntry b,tblBoarding_HostelRegister e,tblBoarding_RoomMaster f where 
    //b.Academic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=b.StudentCode and b.StudentCode=e.StudentCode   and e.roomno=f.roomno and b.ReceiptNo={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        dt = operation.GetTable4Command(qry);
    //        strResult = bf.ConvertDataTableTojSonString(dt);

    //        return strResult;
    //    }

    //[WebMethod]

    //public static string pendingamt()
    //{
    //  string  strresult = "";
    //    OperationClass operation = new OperationClass();
    //    try
    //    {
    //        strresult=
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return strresult;
    //}

    [WebMethod]
    public static List<BusinessEntities> DisplayFeesRegistration(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_feesentry bf = new Boarding_feesentry();
        try
        {
            if (ID == "0")
            {

                //qry = string.Format(@"select c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,b.RoomNo,c.AmountPay,c.RemainingAmt from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b,tblBoarding_FeeEntry c where c.Academic_year={0} and a.StudentCode=c.StudentCode and b.roomno=a.RoomNo", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                qry = string.Format(@"select distinct b.ReceiptNo,ISNULL(CONVERT(varchar,b.date,103),'')as Date, b.StudentCode as 'Student_Code',a.SurName,a.Name,a.Father_Name,
f.RoomNo,b.Total,b.PaymentMode,b.AmountPay,b.Actualbalance,b.previousfees,b.RemainingAmt,b.Remark,B.RoomNo as'RoomNumber',b.BankName,b.BranchName,b.ChequeNo,ISNULL(CONVERT(varchar,b.ChequeDate,103),'')as ChequeDate from tbladmissionfeemaster a,tblBoarding_FeeEntry b,tblBoarding_HostelRegister e,tblBoarding_RoomMaster f where 
b.Academic_year={0} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=b.StudentCode and b.StudentCode=e.StudentCode   and e.roomno=f.roomno  and b.roomno=e.roomno", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                qry = string.Format(@"select distinct b.ReceiptNo,ISNULL(CONVERT(varchar,b.date,103),'')as Date, b.StudentCode as 'Student_Code',a.SurName,a.Name,a.Father_Name,
f.RoomNo,b.Total,b.PaymentMode,b.AmountPay,b.Actualbalance,b.previousfees,b.RemainingAmt,b.Remark,B.RoomNo as'RoomNumber',b.BankName,b.BranchName,b.ChequeNo,ISNULL(CONVERT(varchar,b.ChequeDate,103),'')as ChequeDate from tbladmissionfeemaster a,tblBoarding_FeeEntry b,tblBoarding_HostelRegister e,tblBoarding_RoomMaster f where 
b.Academic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=b.StudentCode and b.StudentCode=e.StudentCode  and b.roomno=e.roomno  and e.roomno=f.roomno and b.ReceiptNo={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            dt = operation.GetTable4Command(qry);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ReceiptNo = Convert.ToInt32(dr["Receiptno"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.FatherName = Convert.ToString(dr["Father_name"]);
                    bs.SurName = Convert.ToString(dr["Surname"]);
                    bs.RollNumber1 = Convert.ToInt32(dr["Roomno"]);
                    bs.Total1 = Convert.ToInt32(dr["Total"]);
                    bs.Total2 = Convert.ToInt32(dr["ActualBalance"]);
                    bs.Date = Convert.ToString(dr["date"]);
                    bs.ChequeDate = Convert.ToString(dr["ChequeDate"]);
                    bs.BankName = Convert.ToString(dr["Bankname"]);
                    bs.Remark1 = Convert.ToString(dr["Remark"]);
                    bs.AmountToPay = Convert.ToInt32(dr["RemainingAmt"]);
                    bs.StudentCode = Convert.ToString(dr["Student_Code"]);
                    bs.BranchName = Convert.ToString(dr["BranchName"]);
                    // bs.ChequeNo = Convert.ToInt32(dr["ChequeNo"]==""? "":dr["ChequeNo"]==DBNull.Value?"0":dr["ChequeNo"]);
                    bs.cheque = Convert.ToString(dr["ChequeNo"]);
                    bs.NewAmount = Convert.ToInt32(dr["AmountPay"]);
                    bs.Amount = Convert.ToInt32(dr["previousfees"]);
                    ilist.Add(bs);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;

    }


    //    [WebMethod]
    //    public static string UpdateFeesInfo(string Date, string StudentCode, string RoomNo, string Total, string PaymentType, string BankName, string BranchName, string ChequeNo, string ChequeDate, string AmountPay, string Remaining, string Remark, string Val, string ReceiptNo)
    //    {
    //        string strResult = string.Empty;
    //        DataTable dt = new DataTable();
    //        Boarding_feesentry bf = new Boarding_feesentry();
    //        string qry = "";
    //        DateTime Date1 = DateTime.Now;
    //        DateTime Date2 = DateTime.Now;
    //        OperationClass operation = new OperationClass();
    //        if (Val == "2")
    //        {

    //            if (Date != "")
    //            {
    //                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    //            }
    //            if (ChequeDate != "")
    //            {
    //                Date2 = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    //            }
    //            qry = string.Format(@"update tblBoarding_FeeEntry set date='{0}',StudentCode='{1}',RoomNo='{2}',Total='{3}',PaymentMode='{4}',BankName='{5}',BranchName='{6}',ChequeNo='{7}',ChequeDate='{8}',AmountPay='{9}',RemainingAmt='{10}',Remark='{11}',Academic_year='{12}',Modified_by='{13}',Modified_on=GETDATE() where ReceiptNo='{14}';
    //	SELECT '200';", Date1,
    //                    StudentCode,
    //                    RoomNo,
    //                    Total,
    //                    PaymentType,
    //                    BankName,
    //                    BranchName,
    //                    ChequeNo,
    //                    Date2,
    //                    AmountPay,
    //                    Remaining,
    //                    Remark,
    //                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
    //                    Convert.ToInt32(HttpContext.Current.Session["UserId"]),
    //                    ReceiptNo);
    //            dt = operation.GetTable4Command(qry);
    //        }

    //        strResult = bf.ConvertDataTableTojSonString(dt);
    //        HttpContext.Current.Session["hostelfees"] = dt;
    //        return strResult;
    //    }

    //    [WebMethod]
    //    public static void ViewFile(string ReceiptNo)
    //    {
    //        try
    //        {
    //            OperationClass operationclass = new OperationClass();


    //            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct d.ReceiptNo Receiptno,Roll_Number RollNumber,
    //upper(Name+' '+Father_Name+' '+SurName) as 'Name',upper(Applicant_type) 'code',d.Total,d.AmountPay,d.RemainingAmt,d.PaymentMode,
    //d.BankName,d.BranchName,d.ChequeDate,d.ChequeNo,convert(varchar,d.date,103) Date,a.class_name 'Class',
    //isnull(upper(Division),'') division,upper(Companyname)SchoolName,
    //Address,Class_name 'Std'
    //from tbladmissionfeemaster a,tblbatchmaster b,tblcompanymaster c,tblBoarding_RoomMaster f,tblBoarding_FeeEntry d where
    //a.Applicant_type=d.StudentCode and d.RoomNo=f.ID and  d.ReceiptNo={0} and a.acadmic_year=b.acadmic_year and
    //d.Academic_year={1} and companycode={1} ", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),
    // Convert.ToInt32(HttpContext.Current.Session["UserID"])));
    //            createHtmlFeeReceipt(dt, "FeeReceipt1", "Fee Receipt");

    //        }
    //        catch (Exception ex)
    //        {
    //            throw;
    //        }
    //    }
    [WebMethod]
    public static string ViewFile(string studentcode)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            Boarding_feesentry fs = new Boarding_feesentry();

            DataTable dt = operationclass.GetTable4Command(string.Format(@"select top 1 d.ReceiptNo Receiptno,Roll_Number RollNumber,
upper(Name+' '+Father_Name+' '+SurName) as 'Name',upper(Applicant_type) 'code',d.Total,d.AmountPay,d.RemainingAmt,d.PaymentMode,
d.BankName,d.BranchName,d.ChequeDate,d.ChequeNo,convert(varchar,d.date,103) Date,a.class_name 'Class',
isnull(upper(Division),'') division,upper(Companyname)SchoolName,
Address,Class_name 'Std'
from tbladmissionfeemaster a,tblbatchmaster b,tblcompanymaster c,tblBoarding_RoomMaster f,tblBoarding_FeeEntry d where
a.Applicant_type=d.StudentCode  and  d.Studentcode={0} and a.acadmic_year=b.acadmic_year and
d.Academic_year={1} and companycode={1} order by Receiptno desc ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
 Convert.ToInt32(HttpContext.Current.Session["UserID"])));
            fs.createHtmlFeeReceipt(dt, "FeeReceipt1", "Fee Receipt");

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    public void createHtmlFeeReceipt(DataTable dt, string FileName, string HeaderName)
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
            sb.Append("<Tr><Td align='right' style='margin-top:0px;' rowspan='3'>");
            //sb.Append("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/logo.gif")) + "\"/></td><td>");
            sb.Append("<td>");
            sb.Append("<Td align='center'><font style='font-size:10.0pt;'><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;A JESUIT INSTITUTION</i></font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></br><font>" + Convert.ToString(dt.Rows[0]["Address"]).Substring(0, 46) + "</br>" + Convert.ToString(dt.Rows[0]["Address"]).Substring(46) + "</font></td>");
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
            sb.Append("</td></tr>");
            // sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >GR Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["GRNumber"]).ToUpper() + "</font>");

            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Class&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Class"]).ToUpper() + "</font>");
            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Roll No&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["RollNumber"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Division&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["division"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Total Fee</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["Total"]).PadLeft(10, ' ') + "");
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
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
        StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
        sw.WriteLine(sb);
        sw.Close();

        sw1.WriteLine(sb);
        sw1.Close();
        sb = null;
    }
    public String ConvertDataTableTojSonString(DataTable dataTable)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer =
               new System.Web.Script.Serialization.JavaScriptSerializer();

        List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

        Dictionary<String, Object> row;

        foreach (DataRow dr in dataTable.Rows)
        {
            row = new Dictionary<String, Object>();
            foreach (DataColumn col in dataTable.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            tableRows.Add(row);
        }
        return serializer.Serialize(tableRows);
    }

}