using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;
using System.Web.UI.HtmlControls;


public partial class Reports_MonthlyCollectionReport : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Monthly Collection Reports")
        {
            normalexcelfilescollectionreport("0");
        }

        if (Request.QueryString["Name"] == "Monthly Collection Reports (ALL)")
        {
            normalexcelfilescollectionreport1("0");
        }
    }
    [WebMethod]
   // public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate)
    public static List<BusinessEntities> getpreprimary(string ClassID, string Division, string MonthFrom, string MonthTo)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        DataTable dtnew = new DataTable();
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0; decimal online = 0; decimal DD = 0; decimal Card = 0;
   
        decimal cashfee = 0;
        decimal chequefee = 0;
        decimal onlinefee = 0;
        decimal DDfee = 0;
        decimal Cardfee = 0;
        string condition = "", condition1 = "";
        try
        {
            
            condition1 += "and  ltrim(rtrim(Batch_Code)) like 'pre%' ";

            condition += "and  ltrim(rtrim(Batch_Code)) like 'pre%' ";

            DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblcompanymaster  where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            
            string startyear = Convert.ToString(dtyear.Rows[0]["acadmicyear"]);
            string[] arrayyear = startyear.Split('-');
            string year1 = arrayyear[0];
            string year2 = arrayyear[1];

            string acadmic_year1 = "";
            string acadmic_year2 = "";

            if (Convert.ToDecimal(MonthFrom) >= 6 && Convert.ToDecimal(MonthFrom) <= 12)
            {
                acadmic_year1 = year1;
            }

            if (Convert.ToDecimal(MonthFrom) >= 1 && Convert.ToDecimal(MonthFrom) <= 5)
            {
                acadmic_year1 = year2;
            }

            if (Convert.ToDecimal(MonthTo) >= 6 && Convert.ToDecimal(MonthTo) <= 12)
            {
                acadmic_year2 = year1;
            }

            if (Convert.ToDecimal(MonthTo) >= 1 && Convert.ToDecimal(MonthTo) <= 5)
            {
                acadmic_year2 = year2;
            }



            string selectstatement = string.Format(@"select  distinct month, year from 
(
select  datepart(month,convert(datetime, cast(a.admission_date as varchar),103)) month,
datepart(year,convert(datetime, cast(a.admission_date as varchar),103))  year
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  
and format(a.admission_date,'yyyy/MM')>='{0}/{2}' 
and format(a.admission_date,'yyyy/MM')<='{1}/{3}' {4}

union all
select datepart(month,convert(datetime, cast(a.created_on as varchar),103)) month,
datepart(year,convert(datetime, cast(a.created_on as varchar),103)) year
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 
and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year 
and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
and format(a.created_on,'yyyy/MM')>='{0}/{2}' 
and format(a.created_on,'yyyy/MM')<='{1}/{3}' {5}
 )as tbmonth 
", acadmic_year1, acadmic_year2, MonthFrom, MonthTo, condition1, condition);


            dtadmission1 = op.GetTable4Command(selectstatement);

            if (dtadmission1.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Month"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("online"),
                        new DataColumn("PayOrder"),
                        new DataColumn("Card"),
                      //  new DataColumn("Total"),
                        new DataColumn("year")

                    
                    });


                foreach (DataRow row in dtadmission1.Rows)
                {
                    decimal cashadmission = 0;
                    decimal chequeadmission = 0;
                    decimal onlineadmission = 0;
                    decimal DDadmission = 0;
                    decimal Cardadmission = 0;


                    sql = string.Format(@"select datepart(month,convert(datetime, cast(admission_date as varchar),103)) Month,  
datepart(year,convert(datetime, cast(admission_date as varchar),103)) year, 
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1   and batch_code like'PRE%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} )as 'cash',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  and batch_code like'PRE%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  )as'cheque',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3 and batch_code like'PRE%' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'online',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and batch_code like'PRE%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'PayOrder',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5 and batch_code like'PRE%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'Card'
from tbladmissionfeemaster where    
 datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  {3}
union
select datepart(month,convert(datetime, cast(created_on as varchar),103)) Month,  
datepart(year,convert(datetime, cast(created_on as varchar),103)) year, 
(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1  and batch_code like'PRE%'   
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}   )as 'cash',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   and batch_code like'PRE%'  
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} )as'cheque' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3   and batch_code like'PRE%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'online',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4   and batch_code like'PRE%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'PayOrder' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5   and batch_code like'PRE%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'Card' 
from tblfeemaster where  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {2} group by created_on", row["month"], row["year"], condition, condition1);
        

                    
                    data1 = op.GetTable4Command(sql);
                    if (data1.Rows.Count > 0)
                    {
                        DataRow rw = dtnew.NewRow();
                        rw[0] = "0"; rw[1] = "0"; rw[2] = "0"; rw[3] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0";

                        DataTable data11 = data1.DefaultView.ToTable(true, "Month", "cash", "cheque", "online", "PayOrder", "Card", "year");   //, "total");
                        HttpContext.Current.Session["dt1"] = data11;
                        BusinessEntities bussiness = null;
                        foreach (DataRow dr1 in data1.Rows)
                        {
                            string Monthname = "";
                            if (Convert.ToString(dr1["month"]) == "1")
                            {
                                Monthname = "JANUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "2")
                            {
                                Monthname = "FEBRUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "3")
                            {
                                Monthname = "MARCH";
                            }
                            else if (Convert.ToString(dr1["month"]) == "4")
                            {
                                Monthname = "APRIL";
                            }
                            else if (Convert.ToString(dr1["month"]) == "5")
                            {
                                Monthname = "MAY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "6")
                            {
                                Monthname = "JUNE";
                            }
                            else if (Convert.ToString(dr1["month"]) == "7")
                            {
                                Monthname = "JULY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "8")
                            {
                                Monthname = "AUGUST";
                            }
                            else if (Convert.ToString(dr1["month"]) == "9")
                            {
                                Monthname = "SEPTEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "10")
                            {
                                Monthname = "OCTOBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "11")
                            {
                                Monthname = "NOVEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "12")
                            {
                                Monthname = "DECEMBER";
                            }

                            rw[0] = Monthname;

                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["Card"]);
                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[3] = onlineadmission;
                            rw[4] = DDadmission;
                            rw[5] = Cardadmission;
                            rw[6] = Convert.ToDecimal(dr1["year"]);
                            //rw[3] = Convert.ToString(dr1["total"]);
                        }

                        dtnew.Rows.Add(rw);
                    }

                }
            }
            HttpContext.Current.Session["dtpre"] = null;
            HttpContext.Current.Session["dtpre"] = dtnew;
            if (dtnew.Rows.Count > 0)
            {
                decimal total = 0;
                foreach (DataRow drr in dtnew.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Date = Convert.ToString(drr["Month"]);
                    bs.PassYear = Convert.ToString(drr["year"]);
                      
                    bs.Source = Convert.ToString(drr["Cash"]);
                    cash += Convert.ToDecimal(drr["Cash"]);
                    bs.Total_Month_Fee = cash;

                    bs.Code = Convert.ToString(drr["online"]);
                    online += Convert.ToDecimal(drr["online"]);
                    bs.GrandAdmission = online;

                    bs.Destination = Convert.ToString(drr["Cheque"]);
                    cheque += Convert.ToDecimal(drr["Cheque"]);
                    bs.TotalNoofMonth = cheque;

                    bs.ExamType = Convert.ToString(drr["PayOrder"]);
                    DD += Convert.ToDecimal(drr["PayOrder"]);
                    bs.GrandExam = DD;

                    bs.DanceType = Convert.ToString(drr["Card"]);
                    Card += Convert.ToDecimal(drr["Card"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    bs.TotalFeeNEW = total;
                    ilist.Add(bs);

                }
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
   // public static List<BusinessEntities> getprimary(string batchcode, string startdate, string enddate)
    public static List<BusinessEntities> getprimary(string ClassID, string Division, string MonthFrom, string MonthTo)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission2 = new DataTable();
        DataTable dtnew = new DataTable();
        DataTable data2 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0;
        decimal online = 0; decimal DD = 0; decimal Card = 0;
     
        decimal cashfee = 0;
        decimal chequefee = 0;
        string condition = "", condition1 = "";
        try
        {
            
            condition1 += "and  ltrim(rtrim(Batch_Code)) like 'pri%' ";

            condition += "and  ltrim(rtrim(Batch_Code)) like 'pri%' ";

            DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblcompanymaster  where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string startyear = Convert.ToString(dtyear.Rows[0]["acadmicyear"]);
            string[] arrayyear = startyear.Split('-');
            string year1 = arrayyear[0];
            string year2 = arrayyear[1];

            string acadmic_year1 = "";
            string acadmic_year2 = "";

            if (Convert.ToDecimal(MonthFrom) >= 6 && Convert.ToDecimal(MonthFrom) <= 12)
            {
                acadmic_year1 = year1;
            }

            if (Convert.ToDecimal(MonthFrom) >= 1 && Convert.ToDecimal(MonthFrom) <= 5)
            {
                acadmic_year1 = year2;
            }

            if (Convert.ToDecimal(MonthTo) >= 6 && Convert.ToDecimal(MonthTo) <= 12)
            {
                acadmic_year2 = year1;
            }

            if (Convert.ToDecimal(MonthTo) >= 1 && Convert.ToDecimal(MonthTo) <= 5)
            {
                acadmic_year2 = year2;
            }


            string selectstatement = string.Format(@"select  distinct month, year from 
(
select  datepart(month,convert(datetime, cast(a.admission_date as varchar),103)) month,
datepart(year,convert(datetime, cast(a.admission_date as varchar),103))  year
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  
and format(a.admission_date,'yyyy/MM')>='{0}/{2}' 
and format(a.admission_date,'yyyy/MM')<='{1}/{3}' {4}

union all
select datepart(month,convert(datetime, cast(a.created_on as varchar),103)) month,
datepart(year,convert(datetime, cast(a.created_on as varchar),103)) year
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 
and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year 
and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
and format(a.created_on,'yyyy/MM')>='{0}/{2}' 
and format(a.created_on,'yyyy/MM')<='{1}/{3}'  {5}
 )as tbmonth 
", acadmic_year1, acadmic_year2, MonthFrom, MonthTo, condition1, condition);



            dtadmission2 = op.GetTable4Command(selectstatement);


            if (dtadmission2.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Month"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("online"),
                        new DataColumn("PayOrder"),
                        new DataColumn("Card"),
                         new DataColumn("year")
                       //  new DataColumn("Total")
                    
                    });


                foreach (DataRow row in dtadmission2.Rows)
                {
                       decimal cashadmission = 0;
        decimal chequeadmission = 0;
        decimal onlineadmission = 0;
        decimal DDadmission = 0;
        decimal Cardadmission = 0;

        sql = string.Format(@"select datepart(month,convert(datetime, cast(admission_date as varchar),103)) Month,  
datepart(year,convert(datetime, cast(admission_date as varchar),103)) year, 
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1   and batch_code='primary'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} )as 'cash',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  and batch_code='primary' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  )as'cheque',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3 and batch_code='primary' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'online',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and batch_code='primary' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'PayOrder',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5 and batch_code='primary' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'Card'
from tbladmissionfeemaster where    
 datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  {3}
union
select datepart(month,convert(datetime, cast(created_on as varchar),103)) Month,
datepart(year,convert(datetime, cast(created_on as varchar),103)) year,   
(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1  and batch_code='primary'  
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}   )as 'cash',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   and batch_code='primary' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} )as'cheque' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3   and batch_code='primary' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'online',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4   and batch_code='primary' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'PayOrder' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5   and batch_code='primary' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'Card' 
from tblfeemaster where  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {2} group by created_on", row["month"], row["year"], condition, condition1);
        
                    data2 = op.GetTable4Command(sql);
                    if (data2.Rows.Count > 0)
                    {
                        DataRow rw = dtnew.NewRow();
                        rw[0] = "0"; rw[1] = "0"; rw[2] = "0"; rw[3] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0";
                        DataTable data12 = data2.DefaultView.ToTable(true, "Month", "cash", "cheque", "online", "PayOrder", "Card","year");// , "total");
                        HttpContext.Current.Session["dt2"] = data12;
                        BusinessEntities bussiness = null;
                        foreach (DataRow dr1 in data2.Rows)
                        {
                            string Monthname = "";
                            if (Convert.ToString(dr1["month"]) == "1")
                            {
                                Monthname = "JANUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "2")
                            {
                                Monthname = "FEBRUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "3")
                            {
                                Monthname = "MARCH";
                            }
                            else if (Convert.ToString(dr1["month"]) == "4")
                            {
                                Monthname = "APRIL";
                            }
                            else if (Convert.ToString(dr1["month"]) == "5")
                            {
                                Monthname = "MAY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "6")
                            {
                                Monthname = "JUNE";
                            }
                            else if (Convert.ToString(dr1["month"]) == "7")
                            {
                                Monthname = "JULY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "8")
                            {
                                Monthname = "AUGUST";
                            }
                            else if (Convert.ToString(dr1["month"]) == "9")
                            {
                                Monthname = "SEPTEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "10")
                            {
                                Monthname = "OCTOBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "11")
                            {
                                Monthname = "NOVEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "12")
                            {
                                Monthname = "DECEMBER";
                            }

                            rw[0] = Monthname;
                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["Card"]);
                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[3] = onlineadmission;
                            rw[4] = DDadmission;
                            rw[5] = Cardadmission;
                            rw[6] = Convert.ToDecimal(dr1["year"]);
                           
                        }
                        dtnew.Rows.Add(rw);
                    }

                }
            }
            HttpContext.Current.Session["dtpri"] = null;
            HttpContext.Current.Session["dtpri"] = dtnew;
            if (dtnew.Rows.Count > 0)
            {
                decimal total = 0;
                foreach (DataRow drr in dtnew.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Date = Convert.ToString(drr["Month"]);
                    bs.PassYear = Convert.ToString(drr["year"]);

                    bs.Source = Convert.ToString(drr["Cash"]);
                    cash += Convert.ToDecimal(drr["Cash"]);
                    bs.Total_Month_Fee = cash;

                    bs.Code = Convert.ToString(drr["online"]);
                    online += Convert.ToDecimal(drr["online"]);
                    bs.GrandAdmission = online;

                    bs.Destination = Convert.ToString(drr["Cheque"]);
                    cheque += Convert.ToDecimal(drr["Cheque"]);
                    bs.TotalNoofMonth = cheque;

                    bs.ExamType = Convert.ToString(drr["PayOrder"]);
                    DD += Convert.ToDecimal(drr["PayOrder"]);
                    bs.GrandExam = DD;

                    bs.DanceType = Convert.ToString(drr["Card"]);
                    Card += Convert.ToDecimal(drr["Card"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    bs.TotalFeeNEW = total;
                    ilist.Add(bs);

                }
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
       
    [WebMethod]
   // public static List<BusinessEntities> getsecodary(string batchcode, string startdate, string enddate)
    public static List<BusinessEntities> getsecondary(string ClassID, string Division, string MonthFrom, string MonthTo)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission3 = new DataTable();
        DataTable dtnew = new DataTable();
        DataTable data3 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0;
        decimal online = 0; decimal DD = 0; decimal Card = 0;
      
        decimal cashfee = 0;
        decimal chequefee = 0;
        string condition = "", condition1 = "";
        try
        {
            
          condition1 += "and  ltrim(rtrim(Batch_Code)) like 'sec%' ";

        condition += "and  ltrim(rtrim(Batch_Code)) like 'sec%' ";

       // DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblusermaster  where userid=1"));
        DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblcompanymaster  where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
        string startyear = Convert.ToString(dtyear.Rows[0]["acadmicyear"]);
        string[] arrayyear = startyear.Split('-');
        string year1 = arrayyear[0];
        string year2 = arrayyear[1];

        string acadmic_year1 = "";
        string acadmic_year2 = "";

        if (Convert.ToDecimal(MonthFrom) >= 6 && Convert.ToDecimal(MonthFrom) <= 12)
        {
            acadmic_year1 = year1;
        }

        if (Convert.ToDecimal(MonthFrom) >= 1 && Convert.ToDecimal(MonthFrom) <= 5)
        {
            acadmic_year1 = year2;
        }

        if (Convert.ToDecimal(MonthTo) >= 6 && Convert.ToDecimal(MonthTo) <= 12)
        {
            acadmic_year2 = year1;
        }

        if (Convert.ToDecimal(MonthTo) >= 1 && Convert.ToDecimal(MonthTo) <= 5)
        {
            acadmic_year2 = year2;
        }




        string selectstatement = string.Format(@"select  distinct month, year from 
(
select  datepart(month,convert(datetime, cast(a.admission_date as varchar),103)) month,
datepart(year,convert(datetime, cast(a.admission_date as varchar),103))  year
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  
and format(a.admission_date,'yyyy/MM')>='{0}/{2}' 
and format(a.admission_date,'yyyy/MM')<='{1}/{3}' {4}

union all
select datepart(month,convert(datetime, cast(a.created_on as varchar),103)) month,
datepart(year,convert(datetime, cast(a.created_on as varchar),103)) year
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 
and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year 
and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
and format(a.created_on,'yyyy/MM')>='{0}/{2}' 
and format(a.created_on,'yyyy/MM')<='{1}/{3}' {5}
 )as tbmonth 
", acadmic_year1, acadmic_year2, MonthFrom, MonthTo, condition1, condition);



        dtadmission3 = op.GetTable4Command(selectstatement);

        if (dtadmission3.Rows.Count > 0)
        {
           
            dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Month"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                         new DataColumn("online"),
                          new DataColumn("PayOrder"),
                         new DataColumn("Card"),
                         new DataColumn("year")
                         //new DataColumn("Total")
                    
                    });


            foreach (DataRow row in dtadmission3.Rows)
            {
                decimal cashadmission = 0;
                decimal chequeadmission = 0;
                decimal onlineadmission = 0;
                decimal DDadmission = 0;
                decimal Cardadmission = 0;

                sql = string.Format(@"select datepart(month,convert(datetime, cast(admission_date as varchar),103)) Month,  
datepart(year,convert(datetime, cast(admission_date as varchar),103)) year, 
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1   and batch_code like'SEC%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} )as 'cash',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  and batch_code like'SEC%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  )as'cheque',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3 and batch_code like'SEC%' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'online',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and batch_code like'SEC%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'PayOrder',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5 and batch_code like'SEC%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'Card'
from tbladmissionfeemaster where    
 datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  {3}
union
select datepart(month,convert(datetime, cast(created_on as varchar),103)) Month,  
datepart(year,convert(datetime, cast(created_on as varchar),103)) year, 
(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1  and batch_code like'SEC%'   
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}   )as 'cash',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   and batch_code like'SEC%'  
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} )as'cheque' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3   and batch_code like'SEC%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'online',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4   and batch_code like'SEC%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'PayOrder' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5   and batch_code like'SEC%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'Card' 
from tblfeemaster where  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {2} group by created_on", row["month"], row["year"], condition, condition1);
        

                
                data3 = op.GetTable4Command(sql);
                if (data3.Rows.Count > 0)
                {
                    DataRow rw = dtnew.NewRow();
                    rw[1] = "0"; rw[2] = "0"; rw[0] = "0"; rw[3] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0";
                  //  DataTable data13 = data3.DefaultView.ToTable(true, "Date", "cash", "cheque");  // , "total");
                  //  DataTable data13 = data3.DefaultView.ToTable(true, "Date", "cash", "cheque", "total");

                    DataTable data13 = data3.DefaultView.ToTable(true, "Month", "cash", "cheque", "online", "PayOrder", "Card","year");   //, "total");
                    HttpContext.Current.Session["dt3"] = data13;

                    BusinessEntities bussiness = null;
                    foreach (DataRow dr1 in data3.Rows)
                    {
                        string Monthname = "";
                        if (Convert.ToString(dr1["month"]) == "1")
                        {
                            Monthname = "JANUARY";
                        }
                        else if (Convert.ToString(dr1["month"]) == "2")
                        {
                            Monthname = "FEBRUARY";
                        }
                        else if (Convert.ToString(dr1["month"]) == "3")
                        {
                            Monthname = "MARCH";
                        }
                        else if (Convert.ToString(dr1["month"]) == "4")
                        {
                            Monthname = "APRIL";
                        }
                        else if (Convert.ToString(dr1["month"]) == "5")
                        {
                            Monthname = "MAY";
                        }
                        else if (Convert.ToString(dr1["month"]) == "6")
                        {
                            Monthname = "JUNE";
                        }
                        else if (Convert.ToString(dr1["month"]) == "7")
                        {
                            Monthname = "JULY";
                        }
                        else if (Convert.ToString(dr1["month"]) == "8")
                        {
                            Monthname = "AUGUST";
                        }
                        else if (Convert.ToString(dr1["month"]) == "9")
                        {
                            Monthname = "SEPTEMBER";
                        }
                        else if (Convert.ToString(dr1["month"]) == "10")
                        {
                            Monthname = "OCTOBER";
                        }
                        else if (Convert.ToString(dr1["month"]) == "11")
                        {
                            Monthname = "NOVEMBER";
                        }
                        else if (Convert.ToString(dr1["month"]) == "12")
                        {
                            Monthname = "DECEMBER";
                        }

                        rw[0] = Monthname;

                        cashadmission += Convert.ToDecimal(dr1["cash"]);
                        chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                        onlineadmission += Convert.ToDecimal(dr1["online"]);
                        DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                        Cardadmission += Convert.ToDecimal(dr1["Card"]);
                        rw[1] = cashadmission;
                        rw[3] = onlineadmission;
                        rw[2] = chequeadmission;
                        rw[4] = DDadmission;
                        rw[5] = Cardadmission;
                        rw[6] = Convert.ToDecimal(dr1["year"]);
                    }
                    dtnew.Rows.Add(rw);
                }

            }
        }
        HttpContext.Current.Session["dtsec"] = null;
        HttpContext.Current.Session["dtsec"] = dtnew;
        if (dtnew.Rows.Count > 0)
        {
            decimal total = 0;
            foreach (DataRow drr in dtnew.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.Date = Convert.ToString(drr["Month"]);
                bs.PassYear = Convert.ToString(drr["year"]);

                bs.Source = Convert.ToString(drr["Cash"]);
                cash += Convert.ToDecimal(drr["Cash"]);
                bs.Total_Month_Fee = cash;

                bs.Code = Convert.ToString(drr["online"]);
                online += Convert.ToDecimal(drr["online"]);
                bs.GrandAdmission = online;

                bs.Destination = Convert.ToString(drr["Cheque"]);
                cheque += Convert.ToDecimal(drr["Cheque"]);
                bs.TotalNoofMonth = cheque;

                bs.ExamType = Convert.ToString(drr["PayOrder"]);
                DD += Convert.ToDecimal(drr["PayOrder"]);
                bs.GrandExam = DD;

                bs.DanceType = Convert.ToString(drr["Card"]);
                Card += Convert.ToDecimal(drr["Card"]);
                bs.GrandDance = Card;

                bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                    Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                    Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                bs.TotalFeeNEW = total;
                ilist.Add(bs);
            }
        }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
  //  public static List<BusinessEntities> getkinder(string batchcode, string startdate, string enddate)
    public static List<BusinessEntities> getkinder(string ClassID, string Division, string MonthFrom, string MonthTo)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission4 = new DataTable();
        DataTable dtnew = new DataTable();
        DataTable data4 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0; decimal online = 0; decimal DD = 0; decimal Card = 0;
     
        decimal cashfee = 0;
        decimal chequefee = 0;
        string condition = "", condition1 = "";
        try
        {
            
            condition1 += "and  ltrim(rtrim(Batch_Code)) like 'jr%' ";

            condition += "and  ltrim(rtrim(Batch_Code)) like 'jr%' ";

            DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblcompanymaster  where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string startyear = Convert.ToString(dtyear.Rows[0]["acadmicyear"]);
            string[] arrayyear = startyear.Split('-');
            string year1 = arrayyear[0];
            string year2 = arrayyear[1];

            string acadmic_year1 = "";
            string acadmic_year2 = "";

            if (Convert.ToDecimal(MonthFrom) >= 6 && Convert.ToDecimal(MonthFrom) <= 12)
            {
                acadmic_year1 = year1;
            }

            if (Convert.ToDecimal(MonthFrom) >= 1 && Convert.ToDecimal(MonthFrom) <= 5)
            {
                acadmic_year1 = year2;
            }

            if (Convert.ToDecimal(MonthTo) >= 6 && Convert.ToDecimal(MonthTo) <= 12)
            {
                acadmic_year2 = year1;
            }

            if (Convert.ToDecimal(MonthTo) >= 1 && Convert.ToDecimal(MonthTo) <= 5)
            {
                acadmic_year2 = year2;
            }


            string selectstatement = string.Format(@"select  distinct month, year from 
(
select  datepart(month,convert(datetime, cast(a.admission_date as varchar),103)) month,
datepart(year,convert(datetime, cast(a.admission_date as varchar),103))  year
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  
and format(a.admission_date,'yyyy/MM')>='{0}/{2}' 
and format(a.admission_date,'yyyy/MM')<='{1}/{3}' {4}

union all
select datepart(month,convert(datetime, cast(a.created_on as varchar),103)) month,
datepart(year,convert(datetime, cast(a.created_on as varchar),103)) year
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 
and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year 
and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
and format(a.created_on,'yyyy/MM')>='{0}/{2}' 
and format(a.created_on,'yyyy/MM')<='{1}/{3}'  {5}
 )as tbmonth 
", acadmic_year1, acadmic_year2, MonthFrom, MonthTo, condition1, condition);


            dtadmission4 = op.GetTable4Command(selectstatement);

            if (dtadmission4.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Month"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("Total"),
                         new DataColumn("online"),
                         new DataColumn("PayOrder"),
                         new DataColumn("Card"),
                        new DataColumn("year")
                    
                    });


                foreach (DataRow row in dtadmission4.Rows)
                {
                    decimal cashadmission = 0;
                    decimal chequeadmission = 0;
                    decimal onlineadmission = 0;
                    decimal DDadmission = 0;
                    decimal Cardadmission = 0;

                    sql = string.Format(@"select datepart(month,convert(datetime, cast(admission_date as varchar),103)) Month, 
datepart(year,convert(datetime, cast(admission_date as varchar),103)) year,  
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1   and batch_code like'jr%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} )as 'cash',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  and batch_code like'jr%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  )as'cheque',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3 and batch_code like'jr%' 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'online',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and batch_code like'jr%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'PayOrder',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5 and batch_code like'jr%'  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  ) as'Card'
from tbladmissionfeemaster where    
 datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  {3}
union
select datepart(month,convert(datetime, cast(created_on as varchar),103)) Month,  
datepart(year,convert(datetime, cast(created_on as varchar),103)) year, 
(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1  and batch_code like'jr%'   
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}   )as 'cash',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   and batch_code like'jr%'  
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} )as'cheque' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3   and batch_code like'jr%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'online',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4   and batch_code like'jr%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'PayOrder' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5   and batch_code like'jr%' 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} ) as'Card' 
from tblfeemaster where  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {2} group by created_on", row["month"], row["year"], condition, condition1);

                    
                    data4 = op.GetTable4Command(sql);
                    if (data4.Rows.Count > 0)
                    {
                       // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque");   //, "total");
                       // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque","total");
                       // HttpContext.Current.Session["dt4"] = data14;

                        DataTable data14 = data4.DefaultView.ToTable(true, "Month", "cash", "cheque", "online", "PayOrder", "Card","year");   //, "total");
                        HttpContext.Current.Session["dt4"] = data14;

                        BusinessEntities bussiness = null;

                        DataRow rw = dtnew.NewRow();
                        rw[1] = "0"; rw[2] = "0"; rw[0] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0"; rw[7] = "0";
                        foreach (DataRow dr1 in data4.Rows)
                        {
                            string Monthname = "";
                            if (Convert.ToString(dr1["month"]) == "1")
                            {
                                Monthname = "JANUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "2")
                            {
                                Monthname = "FEBRUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "3")
                            {
                                Monthname = "MARCH";
                            }
                            else if (Convert.ToString(dr1["month"]) == "4")
                            {
                                Monthname = "APRIL";
                            }
                            else if (Convert.ToString(dr1["month"]) == "5")
                            {
                                Monthname = "MAY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "6")
                            {
                                Monthname = "JUNE";
                            }
                            else if (Convert.ToString(dr1["month"]) == "7")
                            {
                                Monthname = "JULY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "8")
                            {
                                Monthname = "AUGUST";
                            }
                            else if (Convert.ToString(dr1["month"]) == "9")
                            {
                                Monthname = "SEPTEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "10")
                            {
                                Monthname = "OCTOBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "11")
                            {
                                Monthname = "NOVEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "12")
                            {
                                Monthname = "DECEMBER";
                            }

                            rw[0] = Monthname;

                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["Card"]);

                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[4] = onlineadmission;
                            rw[5] = DDadmission;
                            rw[6] = Cardadmission;
                            rw[7] = Convert.ToDecimal(dr1["year"]);

                        }
                        dtnew.Rows.Add(rw);
                    }

                }
            }
            HttpContext.Current.Session["dtkin"] = null;
            HttpContext.Current.Session["dtkin"] = dtnew;
             if (dtnew.Rows.Count > 0)
            {
                decimal total = 0;
                foreach (DataRow drr in dtnew.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Date = Convert.ToString(drr["Month"]);
                    bs.PassYear = Convert.ToString(drr["year"]);

                    bs.Source = Convert.ToString(drr["Cash"]);
                    cash += Convert.ToDecimal(drr["Cash"]);
                    bs.Total_Month_Fee = cash;

                    bs.Code = Convert.ToString(drr["online"]);
                    online += Convert.ToDecimal(drr["online"]);
                    bs.GrandAdmission = online;


                    bs.Destination = Convert.ToString(drr["Cheque"]);
                    cheque += Convert.ToDecimal(drr["Cheque"]);
                    bs.TotalNoofMonth = cheque;

                    bs.ExamType = Convert.ToString(drr["PayOrder"]);
                    DD += Convert.ToDecimal(drr["PayOrder"]);
                    bs.GrandExam = DD;


                    bs.DanceType = Convert.ToString(drr["Card"]);
                    Card += Convert.ToDecimal(drr["Card"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    bs.TotalFeeNEW = total;
                    ilist.Add(bs);

                }
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
   [WebMethod]   
    public static void ViewFile(string startdate, string enddate)
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        // Reports_Dailycollection dr = new Reports_Dailycollection();
        Reports_MonthlyCollectionReport dr = new Reports_MonthlyCollectionReport();
        try
        {

            OperationClass operation = new OperationClass();
            DataTable data1 = (DataTable)HttpContext.Current.Session["dtkin"];
            DataTable data2 = (DataTable)HttpContext.Current.Session["dtpre"];
            DataTable data3 = (DataTable)HttpContext.Current.Session["dtpri"];
            DataTable data4 = (DataTable)HttpContext.Current.Session["dtsec"];
            DataTable data5 = (DataTable)HttpContext.Current.Session["dttotal"];


            dr.createhtmlcollectionreport(data1, data2, data3, data4, data5,"collectionRegister", " Collection Register", 0,startdate,enddate);
        }
        catch (Exception)
        {
            throw;
        }

    }
   public void createhtmlcollectionreport(DataTable dt1, DataTable dt2, DataTable dt3, DataTable dt4, DataTable dt5,string FileName, string HearderName, Int32 MinusColumn,string stardate,string enddate)
    {
     try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='color:blue;width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='color:red;width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='color:red;width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "</font></div></td></tr>");
            sb.Append("<tr><td style='font-size:16px;text-align:center;'>From :&nbsp;" + stardate+ "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;To :&nbsp;"+enddate+"</td></tr>");
            sb.Append("</table>");

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            //sb.Append("<tr>");
            //sb.Append("<td style='text-align:center;'><b>Sr.No</b></td>");
            //sb.Append("<td style='text-align:center;'><b>Date</b></td>");
            //sb.Append("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
            //sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque</b></td>");
            //sb.Append("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
            //sb.Append("<td  colspan='2' style='text-align:center;'><b>Pay Order</b></td>");
            //sb.Append("<td  colspan='2' style='text-align:center;'><b>Card</b></td>");
            //sb.Append("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>");
            
         Int32 count1 = 1, count2 = 1, count3 = 1, count4 = 1;
            
            if (dt2.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'  colspan='14'><b>PRE-PRIMARY</b></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'><b>Sr.No</b></td>");
                sb.Append("<td style='text-align:center;'><b>Date</b></td>");
                sb.Append("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque</b></td>");
                
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Pay Order</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Card</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>");

                decimal total2 = 0, cheque2 = 0, online2 = 0, cash2 = 0, dd2=0, card2=0;
                decimal totaltotal2 = 0, totalcash2 = 0, totalcheque2 = 0, totalonline2 = 0, totaldd2=0, totalcard2=0, totaltotalamount2 = 0;
                foreach (DataRow dr2 in dt2.Rows)
                {


                    sb.Append("<tr><td style='text-align:center;'>" + count2 + "</td>");
                    sb.Append("<td style='text-align:center;'>" + Convert.ToString(dr2["date"]) + "</td>");
                    sb.Append("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["cash"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["cheque"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["PayOrder"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["card"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["online"]) + "</td>");

                    cash2 += Convert.ToDecimal(dr2["cash"]);
                    cheque2 += Convert.ToDecimal(dr2["cheque"]);
                    online2 += Convert.ToDecimal(dr2["online"]);
                    dd2 += Convert.ToDecimal(dr2["PayOrder"]);
                    card2 += Convert.ToDecimal(dr2["card"]);

                    total2 = Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) + Convert.ToDecimal(dr2["online"])
                         + Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["card"]);

                    sb.Append("<td style='text-align:right;'>" + Convert.ToDecimal(total2) + "</td>");
                    totaltotal2 += Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) + Convert.ToDecimal(dr2["online"])
                         + Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["card"]);
                    sb.Append("</tr>");
                    count2++;
                }
                totaltotalamount2 = totaltotal2;
                totalcash2 = cash2;
                totalcheque2 = cheque2;
                totalonline2 = online2;
                totaldd2 = dd2;
                totalcard2 = card2;

                sb.Append("<tr>");
                sb.Append("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                sb.Append("<td  colspan='2'  style='text-align:right;'>" + totalcash2 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcheque2 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totaldd2 + "</td>");
                sb.Append("<td  colspan='2'  style='text-align:right;'>" + totalcard2 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalonline2 + "</td>");
               
                sb.Append("<td  style='text-align:center;'>" + totaltotalamount2 + "</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td colspan='14' style='height:25px;'></td></tr>");
            }
            if (dt3.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'  colspan='14'><b>PRIMARY</b></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'><b>Sr.No</b></td>");
                sb.Append("<td style='text-align:center;'><b>Date</b></td>");
                sb.Append("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque</b></td>");
                
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Pay Order</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Card</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>");

                decimal total3 = 0, cheque3 = 0, online3 = 0, cash3 = 0, dd3=0, card3=0;
                decimal totaltotal3 = 0, totalcash3 = 0, totalcheque3 = 0, totalonline3 = 0, totaldd3=0, totalcard3=0, totaltotalamount3 = 0;
                foreach (DataRow dr3 in dt3.Rows)
                {

                    sb.Append("<tr><td  style='text-align:center;'>" + count3 + "</td>");
                    sb.Append("<td  style='text-align:center;'>" + Convert.ToString(dr3["date"]) + "</td>");
                    sb.Append("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["cash"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["cheque"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["PayOrder"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["card"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["online"]) + "</td>");

                    cash3 += Convert.ToDecimal(dr3["cash"]);
                    cheque3 += Convert.ToDecimal(dr3["cheque"]);
                    online3 += Convert.ToDecimal(dr3["online"]);
                    dd3 += Convert.ToDecimal(dr3["PayOrder"]);
                    card3 += Convert.ToDecimal(dr3["card"]);
                    total3 = Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) + Convert.ToDecimal(dr3["online"])
                         + Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["card"]);

                    sb.Append("<td  style='text-align:right;'>" + Convert.ToDecimal(total3) + "</td>");
                    totaltotal3 += Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) + Convert.ToDecimal(dr3["online"])
                         + Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["card"]);
                    sb.Append("</tr>");
                    count3++;
                }
                totaltotalamount3 = totaltotal3;
                totalcash3 = cash3;
                totalcheque3 = cheque3;
                totalonline3 = online3;
                totaldd3 = dd3;
                totalcard3 = card3;
                sb.Append("<tr>");
                sb.Append("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                sb.Append("<td   colspan='2' style='text-align:center;'>" + totalcash3 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcheque3 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totaldd3 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcard3 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalonline3 + "</td>");
               
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totaltotalamount3 + "</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td colspan='14'  style='height:25px;'></td></tr>");
            }

            if (dt4.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'  colspan='14'><b>SECONDARY</b></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'><b>Sr.No</b></td>");
                sb.Append("<td style='text-align:center;'><b>Date</b></td>");
                sb.Append("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Pay Order</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Card</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>"); 
                
                decimal total4 = 0, cheque4 = 0, cash4 = 0, online4 = 0, dd4 = 0, card4 = 0;
                decimal totaltotal4 = 0, totalcash4 = 0, totalcheque4 = 0, totaltotalamount4 = 0, totalonline5 = 0, totaldd4=0, totalcard4=0;
                foreach (DataRow dr4 in dt4.Rows)
                {

                    sb.Append("<tr><td  style='text-align:center;'>" + count4 + "</td>");
                    sb.Append("<td  style='text-align:center;'>" + Convert.ToString(dr4["date"]) + "</td>");
                    sb.Append("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["cash"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["cheque"]) + "</td>");
                    sb.Append("<td  colspan='2'  style='text-align:right;'>" + Convert.ToString(dr4["PayOrder"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["card"]) + "</td>");
                    sb.Append("<td  colspan='2'  style='text-align:right;'>" + Convert.ToString(dr4["online"]) + "</td>");

                    cash4 += Convert.ToDecimal(dr4["cash"]);
                    cheque4 += Convert.ToDecimal(dr4["cheque"]);
                    online4 += Convert.ToDecimal(dr4["online"]);
                    dd4 += Convert.ToDecimal(dr4["PayOrder"]);
                    card4 += Convert.ToDecimal(dr4["card"]);

                    total4 = Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) + Convert.ToDecimal(dr4["online"])
                         + Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["card"]);

                    sb.Append("<td  style='text-align:right;'>" + Convert.ToDecimal(total4) + "</td>");
                    totaltotal4 += Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) + Convert.ToDecimal(dr4["online"])
                         + Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["card"]);
                    sb.Append("</tr>");
                    count4++;
                }
                totaltotalamount4 = totaltotal4;
                totalcash4 = cash4;
                totalcheque4 = cheque4;
                totalonline5 = online4;
                totaldd4 = dd4;
                totalcard4 = card4;

                sb.Append("<tr>");
                sb.Append("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcash4 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcheque4 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totaldd4 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcard4 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalonline5 + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totaltotalamount4 + "</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td colspan='14'  style='height:25px;'></td></tr>");
            }
            if (dt1.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center' colspan='14'><b>JR. COLLEGE</b></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'><b>Sr.No</b></td>");
                sb.Append("<td style='text-align:center;'><b>Date</b></td>");
                sb.Append("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Pay Order</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Card</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>"); 
                
                decimal total1 = 0, cheque1 = 0, ONLINE1 = 0, cash1 = 0, DD1 = 0, Card1 = 0;
                decimal totaltotal = 0, totalcash = 0, totalcheque = 0, totalonline = 0, totaldd = 0, totalcard = 0, totaltotalamount = 0;
                foreach (DataRow dr1 in dt1.Rows)
                {

                    sb.Append("<tr><td style='text-align:center;'>" + count1 + "</td>");
                    sb.Append("<td style='text-align:center;'>" + Convert.ToString(dr1["date"]) + "</td>");
                    sb.Append("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["cash"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["cheque"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["PayOrder"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["card"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["online"]) + "</td>");

                    cash1 += Convert.ToDecimal(dr1["cash"]);
                    cheque1 += Convert.ToDecimal(dr1["cheque"]);
                    ONLINE1 += Convert.ToDecimal(dr1["online"]);
                    DD1 += Convert.ToDecimal(dr1["PayOrder"]);
                    Card1 += Convert.ToDecimal(dr1["card"]);

                    total1 = Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) + Convert.ToDecimal(dr1["online"])
                         + Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["card"]);

                    sb.Append("<td style='text-align:right;'>" + Convert.ToDecimal(total1) + "</td>");
                    totaltotal += Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) + Convert.ToDecimal(dr1["online"])
                         + Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["card"]);
                    sb.Append("</tr>");
                    count1++;
                }
                totaltotalamount = totaltotal;
                totalcash = cash1;
                totalcheque = cheque1;
                totalonline = ONLINE1;
                totaldd = DD1;
                totalcard = Card1;

                sb.Append("<tr>");
                sb.Append("<td colspan='2' style='text-align:center;'><b>TOTAL</b></td>");
                sb.Append("<td  colspan='2'  style='text-align:right;'>" + totalcash + "</td>");
                sb.Append("<td   colspan='2' style='text-align:right;'>" + totalcheque + "</td>");
                sb.Append("<td  colspan='2'  style='text-align:right;'>" + totaldd + "</td>");
                sb.Append("<td  colspan='2'  style='text-align:right;'>" + totalcard + "</td>");
                sb.Append("<td  colspan='2'  style='text-align:right;'>" + totalonline + "</td>");
                sb.Append("<td   colspan='2' style='text-align:center;'>" + totaltotalamount + "</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td colspan='14' style='height:25px;' ></td></tr>");
            }
            if (dt5.Rows.Count > 0)
            {
                decimal total5 = 0, cheque5 = 0, online5 = 0, cash5 = 0, dd5=0, card5=0;
                decimal totaltotal5 = 0, totalcash5 = 0, totalcheque5 = 0, totalonline6 = 0, totaldd5=0, totalcard5=0, totaltotalamount5 = 0;
        
                foreach (DataRow dr5 in dt5.Rows)
                {

                    cash5 += Convert.ToDecimal(dr5["cash"]);
                    cheque5 += Convert.ToDecimal(dr5["cheque"]);
                    online5 += Convert.ToDecimal(dr5["online"]);
                    dd5 += Convert.ToDecimal(dr5["PayOrder"]);
                    card5 += Convert.ToDecimal(dr5["card"]);

                    totaltotal5 += Convert.ToDecimal(dr5["cash"]) + Convert.ToDecimal(dr5["cheque"]) + Convert.ToDecimal(dr5["online"])
                         + Convert.ToDecimal(dr5["PayOrder"]) + Convert.ToDecimal(dr5["card"]);
                }
                totaltotalamount5 = totaltotal5;
                totalcash5 = cash5;
                totalcheque5 = cheque5;
                totalonline6 = online5;
                totaldd5 = dd5;
                totalcard5 = card5;

                sb.Append("<tr>");
                sb.Append("<td colspan='14' style='text-align:center;'><b>TOTAL</b></td></tr>");
                sb.Append("<td style='text-align:right'><b> CASH</b>&nbsp;</td>");
                sb.Append("<td style='text-align:left'>"+totalcash5+"</td>");
                sb.Append("<td style='text-align:right'><b> CHEQUE</b>&nbsp;</td>");
                sb.Append("<td style='text-align:left'>" + totalcheque5 + "</td>");
                
                sb.Append("<td style='text-align:right'><b> Pay Order</b>&nbsp;</td>");
                sb.Append("<td style='text-align:left'>" + totaldd5 + "</td>");
                sb.Append("<td style='text-align:right'><b> CARD</b>&nbsp;</td>");
                sb.Append("<td style='text-align:left'>" + totalcard5 + "</td>");
                sb.Append("<td style='text-align:right'><b> ONLINE</b>&nbsp;</td>");
                sb.Append("<td style='text-align:left'>" + totalonline6 + "</td>");
                sb.Append("<td colspan='4' style='text-align:right'><b> TOTAL</b>&emsp;" + totaltotalamount5 + "</td>");
                

            }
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
   public static List<BusinessEntities> getfinal(string batchcode, string ClassID, string Division, string MonthFrom, string MonthTo)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission5 = new DataTable();
        DataTable dtnew = new DataTable();
        DataTable datafinal = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0;  decimal DD = 0; decimal Card = 0; 
        decimal online = 0;
        decimal cashfee = 0;
        decimal chequefee = 0;
        decimal onlinefee = 0;
        string condition = "", condition1 = "", condition3 = "", condition4 = "";
        try
        {

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and a.Batch_Code='" + batchcode + "'";
                condition += "and a.Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy" && ClassID.ToLower() != "undefined")
            {
                condition1 += "and a.class_name='" + ClassID + "'";
                condition += "and a.class_id='" + ClassID + "'";
            }

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition3 += "and Batch_Code='" + batchcode + "'";
                condition4 += "and Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy" && ClassID.ToLower() != "undefined")
            {
                condition3 += "and class_name='" + ClassID + "'";
                condition4 += "and class_id='" + ClassID + "'";
            }

          //  DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblusermaster  where userid=1"));
            DataTable dtyear = op.GetTable4Command(string.Format(@"select acadmicyear from tblcompanymaster  where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string startyear = Convert.ToString(dtyear.Rows[0]["acadmicyear"]);
            string[] arrayyear = startyear.Split('-');
            string year1 = arrayyear[0];
            string year2 = arrayyear[1];

            string acadmic_year1 = "";
            string acadmic_year2 = "";

            if (Convert.ToDecimal(MonthFrom) >= 6 && Convert.ToDecimal(MonthFrom) <= 12)
            {
                acadmic_year1 = year1;
            }

            if (Convert.ToDecimal(MonthFrom) >= 1 && Convert.ToDecimal(MonthFrom) <= 5)
            {
                acadmic_year1 = year2;
            }

            if (Convert.ToDecimal(MonthTo) >= 6 && Convert.ToDecimal(MonthTo) <= 12)
            {
                acadmic_year2 = year1;
            }

            if (Convert.ToDecimal(MonthTo) >= 1 && Convert.ToDecimal(MonthTo) <= 5)
            {
                acadmic_year2 = year2;
            }


            string selectstatement = string.Format(@"select  distinct month, year from 
(
select  datepart(month,convert(datetime, cast(a.admission_date as varchar),103)) month,
datepart(year,convert(datetime, cast(a.admission_date as varchar),103))  year
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division  
and format(a.admission_date,'yyyy/MM')>='{0}/{2}' 
and format(a.admission_date,'yyyy/MM')<='{1}/{3}' {4}
union all
select datepart(month,convert(datetime, cast(a.created_on as varchar),103)) month,
datepart(year,convert(datetime, cast(a.created_on as varchar),103)) year
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 
and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year 
and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
and format(a.created_on,'yyyy/MM')>='{0}/{2}' 
and format(a.created_on,'yyyy/MM')<='{1}/{3}' {5}
 )as tbmonth 
", acadmic_year1, acadmic_year2, MonthFrom, MonthTo, condition1, condition);



            dtadmission5 = op.GetTable4Command(selectstatement);

            if (dtadmission5.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Month"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("Total"),
                        new DataColumn("online"),
                        new DataColumn("PayOrder"),
                        new DataColumn("Card"),
                        new DataColumn("year")
                    
                    });


                foreach (DataRow row in dtadmission5.Rows)
                {
                    decimal cashadmission = 0;
                    decimal chequeadmission = 0;
                    decimal onlineadmission = 0;
                    decimal DDadmission = 0;
                    decimal Cardadmission = 0;

                    sql = string.Format(@"select datepart(month,convert(datetime, cast(admission_date as varchar),103)) Month,  
datepart(year,convert(datetime, cast(admission_date as varchar),103)) year, 
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1 
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} {2})as 'cash',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} {2} )as'cheque',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3  
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} {2} ) as'online',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4   
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} {2} ) as'PayOrder',
(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5   
and  datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1} {2} ) as'Card'
from tbladmissionfeemaster where    
 datepart(month,convert(datetime, cast(admission_date as varchar),103))={0}
and datepart(year,convert(datetime, cast(admission_date as varchar),103))={1}  {2}
union
select datepart(month,convert(datetime, cast(created_on as varchar),103)) Month,  
datepart(year,convert(datetime, cast(created_on as varchar),103)) year, 
(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1   
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}   {3})as 'cash',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {3})as'cheque' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3  
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {3}) as'online',
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4  
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {3}) as'PayOrder' ,
(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5 
and  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1}  {3}) as'Card' 
from tblfeemaster where  datepart(month,convert(datetime, cast(created_on as varchar),103))={0}
and datepart(year,convert(datetime, cast(created_on as varchar),103))={1} {3}  group by created_on", row["month"], row["year"], condition3, condition4);

                    datafinal = op.GetTable4Command(sql);
                    if (datafinal.Rows.Count > 0)
                    {
                        // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque");   //, "total");
                        // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque","total");
                        // HttpContext.Current.Session["dt4"] = data14;
                        BusinessEntities bussiness = null;

                        DataRow rw = dtnew.NewRow();
                        rw[1] = "0"; rw[2] = "0"; rw[0] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0"; rw[7] = "0";
                        foreach (DataRow dr1 in datafinal.Rows)
                        {
                            string Monthname = "";
                            if (Convert.ToString(dr1["month"]) == "1")
                            {
                                Monthname = "JANUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "2")
                            {
                                Monthname = "FEBRUARY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "3")
                            {
                                Monthname = "MARCH";
                            }
                            else if (Convert.ToString(dr1["month"]) == "4")
                            {
                                Monthname = "APRIL";
                            }
                            else if (Convert.ToString(dr1["month"]) == "5")
                            {
                                Monthname = "MAY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "6")
                            {
                                Monthname = "JUNE";
                            }
                            else if (Convert.ToString(dr1["month"]) == "7")
                            {
                                Monthname = "JULY";
                            }
                            else if (Convert.ToString(dr1["month"]) == "8")
                            {
                                Monthname = "AUGUST";
                            }
                            else if (Convert.ToString(dr1["month"]) == "9")
                            {
                                Monthname = "SEPTEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "10")
                            {
                                Monthname = "OCTOBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "11")
                            {
                                Monthname = "NOVEMBER";
                            }
                            else if (Convert.ToString(dr1["month"]) == "12")
                            {
                                Monthname = "DECEMBER";
                            }

                            rw[0] = Monthname;

                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["Card"]);

                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[4] = onlineadmission;
                            rw[5] = DDadmission;
                            rw[6] = Cardadmission;

                            rw[7] = Convert.ToDecimal(dr1["year"]);


                        }
                        dtnew.Rows.Add(rw);
                    }

                }
            }
            HttpContext.Current.Session["dttotal"] = null;
            HttpContext.Current.Session["dttotal"] = dtnew;
            if (dtnew.Rows.Count > 0)
            {
                decimal total = 0;
                foreach (DataRow drr in dtnew.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Date = Convert.ToString(drr["Month"]);

                    bs.PassYear = Convert.ToString(drr["year"]);

                    bs.Source = Convert.ToString(drr["Cash"]);
                    cash += Convert.ToDecimal(drr["Cash"]);
                    bs.Total_Month_Fee = cash;

                    bs.Code = Convert.ToString(drr["online"]);
                    online += Convert.ToDecimal(drr["online"]);
                    bs.GrandAdmission = online;

                    bs.Destination = Convert.ToString(drr["Cheque"]);
                    cheque += Convert.ToDecimal(drr["Cheque"]);
                    bs.TotalNoofMonth = cheque;

                    bs.ExamType = Convert.ToString(drr["PayOrder"]);
                    DD += Convert.ToDecimal(drr["PayOrder"]);
                    bs.GrandExam = DD;

                    bs.DanceType = Convert.ToString(drr["Card"]);
                    Card += Convert.ToDecimal(drr["Card"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["Card"]);
                    bs.TotalFeeNEW = total;
                    ilist.Add(bs);

                }
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    private void normalexcelfilescollectionreport(string MinusColumn)
    {
        try
        {
            Int32 count1 = 1, count2 = 1, count3 = 1, count4 = 1;
            DataTable dt = (DataTable)HttpContext.Current.Session["dttotal"];
          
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
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
            context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "</font></div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;'>");
          //  context.Response.Write("<tr><td colspan='8' ></td></tr>");

            if (dt.Rows.Count > 0)
            {
              //  context.Response.Write("<tr>");
              //  context.Response.Write("<td style='text-align:center' colspan='5'><b>Kinder-Garden Section</b></td></tr>");

                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Month</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Cash</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Cheque</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Pay Oder</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Card</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Online</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Total</b></td></tr>");

                decimal total1 = 0, cheque1 = 0, cash1 = 0, online1 = 0, payorder1 = 0, card1 = 0;
                decimal totaltotal = 0, totalcash = 0, totalcheque = 0,totalpayorder = 0, totalcard = 0, totalonline = 0, totaltotalamount = 0;
                foreach (DataRow dr1 in dt.Rows)
                {

                    context.Response.Write("<tr><td style='text-align:center;'>" + count1 + "</td>");
                    context.Response.Write("<td style='text-align:left;'>" + Convert.ToString(dr1["month"]) + "</td>");
                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToString(dr1["cash"]) + "</td>");
                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToString(dr1["cheque"]) + "</td>");
                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToString(dr1["PayOrder"]) + "</td>");
                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToString(dr1["Card"]) + "</td>");
                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToString(dr1["online"]) + "</td>");

                    cash1 += Convert.ToDecimal(dr1["cash"]);
                    cheque1 += Convert.ToDecimal(dr1["cheque"]);
                    payorder1 += Convert.ToDecimal(dr1["PayOrder"]);
                    card1 += Convert.ToDecimal(dr1["Card"]);
                    online1 += Convert.ToDecimal(dr1["online"]);

                    total1 = Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"])+
                        Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["Card"])+ Convert.ToDecimal(dr1["online"]) ;

                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToDecimal(total1) + "</td>");
                    totaltotal += Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"])+
                        Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["Card"])+ Convert.ToDecimal(dr1["online"]);

                    context.Response.Write("</tr>");
                    count1++;
                }
                totaltotalamount = totaltotal;
                totalcash = cash1;
                totalcheque = cheque1;
                totalpayorder = payorder1;
                totalcard = card1;
                totalonline = online1;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2' style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcash + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcheque + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalpayorder + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcard + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalonline + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totaltotalamount + "</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");

            }
            
            
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            context.Response.Flush();
            context.Response.End();

        }
        catch (Exception ex)
        {

        }
    }

    private void normalexcelfilescollectionreport1(string MinusColumn)
    {
        try
        {
            Int32 count1 = 1, count2 = 1, count3 = 1, count4 = 1;
            
            DataTable dt1 = (DataTable)HttpContext.Current.Session["dtpre"];
            DataTable dt2 = (DataTable)HttpContext.Current.Session["dtpri"];
            DataTable dt3 = (DataTable)HttpContext.Current.Session["dtsec"];
            DataTable dt4 = (DataTable)HttpContext.Current.Session["dtkin"];
            DataTable dt5 = (DataTable)HttpContext.Current.Session["dttotal"];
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
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
            context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "</font></div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;'>");
            context.Response.Write("<tr><td colspan='8' ></td></tr>");

            if (dt1.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center' colspan='8'><b>Pre-Primary Section</b></td></tr>");

                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Month</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cash</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cheque</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Pay Oder</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Card</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Online</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Total</b></td></tr>");

                decimal total1 = 0, cheque1 = 0, cash1 = 0, online1 = 0, payorder1 = 0, card1 = 0;
                decimal totaltotal = 0, totalcash = 0, totalcheque = 0, totalpayorder = 0, totalcard = 0, totalonline = 0, totaltotalamount = 0;
                foreach (DataRow dr1 in dt1.Rows)
                {

                    context.Response.Write("<tr><td style='text-align:center; width:10%;'>" + count1 + "</td>");
                    context.Response.Write("<td style='text-align:left; width:20%;'>" + Convert.ToString(dr1["month"]) + "-" + Convert.ToString(dr1["year"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr1["cash"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr1["cheque"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr1["PayOrder"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr1["Card"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:20%;'>" + Convert.ToString(dr1["online"]) + "</td>");

                    cash1 += Convert.ToDecimal(dr1["cash"]);
                    cheque1 += Convert.ToDecimal(dr1["cheque"]);
                    payorder1 += Convert.ToDecimal(dr1["PayOrder"]);
                    card1 += Convert.ToDecimal(dr1["Card"]);
                    online1 += Convert.ToDecimal(dr1["online"]);

                    total1 = Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) +
                        Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["Card"]) + Convert.ToDecimal(dr1["online"]);

                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToDecimal(total1) + "</td>");
                    totaltotal += Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) +
                        Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["Card"]) + Convert.ToDecimal(dr1["online"]);

                    context.Response.Write("</tr>");
                    count1++;
                }

                totaltotalamount = totaltotal;
                totalcash = cash1;
                totalcheque = cheque1;
                totalpayorder = payorder1;
                totalcard = card1;
                totalonline = online1;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2' style='text-align:center; width:10%;'><b>TOTAL</b></td>");
                context.Response.Write("<td  style='text-align:right; width:20%;'><b>" + totalcash + "</b></td>");
                context.Response.Write("<td  style='text-align:right; width:10%;'><b>" + totalcheque + "</b></td>");
                context.Response.Write("<td  style='text-align:right; width:10%;'><b>" + totalpayorder + "</b></td>");
                context.Response.Write("<td  style='text-align:right; width:10%;'><b>" + totalcard + "</b></td>");
                context.Response.Write("<td  style='text-align:right; width:10%;'><b>" + totalonline + "</b></td>");
                context.Response.Write("<td  style='text-align:right; width:20%;'><b>" + totaltotalamount + "</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");
                context.Response.Write("<tr><td  colspan='8'></td></tr>");

            }
            if (dt2.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center'  colspan='8'><b>Primary Section</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Month</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cash</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cheque</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Pay Oder</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Card</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Online</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Total</b></td></tr>");

                decimal total2 = 0, cheque2 = 0, cash2 = 0, online2 = 0, payorder2 = 0, card2 = 0;
                decimal totaltotal2 = 0, totalcash2 = 0, totalcheque2 = 0, totalpayorder2 = 0, totalcard2 = 0, totalonline2 = 0, totaltotalamount2 = 0;
                foreach (DataRow dr2 in dt2.Rows)
                {

                    context.Response.Write("<tr><td style='text-align:center; width:10%;'>" + count2 + "</td>");
                    context.Response.Write("<td style='text-align:left; width:20%;'>" + Convert.ToString(dr2["month"]) + "-" + Convert.ToString(dr2["year"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr2["cash"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr2["cheque"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr2["PayOrder"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr2["Card"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:20%;'>" + Convert.ToString(dr2["online"]) + "</td>");

                    cash2 += Convert.ToDecimal(dr2["cash"]);
                    cheque2 += Convert.ToDecimal(dr2["cheque"]);
                    payorder2 += Convert.ToDecimal(dr2["PayOrder"]);
                    card2 += Convert.ToDecimal(dr2["Card"]);
                    online2 += Convert.ToDecimal(dr2["online"]);

                    total2 = Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) +
                        Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["Card"]) + Convert.ToDecimal(dr2["online"]);

                    context.Response.Write("<td style='text-align:right;'>" + Convert.ToDecimal(total2) + "</td>");
                    totaltotal2 += Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) +
                        Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["Card"]) + Convert.ToDecimal(dr2["online"]);
                    context.Response.Write("</tr>");
                    count2++;
                }
                totaltotalamount2 = totaltotal2;
                totalcash2 = cash2;
                totalcheque2 = cheque2;

                totaltotalamount2 = totaltotal2;
                totalcash2 = cash2;
                totalcheque2 = cheque2;
                totalpayorder2 = payorder2;
                totalcard2 = card2;
                totalonline2 = online2;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcash2 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcheque2 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalpayorder2 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcard2 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalonline2 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totaltotalamount2 + "</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("</br>");
                context.Response.Write("<tr><td colspan='8'></td></tr>");
            }
            if (dt3.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center'  colspan='8'><b>Secondary Section</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Month</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cash</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cheque</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Pay Oder</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Card</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Online</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Total</b></td></tr>");

                decimal total3 = 0, cheque3 = 0, cash3 = 0, online3 = 0, payorder3 = 0, card3 = 0;
                decimal totaltotal3 = 0, totalcash3 = 0, totalcheque3 = 0, totalpayorder3 = 0, totalcard3 = 0, totalonline3 = 0, totaltotalamount3 = 0;

                foreach (DataRow dr3 in dt3.Rows)
                {

                    context.Response.Write("<tr><td  style='text-align:center; width:10%;'>" + count3 + "</td>");
                    context.Response.Write("<td style='text-align:left; width:20%;'>" + Convert.ToString(dr3["month"]) + "-" + Convert.ToString(dr3["year"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr3["cash"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr3["cheque"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr3["PayOrder"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr3["Card"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:20%;'>" + Convert.ToString(dr3["online"]) + "</td>");

                    cash3 += Convert.ToDecimal(dr3["cash"]);
                    cheque3 += Convert.ToDecimal(dr3["cheque"]);
                    payorder3 += Convert.ToDecimal(dr3["PayOrder"]);
                    card3 += Convert.ToDecimal(dr3["Card"]);
                    online3 += Convert.ToDecimal(dr3["online"]);

                    total3 = Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) +
                        Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["Card"]) + Convert.ToDecimal(dr3["online"]);


                    context.Response.Write("<td  style='text-align:right;'>" + Convert.ToDecimal(total3) + "</td>");
                    totaltotal3 += Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) +
                        Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["Card"]) + Convert.ToDecimal(dr3["online"]);

                    context.Response.Write("</tr>");
                    count3++;
                }
                totaltotalamount3 = totaltotal3;
                totalcash3 = cash3;
                totalcheque3 = cheque3;

                totaltotalamount3 = totaltotal3;
                totalcash3 = cash3;
                totalcheque3 = cheque3;
                totalpayorder3 = payorder3;
                totalcard3 = card3;
                totalonline3 = online3;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcash3 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcheque3 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalpayorder3 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcard3 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalonline3 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totaltotalamount3 + "</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");
                context.Response.Write("<tr><td colspan='8'></td></tr>");
            }
            if (dt4.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center'  colspan='8'><b>Jr. College Section</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Month</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cash</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Cheque</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Pay Oder</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Card</b></td>");
                context.Response.Write("<td style='text-align:center; width:10%;'><b>Online</b></td>");
                context.Response.Write("<td style='text-align:center; width:20%;'><b>Total</b></td></tr>");

                decimal total4 = 0, cheque4 = 0, cash4 = 0, online4 = 0, payorder4 = 0, card4 = 0;
                decimal totaltotal4 = 0, totalcash4 = 0, totalcheque4 = 0, totalpayorder4 = 0, totalcard4 = 0, totalonline4 = 0, totaltotalamount4 = 0;
                
                foreach (DataRow dr4 in dt4.Rows)
                {

                    context.Response.Write("<tr><td  style='text-align:center; width:10%;'>" + count4 + "</td>");
                    context.Response.Write("<td style='text-align:left; width:20%;'>" + Convert.ToString(dr4["month"]) + "-" + Convert.ToString(dr4["year"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr4["cash"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr4["cheque"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr4["PayOrder"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:10%;'>" + Convert.ToString(dr4["Card"]) + "</td>");
                    context.Response.Write("<td style='text-align:right; width:20%;'>" + Convert.ToString(dr4["online"]) + "</td>");

                    cash4 += Convert.ToDecimal(dr4["cash"]);
                    cheque4 += Convert.ToDecimal(dr4["cheque"]);
                    payorder4 += Convert.ToDecimal(dr4["PayOrder"]);
                    card4 += Convert.ToDecimal(dr4["Card"]);
                    online4 += Convert.ToDecimal(dr4["online"]);

                    total4 = Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) +
                        Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["Card"]) + Convert.ToDecimal(dr4["online"]);


                    context.Response.Write("<td  style='text-align:right;'>" + Convert.ToDecimal(total4) + "</td>");

                    totaltotal4 += Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) +
                        Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["Card"]) + Convert.ToDecimal(dr4["online"]);


                    context.Response.Write("</tr>");
                    count4++;
                }

                totaltotalamount4 = totaltotal4;
                totalcash4 = cash4;
                totalcheque4 = cheque4;
                totalpayorder4 = payorder4;
                totalcard4 = card4;
                totalonline4 = online4;


                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcash4 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcheque4 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalpayorder4 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalcard4 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totalonline4 + "</b></td>");
                context.Response.Write("<td  style='text-align:right;'><b>" + totaltotalamount4 + "</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");
                context.Response.Write("<tr><td colspan='8'></td></tr>");

            }
            if (dt5.Rows.Count > 0)
            {
                decimal total5 = 0, cheque5 = 0, cash5 = 0, online5 = 0, payorder5 = 0, card5 = 0;
                decimal totaltotal5 = 0, totalcash5 = 0, totalcheque5 = 0, totalpayorder5 = 0, totalcard5 = 0, totalonline5 = 0, totaltotalamount5 = 0;
               

                foreach (DataRow dr5 in dt5.Rows)
                {

                    cash5 += Convert.ToDecimal(dr5["cash"]);
                    cheque5 += Convert.ToDecimal(dr5["cheque"]);
                    online5 += Convert.ToDecimal(dr5["online"]);
                    payorder5 += Convert.ToDecimal(dr5["PayOrder"]);
                    card5 += Convert.ToDecimal(dr5["Card"]);
                    totaltotal5 += Convert.ToDecimal(dr5["cash"]) + Convert.ToDecimal(dr5["cheque"]) + Convert.ToDecimal(dr5["online"]) + Convert.ToDecimal(dr5["PayOrder"]) + Convert.ToDecimal(dr5["Card"]);
                }

                totaltotalamount5 = totaltotal5;
                totalcash5 = cash5;
                totalcheque5 = cheque5;
                totalpayorder5 = payorder5;
                totalcard5 = card5;
                totalonline5 = online5;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='8' style='text-align:center;'><b>TOTAL</b></td></tr>");
                context.Response.Write("<td colspan='2' style='text-align:right'><b> CASH: " + totalcash5 + "</b></td>");
                context.Response.Write("<td colspan='2' style='text-align:right'><b> CHEQUE: " + totalcheque5 + "</b></td>");
                context.Response.Write("<td style='text-align:right'><b> PAYORDER: " + totalpayorder5 + "</b></td>");
                context.Response.Write("<td style='text-align:right'><b> CARD: " + totalcard5 + "</b></td>");
                context.Response.Write("<td style='text-align:right'><b> ONLINE: " + totalonline5 + "</b></td>");
                context.Response.Write("<td style='text-align:right'><b> TOTAL: " + totaltotalamount5 + "</b></td>");

            }
            context.Response.Write("</TR>");
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            context.Response.Flush();
            context.Response.End();

        }
        catch (Exception ex)
        {

        }
    }
}
