using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class Reports_Dailycollection : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Daily Collection Register")
            NormalExcelFileCollection("0");

        else if (Request.QueryString["Name"] == "Daily Collection Register For ALL Batches")
            NormalExcelFileCollection1("0");
    }

    [WebMethod]
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string batchcode, string ClassID, string Division, string Paymentmode)        
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();

            DateTime dateend = new DateTime();
            string Month = "";
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            #region
            //            if (startdate != "" && enddate == "")
            //            {
            //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                startdate = datestart.ToString("MM/dd/yyyy");
            //                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //            }
            //            if (startdate != "" && enddate != "")
            //            {
            //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                startdate = datestart.ToString("MM/dd/yyyy");

            //                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                enddate = dateend.ToString("MM/dd/yyyy");

            //                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //            }
            //            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            //            {
            //                condition1 += "and a.Batch_Code='" + batchcode + "'";
            //                condition += "and a.Batch_Code='" + batchcode + "'";
            //            }
            //            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy" && ClassID.ToLower() != "undefined")
            //            {
            //                condition1 += "and a.class_name='" + ClassID + "'";
            //                condition += "and a.class_id='" + ClassID + "'";
            //            }
            //            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToLower() != "yyy")    
            //            {
            //                condition1 += "and lower(a.division)='" + Division + "'";
            //                condition += "and lower(a.division)='" + Division + "'";
            //            }
            //            if (Paymentmode.ToString() != "0")
            //            {
            //                condition1 += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                condition += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //            }


            //            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',a.paymentmode,applicant_type
            //'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
            //'ADMISSION' 'Fee Type',a.Batch_Code,d.class_Name+'/'+a.Division 'Std/Div',convert(varchar,a.isrenewed)isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
            //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
            //where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
            //fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
            //union all
            //select distinct receipt_no 'Receipt No',a.gr_number 'GR No',a.paymentmode,convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
            //surname+' '+name+' '+father_name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
            //case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
            //when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
            //END	 'Fee Type',a.Batch_Code,e.class_Name+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
            //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
            //where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
            //and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
            //and a.class_id=e.class_name 
            //{0} order by  date, receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            

            //            DataTable dtdaily = operation.GetTable4Command(selectstatement);
            #endregion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            //string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollection", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            //heart.Parameters.AddWithValue("@batch_code", batchcode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList);
            heart.Parameters.AddWithValue("@Class_Name", ClassID);
            heart.Parameters.AddWithValue("@Division", Division);
            heart.Parameters.AddWithValue("@TYPE", "total");
            SqlDataAdapter kgl = new SqlDataAdapter(heart);
            DataTable dtdaily = new DataTable();
            kgl.Fill(dtdaily);
            moti.Close();
            if (dtdaily.Rows.Count > 0)
            {

                dtdaily.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtdaily.NewRow();
                foreach (DataRow dr in dtdaily.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = operation.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + operation.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + operation.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = operation.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        
                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                                }
                                else
                                {
                                    if( intMonth>12)
                                        Month = operation.GetMonth(intMonth-12);
                                    else
                                        Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        #region
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                    //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                    //    if (intMonth > 6)
                    //    {
                    //        Month = operation.GetMonth(PMonth + 6);
                    //        if (Month != "")
                    //        {
                    //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                    //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                    //        }
                    //        else
                    //        {
                    //            if (intMonth >= 12)
                    //            {
                    //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                    //                Month = operation.GetMonth(intMonth);
                    //            }
                    //            else
                    //            {
                    //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                    //            }
                    //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                    //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                    //            {
                    //                if (i == (MonthNew + intMonth) - 1)
                    //                {
                    //                    if (i > 12)
                    //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                    //                    else
                    //                        Month = Month + "-" + operation.GetMonth(i);
                    //                }
                    //            }
                    //        }
                    //    }
                    //    else if (intMonth <= 6 && intMonth != 0)
                    //    {
                    //        intMonth = PMonth + 6;
                    //        if (intMonth <= 6)
                    //        {
                    //            Month = operation.GetMonth(PMonth + 6);
                    //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                    //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                    //        }
                    //        else
                    //        {
                    //            if (intMonth > 12)
                    //            {
                    //                intMonth = intMonth - 12;
                    //            }
                    //            Month = operation.GetMonth(intMonth);
                    //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                    //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                    //            {
                    //                if (i == (MonthNew + intMonth) - 1)
                    //                {
                    //                    if (i > 12)
                    //                        Month = Month + "-" + operation.GetMonth(i - 12);
                    //                    else
                    //                        Month = Month + "-" + operation.GetMonth(i);

                    //                }
                    //            }
                    //        }
                        //    }
                        #endregion
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }
        


                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data = dtadmission.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Student Code", "Fee Type", "Receipt No", "Amount", "payment", "paymode", "Term Fee I", "Term Fee II", "Month");

                data = dtdaily.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "GR No", "Fee Type", "Receipt No", "Amount", "Payment Mode", "Student Code", "paymode", "Term Fee I", "Term Fee II", "Month");

                HttpContext.Current.Session["dtdailymain"] = null;
                HttpContext.Current.Session["dtdailymain"] = data;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtdaily.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                 
                        bussiness.Date = s;
                        bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                        bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["Std/Div"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                        bussiness.Remarks = Convert.ToString(row["fee type"]);
                        bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                        string admin_type;
                        if (Convert.ToString(row["fee type"]) == "Admission")
                        {
                            if (Convert.ToString(row["isrenewed"]) == "0")
                            {
                                admin_type = "New";
                            }
                            else
                            {
                                admin_type = "ReNew";
                            }
                        }
                        else
                        {
                            admin_type = "-";
                        }
                        if (Convert.ToString(row["Term Fee I"]) != "0.00")
                        {
                            terms += " Term-I";
                        }
                        if (Convert.ToString(row["Term Fee II"]) != "0.00")
                        {
                            terms += " Term-II";
                        }
                        if (Convert.ToString(row["paymode"]) == "1")
                            Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                        else if (Convert.ToString(row["paymode"]) == "3")
                            Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        else if (Convert.ToString(row["paymode"]) == "2")
                            Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                        else if (Convert.ToString(row["paymode"]) == "4")
                            DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        else if (Convert.ToString(row["paymode"]) == "5")
                            Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                       // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                        bussiness.NewAmount = Cash;
                        bussiness.NEWAmount = Cheque;
                        bussiness.GrandBus = Online;
                        bussiness.GrandExam = DD;
                        bussiness.GrandDance = Card;


                        bussiness.Address = terms;
                        bussiness.Destination = admin_type;
                        bussiness.TotalFee = totalAmount;
                        bussiness.Source = Convert.ToString(row["Payment Mode"]);
                        bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                        ilist.Add(bussiness);


                }
            }
        }
        catch (Exception b)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetRefundAmountDetails(string startdate, string enddate)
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
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            //GET TRANSFER & CANCELLATION REFUND AMOUNT DETAILS
            DataTable dtTFCF = operation.GetTable4Command(
            string.Format(@"SELECT ROW_NUMBER() over(order by a.created_on) as Sr, b.receipt_no 'Receipt No',gr_number 'GR No',b.Applicant_type 'Student Code',b.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',fee_refund 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3 then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
else 'Cash' end 'payment',a.paymentmode as paymode,
'CF' 'Fee Type',c.BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword+'/'+b.Division 'Std'
FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c,tblcompanymaster d,tblclassmaster e
WHERE  b.Acadmic_Year = d.CompanyCode and c.batchcode=b.batch_code and b.division=e.division and b.class_name=e.class_name and  b.Acadmic_Year=c.Acadmic_Year  and  
b.class_name=c.batch_for and a.Acadmic_Year=c.Acadmic_Year  and isnull(fee_refund,0) !='0.00' and b.batch_code in ({2}) {0} {1}", condition, orderClause,BatchCodeList));


            DataTable data = dtTFCF.DefaultView.ToTable(true, "Sr", "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Amount", "paymode");
            HttpContext.Current.Session["Cancel"] = data;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;

            if (dtTFCF.Rows.Count > 0)
            {
                decimal totalAmount = 0;
                foreach (DataRow rr in dtTFCF.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(rr["date"]);

                    bussiness.Acadmicyear = Convert.ToString(rr["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt16(rr["receipt no"]);
                    bussiness.strClass = Convert.ToString(rr["Std"]);
                    bussiness.BatchCode = Convert.ToString(rr["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(rr["Gr No"]).ToUpper();

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = "Cash";
                    bussiness.Name = Convert.ToString(rr["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(rr["Student Code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(rr["fee type"]);

                    if (Convert.ToString(rr["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    else if (Convert.ToString(rr["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    else if (Convert.ToString(rr["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    else if (Convert.ToString(rr["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    else if (Convert.ToString(rr["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        { return null; }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtdaily = (DataTable)HttpContext.Current.Session["dtdailymain"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];
            Reports_Dailycollection dsdsf = new Reports_Dailycollection();

            if (HttpContext.Current.Session["UserName"] == null)
            {
                
                HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);
               
                return;
            }
            else
            {
                dsdsf.createhtmlDailyCollection(dtdaily, dtnew, "DailyCollectionReport", "Daily Collection Report", 0);
            }
        }
        catch (Exception)
        {
            throw;
        }

    }

    public void createhtmlDailyCollection(DataTable dtdailymain, DataTable dt2, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash3 = 0, Cheque3 = 0, Online3 = 0, DD3 = 0, Card3 = 0;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            decimal Cash2 = 0, Cheque2 = 0, Online2 = 0, DD2 = 0, Card2 = 0;
            string strg = "";
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
            // int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");

       
            sb.Append("<br/><br/>");
            if (dtdailymain != null)
            {
                Int32 columncount = dtdailymain.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtdailymain.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



                    sb.Append("</td></TR><tr><td colspan='14'  align='center'></td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount-5; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dtdailymain.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtdailymain.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount-6; i++)
                        {
                            if (i == 7)
                            {
                                sb.Append("<Td align='right'>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dt2 != null)
            {
                Int32 columncount = dt2.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt2.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dt2.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 1; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt2.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt2.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 2; i++)
                        {
                            if (i == 12)
                            {
                                sb.Append("<Td align='right'>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 6)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            if (i == 6)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");

            decimal alltotal = Total + Total2 + Total3 + Total4;
            decimal Cashall = 0, Chequeall = 0, Onlineall = 0, DDall = 0, Cardall = 0;
            Cashall = Cash + Cash1 + Cash2 + Cash3;
            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
            Onlineall = Online + Online1 + Online2 + Online3;
            DDall = DD + DD1 + DD2 + DD3;
            Cardall = Card + Card1 + Card2 + Card3;
            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='12' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cashall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
            
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DDall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Cardall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Onlineall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + alltotal + "</Td>");
            sb.Append("</TR>");
            sb.Append("</Table>");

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
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate, string Paymentmode)
    {
        OperationClass op = new OperationClass();
       // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
          DataTable dtDaily1 =new DataTable ();
          string Month = "";
          string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollection", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            //heart.Parameters.AddWithValue("@batch_code", batchcode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList);
            heart.Parameters.AddWithValue("@Class_Name", "");
            heart.Parameters.AddWithValue("@Division", "");
            heart.Parameters.AddWithValue("@TYPE", "1");
            SqlDataAdapter kgl = new SqlDataAdapter(heart);           
            kgl.Fill(dtDaily1);
            moti.Close();
            #region
//            if (batchcode == "1")
//            {
//                if (startdate != "" && enddate == "")
//                {
//                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                    startdate = datestart.ToString("MM/dd/yyyy");
//                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
//                }

//                if (Paymentmode.ToString() != "0")
//                {
//                    condition1 += "and lower(a.paymentmode)='" + Paymentmode + "'";
//                    condition += "and lower(a.paymentmode)='" + Paymentmode + "'";
//                }



//                if (startdate != "" && enddate != "")
//                {
//                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                    startdate = datestart.ToString("MM/dd/yyyy");

//                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                    enddate = dateend.ToString("MM/dd/yyyy");

//                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
//                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
//                }

//                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";
              
//                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

//            }
           
//            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
//'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
//'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',convert(varchar,a.isrenewed)isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
//case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
//when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
//when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
//else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
//a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' 
//from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
//where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
//fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
//union all
//select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
//surname+' '+name+' '+father_name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
//case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
//when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
//END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
//case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
//when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
//when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
//else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
//a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' 
//from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
//where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
//and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
//and a.class_id=e.class_name 
//{0} order by date,  receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
//            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;


//            dtDaily1 = op.GetTable4Command(selectstatement);
            #endregion
            if (dtDaily1.Rows.Count > 0)
            {


                dtDaily1.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtDaily1.NewRow();
                foreach (DataRow dr in dtDaily1.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;

                                 if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        //    if (intMonth > 6)
                        //    {
                        //        Month = operation.GetMonth(PMonth + 6);
                        //        if (Month != "")
                        //        {
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth >= 12)
                        //            {
                        //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        //                Month = operation.GetMonth(intMonth);
                        //            }
                        //            else
                        //            {
                        //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                        //            }
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else if (intMonth <= 6 && intMonth != 0)
                        //    {
                        //        intMonth = PMonth + 6;
                        //        if (intMonth <= 6)
                        //        {
                        //            Month = operation.GetMonth(PMonth + 6);
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth > 12)
                        //            {
                        //                intMonth = intMonth - 12;
                        //            }
                        //            Month = operation.GetMonth(intMonth);
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);

                        //                }
                        //            }
                        //        }
                        //    }
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }
        

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                //data1 = dtadmission1.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code", "paymode");
                data1 = dtDaily1.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No","GR No", "Fee Type", "Receipt No", "Amount", "Payment Mode", "Student Code", "Month", "Term Fee I", "Term Fee II", "Batch_Code", "paymode");
                HttpContext.Current.Session["dtdailycoll1"] = null;
                HttpContext.Current.Session["dtdailycoll1"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtDaily1.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToString(row["isrenewed"]) =="0")
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                  //  bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
                     
                       
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    public void createhtmlDailyCollection1(DataTable dtdailycoll1, DataTable dtdailycoll2, DataTable dtdailycoll3, DataTable dtdailycoll4, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string FileName1 = " DailyCollectionReport";
            string HearderName1 = "Daily Collection Report";
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash3 = 0, Cheque3 = 0, Online3 = 0, DD3 = 0, Card3 = 0;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            decimal Cash2 = 0, Cheque2 = 0, Online2 = 0, DD2 = 0, Card2 = 0;
            string strg = "";
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
           // int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");


            if (dtdailycoll1 != null)
            {
                Int32 columncount = dtdailycoll1.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtdailycoll1.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");


                    dtdailycoll1.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dtdailycoll1.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 6; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dtdailycoll1.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
             
                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtdailycoll1.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 7; i++)
                        {
                            if (i == 7)
                            {
                                sb.Append("<Td align='right'>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            
                            
                            
                            
                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
               
            }
            sb.Append("<br/><br/>");
            if (dtdailycoll2 != null)
            {
                Int32 columncount = dtdailycoll2.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtdailycoll2.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");

                    dtdailycoll2.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dtdailycoll2.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 6; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dtdailycoll2.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
        
                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtdailycoll2.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 7; i++)
                        {
                            if (i == 7)
                            {
                                sb.Append("<Td align='right'>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
                
            }
            sb.Append("<br/><br/>");
            if (dtdailycoll3 != null)
            {
                Int32 columncount = dtdailycoll3.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtdailycoll3.Rows.Count <= 65536)
                {
                    int count = 1;
                    //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");

                    dtdailycoll3.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dtdailycoll3.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 6; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dtdailycoll3.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
          
                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtdailycoll3.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 7; i++)
                        {
                            if (i == 7)
                            {
                                sb.Append("<Td align='right'>");
                                Total4 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total4 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
                
            }
            sb.Append("<br/><br/>");

            if (dtdailycoll4 != null)
            {
                Int32 columncount = dtdailycoll4.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtdailycoll4.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");

                    dtdailycoll4.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='14' align='center'>" + dtdailycoll4.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 6; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dtdailycoll4.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtdailycoll4.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 7; i++)
                        {
                            if (i == 7)
                            {
                                sb.Append("<Td align='right'>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
                
            }
            
            decimal alltotal = Total + Total2 + Total3 + Total4;
            decimal Cashall = 0, Chequeall = 0, OnlineAll = 0, DDall = 0, Cardall;
            Cashall = Cash + Cash1 + Cash2 + Cash3;
            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
            OnlineAll = Online + Online1 + Online2 + Online3;
            DDall = DD + DD1 + DD2 + DD3;
            Cardall = Card + Card1 + Card2 + Card3;
            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='12' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cashall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
            
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DDall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Cardall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + OnlineAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + alltotal + "</Td>");
            sb.Append("</TR>");
            sb.Append("</Table>");
        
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
    public static void ViewFile1(string startdate, string enddate)
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        Reports_Dailycollection dr = new Reports_Dailycollection();
        try
        {
             if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

               
            }
             if (startdate != "" && enddate != "")
             {

                 datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                 startdate = datestart.ToString("MM/dd/yyyy");


                 dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                 enddate = dateend.ToString("MM/dd/yyyy");
             }
            OperationClass operation = new OperationClass();
            DataTable dtDaily1 = (DataTable)HttpContext.Current.Session["dtdailycoll1"];
            DataTable dtdaily2 = (DataTable)HttpContext.Current.Session["dtdailycoll2"];
            DataTable dtdaily3 = (DataTable)HttpContext.Current.Session["dtdailycoll3"];
            DataTable dtdaily4 = (DataTable)HttpContext.Current.Session["dtdailycoll4"];

            if (HttpContext.Current.Session["UserName"] == null)
            {

                HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

                return;
            }
            else
            {
                dr.createhtmlDailyCollection1(dtDaily1, dtdaily2, dtdaily3, dtdaily4, "DailyCollectionReport", "Daily Collection Report", 0);
            }
        }
        catch (Exception)
        {
            throw;
        }

    }


    private void NormalExcelFileCollection(string MinusColumn)
    {
        try
        {
            string moti = "Daily Collection Report";
            DataTable dt = (DataTable)HttpContext.Current.Session["dtdailymain"];
            DataTable dta = (DataTable)HttpContext.Current.Session["Cancel"];
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
            string strg = "";
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                //context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                context.Response.Write("<tr><td align='center' colspan='9'><b>Collection Details</b></td></tr>");
                context.Response.Write("<TR>");

                decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0, online = 0, DD = 0, Card = 0;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 5; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 5; i++)
                        {
                            if (i == 7)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }

                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else
                                context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Online&emsp;&emsp;" + online + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

                if (dta != null)
                {
                    if (dta.Rows.Count > 0)
                    {
                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        if (dta.Rows.Count <= 65536)
                        {
                            int ColumnNo = dta.Columns.Count;
                            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                            for (int i = 0; i < ColumnNo; i++)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write("<B>");
                                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                            foreach (DataRow row in dta.Rows)
                            {
                                context.Response.Write("<TR>");
                                for (int i = 0; i < ColumnNo; i++)
                                {
                                    if (i == 9)
                                    {
                                        context.Response.Write("<Td>");
                                        CancelTotal += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        context.Response.Write("<Td style='text-align:left;'>");

                                    if (Convert.ToString(row["paymode"]) == "1" && i == 8)
                                        Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "3" && i == 8)
                                        Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "2" && i == 8)
                                        Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "4" && i == 8)
                                        DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "5" && i == 8)
                                        Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                                    context.Response.Write(row[i].ToString());
                                    context.Response.Write("</Td>");
                                }
                                context.Response.Write("</TR>");
                            }
                            context.Response.Write("<TR>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");

                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("</Table>");
                    }
                }

                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();

            }
        }
        catch (Exception ex)
        {

        }
    }



    private void NormalExcelFileCollection1(string MinusColumn)
    {
        try
        {
            string moti = "Daily Collection Report";
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dtdailycoll1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dtdailycoll2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dtdailycoll3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dtdailycoll4"];
            string strg = "";
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];

            decimal Total3 = 0, Cash3 = 0, Cheque3 = 0, Online3 = 0, DD3 = 0, Card3 = 0;
            decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0, online = 0, DD = 0, Card = 0;
            decimal Total1 = 0, Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            decimal Total2 = 0, Cash2 = 0, Cheque2 = 0, Online2 = 0, DD2 = 0, Card2 = 0;
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=DailyCollectionReport_" + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + date + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='9'><b>Collection Details</b></td></tr>");




            if (dtadmission1 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission1.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission1.Rows.Count <= 65536)
                {
                    dtadmission1.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission1.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 6; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission1.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission1.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 6; i++)
                        {
                            if (i == 7)
                            {
                                context.Response.Write("<Td>");
                                Total1 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else
                                context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Online&emsp;&emsp;" + Online1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total1 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission2 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission2.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission2.Rows.Count <= 65536)
                {
                    dtadmission2.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission2.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 6; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission2.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission2.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 6; i++)
                        {
                            if (i == 7)
                            {
                                context.Response.Write("<Td>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else
                                context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Online&emsp;&emsp;" + Online2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission3 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission3.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission3.Rows.Count <= 65536)
                {
                    dtadmission3.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission3.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 6; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission3.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission3.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 6; i++)
                        {
                            if (i == 7)
                            {
                                context.Response.Write("<Td>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else
                                context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Online&emsp;&emsp;" + Online3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

            }

            context.Response.Write("<BR><BR><BR>");

            if (dtadmission4 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                context.Response.Write("<TR><TD align='center' colspan='8'>" + dtadmission4.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission4.Rows.Count <= 65536)
                {
                    dtadmission4.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission4.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 6; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission4.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission4.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 6; i++)
                        {
                            if (i == 7)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else
                                context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Online&emsp;&emsp;" + online + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

            }

            //if (dta != null)
            //{
            //    if (dta.Rows.Count > 0)
            //    {
            //        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //        if (dta.Rows.Count <= 65536)
            //        {
            //            int ColumnNo = dta.Columns.Count;
            //            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
            //                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
            //            for (int i = 0; i < ColumnNo; i++)
            //            {
            //                context.Response.Write("<Td>");
            //                context.Response.Write("<B>");
            //                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
            //                context.Response.Write("</B>");
            //                context.Response.Write("</Td>");
            //            }
            //            context.Response.Write("</TR>");
            //            foreach (DataRow row in dta.Rows)
            //            {
            //                context.Response.Write("<TR>");
            //                for (int i = 0; i < ColumnNo; i++)
            //                {
            //                    if (i == 9)
            //                    {
            //                        context.Response.Write("<Td>");
            //                        CancelTotal += Convert.ToDecimal(row[i]);
            //                    }
            //                    else
            //                        context.Response.Write("<Td style='text-align:left;'>");

            //                    if (Convert.ToString(row[8]).ToLower() == "cash" && i == 8)
            //                        Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
            //                    else if (Convert.ToString(row[8]).ToLower() == "cheque" && i == 8)
            //                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

            //                    context.Response.Write(row[i].ToString());
            //                    context.Response.Write("</Td>");
            //                }
            //                context.Response.Write("</TR>");
            //            }
            //            context.Response.Write("<TR>");
            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
            //            context.Response.Write("</TR>");
            //        }
            //        context.Response.Write("</Table>");
            //    }
            //}
            decimal alltotal = Total + Total1 + Total2 + Total3;
            decimal cashall = Cash + Cash1 + Cash2 + Cash3;
            decimal chequeall = Cheque + Cheque1 + Cheque2 + Cheque3;
            decimal onlineall = online + Online1 + Online2 + Online3;
            decimal ddall = DD + DD1 + DD2 + DD3;
            decimal cardall = Card + Card1 + Card2 + Card3;

            context.Response.Write("</font>");
            context.Response.Write("<BR><BR>");
            context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
            context.Response.Write("<TR><td colspan='9' align='center'>TOTAL</td></tr>");
            context.Response.Write("<TR>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + cashall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + chequeall + "</Td>");

            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + ddall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + cardall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Online&emsp;&emsp;" + onlineall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + alltotal + "</Td>");
            context.Response.Write("</TR></table>");
            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }


    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate, string enddate, string Paymentmode)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
                string Month = "";
                string Month1 = "";
        DateTime datestart = new DateTime();
        DataTable dtdaily2 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            #region
            //            if (batchcode == "2")
            //            {
            //                if (startdate != "" && enddate == "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //                }
            //                if (Paymentmode.ToString() != "0")
            //                {
            //                    condition1 += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                    condition += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                }

            //                if (startdate != "" && enddate != "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");

            //                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    enddate = dateend.ToString("MM/dd/yyyy");

            //                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //                }

            //                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

            //                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

            //            }

            //            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
            //'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
            //'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',convert(varchar,a.isrenewed)isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
            //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
            //where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
            //fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
            //union all
            //select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
            //surname+' '+name+' '+father_name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
            //case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
            //when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
            //END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
            //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
            //where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
            //and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
            //and a.class_id=e.class_name 
            //{0} order by  date, receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;


            //            dtdaily2 = op.GetTable4Command(selectstatement);
            #endregion

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollection", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            //heart.Parameters.AddWithValue("@batch_code", batchcode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList); 
            heart.Parameters.AddWithValue("@Class_Name", "");
            heart.Parameters.AddWithValue("@Division", "");
            heart.Parameters.AddWithValue("@TYPE", "2");
            SqlDataAdapter kgl = new SqlDataAdapter(heart);
            kgl.Fill(dtdaily2);
            moti.Close();
            if (dtdaily2.Rows.Count > 0)
            {
                dtdaily2.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtdaily2.NewRow();
                foreach (DataRow dr in dtdaily2.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                  else  if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                        {
                    string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                    Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                    if (intMonth <= 6)
                    {
                        Month = op.GetMonth(PMonth + 6);
                        if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                            Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                    }
                    else
                    {
                        intMonth = PMonth + 6;
                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            if (intMonth > 12)
                                Month = op.GetMonth(intMonth - 12);
                            else
                                Month = op.GetMonth(intMonth);
                            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                            {
                                if (i == (MonthNew + intMonth) - 1)
                                {
                                    if (i > 12)
                                        Month = Month + "-" + op.GetMonth(i - 12);
                                    else
                                        Month = Month + "-" + op.GetMonth(i);

                                }
                            }
                        }
                    }
                            //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                            //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                            //    if (intMonth > 6)
                            //    {
                            //        Month = operation.GetMonth(PMonth + 6);
                            //        if (Month != "")
                            //        {
                            //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                            //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                            //        }
                            //        else
                            //        {
                            //            if (intMonth >= 12)
                            //            {
                            //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                            //                Month = operation.GetMonth(intMonth);
                            //            }
                            //            else
                            //            {
                            //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                            //            }
                            //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                            //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                            //            {
                            //                if (i == (MonthNew + intMonth) - 1)
                            //                {
                            //                    if (i > 12)
                            //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                            //                    else
                            //                        Month = Month + "-" + operation.GetMonth(i);
                            //                }
                            //            }
                            //        }
                            //    }
                            //    else if (intMonth <= 6 && intMonth != 0)
                            //    {
                            //        intMonth = PMonth + 6;
                            //        if (intMonth <= 6)
                            //        {
                            //            Month = operation.GetMonth(PMonth + 6);
                            //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                            //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            //        }
                            //        else
                            //        {
                            //            if (intMonth > 12)
                            //            {
                            //                intMonth = intMonth - 12;
                            //            }
                            //            Month = operation.GetMonth(intMonth);
                            //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                            //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                            //            {
                            //                if (i == (MonthNew + intMonth) - 1)
                            //                {
                            //                    if (i > 12)
                            //                        Month = Month + "-" + operation.GetMonth(i - 12);
                            //                    else
                            //                        Month = Month + "-" + operation.GetMonth(i);

                            //                }
                            //            }
                            //        }
                            //    }
                        }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }
        

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                //data1 = dtadmission2.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code", "paymode");
                data1 = dtdaily2.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "GR No", "Fee Type", "Receipt No", "Amount", "Payment Mode", "Student Code", "Month", "Term Fee I", "Term Fee II", "Batch_Code", "paymode");
                HttpContext.Current.Session["dtdailycoll2"] = null;
                HttpContext.Current.Session["dtdailycoll2"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtdaily2.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToString(row["isrenewed"]) =="0")
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["payment"]).ToLower() == "online")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    bussiness.Address = terms;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"]==DBNull.Value?"":row["Month"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);

                  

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
    public static List<BusinessEntities> getjrcollge(string batchcode, string startdate, string enddate, string Paymentmode)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string Month = "";
        string Month1 = "";
        DateTime datestart = new DateTime();
        DataTable dtdaily4 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            #region
            //if (batchcode == "2")
            //{
            //                if (startdate != "" && enddate == "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //                }

            //                if (Paymentmode.ToString() != "0")
            //                {
            //                    condition1 += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                    condition += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                }

            //                if (startdate != "" && enddate != "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");

            //                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    enddate = dateend.ToString("MM/dd/yyyy");

            //                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //                }

            //                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

            //                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

            //          //  }

            //            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
            //'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
            //'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',convert(varchar,a.isrenewed)isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
            //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
            //where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
            //fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
            //union all
            //select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
            //surname+' '+name+' '+father_name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
            //case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
            //when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
            //END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
            //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
            //where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
            //and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
            //and a.class_id=e.class_name 
            //{0} order by  date, receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;


            //            dtdaily4 = op.GetTable4Command(selectstatement);
            #endregion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollection", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            //heart.Parameters.AddWithValue("@batch_code", batchcode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList);
            heart.Parameters.AddWithValue("@Class_Name", "");
            heart.Parameters.AddWithValue("@Division", "");
            heart.Parameters.AddWithValue("@TYPE", "");
            SqlDataAdapter kgl = new SqlDataAdapter(heart);
            kgl.Fill(dtdaily4);
            moti.Close();
            if (dtdaily4.Rows.Count > 0)
            {
                dtdaily4.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtdaily4.NewRow();
                foreach (DataRow dr in dtdaily4.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        //    if (intMonth > 6)
                        //    {
                        //        Month = operation.GetMonth(PMonth + 6);
                        //        if (Month != "")
                        //        {
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth >= 12)
                        //            {
                        //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        //                Month = operation.GetMonth(intMonth);
                        //            }
                        //            else
                        //            {
                        //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                        //            }
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else if (intMonth <= 6 && intMonth != 0)
                        //    {
                        //        intMonth = PMonth + 6;
                        //        if (intMonth <= 6)
                        //        {
                        //            Month = operation.GetMonth(PMonth + 6);
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth > 12)
                        //            {
                        //                intMonth = intMonth - 12;
                        //            }
                        //            Month = operation.GetMonth(intMonth);
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);

                        //                }
                        //            }
                        //        }
                        //    }
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }


                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data1 = dtadmission4.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code", "paymode");
                data1 = dtdaily4.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "GR No", "Fee Type", "Receipt No", "Amount", "Payment Mode", "Student Code", "Month", "Term Fee I", "Term Fee II", "Batch_Code", "paymode");
                HttpContext.Current.Session["dtdailycoll4"] = null;
                HttpContext.Current.Session["dtdailycoll4"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtdaily4.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToString(row["isrenewed"]) =="0")
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["payment"]).ToLower() == "online")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    bussiness.Address = terms;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);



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
    public static List<BusinessEntities> getMISC(string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtdaily3 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollectionMISC", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList==null ? "YYY" : BatchCodeList);
            SqlDataAdapter kgl = new SqlDataAdapter(heart);
            kgl.Fill(dtdaily3);
            moti.Close();

            if (dtdaily3.Rows.Count > 0)
            {
                dtdaily3.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtdaily3.NewRow();

                foreach (DataRow dr in dtdaily3.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }                       
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                // data1 = dtadmission3.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code", "paymode");
                data1 = dtdaily3.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "GR No", "Fee Type", "Receipt No", "Amount", "Payment Mode", "Student Code", "Month", "Term Fee I", "Term Fee II", "Batch_Code", "paymode");

                HttpContext.Current.Session["dtdailycoll3"] = null;
                HttpContext.Current.Session["dtdailycoll3"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtdaily3.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToString(row["isrenewed"]) == "0")
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["payment"]).ToLower() == "online")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;


                    bussiness.Address = terms;
                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate, string enddate, string Paymentmode)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtdaily3 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            #region
            //            if (batchcode == "3")
            //            {
            //                if (startdate != "" && enddate == "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //                }
            //                if (Paymentmode.ToString() != "0")
            //                {
            //                    condition1 += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                    condition += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                }

            //                if (startdate != "" && enddate != "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");

            //                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    enddate = dateend.ToString("MM/dd/yyyy");

            //                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //                }

            //                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

            //                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

            //            }

            //            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
            //'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
            //'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',convert(varchar,a.isrenewed)isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' 
            //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
            //where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
            //fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
            //union all
            //select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
            //surname+' '+name+' '+father_name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
            //case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
            //when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
            //END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
            //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
            //where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
            //and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
            //and a.class_id=e.class_name 
            //{0} order by date,  receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;


            //            dtdaily3 = op.GetTable4Command(selectstatement);
            #endregion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollection", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            //heart.Parameters.AddWithValue("@batch_code", batchcode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList);
            heart.Parameters.AddWithValue("@Class_Name", "");
            heart.Parameters.AddWithValue("@Division", "");
            heart.Parameters.AddWithValue("@TYPE", "3");
            SqlDataAdapter kgl = new SqlDataAdapter(heart);
            kgl.Fill(dtdaily3);
            moti.Close();

            if (dtdaily3.Rows.Count > 0)
            {
                dtdaily3.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtdaily3.NewRow();

                foreach (DataRow dr in dtdaily3.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        //    if (intMonth > 6)
                        //    {
                        //        Month = operation.GetMonth(PMonth + 6);
                        //        if (Month != "")
                        //        {
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth >= 12)
                        //            {
                        //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        //                Month = operation.GetMonth(intMonth);
                        //            }
                        //            else
                        //            {
                        //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                        //            }
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else if (intMonth <= 6 && intMonth != 0)
                        //    {
                        //        intMonth = PMonth + 6;
                        //        if (intMonth <= 6)
                        //        {
                        //            Month = operation.GetMonth(PMonth + 6);
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth > 12)
                        //            {
                        //                intMonth = intMonth - 12;
                        //            }
                        //            Month = operation.GetMonth(intMonth);
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);

                        //                }
                        //            }
                        //        }
                        //    }
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }
        
                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data1 = dtadmission3.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code", "paymode");
                data1 = dtdaily3.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "GR No", "Fee Type", "Receipt No", "Amount", "Payment Mode", "Student Code", "Month", "Term Fee I", "Term Fee II", "Batch_Code", "paymode");

                HttpContext.Current.Session["dtdailycoll3"] = null;
                HttpContext.Current.Session["dtdailycoll3"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtdaily3.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToString(row["isrenewed"]) =="0")
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["payment"]).ToLower() == "online")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;


                    bussiness.Address = terms;
                   // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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
    public static List<BusinessEntities> getkinder(string batchcode, string startdate, string enddate, string Paymentmode)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission5 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            #region

            //                if (startdate != "" && enddate == "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //                }

            //                if (Paymentmode.ToString() != "0")
            //                {
            //                    condition1 += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                    condition += "and lower(a.paymentmode)='" + Paymentmode + "'";
            //                }
            //                if (startdate != "" && enddate != "")
            //                {
            //                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    startdate = datestart.ToString("MM/dd/yyyy");

            //                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                    enddate = dateend.ToString("MM/dd/yyyy");

            //                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //                }

            //                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'kin%' ";

            //                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'kin%' ";



            //            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
            //'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
            //'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',convert(varchar,a.isrenewed)isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end 'payment',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'    
            //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
            //where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
            //fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
            //union all
            //select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
            //surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
            //case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
            //when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
            //END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
            //case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
            //when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
            //else 'Cash' end collate database_default 'payment',a.paymentmode as paymode, 
            //a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
            //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
            //where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
            //and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
            //and a.class_id=e.class_name
            //{0} order by  date, receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;


            //            dtadmission5 = op.GetTable4Command(selectstatement);
            #endregion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            datestart = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = datestart.ToString("MM/dd/yyyy");
            SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            moti.Open();
            SqlCommand heart = new SqlCommand("Arvind_GetDailyCollection", moti);
            heart.CommandType = CommandType.StoredProcedure;
            heart.Parameters.AddWithValue("@startdate", startdate);
            heart.Parameters.AddWithValue("@enddate", enddate);
            //heart.Parameters.AddWithValue("@batch_code", batchcode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList);
            heart.Parameters.AddWithValue("@Class_Name", "");
            heart.Parameters.AddWithValue("@Division", "");
            heart.Parameters.AddWithValue("@TYPE", "4");
            SqlDataAdapter kgl = new SqlDataAdapter(heart);
            kgl.Fill(dtadmission5);
            moti.Close();
            if (dtadmission5.Rows.Count > 0)
            {
                dtadmission5.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission5.NewRow();

                foreach (DataRow dr in dtadmission5.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        //    if (intMonth > 6)
                        //    {
                        //        Month = operation.GetMonth(PMonth + 6);
                        //        if (Month != "")
                        //        {
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth >= 12)
                        //            {
                        //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        //                Month = operation.GetMonth(intMonth);
                        //            }
                        //            else
                        //            {
                        //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                        //            }
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else if (intMonth <= 6 && intMonth != 0)
                        //    {
                        //        intMonth = PMonth + 6;
                        //        if (intMonth <= 6)
                        //        {
                        //            Month = operation.GetMonth(PMonth + 6);
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth > 12)
                        //            {
                        //                intMonth = intMonth - 12;
                        //            }
                        //            Month = operation.GetMonth(intMonth);
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);

                        //                }
                        //            }
                        //        }
                        //    }
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission5.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code", "paymode");
                HttpContext.Current.Session["dt5"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission5.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToString(row["isrenewed"]) =="0")
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["payment"]).ToLower() == "online")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;


                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["payment"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
}


