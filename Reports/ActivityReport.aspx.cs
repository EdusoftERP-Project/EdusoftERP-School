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

public partial class Reports_ActivityReport : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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

        if (Request.QueryString["Name"] == "Daily Collection Register")
        {
            NormalExcelFileCollection1("0");
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string batchcode, string ClassID, string Division)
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
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and a.Batch_Code='" + batchcode + "'";
                condition += "and a.Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy")
            {
                condition1 += "and a.class_name='" + ClassID + "'";
                condition += "and a.class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToLower() != "yyy")
            {
                condition1 += "and lower(a.division)='" + Division + "'";
                condition += "and lower(a.division)='" + Division + "'";
            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ ' ' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.applicant_type,
a.Acadmic_Year,convert(varchar,a.idcard,0) 'ID Card',convert(varchar,a.SchoolActivities,0) 'School Activities',convert(varchar,a.Sportsfee,0) 'Smart Class', 
convert(varchar,a.other_fee,0) 'IT' , convert(varchar,a.MaterialCharge,0) 'Lab' ,convert(varchar,a.Schoolfund,0) Schoolfund,
(a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund) 'Total','ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II', isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  and a.acadmic_year={1} 
and (a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund)!=0  {2} 
union all
select min(a.receipt_no) 'Receipt No',min(a.roll_number) 'Roll No',
min(f.surname)+' '+min(f.name)+' '+min(f.father_name) as 'Name' , min(acadmicyear) 'Year',min(convert(varchar,a.Created_On,101)) 'Date',
min(a.Batch_Code)Batch_Code,min(e.class_Name)+'/'+min(a.Division) 'Std',  min(convert(varchar,applicant_no)),min(a.Acadmic_Year)Acadmic_Year,
min(convert(varchar,c.idcard,0)) 'ID Card',min(convert(varchar,c.SchoolActivities,0)) 'School Activities',min(convert(varchar,c.Sportsfee,0)) 'Smart Class',
min(convert(varchar,c.other_fee,0)) 'IT' , min(convert(varchar,c.MaterialCharge,0)) 'Lab' , min(convert(varchar,c.Schoolfund,0)) Schoolfund,
(min(c.idcard)+min(c.SchoolActivities)+min(c.Sportsfee)+min(c.other_fee)+min(c.MaterialCharge)+min(c.Schoolfund)) 'Total',
case when min(Fee_Type)=5 then 'UNIFORM'  when min(Fee_Type)=3 then 'COMPUTER'when min(Fee_Type)=6 then 'BOOK' when min(Fee_Type)=7 then 'ADDITIONAL' 
when min(Fee_Type)=8 then 'Transfer' when min(Fee_Type)=9 then 'FEE'  when min(Fee_Type)=10 then 'DANCE' when min(Fee_Type)=11 then 'BUS' 
when min(Fee_Type)=14 then 'OTHER' when min(Fee_Type)=16 then 'LIBRARY FINE' when min(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',
min(a.No_Month_Fees)  'No of month',
case when min(a.paymentmode)=2 then 'Cheque / '+min(a.Cheque_DD_No) when min(a.paymentmode)=1 then 'Cash' when min(a.paymentmode)=3 then 'Online' end 'payment',
min(a.id) id,min(isnull(a.Term_Fee_I,0)) 'Term Fee I', min(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', cast(min(cast(isnull(f.iscancelled,0) as int)) as bit)iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name   and a.acadmic_year={1}  and fee_type=9  and a.installmentfee!=0    and a.acadmic_year=f.acadmic_year and fee_paid=0.00 and convert(varchar,applicant_no)=applicant_type
and (c.idcard+c.SchoolActivities+c.Sportsfee+c.other_fee+c.MaterialCharge+c.Schoolfund) !=0
{0} group by applicant_no", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g=0;
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {

                dtadmission.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission.NewRow();
                foreach (DataRow dr in dtadmission.Rows)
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
                                if (intMonth > 12)
                                    Month = operation.GetMonth(intMonth - 12);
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
                        
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }



                data = dtadmission.DefaultView.ToTable(true, "Name", "Std", "Receipt No", "Roll No", "Date", "ID Card", "School Activities", "Smart Class", "IT", "Lab","Schoolfund", "Total","iscancelled"); 
                HttpContext.Current.Session["dtmain"] = null;
                HttpContext.Current.Session["dtmain"] = data;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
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
                    //bussiness.paidfee = convert.todecimal(convert.tostring(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();

                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                    var activityy = "";
                    var smartclasss = "";
                    var Iddd = "";
                    var ITFee = "";
                    var Labfee = "";
                    var welfare = "";

                   // string substract = Convert.ToString(row["School Activities"]).Substring(Convert.ToString(row["School Activities"]).Length - 3);
                    //if (substract != ".00") { activityy = Convert.ToString(row["School Activities"]) + ".00"; }
                    //else { activityy = Convert.ToString(row["School Activities"]); }

                    string substract = Convert.ToString(row["School Activities"]);
                    if (substract.Contains(".00") == true) { activityy = Convert.ToString(row["School Activities"]);}
                    else { activityy = Convert.ToString(row["School Activities"]) + ".00"; }

                    string substrsmart = Convert.ToString(row["Smart Class"]);
                    if (substrsmart.Contains(".00") == true){smartclasss = Convert.ToString(row["Smart Class"]); }
                    else { smartclasss = Convert.ToString(row["Smart Class"]) + ".00";}

                    string substrid = Convert.ToString(row["ID Card"]);
                    if (substrid.Contains(".00") == true){Iddd = Convert.ToString(row["ID Card"]);}
                    else { Iddd = Convert.ToString(row["ID Card"]) + ".00"; }

                    string substrIT = Convert.ToString(row["IT"]);
                    if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(row["IT"]); }
                    else { ITFee = Convert.ToString(row["IT"]) + ".00"; }

                    string substrLab = Convert.ToString(row["Lab"]);
                    if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(row["Lab"]); }
                    else { Labfee = Convert.ToString(row["Lab"]) + ".00"; }

                    string substrwel = Convert.ToString(row["Schoolfund"]);
                    if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(row["Schoolfund"]); }
                    else { welfare = Convert.ToString(row["Schoolfund"]) + ".00"; }
                   
                    bussiness.institute = Iddd;
                    bussiness.Remarks = activityy;
                    bussiness.StudentCode = smartclasss;
                    bussiness.SGPA1 = ITFee;
                    bussiness.Category = Labfee;
                    bussiness.PM = welfare;
                   
                    // bussiness.Remarks = Convert.ToString(row["School Activities"]);
                   // bussiness.StudentCode = Convert.ToString(row["ID Card"]).ToUpper();
                 //   bussiness.institute = Convert.ToString(row["Smart Class"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["ID Card"]) == "" ? "0.00" : row["ID Card"]);
                    b += Convert.ToDecimal(Convert.ToString(row["School Activities"]) == "" ? "0.00" : row["School Activities"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Smart Class"]) == "" ? "0.00" : row["Smart Class"]);
                    d += Convert.ToDecimal(Convert.ToString(row["IT"]) == "" ? "0.00" : row["IT"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Lab"]) == "" ? "0.00" : row["Lab"]);
                    f += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);
                    g += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    
                    bussiness.Amount=a;
                    bussiness.NewAmount = b;
                    bussiness.NetFee = c;
                    bussiness.ITFee = d;
                    bussiness.LateFee = e;
                    bussiness.Fund = f;
                    bussiness.TotalFee = g;
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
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
                  //  if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                  //  Cash += Convert.ToDecimal(Convert.ToString(row["idcard"]) == "" ? "0.00" : row["idcard"]);

                  // else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                  //  Online += Convert.ToDecimal(Convert.ToString(row["SchoolActivities"]) == "" ? "0.00" : row["SchoolActivities"]);
                  //else
                  //  Cheque += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);

                  //   bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                  //   bussiness.NewAmount = Cash;
                  //   bussiness.NewAmount = Cheque;
                  //   bussiness.GrandBus = Online;

                    //bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                   bussiness.TotalFee = totalAmount;
                  //  bussiness.Source = Convert.ToString(row["payment"]);
                 //   bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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

            //GET TRANSFER & CANCELLATION REFUND AMOUNT DETAILS
            DataTable dtTFCF = operation.GetTable4Command(
            string.Format(@"SELECT ROW_NUMBER() over(order by a.created_on) as Sr, b.receipt_no 'Receipt No',gr_number 'GR No',b.Applicant_type 'Student Code',b.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',fee_refund 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','Cash' 'payment',
'CF' 'Fee Type',c.BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword+'/'+b.Division 'Std'
FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c,tblcompanymaster d,tblclassmaster e
WHERE  b.Acadmic_Year = d.CompanyCode and c.batchcode=b.batch_code and b.division=e.division and b.class_name=e.class_name and  b.Acadmic_Year=c.Acadmic_Year  and  
b.class_name=c.batch_for and a.Acadmic_Year=c.Acadmic_Year  and isnull(fee_refund,0) !='0.00'  {0} {1}", condition, orderClause));


            DataTable data = dtTFCF.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Receipt No", "idcard", "SchoolActivities", "Schoolfund","Total");
            HttpContext.Current.Session["Cancel"] = data;
            decimal Cash = 0, Cheque = 0;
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

                    if (Convert.ToString(rr["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    else if (Convert.ToString(rr["payment"]).ToLower() == "cheque")
                        Cheque += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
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
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dtmain"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];
            Reports_ActivityReport dsdsf = new Reports_ActivityReport();
            if (HttpContext.Current.Session["UserName"] == null)
            {

                HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

                return;
            }
            else
            {
                dsdsf.createpayfeereport(dtadmission, "ActivityReport", "Activity Report");
            }
        }
        catch (Exception)
        {
            throw;
        }

    }


    public void createpayfeereport(DataTable dtmain, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
              decimal a1 = 0, b1 = 0,c1 = 0 ,d1= 0, e1=0, f1=0, g1=0 ;
            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dtmain.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:12.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dtmain.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='6" + dtmain.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HeaderName + "</font></div>");

                sb.Append("</td></TR>");




                //sb.Append("<TR><td colspan='5'><b>Check deposit slip/pay-in-slip</b></td></TR>");
                //sb.Append("<TR><td colspan='5'><b> Bank Name   :   UNITED BANK OF INDIA</b>     &emsp; &emsp;&emsp;&emsp;&emsp;&emsp; DATE : " + date + "</td></TR>");
                //sb.Append("<TR><td colspan='5'><b> Brnach name:Chembur</b></td></TR>");
                //sb.Append("<TR><td colspan='5'><b> Account no</b></td></TR>");
                //sb.Append("<TR><td colspan='5'><b>Account holder name</b></td></TR>");


                //sb.Append("<TR rowsapan='5'><td colspan='6'>");
                //sb.Append("<div align='center' style='width:1000px;font-size:15.0pt'><b>Check deposit slip/pay-in-slip</b></div>");
                //sb.Append("<div align='left' style='width:1000px;'><b> Bank Name   :   UNITED BANK OF INDIA</b>   &emsp; &emsp;&emsp;&emsp;&emsp;&emsp;  &emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;  &emsp; &emsp;&emsp;&emsp;&emsp;&emsp; DATE :   &emsp;&emsp;&emsp;&emsp;&emsp;     " + date + "</div>");
                //sb.Append("<div align='left' style='width:1000px;'><b> Brnach name:Chembur</b></div>");
                //sb.Append("<div align='left' style='width:1000px;'><b> Account no : 0551011077066</b></div>");
                //sb.Append("<div align='left' style='width:1000px;'><b>Account Holder Name: SHREE SANATAN DHARAM EDUCATION SOCIETY(Regd.)</b></div>");
                //sb.Append("</td></TR>");

                sb.Append("<TR>");

                //sb.Append("<td>Sr.No.</td>");
                //for (Int32 z = 0; z < columncount; z++)
                //{
                //    if (z == 0 || z == 1 || z == 3 || z == 4 || z == 5 || z == 6 || z == 7 || z == 8 || z == 9)
                //    {
                //        sb.Append("<Td align='center' style='font-weight:bold;'>");
                //        sb.Append("<B>");
                //        sb.Append(dt1.Columns[z].ColumnName);
                //        sb.Append("</B>");
                //        sb.Append("</Td>");
                //    }
                //}
                //sb.Append("</TR>");

                //sb.Append("<td>Sr.No.</td>");
                //for (Int32 z = 0; z < columncount; z++)
                //{ 
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>SR NO</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>NAME</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>STANDARD</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>RECEIPT NO</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ID CARD</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ACTIVITY FEE</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SMART CLASS</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>IT FEE</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>LAB FEE</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SWF</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>TOTAL</b></td>");

                //for (Int32 z = 0; z < columncount; z++)
                //{
                //    if (z == 0 || z == 1 || z == 2 || z == 5 || z == 6 || z == 7 || z == 8 )
                //    {
                //        if (z == 5 || z == 6 || z == 7 || z == 8)
                //        {
                //            sb.Append("<Td align='right' style='font-weight:bold;'>");
                //        }
                //        else
                //        {
                //            sb.Append("<Td align='left' style='font-weight:bold;'>");
                //        }
                //        sb.Append("<B>");
                //        sb.Append(dtmain.Columns[z].ColumnName);
                //        sb.Append("</B>");
                //        sb.Append("</Td>");
                //    }
                //}
                sb.Append("</TR>");
                int sr = 1;

                for (int i = 0; i < dtmain.Rows.Count; i++)
                {
                    var activityy = "";
                    var smartclasss = "";
                    var Iddd = "";
                    var ITFee = "";
                    var Labfee = "";
                    var welfare = "";

                    string substract = Convert.ToString(dtmain.Rows[i]["School Activities"]);
                    if (substract.Contains(".00") == true) { activityy = Convert.ToString(dtmain.Rows[i]["School Activities"]); }
                    else { activityy = Convert.ToString(dtmain.Rows[i]["School Activities"]) + ".00"; }

                    string substrsmart = Convert.ToString(dtmain.Rows[i]["Smart Class"]);
                    if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(dtmain.Rows[i]["Smart Class"]); }
                    else { smartclasss = Convert.ToString(dtmain.Rows[i]["Smart Class"]) + ".00"; }

                    string substrid = Convert.ToString(dtmain.Rows[i]["ID Card"]);
                    if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(dtmain.Rows[i]["ID Card"]); }
                    else { Iddd = Convert.ToString(dtmain.Rows[i]["ID Card"]) + ".00"; }

                    string substrIT = Convert.ToString(dtmain.Rows[i]["IT"]);
                    if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(dtmain.Rows[i]["IT"]); }
                    else { ITFee = Convert.ToString(dtmain.Rows[i]["IT"]) + ".00"; }

                    string substrLab = Convert.ToString(dtmain.Rows[i]["Lab"]);
                    if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(dtmain.Rows[i]["Lab"]); }
                    else { Labfee = Convert.ToString(dtmain.Rows[i]["Lab"]) + ".00"; }

                    string substrwel = Convert.ToString(dtmain.Rows[i]["Schoolfund"]);
                    if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(dtmain.Rows[i]["Schoolfund"]); }
                    else { welfare = Convert.ToString(dtmain.Rows[i]["Schoolfund"]) + ".00"; }
                   
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td align='left' style='border:1px solid black;'>" + sr + "</td>");
                    if (dtmain.Rows[i]["iscancelled"].ToString().ToUpper()=="TRUE")
                    {
                        sb.Append("<Td align='left' style='color:red; border:1px solid black;'>" + dtmain.Rows[i]["Name"] + "(Cancelled)</td>");
                    }
                    else{
                     sb.Append("<Td align='left' style='border:1px solid black;'>" + dtmain.Rows[i]["Name"] + "</td>");
                    }

                    sb.Append("<Td align='left' style='border:1px solid black;'>" + dtmain.Rows[i]["Std"] + "</td>");
                    sb.Append("<Td align='left' style='border:1px solid black;'>" + dtmain.Rows[i]["Receipt No"] + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + Iddd + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + activityy + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + smartclasss + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + ITFee + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + Labfee + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + welfare + "</td>");
                    sb.Append("<Td align='right' style='border:1px solid black;'>" + dtmain.Rows[i]["Total"] + "</td>");
                    sb.Append("</tr>");
                    sr++;
                
                    // Get DataTable Column's Row 
                    //foreach (DataRow row in dtmain.Rows)
                    //{

                    //    //Write in new row 
                    //    sb.Append("<TR style='border:1px solid black;'>");
                    //    sb.Append("<td>" + sr + "</td>");
                    //    sr++;

                    //    for (int i = 0; i <= columncount - 1; i++)
                    //    {
                    //        if (i == 0 || i == 1 || i == 2 || i == 5 || i == 6 || i == 7 || i == 8)
                    //        {
                                
                    //            if (i == 5 || i == 6 || i == 7 || i == 8)
                    //            {
                    //                sb.Append("<Td align='right' style='border:1px solid black;'>");
                    //            }
                    //            else
                    //            {
                    //                sb.Append("<Td align='left' style='border:1px solid black;'>");
                    //            }
                    //            sb.Append(row[i].ToString());
                    //            sb.Append("</Td>");
                    //        }

                    //    }

                    a1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["ID Card"]) == "" ? "0.00" : dtmain.Rows[i]["ID Card"]);
                    b1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["School Activities"]) == "" ? "0.00" : dtmain.Rows[i]["School Activities"]);
                    c1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["Smart Class"]) == "" ? "0.00" : dtmain.Rows[i]["Smart Class"]);
                    d1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["IT"]) == "" ? "0.00" : dtmain.Rows[i]["IT"]);
                    e1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["Lab"]) == "" ? "0.00" : dtmain.Rows[i]["Lab"]);
                    f1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["Schoolfund"]) == "" ? "0.00" : dtmain.Rows[i]["Schoolfund"]);
                    g1 += Convert.ToDecimal(Convert.ToString(dtmain.Rows[i]["Total"]) == "" ? "0.00" : dtmain.Rows[i]["Total"]);

                    }
                sb.Append("<TR>");
                sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + e1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + f1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + g1 + "</Td>");
                sb.Append("</TR>");

            }

            sb.Append("</Table>");
            sb.Append("</font>");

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
        // return FileName + ".html";
    }

    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission001 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            if (batchcode == "1")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ ' ' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.applicant_type,
a.Acadmic_Year,convert(varchar,a.idcard,0) 'ID Card',convert(varchar,a.SchoolActivities,0) 'School Activities',convert(varchar,a.Sportsfee,0) 'Smart Class', 
convert(varchar,a.other_fee,0) 'IT' , convert(varchar,a.MaterialCharge,0) 'Lab' ,convert(varchar,a.Schoolfund,0) Schoolfund,
(a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund) 'Total','ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II', isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  and a.acadmic_year={1} 
and (a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund)!=0  {2} 
union all
select min(a.receipt_no) 'Receipt No',min(a.roll_number) 'Roll No',
min(f.surname)+' '+min(f.name)+' '+min(f.father_name) as 'Name' , min(acadmicyear) 'Year',min(convert(varchar,a.Created_On,101)) 'Date',
min(a.Batch_Code)Batch_Code,min(e.class_Name)+'/'+min(a.Division) 'Std',  min(convert(varchar,applicant_no)),min(a.Acadmic_Year)Acadmic_Year,
min(convert(varchar,c.idcard,0)) 'ID Card',min(convert(varchar,c.SchoolActivities,0)) 'School Activities',min(convert(varchar,c.Sportsfee,0)) 'Smart Class',
min(convert(varchar,c.other_fee,0)) 'IT' , min(convert(varchar,c.MaterialCharge,0)) 'Lab' , min(convert(varchar,c.Schoolfund,0)) Schoolfund,
(min(c.idcard)+min(c.SchoolActivities)+min(c.Sportsfee)+min(c.other_fee)+min(c.MaterialCharge)+min(c.Schoolfund)) 'Total',
case when min(Fee_Type)=5 then 'UNIFORM'  when min(Fee_Type)=3 then 'COMPUTER'when min(Fee_Type)=6 then 'BOOK' when min(Fee_Type)=7 then 'ADDITIONAL' 
when min(Fee_Type)=8 then 'Transfer' when min(Fee_Type)=9 then 'FEE'  when min(Fee_Type)=10 then 'DANCE' when min(Fee_Type)=11 then 'BUS' 
when min(Fee_Type)=14 then 'OTHER' when min(Fee_Type)=16 then 'LIBRARY FINE' when min(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',
min(a.No_Month_Fees)  'No of month',
case when min(a.paymentmode)=2 then 'Cheque / '+min(a.Cheque_DD_No) when min(a.paymentmode)=1 then 'Cash' when min(a.paymentmode)=3 then 'Online' end 'payment',
min(a.id) id,min(isnull(a.Term_Fee_I,0)) 'Term Fee I', min(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', cast(min(cast(isnull(f.iscancelled,0) as int)) as bit)iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name   and a.acadmic_year={1}  and fee_type=9  and a.installmentfee!=0    and a.acadmic_year=f.acadmic_year and fee_paid=0.00 and convert(varchar,applicant_no)=applicant_type
and (c.idcard+c.SchoolActivities+c.Sportsfee+c.other_fee+c.MaterialCharge+c.Schoolfund) !=0
{0} group by applicant_no", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0;


            dtadmission001 = op.GetTable4Command(selectstatement);

            if (dtadmission001.Rows.Count > 0)
            {


                dtadmission001.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission001.NewRow();
                foreach (DataRow dr in dtadmission001.Rows)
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


                data1 = dtadmission001.DefaultView.ToTable(true, "Name", "Std", "Receipt No", "Roll No", "Date", "ID Card", "School Activities", "Smart Class", "IT", "Lab", "Schoolfund", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtAct1"] = null;
                HttpContext.Current.Session["dtAct1"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission001.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                    var activityy = "";
                    var smartclasss = "";
                    var Iddd = "";
                    var ITFee = "";
                    var Labfee = "";
                    var welfare = "";

                    // string substract = Convert.ToString(row["School Activities"]).Substring(Convert.ToString(row["School Activities"]).Length - 3);
                    //if (substract != ".00") { activityy = Convert.ToString(row["School Activities"]) + ".00"; }
                    //else { activityy = Convert.ToString(row["School Activities"]); }

                    string substract = Convert.ToString(row["School Activities"]);
                    if (substract.Contains(".00") == true) { activityy = Convert.ToString(row["School Activities"]); }
                    else { activityy = Convert.ToString(row["School Activities"]) + ".00"; }

                    string substrsmart = Convert.ToString(row["Smart Class"]);
                    if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(row["Smart Class"]); }
                    else { smartclasss = Convert.ToString(row["Smart Class"]) + ".00"; }

                    string substrid = Convert.ToString(row["ID Card"]);
                    if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(row["ID Card"]); }
                    else { Iddd = Convert.ToString(row["ID Card"]) + ".00"; }

                    string substrIT = Convert.ToString(row["IT"]);
                    if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(row["IT"]); }
                    else { ITFee = Convert.ToString(row["IT"]) + ".00"; }

                    string substrLab = Convert.ToString(row["Lab"]);
                    if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(row["Lab"]); }
                    else { Labfee = Convert.ToString(row["Lab"]) + ".00"; }

                    string substrwel = Convert.ToString(row["Schoolfund"]);
                    if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(row["Schoolfund"]); }
                    else { welfare = Convert.ToString(row["Schoolfund"]) + ".00"; }

                    bussiness.institute = Iddd;
                    bussiness.Remarks = activityy;
                    bussiness.StudentCode = smartclasss;
                    bussiness.SGPA1 = ITFee;
                    bussiness.Category = Labfee;
                    bussiness.PM = welfare;

                    // bussiness.Remarks = Convert.ToString(row["School Activities"]);
                    // bussiness.StudentCode = Convert.ToString(row["ID Card"]).ToUpper();
                    //   bussiness.institute = Convert.ToString(row["Smart Class"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["ID Card"]) == "" ? "0.00" : row["ID Card"]);
                    b += Convert.ToDecimal(Convert.ToString(row["School Activities"]) == "" ? "0.00" : row["School Activities"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Smart Class"]) == "" ? "0.00" : row["Smart Class"]);
                    d += Convert.ToDecimal(Convert.ToString(row["IT"]) == "" ? "0.00" : row["IT"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Lab"]) == "" ? "0.00" : row["Lab"]);
                    f += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);
                    g += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);

                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.NetFee = c;
                    bussiness.ITFee = d;
                    bussiness.LateFee = e;
                    bussiness.Fund = f;
                    bussiness.TotalFee = g;

                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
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
                    //if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    //{
                    //    terms += " Term-I";
                    //}
                    //if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    //{
                    //    terms += " Term-II";
                    //}
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    ////  bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.Address = terms;
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Source = Convert.ToString(row["payment"]);


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    public void createhtmlDailyCollection1(DataTable dtAct1, DataTable dtAct2, DataTable dtAct3, DataTable dtAct4, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal a3 = 0, b3 = 0, c3 = 0, d3=0, e3=0, f3=0, g3=0 ;
            decimal a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g=0;
            decimal a1 = 0, b1 = 0, c1 = 0, d1 = 0, e1 = 0, f1 = 0, g1=0;
            decimal a2 = 0, b2 = 0, c2 = 0, d2 = 0, e2 = 0, f2 = 0, g2=0;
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

            if (dtAct1 != null)
            {
                Int32 columncount = dtAct1.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtAct1.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='11' align='center'><b>" + dtAct1.Rows[0]["Batch_code"] + "</b></td></tr><TR>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>SR NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>NAME</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>STANDARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>RECEIPT NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ID CARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ACTIVITY FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SMART CLASS</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>IT FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>LAB FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SWF</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>TOTAL</b></td>");
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 

                    for (int i = 0; i < dtAct1.Rows.Count; i++)
                    {
                        var activityy = "";
                        var smartclasss = "";
                        var Iddd = "";
                        var ITFee = "";
                        var Labfee = "";
                        var welfare = "";

                        string substract = Convert.ToString(dtAct1.Rows[i]["School Activities"]);
                        if (substract.Contains(".00") == true) { activityy = Convert.ToString(dtAct1.Rows[i]["School Activities"]); }
                        else { activityy = Convert.ToString(dtAct1.Rows[i]["School Activities"]) + ".00"; }

                        string substrsmart = Convert.ToString(dtAct1.Rows[i]["Smart Class"]);
                        if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(dtAct1.Rows[i]["Smart Class"]); }
                        else { smartclasss = Convert.ToString(dtAct1.Rows[i]["Smart Class"]) + ".00"; }

                        string substrid = Convert.ToString(dtAct1.Rows[i]["ID Card"]);
                        if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(dtAct1.Rows[i]["ID Card"]); }
                        else { Iddd = Convert.ToString(dtAct1.Rows[i]["ID Card"]) + ".00"; }

                        string substrIT = Convert.ToString(dtAct1.Rows[i]["IT"]);
                        if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(dtAct1.Rows[i]["IT"]); }
                        else { ITFee = Convert.ToString(dtAct1.Rows[i]["IT"]) + ".00"; }

                        string substrLab = Convert.ToString(dtAct1.Rows[i]["Lab"]);
                        if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(dtAct1.Rows[i]["Lab"]); }
                        else { Labfee = Convert.ToString(dtAct1.Rows[i]["Lab"]) + ".00"; }

                        string substrwel = Convert.ToString(dtAct1.Rows[i]["Schoolfund"]);
                        if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(dtAct1.Rows[i]["Schoolfund"]); }
                        else { welfare = Convert.ToString(dtAct1.Rows[i]["Schoolfund"]) + ".00"; }
                   
                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + count + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct1.Rows[i]["Name"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct1.Rows[i]["Std"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct1.Rows[i]["Receipt No"] + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Iddd + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + activityy + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + smartclasss + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + ITFee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Labfee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + welfare + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + dtAct1.Rows[i]["Total"] + "</td>");
                        sb.Append("</tr>");
                        count++;

                        a += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["ID Card"]) == "" ? "0.00" : dtAct1.Rows[i]["ID Card"]);
                        b += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["School Activities"]) == "" ? "0.00" : dtAct1.Rows[i]["School Activities"]);
                        c += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["Smart Class"]) == "" ? "0.00" : dtAct1.Rows[i]["Smart Class"]);
                        d += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["IT"]) == "" ? "0.00" : dtAct1.Rows[i]["IT"]);
                        e += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["Lab"]) == "" ? "0.00" : dtAct1.Rows[i]["Lab"]);
                        f += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["Schoolfund"]) == "" ? "0.00" : dtAct1.Rows[i]["Schoolfund"]);
                        g += Convert.ToDecimal(Convert.ToString(dtAct1.Rows[i]["Total"]) == "" ? "0.00" : dtAct1.Rows[i]["Total"]);
                    }

                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + e + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + f + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + g + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dtAct2 != null)
            {
                Int32 columncount = dtAct2.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtAct2.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='11' align='center'><b>" + dtAct2.Rows[0]["Batch_code"] + "</b></td></tr><TR>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>SR NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>NAME</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>STANDARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>RECEIPT NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ID CARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ACTIVITY FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SMART CLASS</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>IT FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>LAB FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SWF</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>TOTAL</b></td>");
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 


                    for (int i = 0; i < dtAct2.Rows.Count; i++)
                    {
                        var activityy = "";
                        var smartclasss = "";
                        var Iddd = "";
                        var ITFee = "";
                        var Labfee = "";
                        var welfare = "";

                        string substract = Convert.ToString(dtAct2.Rows[i]["School Activities"]);
                        if (substract.Contains(".00") == true) { activityy = Convert.ToString(dtAct2.Rows[i]["School Activities"]); }
                        else { activityy = Convert.ToString(dtAct2.Rows[i]["School Activities"]) + ".00"; }

                        string substrsmart = Convert.ToString(dtAct2.Rows[i]["Smart Class"]);
                        if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(dtAct2.Rows[i]["Smart Class"]); }
                        else { smartclasss = Convert.ToString(dtAct2.Rows[i]["Smart Class"]) + ".00"; }

                        string substrid = Convert.ToString(dtAct2.Rows[i]["ID Card"]);
                        if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(dtAct2.Rows[i]["ID Card"]); }
                        else { Iddd = Convert.ToString(dtAct2.Rows[i]["ID Card"]) + ".00"; }

                        string substrIT = Convert.ToString(dtAct2.Rows[i]["IT"]);
                        if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(dtAct2.Rows[i]["IT"]); }
                        else { ITFee = Convert.ToString(dtAct2.Rows[i]["IT"]) + ".00"; }

                        string substrLab = Convert.ToString(dtAct2.Rows[i]["Lab"]);
                        if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(dtAct2.Rows[i]["Lab"]); }
                        else { Labfee = Convert.ToString(dtAct2.Rows[i]["Lab"]) + ".00"; }

                        string substrwel = Convert.ToString(dtAct2.Rows[i]["Schoolfund"]);
                        if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(dtAct2.Rows[i]["Schoolfund"]); }
                        else { welfare = Convert.ToString(dtAct2.Rows[i]["Schoolfund"]) + ".00"; }
                   

                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + count + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct2.Rows[i]["Name"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct2.Rows[i]["Std"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct2.Rows[i]["Receipt No"] + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Iddd + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + activityy + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + smartclasss + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + ITFee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Labfee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + welfare + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + dtAct2.Rows[i]["Total"] + "</td>");
                        sb.Append("</tr>");
                        count++;

                        a1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["ID Card"]) == "" ? "0.00" : dtAct2.Rows[i]["ID Card"]);
                        b1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["School Activities"]) == "" ? "0.00" : dtAct2.Rows[i]["School Activities"]);
                        c1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["Smart Class"]) == "" ? "0.00" : dtAct2.Rows[i]["Smart Class"]);
                        d1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["IT"]) == "" ? "0.00" : dtAct2.Rows[i]["IT"]);
                        e1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["Lab"]) == "" ? "0.00" : dtAct2.Rows[i]["Lab"]);
                        f1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["Schoolfund"]) == "" ? "0.00" : dtAct2.Rows[i]["Schoolfund"]);
                        g1 += Convert.ToDecimal(Convert.ToString(dtAct2.Rows[i]["Total"]) == "" ? "0.00" : dtAct2.Rows[i]["Total"]);
                    }


                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + e1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + f1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + g1 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dtAct3 != null)
            {
                Int32 columncount = dtAct3.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtAct3.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                   
                    sb.Append("</td></TR><tr><td colspan='11' align='center'><b>" + dtAct3.Rows[0]["Batch_code"] + "</b></td></tr><TR>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>SR NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>NAME</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>STANDARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>RECEIPT NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ID CARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ACTIVITY FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SMART CLASS</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>IT FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>LAB FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SWF</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>TOTAL</b></td>");
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 

                    for (int i = 0; i < dtAct3.Rows.Count; i++)
                    {
                        var activityy = "";
                        var smartclasss = "";
                        var Iddd = "";
                        var ITFee = "";
                        var Labfee = "";
                        var welfare = "";

                        string substract = Convert.ToString(dtAct3.Rows[i]["School Activities"]);
                        if (substract.Contains(".00") == true) { activityy = Convert.ToString(dtAct3.Rows[i]["School Activities"]); }
                        else { activityy = Convert.ToString(dtAct3.Rows[i]["School Activities"]) + ".00"; }

                        string substrsmart = Convert.ToString(dtAct3.Rows[i]["Smart Class"]);
                        if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(dtAct3.Rows[i]["Smart Class"]); }
                        else { smartclasss = Convert.ToString(dtAct3.Rows[i]["Smart Class"]) + ".00"; }

                        string substrid = Convert.ToString(dtAct3.Rows[i]["ID Card"]);
                        if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(dtAct3.Rows[i]["ID Card"]); }
                        else { Iddd = Convert.ToString(dtAct3.Rows[i]["ID Card"]) + ".00"; }

                        string substrIT = Convert.ToString(dtAct3.Rows[i]["IT"]);
                        if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(dtAct3.Rows[i]["IT"]); }
                        else { ITFee = Convert.ToString(dtAct3.Rows[i]["IT"]) + ".00"; }

                        string substrLab = Convert.ToString(dtAct3.Rows[i]["Lab"]);
                        if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(dtAct3.Rows[i]["Lab"]); }
                        else { Labfee = Convert.ToString(dtAct3.Rows[i]["Lab"]) + ".00"; }

                        string substrwel = Convert.ToString(dtAct3.Rows[i]["Schoolfund"]);
                        if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(dtAct3.Rows[i]["Schoolfund"]); }
                        else { welfare = Convert.ToString(dtAct3.Rows[i]["Schoolfund"]) + ".00"; }
                   
                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + count + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct3.Rows[i]["Name"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct3.Rows[i]["Std"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct3.Rows[i]["Receipt No"] + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Iddd + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + activityy + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + smartclasss + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + ITFee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Labfee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + welfare + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + dtAct3.Rows[i]["Total"] + "</td>");
                        sb.Append("</tr>");
                        count++;

                        a2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["ID Card"]) == "" ? "0.00" : dtAct3.Rows[i]["ID Card"]);
                        b2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["School Activities"]) == "" ? "0.00" : dtAct3.Rows[i]["School Activities"]);
                        c2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["Smart Class"]) == "" ? "0.00" : dtAct3.Rows[i]["Smart Class"]);
                        d2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["IT"]) == "" ? "0.00" : dtAct3.Rows[i]["IT"]);
                        e2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["Lab"]) == "" ? "0.00" : dtAct3.Rows[i]["Lab"]);
                        f2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["Schoolfund"]) == "" ? "0.00" : dtAct3.Rows[i]["Schoolfund"]);
                        g2 += Convert.ToDecimal(Convert.ToString(dtAct3.Rows[i]["Total"]) == "" ? "0.00" : dtAct3.Rows[i]["Total"]);
                    }

                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a2 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b2 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c2 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d2 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + e2 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + f2 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + g2 + "</Td>");
                    sb.Append("</TR>");
                }

                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dtAct4 != null)
            {
                Int32 columncount = dtAct4.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtAct4.Rows.Count <= 65536)
                {
                    int count = 1;
                    //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");


                    
                    sb.Append("</td></TR><tr><td colspan='11' align='center'><b>" + dtAct4.Rows[0]["Batch_code"] + "</b></td></tr><TR>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>SR NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>NAME</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>STANDARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>RECEIPT NO</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ID CARD</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>ACTIVITY FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SMART CLASS</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>IT FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>LAB FEE</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>SWF</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>TOTAL</b></td>");
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 

                    for (int i = 0; i < dtAct4.Rows.Count; i++)
                    {
                        var activityy = "";
                        var smartclasss = "";
                        var Iddd = "";
                        var ITFee = "";
                        var Labfee = "";
                         var welfare = "";

                        string substract = Convert.ToString(dtAct4.Rows[i]["School Activities"]);
                        if (substract.Contains(".00") == true) { activityy = Convert.ToString(dtAct4.Rows[i]["School Activities"]); }
                        else { activityy = Convert.ToString(dtAct4.Rows[i]["School Activities"]) + ".00"; }

                        string substrsmart = Convert.ToString(dtAct4.Rows[i]["Smart Class"]);
                        if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(dtAct4.Rows[i]["Smart Class"]); }
                        else { smartclasss = Convert.ToString(dtAct4.Rows[i]["Smart Class"]) + ".00"; }

                        string substrid = Convert.ToString(dtAct4.Rows[i]["ID Card"]);
                        if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(dtAct4.Rows[i]["ID Card"]); }
                        else { Iddd = Convert.ToString(dtAct4.Rows[i]["ID Card"]) + ".00"; }

                        string substrIT = Convert.ToString(dtAct4.Rows[i]["IT"]);
                        if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(dtAct4.Rows[i]["IT"]); }
                        else { ITFee = Convert.ToString(dtAct4.Rows[i]["IT"]) + ".00"; }

                        string substrLab = Convert.ToString(dtAct4.Rows[i]["Lab"]);
                        if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(dtAct4.Rows[i]["Lab"]); }
                        else { Labfee = Convert.ToString(dtAct4.Rows[i]["Lab"]) + ".00"; }

                        string substrwel = Convert.ToString(dtAct4.Rows[i]["Schoolfund"]);
                        if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(dtAct4.Rows[i]["Schoolfund"]); }
                        else { welfare = Convert.ToString(dtAct4.Rows[i]["Schoolfund"]) + ".00"; }
                   

                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + count + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct4.Rows[i]["Name"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct4.Rows[i]["Std"] + "</td>");
                        sb.Append("<Td align='left' style='border:1px solid black;'>" + dtAct4.Rows[i]["Receipt No"] + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Iddd + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + activityy + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + smartclasss + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + ITFee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + Labfee + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + welfare + "</td>");
                        sb.Append("<Td align='right' style='border:1px solid black;'>" + dtAct4.Rows[i]["Total"] + "</td>");
                        sb.Append("</tr>");
                        count++;

                        a3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["ID Card"]) == "" ? "0.00" : dtAct4.Rows[i]["ID Card"]);
                        b3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["School Activities"]) == "" ? "0.00" : dtAct4.Rows[i]["School Activities"]);
                        c3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["Smart Class"]) == "" ? "0.00" : dtAct4.Rows[i]["Smart Class"]);
                        d3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["IT"]) == "" ? "0.00" : dtAct4.Rows[i]["IT"]);
                        e3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["Lab"]) == "" ? "0.00" : dtAct4.Rows[i]["Lab"]);
                        f3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["Schoolfund"]) == "" ? "0.00" : dtAct4.Rows[i]["Schoolfund"]);
                        g3 += Convert.ToDecimal(Convert.ToString(dtAct4.Rows[i]["Total"]) == "" ? "0.00" : dtAct4.Rows[i]["Total"]);
                    }

                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + e3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + f3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + g3 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
                  
            decimal dall = d + d1 + d2 + d3;
            decimal aAll = 0, bAll = 0, cAll = 0, eAll = 0, fAll = 0, gAll = 0;
            aAll = a + a1 + a2 + a3;
            bAll = b + b1 + b2 + b3;
            cAll = c + c1 + c2 + c3;
            eAll = e + e1 + e2 + e3;
            fAll = f + f1 + f2 + f3;
            gAll = g + g1 + g2 + g3;
            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='14' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>ID CARD&emsp;&emsp;" + aAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>ACTIVITY FEE&emsp;&emsp;" + bAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Smart Class&emsp;&emsp;" + cAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>IT FEE&emsp;&emsp;" + dall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>LAB FEE&emsp;&emsp;" + eAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>SWF&emsp;&emsp;" + fAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>TOTAL&emsp;&emsp;" + gAll + "</Td>");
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
        Reports_ActivityReport dr = new Reports_ActivityReport();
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
            DataTable dtadmission001 = (DataTable)HttpContext.Current.Session["dtAct1"];
            DataTable dtadmission002 = (DataTable)HttpContext.Current.Session["dtAct2"];
            DataTable dtadmission003 = (DataTable)HttpContext.Current.Session["dtAct3"];
            DataTable dtadmission004 = (DataTable)HttpContext.Current.Session["dtAct4"];

            if (HttpContext.Current.Session["UserName"] == null)
            {

                HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

                return;
            }
            else
            {
                dr.createhtmlDailyCollection1(dtadmission001, dtadmission002, dtadmission003, dtadmission004, "ActivityReport", "Activity Report", 0);
            }
        }
        catch (Exception)
        {
            throw;
        }

    }

    [WebMethod]
    private void NormalExcelFileCollection1(string MinusColumn)
    {
        //Request.QueryString["Name"] = "0";
        try
        {
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];

            decimal Total3 = 0, Cash3 = 0, Cheque3 = 0;
            decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
            decimal Total1 = 0, Cash1 = 0, Cheque1 = 0;
            decimal Total2 = 0, Cash2 = 0, Cheque2 = 0;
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
            context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='12'><b>Collection Details</b></td></tr>");

            if (dtadmission4 != null)
            {
                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission4.Rows[0]["Batch_Code"] + "</TD></TR>");


                if (dtadmission4.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission4.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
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
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");
                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                            //    Cash += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            //else if (i == 7)
                            //    Cheque += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");

            if (dtadmission1 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission1.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission1.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission1.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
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
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total1 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                            //    Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            //else if (i == 7)
                            //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total1 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission2 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission2.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission2.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission2.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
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
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission3 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission3.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission3.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission3.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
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
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total3 + "</Td>");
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
            context.Response.Write("</font>");
            context.Response.Write("<BR><BR>");
            context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
            context.Response.Write("<TR><td colspan='12' align='center'>TOTAL</td></tr>");
            context.Response.Write("<TR>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + cashall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + chequeall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + alltotal + "</Td>");
            context.Response.Write("</TR></table>");
            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string Month = "";
        string Month1 = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission002 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            if (batchcode == "2")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ ' ' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.applicant_type,
a.Acadmic_Year,convert(varchar,a.idcard,0) 'ID Card',convert(varchar,a.SchoolActivities,0) 'School Activities',convert(varchar,a.Sportsfee,0) 'Smart Class', 
convert(varchar,a.other_fee,0) 'IT' , convert(varchar,a.MaterialCharge,0) 'Lab' ,convert(varchar,a.Schoolfund,0) Schoolfund,
(a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund) 'Total','ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II', isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  and a.acadmic_year={1} 
and (a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund)!=0  {2} 
union all
select min(a.receipt_no) 'Receipt No',min(a.roll_number) 'Roll No',
min(f.surname)+' '+min(f.name)+' '+min(f.father_name) as 'Name' , min(acadmicyear) 'Year',min(convert(varchar,a.Created_On,101)) 'Date',
min(a.Batch_Code)Batch_Code,min(e.class_Name)+'/'+min(a.Division) 'Std',  min(convert(varchar,applicant_no)),min(a.Acadmic_Year)Acadmic_Year,
min(convert(varchar,c.idcard,0)) 'ID Card',min(convert(varchar,c.SchoolActivities,0)) 'School Activities',min(convert(varchar,c.Sportsfee,0)) 'Smart Class',
min(convert(varchar,c.other_fee,0)) 'IT' , min(convert(varchar,c.MaterialCharge,0)) 'Lab' , min(convert(varchar,c.Schoolfund,0)) Schoolfund,
(min(c.idcard)+min(c.SchoolActivities)+min(c.Sportsfee)+min(c.other_fee)+min(c.MaterialCharge)+min(c.Schoolfund)) 'Total',
case when min(Fee_Type)=5 then 'UNIFORM'  when min(Fee_Type)=3 then 'COMPUTER'when min(Fee_Type)=6 then 'BOOK' when min(Fee_Type)=7 then 'ADDITIONAL' 
when min(Fee_Type)=8 then 'Transfer' when min(Fee_Type)=9 then 'FEE'  when min(Fee_Type)=10 then 'DANCE' when min(Fee_Type)=11 then 'BUS' 
when min(Fee_Type)=14 then 'OTHER' when min(Fee_Type)=16 then 'LIBRARY FINE' when min(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',
min(a.No_Month_Fees)  'No of month',
case when min(a.paymentmode)=2 then 'Cheque / '+min(a.Cheque_DD_No) when min(a.paymentmode)=1 then 'Cash' when min(a.paymentmode)=3 then 'Online' end 'payment',
min(a.id) id,min(isnull(a.Term_Fee_I,0)) 'Term Fee I', min(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', cast(min(cast(isnull(f.iscancelled,0) as int)) as bit)iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name   and a.acadmic_year={1}  and fee_type=9  and a.installmentfee!=0    and a.acadmic_year=f.acadmic_year and fee_paid=0.00 and convert(varchar,applicant_no)=applicant_type
and (c.idcard+c.SchoolActivities+c.Sportsfee+c.other_fee+c.MaterialCharge+c.Schoolfund) !=0
{0} group by applicant_no", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0;


            dtadmission002 = op.GetTable4Command(selectstatement);

            if (dtadmission002.Rows.Count > 0)
            {
                dtadmission002.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission002.NewRow();
                foreach (DataRow dr in dtadmission002.Rows)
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

                data1 = dtadmission002.DefaultView.ToTable(true, "Name", "Std", "Receipt No", "Roll No", "Date", "ID Card", "School Activities", "Smart Class", "IT", "Lab", "Schoolfund", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtAct2"] = null;
                HttpContext.Current.Session["dtAct2"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission002.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                    var activityy = "";
                    var smartclasss = "";
                    var Iddd = "";
                    var ITFee = "";
                    var Labfee = "";
                    var welfare = "";

                    // string substract = Convert.ToString(row["School Activities"]).Substring(Convert.ToString(row["School Activities"]).Length - 3);
                    //if (substract != ".00") { activityy = Convert.ToString(row["School Activities"]) + ".00"; }
                    //else { activityy = Convert.ToString(row["School Activities"]); }

                    string substract = Convert.ToString(row["School Activities"]);
                    if (substract.Contains(".00") == true) { activityy = Convert.ToString(row["School Activities"]); }
                    else { activityy = Convert.ToString(row["School Activities"]) + ".00"; }

                    string substrsmart = Convert.ToString(row["Smart Class"]);
                    if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(row["Smart Class"]); }
                    else { smartclasss = Convert.ToString(row["Smart Class"]) + ".00"; }

                    string substrid = Convert.ToString(row["ID Card"]);
                    if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(row["ID Card"]); }
                    else { Iddd = Convert.ToString(row["ID Card"]) + ".00"; }

                    string substrIT = Convert.ToString(row["IT"]);
                    if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(row["IT"]); }
                    else { ITFee = Convert.ToString(row["IT"]) + ".00"; }

                    string substrLab = Convert.ToString(row["Lab"]);
                    if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(row["Lab"]); }
                    else { Labfee = Convert.ToString(row["Lab"]) + ".00"; }

                    string substrwel = Convert.ToString(row["Schoolfund"]);
                    if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(row["Schoolfund"]); }
                    else { welfare = Convert.ToString(row["Schoolfund"]) + ".00"; }

                    bussiness.institute = Iddd;
                    bussiness.Remarks = activityy;
                    bussiness.StudentCode = smartclasss;
                    bussiness.SGPA1 = ITFee;
                    bussiness.Category = Labfee;
                    bussiness.PM = welfare;

                    // bussiness.Remarks = Convert.ToString(row["School Activities"]);
                    // bussiness.StudentCode = Convert.ToString(row["ID Card"]).ToUpper();
                    //   bussiness.institute = Convert.ToString(row["Smart Class"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["ID Card"]) == "" ? "0.00" : row["ID Card"]);
                    b += Convert.ToDecimal(Convert.ToString(row["School Activities"]) == "" ? "0.00" : row["School Activities"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Smart Class"]) == "" ? "0.00" : row["Smart Class"]);
                    d += Convert.ToDecimal(Convert.ToString(row["IT"]) == "" ? "0.00" : row["IT"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Lab"]) == "" ? "0.00" : row["Lab"]);
                    f += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);
                    g += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);

                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.NetFee = c;
                    bussiness.ITFee = d;
                    bussiness.LateFee = e;
                    bussiness.Fund = f;
                    bussiness.TotalFee = g;

                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Source = Convert.ToString(row["payment"]);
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
    public static List<BusinessEntities> getjrcollge(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string Month = "";
        string Month1 = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission004 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            //if (batchcode == "2")
            //{
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }

            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

            //  }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ ' ' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.applicant_type,
a.Acadmic_Year,convert(varchar,a.idcard,0) 'ID Card',convert(varchar,a.SchoolActivities,0) 'School Activities',convert(varchar,a.Sportsfee,0) 'Smart Class', 
convert(varchar,a.other_fee,0) 'IT' , convert(varchar,a.MaterialCharge,0) 'Lab' ,convert(varchar,a.Schoolfund,0) Schoolfund,
(a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund) 'Total','ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II', isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  and a.acadmic_year={1} 
and (a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund)!=0  {2} 
union all
select min(a.receipt_no) 'Receipt No',min(a.roll_number) 'Roll No',
min(f.surname)+' '+min(f.name)+' '+min(f.father_name) as 'Name' , min(acadmicyear) 'Year',min(convert(varchar,a.Created_On,101)) 'Date',
min(a.Batch_Code)Batch_Code,min(e.class_Name)+'/'+min(a.Division) 'Std',  min(convert(varchar,applicant_no)),min(a.Acadmic_Year)Acadmic_Year,
min(convert(varchar,c.idcard,0)) 'ID Card',min(convert(varchar,c.SchoolActivities,0)) 'School Activities',min(convert(varchar,c.Sportsfee,0)) 'Smart Class',
min(convert(varchar,c.other_fee,0)) 'IT' , min(convert(varchar,c.MaterialCharge,0)) 'Lab' , min(convert(varchar,c.Schoolfund,0)) Schoolfund,
(min(c.idcard)+min(c.SchoolActivities)+min(c.Sportsfee)+min(c.other_fee)+min(c.MaterialCharge)+min(c.Schoolfund)) 'Total',
case when min(Fee_Type)=5 then 'UNIFORM'  when min(Fee_Type)=3 then 'COMPUTER'when min(Fee_Type)=6 then 'BOOK' when min(Fee_Type)=7 then 'ADDITIONAL' 
when min(Fee_Type)=8 then 'Transfer' when min(Fee_Type)=9 then 'FEE'  when min(Fee_Type)=10 then 'DANCE' when min(Fee_Type)=11 then 'BUS' 
when min(Fee_Type)=14 then 'OTHER' when min(Fee_Type)=16 then 'LIBRARY FINE' when min(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',
min(a.No_Month_Fees)  'No of month',
case when min(a.paymentmode)=2 then 'Cheque / '+min(a.Cheque_DD_No) when min(a.paymentmode)=1 then 'Cash' when min(a.paymentmode)=3 then 'Online' end 'payment',
min(a.id) id,min(isnull(a.Term_Fee_I,0)) 'Term Fee I', min(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', cast(min(cast(isnull(f.iscancelled,0) as int)) as bit)iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name   and a.acadmic_year={1}  and fee_type=9  and a.installmentfee!=0    and a.acadmic_year=f.acadmic_year and fee_paid=0.00 and convert(varchar,applicant_no)=applicant_type
and (c.idcard+c.SchoolActivities+c.Sportsfee+c.other_fee+c.MaterialCharge+c.Schoolfund) !=0
{0} group by applicant_no", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0;


            dtadmission004 = op.GetTable4Command(selectstatement);

            if (dtadmission004.Rows.Count > 0)
            {
                dtadmission004.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission004.NewRow();
                foreach (DataRow dr in dtadmission004.Rows)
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
                data1 = dtadmission004.DefaultView.ToTable(true, "Name", "Std", "Receipt No", "Roll No", "Date", "ID Card", "School Activities", "Smart Class", "IT", "Lab", "Schoolfund", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtAct4"] = null;
                HttpContext.Current.Session["dtAct4"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission004.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                    var activityy = "";
                    var smartclasss = "";
                    var Iddd = "";
                    var ITFee = "";
                    var Labfee = "";
                    var welfare = "";

                    // string substract = Convert.ToString(row["School Activities"]).Substring(Convert.ToString(row["School Activities"]).Length - 3);
                    //if (substract != ".00") { activityy = Convert.ToString(row["School Activities"]) + ".00"; }
                    //else { activityy = Convert.ToString(row["School Activities"]); }

                    string substract = Convert.ToString(row["School Activities"]);
                    if (substract.Contains(".00") == true) { activityy = Convert.ToString(row["School Activities"]); }
                    else { activityy = Convert.ToString(row["School Activities"]) + ".00"; }

                    string substrsmart = Convert.ToString(row["Smart Class"]);
                    if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(row["Smart Class"]); }
                    else { smartclasss = Convert.ToString(row["Smart Class"]) + ".00"; }

                    string substrid = Convert.ToString(row["ID Card"]);
                    if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(row["ID Card"]); }
                    else { Iddd = Convert.ToString(row["ID Card"]) + ".00"; }

                    string substrIT = Convert.ToString(row["IT"]);
                    if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(row["IT"]); }
                    else { ITFee = Convert.ToString(row["IT"]) + ".00"; }

                    string substrLab = Convert.ToString(row["Lab"]);
                    if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(row["Lab"]); }
                    else { Labfee = Convert.ToString(row["Lab"]) + ".00"; }

                    string substrwel = Convert.ToString(row["Schoolfund"]);
                    if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(row["Schoolfund"]); }
                    else { welfare = Convert.ToString(row["Schoolfund"]) + ".00"; }
                   
                    bussiness.institute = Iddd;
                    bussiness.Remarks = activityy;
                    bussiness.StudentCode = smartclasss;
                    bussiness.SGPA1 = ITFee;
                    bussiness.Category = Labfee;
                    bussiness.PM = welfare;

                    // bussiness.Remarks = Convert.ToString(row["School Activities"]);
                    // bussiness.StudentCode = Convert.ToString(row["ID Card"]).ToUpper();
                    //   bussiness.institute = Convert.ToString(row["Smart Class"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["ID Card"]) == "" ? "0.00" : row["ID Card"]);
                    b += Convert.ToDecimal(Convert.ToString(row["School Activities"]) == "" ? "0.00" : row["School Activities"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Smart Class"]) == "" ? "0.00" : row["Smart Class"]);
                    d += Convert.ToDecimal(Convert.ToString(row["IT"]) == "" ? "0.00" : row["IT"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Lab"]) == "" ? "0.00" : row["Lab"]);
                    f += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);
                    g += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);

                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.NetFee = c;
                    bussiness.ITFee = d;
                    bussiness.LateFee = e;
                    bussiness.Fund = f;
                    bussiness.TotalFee = g;

                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Source = Convert.ToString(row["payment"]);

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
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission003 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {
            if (batchcode == "3")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ ' ' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.applicant_type,
a.Acadmic_Year,convert(varchar,a.idcard,0) 'ID Card',convert(varchar,a.SchoolActivities,0) 'School Activities',convert(varchar,a.Sportsfee,0) 'Smart Class', 
convert(varchar,a.other_fee,0) 'IT' , convert(varchar,a.MaterialCharge,0) 'Lab' ,convert(varchar,a.Schoolfund,0) Schoolfund,
(a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund) 'Total','ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II', isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  and a.acadmic_year={1} 
and (a.idcard+a.SchoolActivities+a.Sportsfee+a.other_fee+a.MaterialCharge+a.Schoolfund)!=0  {2} 
union all
select min(a.receipt_no) 'Receipt No',min(a.roll_number) 'Roll No',
min(f.surname)+' '+min(f.name)+' '+min(f.father_name) as 'Name' , min(acadmicyear) 'Year',min(convert(varchar,a.Created_On,101)) 'Date',
min(a.Batch_Code)Batch_Code,min(e.class_Name)+'/'+min(a.Division) 'Std',  min(convert(varchar,applicant_no)),min(a.Acadmic_Year)Acadmic_Year,
min(convert(varchar,c.idcard,0)) 'ID Card',min(convert(varchar,c.SchoolActivities,0)) 'School Activities',min(convert(varchar,c.Sportsfee,0)) 'Smart Class',
min(convert(varchar,c.other_fee,0)) 'IT' , min(convert(varchar,c.MaterialCharge,0)) 'Lab' , min(convert(varchar,c.Schoolfund,0)) Schoolfund,
(min(c.idcard)+min(c.SchoolActivities)+min(c.Sportsfee)+min(c.other_fee)+min(c.MaterialCharge)+min(c.Schoolfund)) 'Total',
case when min(Fee_Type)=5 then 'UNIFORM'  when min(Fee_Type)=3 then 'COMPUTER'when min(Fee_Type)=6 then 'BOOK' when min(Fee_Type)=7 then 'ADDITIONAL' 
when min(Fee_Type)=8 then 'Transfer' when min(Fee_Type)=9 then 'FEE'  when min(Fee_Type)=10 then 'DANCE' when min(Fee_Type)=11 then 'BUS' 
when min(Fee_Type)=14 then 'OTHER' when min(Fee_Type)=16 then 'LIBRARY FINE' when min(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',
min(a.No_Month_Fees)  'No of month',
case when min(a.paymentmode)=2 then 'Cheque / '+min(a.Cheque_DD_No) when min(a.paymentmode)=1 then 'Cash' when min(a.paymentmode)=3 then 'Online' end 'payment',
min(a.id) id,min(isnull(a.Term_Fee_I,0)) 'Term Fee I', min(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', cast(min(cast(isnull(f.iscancelled,0) as int)) as bit)iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name   and a.acadmic_year={1}  and fee_type=9  and a.installmentfee!=0    and a.acadmic_year=f.acadmic_year and fee_paid=0.00 and convert(varchar,applicant_no)=applicant_type
and (c.idcard+c.SchoolActivities+c.Sportsfee+c.other_fee+c.MaterialCharge+c.Schoolfund) !=0
{0} group by applicant_no", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0; 


            dtadmission003 = op.GetTable4Command(selectstatement);

            if (dtadmission003.Rows.Count > 0)
            {
                dtadmission003.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission003.NewRow();

                foreach (DataRow dr in dtadmission003.Rows)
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
                data1 = dtadmission003.DefaultView.ToTable(true, "Name", "Std", "Receipt No", "Roll No", "Date", "ID Card", "School Activities", "Smart Class", "IT", "Lab", "Schoolfund", "Total", "Batch_Code","iscancelled");
                HttpContext.Current.Session["dtAct3"] = null;
                HttpContext.Current.Session["dtAct3"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission003.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();

                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                    var activityy = "";
                    var smartclasss = "";
                    var Iddd = "";
                    var ITFee = "";
                    var Labfee = "";
                    var welfare = "";

                    // string substract = Convert.ToString(row["School Activities"]).Substring(Convert.ToString(row["School Activities"]).Length - 3);
                    //if (substract != ".00") { activityy = Convert.ToString(row["School Activities"]) + ".00"; }
                    //else { activityy = Convert.ToString(row["School Activities"]); }

                    string substract = Convert.ToString(row["School Activities"]);
                    if (substract.Contains(".00") == true) { activityy = Convert.ToString(row["School Activities"]); }
                    else { activityy = Convert.ToString(row["School Activities"]) + ".00"; }

                    string substrsmart = Convert.ToString(row["Smart Class"]);
                    if (substrsmart.Contains(".00") == true) { smartclasss = Convert.ToString(row["Smart Class"]); }
                    else { smartclasss = Convert.ToString(row["Smart Class"]) + ".00"; }

                    string substrid = Convert.ToString(row["ID Card"]);
                    if (substrid.Contains(".00") == true) { Iddd = Convert.ToString(row["ID Card"]); }
                    else { Iddd = Convert.ToString(row["ID Card"]) + ".00"; }

                    string substrIT = Convert.ToString(row["IT"]);
                    if (substrIT.Contains(".00") == true) { ITFee = Convert.ToString(row["IT"]); }
                    else { ITFee = Convert.ToString(row["IT"]) + ".00"; }

                    string substrLab = Convert.ToString(row["Lab"]);
                    if (substrLab.Contains(".00") == true) { Labfee = Convert.ToString(row["Lab"]); }
                    else { Labfee = Convert.ToString(row["Lab"]) + ".00"; }

                    string substrwel = Convert.ToString(row["Schoolfund"]);
                    if (substrwel.Contains(".00") == true) { welfare = Convert.ToString(row["Schoolfund"]); }
                    else { welfare = Convert.ToString(row["Schoolfund"]) + ".00"; }
                   
                    bussiness.institute = Iddd;
                    bussiness.Remarks = activityy;
                    bussiness.StudentCode = smartclasss;
                    bussiness.SGPA1 = ITFee;
                    bussiness.Category = Labfee;
                    bussiness.PM = welfare;

                    // bussiness.Remarks = Convert.ToString(row["School Activities"]);
                    // bussiness.StudentCode = Convert.ToString(row["ID Card"]).ToUpper();
                    //   bussiness.institute = Convert.ToString(row["Smart Class"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["ID Card"]) == "" ? "0.00" : row["ID Card"]);
                    b += Convert.ToDecimal(Convert.ToString(row["School Activities"]) == "" ? "0.00" : row["School Activities"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Smart Class"]) == "" ? "0.00" : row["Smart Class"]);
                    d += Convert.ToDecimal(Convert.ToString(row["IT"]) == "" ? "0.00" : row["IT"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Lab"]) == "" ? "0.00" : row["Lab"]);
                    f += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);
                    g += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.NetFee = c;
                    bussiness.ITFee = d;
                    bussiness.LateFee = e;
                    bussiness.Fund = f;
                    bussiness.TotalFee = g;

                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Source = Convert.ToString(row["payment"]);
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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
    public static List<BusinessEntities> getkinder(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission55 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {

            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }

            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'kin%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'kin%' ";



            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ '' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',
a.Acadmic_Year,convert(varchar,a.idcard,0) idcard,convert(varchar,a.SchoolActivities,0) SchoolActivities,convert(varchar,a.Schoolfund,0) Schoolfund, 
a.idcard+a.SchoolActivities+a.Schoolfund 'Total','ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II', isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
a.Batch_Code,e.class_Name+'/'+a.Division 'Std',a.Acadmic_Year,''idcard,'' SchoolActivities,''Schoolfund,idcard+SchoolActivities+Schoolfund 'Total',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER'when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' 
when Fee_Type=8 then 'Transfer' when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' 
when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE' END 'Fee Type',a.No_Month_Fees  'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' when a.paymentmode=3 then 'Online' end 'paymentmode',
a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  , cast(min(cast(isnull(f.iscancelled,0) as int)) as bit)iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name
{0} order by  date, receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0,d = 0;


            dtadmission55 = op.GetTable4Command(selectstatement);

            if (dtadmission55.Rows.Count > 0)
            {
                dtadmission55.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission55.NewRow();

                foreach (DataRow dr in dtadmission55.Rows)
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

                data1 = dtadmission55.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Receipt No", "idcard", "SchoolActivities", "Schoolfund", "Total", "Batch_Code","iscancelled");

                HttpContext.Current.Session["dt5"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission55.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);


                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["idcard"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["SchoolActivities"]);
                    bussiness.institute = Convert.ToString(row["Schoolfund"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["idcard"]) == "" ? "0.00" : row["idcard"]);
                    b += Convert.ToDecimal(Convert.ToString(row["SchoolActivities"]) == "" ? "0.00" : row["SchoolActivities"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Schoolfund"]) == "" ? "0.00" : row["Schoolfund"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Source = Convert.ToString(row["payment"]);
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


