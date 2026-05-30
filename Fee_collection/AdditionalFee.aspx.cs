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


using System.Text;
using System.Text.RegularExpressions;


public partial class Entry_AdditionalFee : System.Web.UI.Page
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
                    //{
                    //    paymodename = "THIS STUDENT IS RTE STUDENT";
                    //}
                    //else
                        paymodename = "CASH";
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "2")
                {
                    //paymodename = "CHEQUE/";
                    paymodename += "Cheque No:" + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper();                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "4")
                {
                    //paymodename = "DD/";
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
            Console.WriteLine("\nMessage ---\n{0}", sorry.Message);
        }
        return jaishreeram;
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
            ilist[19] = ilist[19].ToUpper().Replace("'", "''").Trim();
            ilist[20] = ilist[20].ToUpper().Replace("'", "''").Trim();
            ilist[21] = ilist[21].ToUpper().Replace("'", "''").Trim();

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

            if (ilist[1] != "" && ilist[1] != null)
            {
                string insertstatement = "";
                if (ilist[14] == "1")
                {
                    Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 
from tbladditionfee where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    insertstatement = string.Format(@"insert into tbladditionfee(Acadmic_Year,Applicant_No,GR_Number,
Batch_code,Roll_Number,Receipt_Amount,Additional_Fee_Type,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,
Created_On,Created_By,Class_name,Division,
receipt_no,currency,paymentmode,Surname,Name,Father_Name,contact)
values({0},{1},'{2}','{3}','{4}',{5},'{6}','{7}',{8},'{9}','{10}','{11}',{12},'{13}','{14}',{15},'{16}',{17},'{18}','{19}','{20}',{21}) select {15}",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0] == "0" ? "000" : ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
    Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]), ilist[8], ilist[9],

    ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), ReceiptNo, ilist[17], 
    ilist[18], ilist[19], ilist[20], ilist[21], ilist[22]);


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
                                        receipt_no,fee_type,penalty_amount,Additional_type,Additional_fee,Discount,currency,paymentmode, Original_Created_on,ispaid)
                                        values(
                                        {0},{1},'{2}','{3}','{4}',{5},'{6}',{7},'{8}','{9}','{10}',{11},'{12}','{13}',{14},7,{15},'{16}',{17},{18},'{19}',{20}, getdate(),{20}
                                        ) select {14}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                          ilist[0] == "0" ? "000" : ilist[0],
                                                    ilist[1],
                                                    ilist[2],
                                                    ilist[3],
                                                ilist[4],
                                                ilist[6],
                                                Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
                                                ilist[8],
                                                ilist[9], ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                                ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), ReceiptNo, ilist[15] == "" ? "0" : ilist[15], ilist[5], ilist[4], 0, ilist[17], ilist[18]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        //addTOSessionMobile(ilist[17], ilist[4]);
                    }
                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                    {
                        insertstatement = string.Format(@"update tblfeemaster set balance_amount=0 where Acadmic_Year={1} and isbounced=1 and fee_type=7 and applicant_no={2} select {3} ",
                                          ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0] == "0" ? "000" : ilist[0], ReceiptNo);
                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    }

                    //INSERT INTO tbladditionfee

                }
                else
                {
                    insertstatement = string.Format(@"update tbladditionfee set
Acadmic_Year={0},Applicant_No={1},
GR_Number='{2}',Batch_code='{3}',
Roll_Number='{4}',Receipt_Amount={5},
Additional_Fee_Type='{6}',Cheque_Date='{7}',
Cheque_DD_No={8},Bank_Name='{9}',
Branch='{10}',Modified_On=getdate(),
modified_By={11},Class_name='{12}',Division='{13}',currency='{15}',paymentmode={17},contact='{18}'
where receipt_no={14}  and acadmic_year={0} 
 select {14} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                        ilist[0] == "0" ? "000" : ilist[0], ilist[1],
                        ilist[2], ilist[3],
                        ilist[4], ilist[5], ilist[6],
            Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
            ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
            ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[5], ilist[17], ilist[18], ilist[22]);


                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[10]))
                    {
                        insertstatement = string.Format(@"update tblfeemaster set Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',
                    Batch_code='{3}',Roll_Number='{4}',Receipt_Amount={5},Cheque_Date='{6}',Cheque_DD_No={7},Bank_Name='{8}',
                    Branch='{9}',Modified_On=getdate(),modified_By={10},Class_id='{11}',Division='{12}', 
                    Additional_type='{14}',Additional_fee='{5}',currency='{14}',paymentmode={16} where receipt_no={13}  
                    and acadmic_year={0} and fee_type=7 select {13}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
          ilist[0] == "0" ? "000" : ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[6], Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
         ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(),
         Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[5], ilist[17], ilist[18]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        //addTOSessionMobile(ilist[17], ilist[4]);
                    }
                }
            }
            else {

                string insertstatement = "";
                if (ilist[14] == "1")
                {
                    Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 
from tbladditionfee where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    insertstatement = string.Format(@"insert into tbladditionfee(Acadmic_Year,Applicant_No,GR_Number,
Batch_code,Roll_Number,Receipt_Amount,Additional_Fee_Type,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,
Created_On,Created_By,Class_name,Division,
receipt_no,currency,paymentmode,Surname,Name,Father_Name,contact)
values({0},{1},'{2}','{3}','{4}',{5},'{6}','{7}',{8},'{9}','{10}','{11}',{12},'{13}','{14}',{15},'{16}',{17},'{18}','{19}','{20}','{21}') select {15}",
                                                                                                                            Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0] == "0" ? "000" : ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
    Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]), ilist[8], ilist[9],

    ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), ReceiptNo, ilist[17], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22]);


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
                                        receipt_no,fee_type,penalty_amount,Additional_type,Additional_fee,Discount,currency,paymentmode)
                                        values(
                                        {0},{1},'{2}','{3}','{4}',{5},'{6}',{7},'{8}','{9}','{10}',{11},'{12}','{13}',{14},7,{15},'{16}',{17},{18},'{19}',{20}
                                        ) select {14}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                          ilist[0] == "0" ? "000" : ilist[0],
                                                    ilist[1],
                                                    ilist[2],
                                                    ilist[3],
                                                ilist[4],
                                                ilist[6],
                                                Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
                                                ilist[8],
                                                ilist[9], ilist[13], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                                ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), ReceiptNo, ilist[15] == "" ? "0" : ilist[15], ilist[5], ilist[4], 0, ilist[17], ilist[18]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        //addTOSessionMobile(ilist[17], ilist[4]);
                    }
                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                    {
                        insertstatement = string.Format(@"update tblfeemaster set balance_amount=0 where Acadmic_Year={1} and isbounced=1 and fee_type=7 and applicant_no={2} select {3} ",
                                          ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0] == "0" ? "000" : ilist[0], ReceiptNo);
                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    }

                    //INSERT INTO tbladditionfee

                }
                else
                {
                    #region
//                    insertstatement = string.Format(@"update tbladditionfee set
//Acadmic_Year={0},Applicant_No=0,
//GR_Number='{2}',Batch_code='{3}',
//Roll_Number='{4}',Receipt_Amount={5},
//Additional_Fee_Type='{6}',Cheque_Date='{7}',
//Cheque_DD_No={8},Bank_Name='{9}',
//Branch='{10}',Modified_On=getdate(),
//modified_By={11},Class_name='{12}',Division='{13}',currency='{15}',paymentmode={17},contact='{18}'
//where receipt_no={14}  and acadmic_year={0} 
// select {14} 
//", Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                        ilist[0] == "0" ? "000" : ilist[0], ilist[1],
//                        ilist[2], ilist[3],
//                        ilist[4], ilist[5], ilist[6],
//            Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
//            ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
//            ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[5], ilist[17], ilist[18], ilist[22]);
                    #endregion//old
                    insertstatement = string.Format(@"update tbladditionfee set
Acadmic_Year={0},Applicant_No={1},
GR_Number='{2}',Batch_code='{3}',
Roll_Number='{4}',Receipt_Amount={5},
Additional_Fee_Type='{6}',Cheque_Date='{7}',
Cheque_DD_No={8},Bank_Name='{9}',
Branch='{10}',Modified_On=getdate(),
modified_By={11},Class_name='{12}',Division='{13}',currency='{16}',paymentmode={17},contact='{18}'
where receipt_no={14}  and acadmic_year={0} 
 select {14} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]),
 ilist[0] == "0" ? "000" : ilist[0], ilist[1]=="" ? "0" : ilist[1],
                        ilist[2], ilist[3],
                        ilist[4], ilist[5], ilist[6],
            Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
            ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
            ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(), Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[5], ilist[17], ilist[18], ilist[22]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[10]))
                    {
                        #region old
//                        insertstatement = string.Format(@"update tblfeemaster set Acadmic_Year={0},Applicant_No=0,GR_Number='{2}',
//                    Batch_code='{3}',Roll_Number='{4}',Receipt_Amount={5},Cheque_Date='{6}',Cheque_DD_No={7},Bank_Name='{8}',
//                    Branch='{9}',Modified_On=getdate(),modified_By={10},Class_id='{11}',Division='{12}', 
//                    Additional_type='{14}',Additional_fee='{5}',currency='{15}',paymentmode={16} where receipt_no={13}  
//                    and acadmic_year={0} and fee_type=7 select {13}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
//          ilist[0] == "0" ? "000" : ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[6], Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
//         ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(),
//         Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[5], ilist[17], ilist[18]);
                        #endregion
                        insertstatement = string.Format(@"update tblfeemaster set Acadmic_Year={0},Applicant_No='{1}',GR_Number='{2}',
                    Batch_code='{3}',Roll_Number='{4}',Receipt_Amount={5},Cheque_Date='{6}',Cheque_DD_No={7},Bank_Name='{8}',
                    Branch='{9}',Modified_On=getdate(),modified_By={10},Class_id='{11}',Division='{12}', 
                    Additional_type='{14}',Additional_fee='{5}',currency='{15}',paymentmode={16} where receipt_no={13}  
                    and acadmic_year={0} and fee_type=7 select {13}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
  ilist[0] == "0" ? "000" : ilist[0], ilist[1] == "" ? "0" : ilist[1], ilist[2], ilist[3], ilist[4], ilist[6], Convert.ToInt64(ilist[7] == "null" ? "0" : ilist[7] == "" ? "0" : ilist[7]),
        ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11].Trim() == "Select" ? "" : ilist[11].Trim(), ilist[12].ToUpper(),
        Convert.ToInt32(ilist[10] == "null" ? "0" : ilist[10] == "" ? "0" : ilist[10]), ilist[5], ilist[17], ilist[18]);
                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        //addTOSessionMobile(ilist[17], ilist[4]);
                    }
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

            string applicantno = string.Format(@" select Applicant_No from tbladditionfee where Acadmic_Year={0} and  Receipt_No={1} and Batch_Code in ({2})", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber, BatchCodeList);
            DataTable dt = opration.GetTable4Command(applicantno);
            if (Convert.ToInt32(dt.Rows[0]["Applicant_No"]) != 0)
            //if (dt.ToString() != "0")
            {
                DataTable dtadmission = opration.GetTable4Command(
                                        string.Format(@"select distinct student_code code,a.Additional_Fee_Type,upper(b.Name) Name ,
upper(b.Father_Name) Father_Name, upper(b.Surname) Surname ,upper(b.GR_Number) GR_Number,batchcode,a.batch_code,a.division,
b.Roll_Number,isnull(Receipt_Amount,0) Receipt_Amount,batch_for,convert(varchar(12),Cheque_Date,103) Chequedate,Cheque_DD_No,currency,
Bank_Name,Branch,convert(varchar(12),b.Created_On,103) date,additional_fee_type ,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',a.contact, a.paymentmode 
from tbladditionfee a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code
and a.receipt_no={0} and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year  and ltrim(rtrim(batch_for))=ltrim(rtrim(class_name))
and a.Batch_Code in ({2})
", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));

                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.BookName = Convert.ToString(row["additional_fee_type"]).ToLower();
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);

                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);

                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        bussiness.SrNo = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"]);
                        bussiness.ContactNo = Convert.ToString(row["contact"]);



                        string additionaltype = opration.ExecuteScalar4Command(string.Format(@"select isnull(Additional_fee,0)  Additional_fee from tbladditionfee a, tblfeemaster b
                    where a.receipt_no={0} and a.applicant_no={1} and b.additional_type=a.additional_fee_type
and class_name=ltrim(rtrim('{2}')) and b.fee_type=7 and a.acadmic_year={3} and a.acadmic_year=b.acadmic_year and a.receipt_no=b.receipt_no and  isnull(isbounced,0)!=1 ",
                                              ReceiptNumber, bussiness.StudentCode, bussiness.BatchFor, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        bussiness.PaidFee = Convert.ToDecimal(additionaltype == "" ? "0" : additionaltype == "null" ? "0" : additionaltype);

                        bussiness.PaidFeeNEW = Convert.ToDecimal(row["Receipt_amount"]);
                        string penalty = opration.ExecuteScalar4Command(string.Format(@"select isnull(penalty_amount,0) penalty_amount from tblfeemaster where
                    fee_type=7 and applicant_no={0} and class_id=ltrim(rtrim('{1}')) and acadmic_year={2} and receipt_no={3}",
                       bussiness.StudentCode, bussiness.BatchFor, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));
                        bussiness.Amount = Convert.ToDecimal(penalty == "" ? "0" : penalty == "null" ? "0" : penalty);
                        //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                        bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);
                        bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                        bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                        bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                        bussiness.CreatedDate = Convert.ToString(row["date"]);
                        bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                        string isbounce = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where  isbounced=1 and fee_type=7 and acadmic_year={1} and applicant_no={0} ",
                        bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        bussiness.Source = Convert.ToString(isbounce == "True" ? "1" : isbounce == "False" ? "0" : isbounce == "" ? "0" : isbounce == "null" ? "0" : isbounce);

                        string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=7 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
                        bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));
                        bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);

                        bussiness.Remark1 = Convert.ToString(row["additional_fee_type"]).ToUpper();
                        string sph = "", fph = "", mph = "", call = "";

                        sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                        fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                        mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);
                        bussiness.HelperName = fph;

                        call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                               sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                               sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                               sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                        bussiness.SelfMobile = call;
                        ilist.Add(bussiness);

                    }
                }
            }


            else {
 DataTable dtadmission = opration.GetTable4Command(
                                              string.Format(@"
select Receipt_No,Name,Father_Name,Surname,isnull(Receipt_Amount,0) Receipt_Amount
,convert(varchar(12),Cheque_Date,103) Chequedate,Cheque_DD_No,currency,
Bank_Name,Branch,convert(varchar(12),Created_On,103) date,additional_fee_type,contact, paymentmode 
 from  tbladditionfee 
 where  acadmic_year={1} and Applicant_No =0 and Receipt_No={0} and Batch_Code in ({2})
", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList));





                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.BookName = Convert.ToString(row["additional_fee_type"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.ColContactNo = Convert.ToString(row["contact"]);

                        string additionaltype = opration.ExecuteScalar4Command(string.Format(@"select isnull(Additional_fee,0)  Additional_fee from tbladditionfee a, tblfeemaster b
                    where a.receipt_no={0} and a.applicant_no=0 and b.additional_type=a.additional_fee_type
 and b.fee_type=7 and a.acadmic_year={1} and a.acadmic_year=b.acadmic_year and a.receipt_no=b.receipt_no and  isnull(isbounced,0)!=1 ",
                                              ReceiptNumber,  Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        bussiness.PaidFee = Convert.ToDecimal(additionaltype == "" ? "0" : additionaltype == "null" ? "0" : additionaltype);

                        bussiness.PaidFeeNEW = Convert.ToDecimal(row["Receipt_amount"]);
                        string penalty = opration.ExecuteScalar4Command(string.Format(@"select isnull(penalty_amount,0) penalty_amount from tblfeemaster where
                    fee_type=7 and applicant_no=0 and acadmic_year={0} and receipt_no={1}",
                       Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));

                        bussiness.Amount = Convert.ToDecimal(penalty == "" ? "0" : penalty == "null" ? "0" : penalty);

                        bussiness.SrNo = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"]); 
                        //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                        bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);
                        bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                        bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                        bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                        bussiness.CreatedDate = Convert.ToString(row["date"]);
                        bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                        string isbounce = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where  isbounced=1 and fee_type=7 and acadmic_year={0} and applicant_no={0} ",
                      Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        bussiness.Source = Convert.ToString(isbounce == "True" ? "1" : isbounce == "False" ? "0" : isbounce == "" ? "0" : isbounce == "null" ? "0" : isbounce);

                        string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=7 and isbounced=1 and acadmic_year={0} and applicant_no=0 and receipt_no={1}",
                         Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));


                        bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);

                        bussiness.Remark1 = Convert.ToString(row["additional_fee_type"]).ToUpper();
                        string sph = "", fph = "", mph = "", call = "";

                       
                        ilist.Add(bussiness);

                    }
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
            string condition = "";

            if (student.Trim() != "")
            {
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }
             
                DataTable dtadmission = operation.GetTable4Command(
                        string.Format(@"select distinct student_code code,upper(A.Name) Name,upper(a.Father_Name) Father_Name,
                        upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,Class_name,b.batch_code,b.division,isnull(c.Term_FeeII,0) Term_FeeII,
                        b.Roll_Number,c.batch_for,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno'
                        from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where c.batchcode =b.batch_code and b.class_name=c.batch_for and
                        convert(varchar,student_code)=applicant_type and b.acadmic_Year=c.acadmic_Year and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.Batch_Code in ({2}) {0}", 
                                condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));
              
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
                        bussiness.Division = Convert.ToString(row["division"]);
                    
                        string balance = operation.ExecuteScalar4Command(
                                         string.Format(@"select isnull(balance_amount,0) from tblfeemaster
                                         where isbounced=1 and acadmic_year={0} and fee_type=7  and applicant_no={1}",
                                         Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                        bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        string sph = "", fph = "", mph = "", call = "";

                        sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                        fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                        mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);
                        //bussiness.HelperName = fph;
                        bussiness.HelperName = sph;
                        call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                               sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                               sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                               sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                        bussiness.SelfMobile = call;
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
    public static List<BusinessEntities> Getpaidadditionalfeedetails(string student, string receipt_no)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and a.applicant_no =" + student.ToLower().Trim();
                }

                if (receipt_no != "0" && receipt_no != "000" && receipt_no != "")
                {
                    condition = condition + " and a.receipt_no =" + receipt_no.Trim();
                }
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

                DataTable dtadmission = operation.GetTable4Command(
                   string.Format(@"select isnull(a.Receipt_Amount,0) Receipt_Amount,a.other_fee_type
                         from tblotherfee a,tblfeemaster b where b.fee_type=7 and isnull(isbounced,0)!=0 and 
ltrim(rtrim(a.class_name))=ltrim(rtrim(b.class_id)) and b.acadmic_year={1} and b.Batch_Code in ({2}) {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Remark1 = Convert.ToString(row["additional_fee_type"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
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
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string applicantno = string.Format(@" select Applicant_No from tbladditionfee where Acadmic_Year={0} and  Receipt_No={1} and Batch_Code in ({2}) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo,BatchCodeList);
            DataTable dt1 = operationclass.GetTable4Command(applicantno);
            DataTable dt = new DataTable();
            if (Convert.ToInt32(dt1.Rows[0]["Applicant_No"]) != 0)
            {
   string sqll = string.Format(@"select distinct penalty_amount, upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(e.Name+' '+e.SurName) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,e.Created_On,103) date,c.Class_Name 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.additional_fee_type,b.batchcode,c.Class_name,ltrim(rtrim(g.address)),
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode, f.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbladditionfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code) =convert(varchar,b.batchcode)  and 
ltrim(rtrim(e.Class_Name))=ltrim(rtrim(c.Class_Name)) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and ltrim(rtrim(e.Class_Name))=ltrim(rtrim(f.Class_id)) and f.fee_type=7 and e.receipt_no={0} and 
e.acadmic_year={1} and e.Batch_Code in ({2}) ", ReceiptNo, System.Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
                 dt = operationclass.GetTable4Command(sqll);
                //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                Entry_AdditionalFee esadasd = new Entry_AdditionalFee();

  HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
            }
            else 
            {
                string sqll = string.Format(@"select convert(varchar,Created_on,103) date,*,upper(Name+' '+SurName) as 'Name' from tbladditionfee where receipt_no={0}  and acadmic_year={1} ", ReceiptNo, System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                 dt = operationclass.GetTable4Command(sqll);
                //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                Entry_AdditionalFee esadasd = new Entry_AdditionalFee();

 HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile1_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");

            }
            HttpContext.Current.Session["moti"] = dt;
        }
        catch (Exception ex)
        {

            throw;
        }

    }


    public object createadditionalTextFile1_inHtml(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();


                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string trust = operation.ExecuteScalar4Command(string.Format(@"select trust from tblorgmaster"));
                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                //string address = Convert.ToString(dt.Rows[0]["address"]);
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
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; margin-left:50px;'><font style='font-size:algerian; marin:0px;'>" + trust + @"</font><br/>
                    <font style='font-size:11.0pt;text-align:left; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  margin-left:50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; margin-left:50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");





                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;color:red;'> <b>RECEIPT</b></font></td></tr></Table>");
                sb.Append("<Table style='width:576px;'>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");               
                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("</tr>");               
                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Receipt_No"]) + "</td></tr>");                
                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name1"]) + "</td></tr>");
              

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                Int32 i = 1;
                // decimal totalAmount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["additional_fee_type"])).Split(',');
//      old          foreach (string word in words)
//                {
//                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
//        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
//            Convert.ToInt32(HttpContext.Current.Session["Year"]), word);
//                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
//                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + Convert.ToString(dtAddiotionalType.Rows[0]["additional_type"]) + "</td><td style=' width:170px;font-size:11pt; '></td>");
//                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>"+ "</font></td></tr>");
//                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
//                    i++;
//                }
                // new
                foreach (string word in words)
                {
                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), word);
                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + words[0].ToUpper() + "</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                //if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                //{
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Book Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                //    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["book_fee"]) * Convert.ToInt32(dt.Rows[0]["noofbookset"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                //    i++;
                //}
           
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Receipt_Amount"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "0" && Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cheque_dd_no"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Branch  &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "0" && Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cheque_dd_no"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                   // sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Branch  &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "0" && Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cheque_dd_no"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Branch  &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "0" && Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cheque_dd_no"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>&emsp; &emsp;Branch  &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                    
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");    
                sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }

//            if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
//            {
//                //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
//                sb.AppendFormat(@"<tr>
//		  <td style='width:35%;font-size:11pt;'>Currency: </td>
//		  <td style='font-size:11pt;' colspan='3'> {0}</td>
//		
//	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
//            }
//                else
//                {
//                }
                if (Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "0" && Convert.ToString(dt.Rows[0]["Cheque_DD_No"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");

                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }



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






    public object createadditionalTextFile_inHtml(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                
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
//                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
//                sb.Append(@"<Td style='text-align:left;margin:0px; marign-left:20px;'><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                    <font style='font-size:11.0pt;text-align:left; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
//                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left; marign-left:20px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; marign-left:20px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                sb.Append("</td></tr></Table>");
//                sb.Append("</header>");
//                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;color:red;'> <b>RECEIPT</b></font></td></tr></Table>");
//                sb.Append("<Table style='width:576px;'>");             
//                sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
//  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
//    <tbody>
//      <tr>
//      <td style='width:25%;'>Academic Year </td>
//      <td style='width:25%;'>:&nbsp;{0} </td>
//      <td style='width:25%;'>Date</td>
//      <td style='width:25%;'>:&nbsp;{1} </td>
//    </tr>
//      <tr>
//      <td style='width:15%;'>Student Code</td>
//      <td style='width:20%;'>:&nbsp;{3} </td>
//      <td style='width:20%;'>Receipt No</td>
//      <td style='width:32%;'>:&nbsp;{2} </td>
//    </tr>
//       
//      <tr>
//      <td style='width:15%;'>Student's Name </td>
//      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
//    </tr>
//       <tr>
//      <td style='width:11%;'>Class </td>
//      <td style='width:20%;'>:&nbsp;{5} </td>
//      <td style='width:18%;'>Division </td>
//      <td style='width:32%;'>:&nbsp;{6} </td>
//    </tr>
//  </tbody></table>
//  </td>
                //</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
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
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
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
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                Int32 i = 1;
                // decimal totalAmount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["additional_fee_type"])).Split(',');
//   old             foreach (string word in words)
//                {
//                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
//        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
//            Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));
//                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
//                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + Convert.ToString(dtAddiotionalType.Rows[0]["additional_type"]) + "</td><td style=' width:170px;font-size:11pt; '></td>");
//                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
//                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
//                    i++;
//                }
                //---new
                foreach (string word in words)
                {
                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), word);
                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                    #region Avnish  pahle jo tha vo else main hain
                    string[] av = words[0].Split(new string[] { "xx" }, StringSplitOptions.None);
                    if (av.Count() > 0)
                    {
                        int count = 0;
                        foreach (var item in av)
                        {
                            if (item != "")
                            {
                                count++;
                                string[] NewValues = item.Split('_');
                                string NamePaymorde = operation.ExecuteScalar4Command(string.Format(@"SELECT Additional_Type  FROM tbladditionaltypemaster where acadmic_year={0} and id={1}", HttpContext.Current.Session["Year"], NewValues[0]));
                                sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + count + "&emsp;&nbsp;&nbsp;" + NamePaymorde + "</td><td style=' width:170px;font-size:11pt; '></td>");
                                sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" +(NewValues[1]+".00") +"</font></td></tr>");
                            }
                            
                        }
                    }
                    else
                    {
                        sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + words[0] + "</td><td style=' width:170px;font-size:11pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                    }
                    #endregion

                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                //if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                //{
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Book Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                //    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["book_fee"]) * Convert.ToInt32(dt.Rows[0]["noofbookset"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                //    i++;
                //}
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" &&Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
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
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:11pt;'>Currency: </td>
		  <td style='font-size:11pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");

                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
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

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"SELECT ID,Additional_Type  FROM tbladditionaltypemaster where acadmic_year={0} ORDER BY ID asc;",
            Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetAdditionalFees(string Batchcode, string Class_name)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select b.ID, Additional_Type,Fee_Amount From tbladditionalfeemaster a,tbladditionaltypemaster b Where a.Additional_Type_ID = b.ID and a.Batchcode='{0}' and a.Class_name='{1}' and Acadmic_Year={2}", Batchcode, Class_name, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Remark1 = Convert.ToString(row["Additional_Type"]);
                    bussiness.Remark2 = Convert.ToString(row["Fee_Amount"]);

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
        string strResult = "", result="",val="7";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            //result = operationclass.SendMailAfterDeletion(ilist[1], ilist[3], ilist[5], val, ilist[0],ilist[4]);
            //if (result == "true")
            //{
            string sqlAdd = string.Format(@"if exists(select * from tbladditionfee where Applicant_no={1} and 
                    Receipt_No={0} and Acadmic_Year={4}) begin delete from tbladditionfee where Receipt_No={0} and Applicant_no={1} and 
            Batch_code='{2}' and roll_number={3} and Acadmic_Year={4} and class_name='{5}' 
            select 10 end else begin  select 0 end", ilist[0], ilist[1], ilist[3],
                ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);
               
            strResult = operationclass.ExecuteScalar4Command(sqlAdd);

            if (Convert.ToInt32(strResult) == 10)
            {
                string sql = string.Format(@"if exists(select * from tblfeemaster where Applicant_no={1} and fee_type=7 and 
                    Receipt_No={0} and Acadmic_Year={4}) begin delete from tblfeemaster where Receipt_No={0} and Applicant_no={1} and Acadmic_Year={4} 
                    and fee_type=7 select 100 end else begin  select 150 end", ilist[0], ilist[1], ilist[3],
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
            string msg1 = "Additional Fee \n Thank you for payment of Rs." + Amount + "/- only";


            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = "8652393360";

            //msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
           // msg2 = Regex.Replace(msg2, @" ", @"");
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
        //Stopwatch timer = new Stopwatch();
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
