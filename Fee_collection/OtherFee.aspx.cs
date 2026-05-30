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
using System.Net;
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Data;
using System.ComponentModel;
using System.Windows.Forms;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Net.Mail;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
//using Microsoft.Office.Interop.Word;
using PdfToImage;
public partial class Entry_OtherFee : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static string getsee()
    {
        string jaishreeram = "", paymodename = "";
        DataTable dtmoti = null;
        OperationClass moti = new OperationClass();
        try
        {

            dtmoti = (DataTable)HttpContext.Current.Session["moti"];
            if (dtmoti != null)
            {
                if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "1")
                {
                    //if (Convert.ToString(dtmoti.Rows[0]["Isdiscount"]).ToLower() == "true" || dtmoti.Rows[0]["Isdiscount"] == "1")
                    // {
                    //     paymodename = "THIS STUDENT IS RTE STUDENT";
                    //  }
                    // else
                    paymodename = "CASH";
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "2")
                {
                    // paymodename = "CHEQUE/";
                    paymodename += "Cheque No:" + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper();                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "4")
                {
                    // paymodename = "DD/";
                    paymodename += "DD No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "3")
                {
                    paymodename = "ONLINE/";
                    paymodename += "Reference No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;
                }

                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "5")
                {

                    paymodename = "UPI ";
                    paymodename = Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    //Convert.ToString(dt.Rows[0]["bank"]).ToUpper();
                }
                DataTable kgnl = moti.GetTable4Command(string.Format(@"select Contact_no from tbladmissionfeemaster where upper(Applicant_type)='{0}' and Acadmic_Year='{1}'", Convert.ToString(dtmoti.Rows[0]["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                //string motoparents = "Dear Parents, Your payment has been received of :" + dtmoti.Rows[0]["Name"] + "Student Code:" + dtmoti.Rows[0]["code"] + ",\n Thank you for payment of Rs." + dtmoti.Rows[0]["PaidFee"] + "/- only with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ". \n Regards." + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motoparents = "Dear Parents\n, You have paid the amount Rs-" + dtmoti.Rows[0]["PaidFee"] + " by " + paymodename + " with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ", For: " + dtmoti.Rows[0]["Name"] + ",Student Code:" + dtmoti.Rows[0]["code"] + "\n Regards," + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motiwhatsappno = Convert.ToString(kgnl.Rows[0]["contact_no"].ToString());
                string motino = motiwhatsappno;
                motino = Regex.Replace(motino, @"\r\n", @"%0A");
                motino = Regex.Replace(motino, @" ", @"");
                if (motino.Length <= 0)
                {
                    motino = "+91" + motino;
                }
                motino = motino.Replace(" ", "");
                string babuapi = ConfigurationManager.AppSettings["sona"].ToString();
                jaishreeram = (babuapi + motino + "&text=" + motoparents + "&source=&data=&app_absent");
            }

        }

        catch (Exception sorry)
        {
            MessageBox.Show("Technical Issue", sorry.Message);
            //Console.WriteLine("\nMessage ---\n{0}", sorry.Message);
        }
        return jaishreeram;
    }
    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }

    [WebMethod]
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {

        string strResult = "Error";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[6] != "null" && ilist[6] != "" && ilist[6] != "dd/MM/yyyy" && ilist[6] != null)
            {
                date = DateTime.ParseExact(ilist[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[6] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[6] = null;
            }
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //ilist[13] = date.ToString("MM/dd/yyyy");
                var Time = DateTime.Now.ToString("HH:mm:ss");
                ilist[13] = date.ToString("MM/dd/yyyy") + ' ' + Time;
            }
            else
            {
                ilist[13] = null;
            }



            decimal cansession = 0;
            cansession = Convert.ToDecimal(ilist[21] == "" ? "0.00" : ilist[21]);
            string balanceammount = "";
            //if (ilist[14] == "1")
            //{

            if (ilist[20] != "" && ilist[14] != "2")
            {
                if (ilist[4] != "" || ilist[4] != "0.00" || ilist[4] != "0")
                {
                    // balanceammount = Convert.ToDecimal(ilist[20]) - Convert.ToDecimal(ilist[4]);
                    //balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[20]) - Convert.ToDecimal(ilist[4]) - cansession);
                    balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[17]) - Convert.ToDecimal(ilist[4]) - cansession);
                }
            }
            else
            {
                if (ilist[23] == "3" && cansession != 0)
                {
                    //balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[24]));
                    balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[24]));
                }
                //balanceammount = Convert.ToDecimal(0.00);
                else
                {
                    // balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[17]) - Convert.ToDecimal(ilist[4]) - cansession);
                    balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[17]) - Convert.ToDecimal(ilist[4]) - cansession);
                }

            }
            //}
            //else {
            //    balanceammount = string.Format("{0:0.00}", Convert.ToDecimal(ilist[20]) - Convert.ToDecimal(ilist[4]));
            //}
            string insertstatement = "";
            if (ilist[14] == "1")
            {
                Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 
from tblotherfee where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                insertstatement = string.Format(@"insert into tblotherfee(Acadmic_Year,Applicant_No,GR_Number,Batch_code,Roll_Number,Receipt_Amount,Other_Fee_Type,
                                                        Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,
                                                        Class_name,Division,receipt_no,currency,balance_Amount,Cansessionamount,
                                                         Consessiondescription,paymentmode)
                                                    values({0},{1},'{2}','{3}',{4},{5},'{6}',
                                                          '{7}','{8}','{9}','{10}','{11}',{12},
                                                            '{13}', '{14}',{15},'{16}',{17},{18},
                                                            '{19}',{20}
) select {15}",
                Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5],
                ilist[6], Convert.ToString(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]), ilist[8], ilist[9], ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                ilist[11].Trim(), ilist[12].ToUpper(), ReceiptNo, ilist[19], balanceammount, ilist[21],
                ilist[22], ilist[23]
                );


                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {

                    insertstatement = string.Format(@"insert into tblfeemaster(Acadmic_Year,Applicant_No,  GR_Number, Batch_code,Roll_Number,
                                        Receipt_Amount, Cheque_Date,
                                        Cheque_DD_No,
                                        Bank_Name,
                                        Branch,
                                        Created_On,
                                        Created_By,
                                        Class_id,
                                        Division,
                                        receipt_no,fee_type,ispaid,No_month_fees,penalty_amount,other_fee,other_fee_type,currency,balance_amount,paymentmode, Original_Created_on)
                                        values(
                                        {0},{1},'{2}','{3}',{4},{5},'{6}','{7}','{8}','{9}','{10}',{11},'{12}','{13}',{14},14,1,1,{15},{16},'{17}','{18}','{19}',{20}, getdate()
                                        ) select {14}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                ilist[0],
                                                ilist[1],
                                                ilist[2],
                                                ilist[3],
                                            ilist[4],
                                            ilist[6],
                                            Convert.ToString(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
                                            ilist[8],
                                            ilist[9], ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                            ilist[11].Trim(), ilist[12].ToUpper(), ReceiptNo, ilist[16], ilist[17], ilist[5], ilist[19], balanceammount, ilist[23]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[18], ilist[4]);
                }
                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {
                    insertstatement = string.Format(@"update tblfeemaster set balance_amount=0 where Acadmic_Year={1} and isbounced=1 and fee_type=14 and applicant_no={2} select {3} ",
                                      ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ReceiptNo);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                }

            }
            else
            {
                insertstatement = string.Format(@"update tblotherfee set
Acadmic_Year={0},
Applicant_No={1},
GR_Number='{2}',
Batch_code='{3}',
Roll_Number={4},
balance_Amount={18},
Receipt_Amount={5},
Other_Fee_Type='{6}',
Cheque_Date='{7}',
Cheque_DD_No={8},
Bank_Name='{9}',
Branch='{10}',
Cansessionamount={19},
Consessiondescription='{20}',
created_on='{11}',
Modified_On=getdate(),
modified_By={12},Class_name='{13}',Division='{14}',currency='{16}', paymentmode={21} 
where receipt_no={16}  and acadmic_year={0} 
 select {15} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]),
 ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], Convert.ToString(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
 ilist[8], ilist[9], ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
ilist[11].Trim(), ilist[12].ToUpper(), ilist[14], Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]),
ilist[19], balanceammount, Convert.ToDecimal(ilist[21] == "" ? "0.00" : ilist[21]), ilist[22], ilist[23]);


                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[14]))
                {

                    insertstatement = string.Format(@"update tblfeemaster set Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',
                        Batch_code='{3}',Roll_Number={4},Receipt_Amount={5},Cheque_Date='{6}',Cheque_DD_No={7},Bank_Name='{8}',
                        Branch='{9}',Modified_On=getdate(),modified_By={10},Class_id='{11}',Division='{12}',

                        other_fee={14},other_fee_type='{15}',

currency='{16}',balance_Amount={18}, 
paymentmode={19} where receipt_no={13}  
                        and acadmic_year={0} and fee_type=14 select {13}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
       ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[6], Convert.ToString(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
     ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11].Trim(), ilist[12].ToUpper(),

      Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[17], ilist[5],
      ilist[19], ilist[23], balanceammount, ilist[23], ilist[16]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[18], ilist[4]);
                }
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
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
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            DataTable dtadmission = opration.GetTable4Command(
                                    string.Format(@"select distinct student_code code,upper(b.Name) Name ,upper(b.Father_Name) Father_Name, upper(b.Surname) Surname ,upper(b.GR_Number) GR_Number,
batchcode,a.batch_code,a.division,b.Roll_Number,isnull(Receipt_Amount,0) Receipt_Amount,batch_for,convert(varchar(12),Cheque_Date,103) Chequedate,Cheque_DD_No,Bank_Name,Branch,
convert(varchar(12),b.Created_On,103) date,other_fee_type ,a.balance_amount,isnull(a.Cansessionamount,0)Cansessionamount,a.Consessiondescription,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',currency, a.paymentmode 
from tblotherfee a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code
and a.receipt_no={0} and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year  and ltrim(rtrim(batch_for))=ltrim(rtrim(class_name)) and a.Batch_code in ({2}) ", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList));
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
                    bussiness.strClass = Convert.ToString(row["batch_for"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    //bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                    bussiness.SingleMonthFee = Convert.ToDecimal(row["Cansessionamount"] == "" ? "0" : row["Cansessionamount"] == "null" ? "0" : row["Cansessionamount"]);
                    bussiness.ObtainExam = Convert.ToString(row["Consessiondescription"]);

                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.AtktExamAttempt = Convert.ToString(row["currency"]);
                    string penalty = opration.ExecuteScalar4Command(string.Format(@"select isnull(penalty_amount,0) penalty_amount from tblfeemaster where
                    fee_type=14 and applicant_no={0} and class_id=ltrim(rtrim('{1}')) and acadmic_year={2} and receipt_no={3}",
                    bussiness.StudentCode, bussiness.strClass, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));

                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Amount = Convert.ToDecimal(penalty == "" ? "0" : penalty == "null" ? "0" : penalty);
                    string otherfee = opration.ExecuteScalar4Command(string.Format(@"select isnull(other_fee,0) from tblfeemaster
                    where fee_type=14 and receipt_no={0} and isnull(isbounced,0)!=1 and applicant_no={1} and class_id=ltrim(rtrim('{2}')) and acadmic_year={3}",
                    ReceiptNumber, bussiness.StudentCode, bussiness.strClass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    bussiness.PaidFeeNEW = Convert.ToDecimal(row["Receipt_Amount"]);
                    bussiness.PaidFee = Convert.ToDecimal(otherfee == "" ? "0" : otherfee == "null" ? "0" : otherfee);
                    bussiness.DiscountFee = Convert.ToDecimal(row["balance_amount"] == "" ? "0" : row["balance_amount"] == "null" ? "0" : row["balance_amount"]);

                    bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                    //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;
                    bussiness.SrNo = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"]);
                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["Chequedate"]);
                    bussiness.Remark1 = Convert.ToString(row["other_fee_type"]).ToUpper();
                    string isbounce = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where  isbounced=1 and fee_type=14 and acadmic_year={1} and applicant_no={0} ",
                   bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    bussiness.Source = Convert.ToString(isbounce == "True" ? "1" : isbounce == "False" ? "0" : isbounce == "" ? "0" : isbounce == "null" ? "0" : isbounce);

                    string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=14 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));
                    bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", id = "", balnceamout = "", message = "";
            DataTable dtadmission = new DataTable();
            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

                id = operation.ExecuteScalar4Command(string.Format(@"if not exists (select * from tblotherfee where applicant_no={0} and acadmic_year={1} and Batch_Code in ({2})) begin select 100 end else begin select 90 end", student, HttpContext.Current.Session["Year"], BatchCodeList));
                HttpContext.Current.Session["id"] = id;
                balnceamout = operation.ExecuteScalar4Command(string.Format(@"select min(balance_amount) from tblotherfee where applicant_no={0} and acadmic_year={1} and Batch_Code in ({2})", student, HttpContext.Current.Session["Year"], BatchCodeList));


                //if (balnceamout != "0.00")
                //{
                if (id == "100")
                {
                    dtadmission = operation.GetTable4Command(



                                    string.Format(@" select distinct student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,
Class_name,b.batch_code,b.division,isnull(c.Term_FeeII,0) Term_FeeII,b.Roll_Number,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where  convert(varchar,c.batchcode) 
=convert(varchar,b.batch_code)   and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for))
and convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.Batch_Code in ({2}) {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList));
                }
                else
                {
                    // MessageBox.Show("Already Paid");
                    dtadmission = operation.GetTable4Command(



                                  string.Format(@" select distinct student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,
Class_name,b.batch_code,b.division,isnull(c.Term_FeeII,0) Term_FeeII,b.Roll_Number,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where  convert(varchar,c.batchcode) 
=convert(varchar,b.batch_code)   and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for))
and convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.Batch_Code in ({2}) {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList));

                }
            }
            //  else 
            //   {
            // MessageBox.Show("Already Paid"); 
            //  message= "9";

            //  }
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
                    bussiness.strClass = Convert.ToString(row["class_name"]);
                    bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                    //bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;
                    string balance = operation.ExecuteScalar4Command(
                                     string.Format(@"select isnull(balance_amount,0)  from tblfeemaster
                                         where isbounced=1 and acadmic_year={0} and fee_type=14  and applicant_no={1}",
                                     Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                    bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    //bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                    ilist.Add(bussiness);

                }
            }
            HttpContext.Current.Session["messagess"] = message;
            // }
            HttpContext.Current.Session["messagess"] = message;
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetpaidOtherfeedetails(string student, string receipt_no, string radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = new System.Data.DataTable();
            string condition = "", id = "";

            if (student.Trim() != "")
            {
                id = operation.ExecuteScalar4Command(string.Format(@"if not exists (select * from tblotherfee where applicant_no={0} and acadmic_year={1}) begin select 100 end else begin select 90 end", student, HttpContext.Current.Session["Year"]));
                if (student.ToLower() != "new")
                {
                    condition = condition + " and applicant_no =" + student.ToLower().Trim();
                }

                if (receipt_no != "0" && receipt_no != "000" && receipt_no != "")
                {
                    condition = condition + " and receipt_no =" + receipt_no.Trim();
                }
                if (id == "1001")
                {

                    dtadmission = operation.GetTable4Command(
                              string.Format(@"select isnull(a.Receipt_Amount,0) Receipt_Amount,a.balance_amount,other_fee_type
                         from tblotherfee a,tblfeemaster b where b.fee_type=14 and isnull(isbounced,0)!=0 and 
ltrim(rtrim(a.class_name))=ltrim(rtrim(b.class_id)) and b.acadmic_year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                }
                else
                {

                    if (radio == "1")
                    {
                        dtadmission = operation.GetTable4Command(
                        string.Format(@"SELECT 
TOP 1 isnull(sum(Receipt_Amount),0) Receipt_Amount,isnull(min(balance_amount),0) balance_amount, STUFF((SELECT ',' + US.other_fee_type FROM tblotherfee US
WHERE US.applicant_no = SS.applicant_no FOR XML PATH('')), 1, 1, '') other_fee_type
FROM tblotherfee SS where acadmic_year={1} {0}
GROUP BY SS.applicant_no, SS.other_fee_type ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    }
                    else
                    {

                        dtadmission = operation.GetTable4Command(
                        string.Format(@"select sum(Receipt_Amount) Receipt_Amount,min(balance_amount) balance_amount,max(other_fee_type) other_fee_type        
from tblotherfee where acadmic_year={1} {0}
", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    }





                }
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Remark1 = Convert.ToString(row["other_fee_type"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                        bussiness.BalanceFee = Convert.ToDecimal(row["balance_amount"]);

                        ilist.Add(bussiness);

                    }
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
    public static void ViewFile(string ReceiptNo, string strfeetype)
    {
        try
        {

            OperationClass operationclass = new OperationClass();

            //            string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(isnull(g.address,''))) address,e.Receipt_no Receiptno,
            //e.Roll_Number RollNumber,a.currency,
            //upper(isnull(SurName,'')+' '+isnull(Name,'')+' '+isnull(Father_Name,'')) as 'Name',case when 
            //isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',
            //e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',e.Receipt_Amount 'PaidFee',e.Batch_Code,0 'Balance',0 Panalty_amount,
            //convert(varchar,a.Created_On,103) date,
            //a.Class_ID 'Class',0 Addmission_Fee ,0 Tuition_Fees,0 Term_Fee_I,a.term_fee_II,0 Computer_Fee,0 Other_Fee,
            //e.balance_amount,e.Cansessionamount,e.Consessiondescription,
            //isnull(upper(c.Division),'') division,No_Month_Fees,a.uniform_type,a.uniform_size,a.no_of_set,e.other_fee_type
            //as 'booktype',case when 
            //ltrim(rtrim(e.Cheque_DD_No))='null' then 0 else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103)
            // cdate,
            //isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch 
            //from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblstudentmaster d,tblcompanymaster g,tblotherfee e
            //where e.applicant_no=d.student_code and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
            //and a.acadmic_year=g.companycode and b.acadmic_year=a.acadmic_year and c.division=a.division and 
            //a.Applicant_no=e.applicant_no and a.acadmic_Year=e.Acadmic_Year and a.Roll_number=e.Roll_number
            // and b.Acadmic_year=e.Acadmic_year and a.Receipt_No=e.Receipt_No and 
            //ltrim(rtrim(e.Class_name))=ltrim(rtrim(a.Class_id))  and fee_type=14  and e.receipt_no={0} and e.acadmic_year={1} ",
            //ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //            DataTable dt = operationclass.GetTable4Command(sqll);
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(Name+' '+SurName) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.other_fee_type,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch, e.paymentmode , e.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tblotherfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=14  and e.receipt_no={0} and e.acadmic_year={1} and e.Batch_Code in ({2}) ",
ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
            DataTable dt = operationclass.GetTable4Command(sqll);
            Entry_OtherFee other = new Entry_OtherFee();
            HttpContext.Current.Session["FileName"] = other.createotherTextFile_inHtml(dt, "otherfeereceipt.txt", "Other Fee Receipt");
            HttpContext.Current.Session["moti"] = dt;
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    //Other Fee.//
    public object createotherTextFile_inHtml(DataTable dt, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"])))) ;
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }

                #region
                //                sb.Append("<header valign='top'>");
                //                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; margin:0px; color:blue;'><center>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</center></font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //                sb.Append("</td></tr></Table>");
                //                sb.Append("</header>");
                //                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                //                }
                //                else
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                //                }

                //                sb.Append("<Table style='width:576px;'>");
                //                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");

                //                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //                sb.Append("</tr>");               
                //                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;&emsp;Enrollment no&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Standard &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
                #endregion
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No.&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                decimal Totalamount = 0;
                Int32 i = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["other_fee_type"])).Split(',');
                foreach (string word in words)
                {
                    i++;
                    string getotherfeetype = string.Format(@"select other_type,Convert(numeric(18,2),fee_amount) fee_amount
                    from tblothertypemaster a,tblotherfeemaster b where a.id={1} and a.id=b.other_type_id and b.acadmic_year={0} and 
                    batchcode='{2}' and class_name=ltrim(rtrim('{3}'))",
     Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));

                    DataTable dtOtherType = operation.GetTable4Command(getotherfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtOtherType.Rows[0]["other_type"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtOtherType.Rows[0]["fee_amount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtOtherType.Rows[0]["fee_amount"]);
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                // decimal amiunt = gettotalamoutn(dt);
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:35%;font-size:11pt;'>Currency: </td>
                    //		  <td style='font-size:11pt;' colspan='3'> {0}</td>
                    //		
                    //	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Currency : &nbsp;&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' ') + "</td></tr>");
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    [WebMethod]
    public static List<BusinessEntities> GetOtherFees(string Batchcode, string Classname)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select  distinct b.ID, b.Other_Type,fee_Amount From tblotherfeemaster a,tblothertypemaster b 
Where b.id = a.other_type_id  and a.Batchcode='{0}'  and a.Acadmic_Year={1} and class_name=ltrim(rtrim('{2}'))", Batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), Classname));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Remark1 = Convert.ToString(row["Other_Type"]);
                    bussiness.Remark2 = Convert.ToString(row["fee_Amount"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return ilist;
        }
        return ilist;
    }

    [WebMethod]
    public static string DelAdditionalReceptCS(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "", result = "", val = "7";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            //result = operationclass.SendMailAfterDeletion(ilist[1], ilist[3], ilist[5], val, ilist[0], ilist[4]);
            //if (result == "true")
            //{
            string sqlAdd = string.Format(@"if exists(select * from tblotherfee where Applicant_no={1} and 
                    Receipt_No={0} and Acadmic_Year={4}) begin delete from tblotherfee where Receipt_No={0} and Applicant_no={1} and 
            Batch_code='{2}' and roll_number={3} and Acadmic_Year={4} and class_name='{5}' 
            select 10 end else begin  select 0 end", ilist[0], ilist[1], ilist[3],
                ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);

            strResult = operationclass.ExecuteScalar4Command(sqlAdd);

            if (Convert.ToInt32(strResult) == 10)
            {
                string sql = string.Format(@"if exists(select * from tblfeemaster where Applicant_no={1} and fee_type=14 and 
                    Receipt_No={0} and Acadmic_Year={4}) begin delete from tblfeemaster where Receipt_No={0} and Applicant_no={1} and Acadmic_Year={4} 
                    and fee_type=14 select 100 end else begin  select 150 end", ilist[0], ilist[1], ilist[3],
                ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);

                strResult = operationclass.ExecuteScalar4Command(sql);
            }

            //}
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static void addTOSessionMobile(string data, string Amount)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "Other Fee \n Thank you for payment of Rs." + Amount + "/- only";


            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = "8652393360";

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //     string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno=" + msg2 + "&message=" + msg1);
            //Response.Redirect(url);
            string msg;

            if ((!(string.IsNullOrEmpty(data))))
            {
                MakeRequest(url, out msg);

                if (msg == "")
                {

                    msg = "Message Send Sucessfully!!";
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
    }
    public static void MakeRequest(string url, out string msg)
    {
        // Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }


    [WebMethod]
    public static string getbankname()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select bankid,bankname from tblbankname ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}
