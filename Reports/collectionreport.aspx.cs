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
using System.Web.Configuration;
using System.Data.SqlClient;


public partial class Reports_collectionreport : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Collection Reports")
        {
            normalexcelfilescollectionreport("0");
        }
    }
    [WebMethod]
   // public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate)
    public static List<BusinessEntities> getpreprimary(string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        DataTable dtnew = new DataTable();
        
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
            //if (batchcode == "3")
            //{
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + "   DATEDIFF(d,convert(varchar,admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,admission_date,101), '" + enddate + "')>=0";
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), ' " + enddate + "')>=0";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            condition1 += "and  (ltrim(rtrim(Batch_Code)) like 'pre%' and batch_code in (" + BatchCodeList + ") )";

            condition += "and  (ltrim(rtrim(Batch_Code)) like 'pre%' and batch_code in ("+ BatchCodeList + ") )";

            //}
            
            string selectstatement = string.Format(@"select convert(varchar,Admission_Date,101)date  
from tbladmissionfeemaster  where  {1}
union
select convert(varchar,created_on,101)date  
from tblfeemaster  where   {2} group by created_on
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition);



            dtadmission1 = op.GetTable4Command(selectstatement);

            if (dtadmission1.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Date"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("online"),
                        new DataColumn("PayOrder"),
                        new DataColumn("UPI")
                        //new DataColumn("Total")
                    
                    });


                foreach (DataRow row in dtadmission1.Rows)
                {
                    decimal cashadmission = 0;
                    decimal chequeadmission = 0;
                    decimal onlineadmission = 0;
                    decimal DDadmission = 0;
                    decimal Cardadmission = 0;
                    #region old
                    //                    sql = string.Format(@"select convert(varchar,admission_date,103)date, 
                    //(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where   paymentmode=1  
                    //and batch_code like'PRE%'  and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'cash',
                    //(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  
                    //and batch_code like'PRE%'  and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'cheque',
                    // (select isnull(sum(fee_paid),0) from tbladmissionfeemaster where   paymentmode=3    
                    // and DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'online',
                    //(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  
                    //and batch_code like'PRE%'  and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'PayOrder',
                    //(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5  
                    //and batch_code like'PRE%'  and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'UPI'
                    //from tbladmissionfeemaster where    DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0
                    //union
                    //select convert(varchar,created_on,103)date, 
                    //(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=1
                    //and batch_code like'PRE%'  and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 ) as 'cash',
                    //(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=2   and batch_code like'PRE%'
                    //and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0) as'cheque',
                    //(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=3   and batch_code like'PRE%'
                    //and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0) as 'online',
                    //(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=4   and batch_code like'PRE%'
                    //and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0) as 'PayOrder',
                    //(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=5   and batch_code like'PRE%'
                    //and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as  'UPI'

                    //from tblfeemaster where
                    // DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 group by created_on", Convert.ToInt32(HttpContext.Current.Session["Year"]), row["date"]);
                    //                    data1 = op.GetTable4Command(sql);
                    #endregion
                    string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
                    SqlCommand di_running = null;
                    SqlDataAdapter da = null;
                    SqlConnection _con = null;
                    DataTable data1 = new DataTable();
                    using (_con = new SqlConnection(heartconnected))
                    {
                        _con.Open();
                        di_running = new SqlCommand("Arvind_GetcollectionfeeForPREprimary", _con);
                        di_running.CommandType = CommandType.StoredProcedure;
                        di_running.Parameters.AddWithValue("@Selected_date", row["date"]);
                        da = new SqlDataAdapter(di_running);
                        da.Fill(data1);
                        _con.Close();
                    }
                    if (data1.Rows.Count > 0)
                    {
                        DataRow rw = dtnew.NewRow();
                        rw[1] = "0"; rw[2] = "0"; rw[3] = "0"; rw[4] = "0"; rw[5] = "0";

                        DataTable data11 = data1.DefaultView.ToTable(true, "Date", "cash", "cheque", "online", "PayOrder", "UPI");   //, "total");
                        HttpContext.Current.Session["dt1"] = data11;
                        BusinessEntities bussiness = null;
                        foreach (DataRow dr1 in data1.Rows)
                        {
                            rw[0] = Convert.ToString(dr1["date"]);
                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["UPI"]);
                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[3] = onlineadmission;
                            rw[4] = DDadmission;
                            rw[5] = Cardadmission;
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
                    bs.Date = Convert.ToString(drr["Date"]);
                    
                      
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

                    bs.DanceType = Convert.ToString(drr["UPI"]);
                    Card += Convert.ToDecimal(drr["UPI"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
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
   public static List<BusinessEntities> getprimary( string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission2 = new DataTable();
        DataTable dtnew = new DataTable();
        //DataTable data2 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0;
        decimal online = 0; decimal DD = 0; decimal Card = 0;
     
        decimal cashfee = 0;
        decimal chequefee = 0;
        string condition = "", condition1 = "";
        try
        {
            //if (batchcode == "3")
            //{
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + "   DATEDIFF(d,convert(varchar,admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,admission_date,101), '" + enddate + "')>=0";
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), ' " + enddate + "')>=0";
            }

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            condition1 += "and  (ltrim(rtrim(Batch_Code)) like 'primary%' and batch_code in (" + BatchCodeList + ") )";

            condition += "and  (ltrim(rtrim(Batch_Code)) like 'primary%' and batch_code in (" + BatchCodeList + ") )";
            //}
            
            string selectstatement = string.Format(@"select convert(varchar,Admission_Date,101)date  
from tbladmissionfeemaster  where {1}
union
select convert(varchar,created_on,101)date  
from tblfeemaster  where {2} group by created_on
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition,BatchCodeList);



            dtadmission2 = op.GetTable4Command(selectstatement);

            if (dtadmission2.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Date"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("online"),
                        new DataColumn("PayOrder"),
                        new DataColumn("UPI")
                       //  new DataColumn("Total")
                    
                    });


                foreach (DataRow row in dtadmission2.Rows)
                {
                       decimal cashadmission = 0;
        decimal chequeadmission = 0;
        decimal onlineadmission = 0;
        decimal DDadmission = 0;
        decimal Cardadmission = 0;
        #region
//        sql = string.Format(@"select convert(varchar,admission_date,103)date, 
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1   and batch_code='primary'  
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'cash',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'cheque',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3 and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0) as'online',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0) as'PayOrder',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5 and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0) as'UPI'
//from tbladmissionfeemaster where    
//DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0
//union
//select convert(varchar,created_on,103)date, 
//(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1   
//and batch_code='primary'  and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 )as 'cash',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'cheque' ,
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3   and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0) as'online',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4   and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0) as'PayOrder' ,
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5   and batch_code='primary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0) as'UPI' 
//from tblfeemaster where    DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 group by created_on", Convert.ToInt32(HttpContext.Current.Session["Year"]), row["date"]);
//                    data2 = op.GetTable4Command(sql);
        #endregion
                    string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
                    SqlCommand di_running = null;
                    SqlDataAdapter da = null;
                    SqlConnection _con = null;
                    DataTable data2 = new DataTable();
                    using (_con = new SqlConnection(heartconnected))
                    {
                        _con.Open();
                        di_running = new SqlCommand("Arvind_GetcollectionfeeForprimary", _con);
                        di_running.CommandType = CommandType.StoredProcedure;
                        di_running.Parameters.AddWithValue("@Selected_date", row["date"]);
                        da = new SqlDataAdapter(di_running);
                        da.Fill(data2);
                        _con.Close();
                    }
                    if (data2.Rows.Count > 0)
                    {
                        DataRow rw = dtnew.NewRow();
                        rw[0] = "0"; rw[1] = "0"; rw[2] = "0"; rw[3] = "0"; rw[4] = "0"; rw[5] = "0";
                        DataTable data12 = data2.DefaultView.ToTable(true, "Date", "cash", "cheque", "online", "PayOrder", "UPI");// , "total");
                        HttpContext.Current.Session["dt2"] = data12;
                        BusinessEntities bussiness = null;
                        foreach (DataRow dr1 in data2.Rows)
                        {
                            rw[0] = Convert.ToString(dr1["date"]);
                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["UPI"]);
                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[3] = onlineadmission;
                            rw[4] = DDadmission;
                            rw[5] = Cardadmission;

                           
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
                    bs.Date = Convert.ToString(drr["Date"]);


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

                    bs.DanceType = Convert.ToString(drr["UPI"]);
                    Card += Convert.ToDecimal(drr["UPI"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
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
       public static List<BusinessEntities> getsecondary(string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission3 = new DataTable();
        DataTable dtnew = new DataTable();
        //DataTable data3 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0;
        decimal online = 0; decimal DD = 0; decimal Card = 0;
      
        decimal cashfee = 0;
        decimal chequefee = 0;
        string condition = "", condition1 = "";
        try
        {
            //if (batchcode == "3")
            //{
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + "   DATEDIFF(d,convert(varchar,admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,admission_date,101), '" + enddate + "')>=0";
                    condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), ' " + enddate + "')>=0";
                }

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            condition1 += "and  (ltrim(rtrim(Batch_Code)) like 'sec%' and batch_code in (" + BatchCodeList + ") )";

            condition += "and  (ltrim(rtrim(Batch_Code)) like 'sec%' and batch_code in (" + BatchCodeList + ") )";
            
            //}

            string selectstatement = string.Format(@"select convert(varchar,Admission_Date,101)date  
from tbladmissionfeemaster  where {1}
union
select convert(varchar,created_on,101)date  
from tblfeemaster  where {2} group by created_on
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition,BatchCodeList);



        dtadmission3 = op.GetTable4Command(selectstatement);

        if (dtadmission3.Rows.Count > 0)
        {
           
            dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Date"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                         new DataColumn("online"),
                          new DataColumn("PayOrder"),
                         new DataColumn("UPI")
                         //new DataColumn("Total")
                    
                    });


            foreach (DataRow row in dtadmission3.Rows)
            {
                decimal cashadmission = 0;
                decimal chequeadmission = 0;
                decimal onlineadmission = 0;
                decimal DDadmission = 0;
                decimal Cardadmission = 0;
                #region old
                //                sql = string.Format(@"select convert(varchar,admission_date,103)date, 
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where 
//paymentmode=1     and batch_code='secondary'  and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'cash',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where   paymentmode=2    and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'cheque',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where   paymentmode=3  and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'online',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where   paymentmode=4    and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'PayOrder',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where   paymentmode=5  and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'UPI'
//
//from tbladmissionfeemaster where   
//DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0
//union
//select convert(varchar,created_on,103)date, 
//(select isnull(sum(receipt_amount),0) from tblfeemaster where    paymentmode=1  
//and batch_code='secondary'  and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 )as 'cash',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2     and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'cheque',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3    and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'online',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4     and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'PayOrder',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5    and batch_code='secondary' 
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'UPI'
//
//from tblfeemaster where    DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 
//group by created_on", Convert.ToInt32(HttpContext.Current.Session["Year"]), row["date"]);
                //                data3 = op.GetTable4Command(sql);
                #endregion

                string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
                SqlCommand di_running = null;
                SqlDataAdapter da = null;
                SqlConnection _con = null;
                DataTable data3 = new DataTable();
                using (_con = new SqlConnection(heartconnected))
                {
                    _con.Open();
                    di_running = new SqlCommand("Arvind_GetcollectionfeeForSECONDARY", _con);
                    di_running.CommandType = CommandType.StoredProcedure;
                    di_running.Parameters.AddWithValue("@Selected_date", row["date"]);
                    da = new SqlDataAdapter(di_running);
                    da.Fill(data3);
                    _con.Close();
                }
                if (data3.Rows.Count > 0)
                {
                    DataRow rw = dtnew.NewRow();
                    rw[1] = "0"; rw[2] = "0"; rw[0] = "0"; rw[3] = "0"; rw[4] = "0"; rw[5] = "0";
                  //  DataTable data13 = data3.DefaultView.ToTable(true, "Date", "cash", "cheque");  // , "total");
                  //  DataTable data13 = data3.DefaultView.ToTable(true, "Date", "cash", "cheque", "total");

                   // HttpContext.Current.Session["dt3"] = data13;
                    BusinessEntities bussiness = null;
                    foreach (DataRow dr1 in data3.Rows)
                    {
                        rw[0] = Convert.ToString(dr1["date"]);
                        cashadmission += Convert.ToDecimal(dr1["cash"]);
                        chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                        onlineadmission += Convert.ToDecimal(dr1["online"]);
                        DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                        Cardadmission += Convert.ToDecimal(dr1["UPI"]);
                        rw[1] = cashadmission;
                        rw[3] = onlineadmission;
                        rw[2] = chequeadmission;
                        rw[4] = DDadmission;
                        rw[5] = Cardadmission;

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
                bs.Date = Convert.ToString(drr["Date"]);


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

                bs.DanceType = Convert.ToString(drr["UPI"]);
                Card += Convert.ToDecimal(drr["UPI"]);
                bs.GrandDance = Card;

                bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                    Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
                total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                    Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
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
    public static List<BusinessEntities> getkinder(string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission4 = new DataTable();
        DataTable dtnew = new DataTable();
        //DataTable data4 = new DataTable();
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0; decimal online = 0; decimal DD = 0; decimal Card = 0;
     
        decimal cashfee = 0;
        decimal chequefee = 0;
        string condition = "", condition1 = "";
        try
        {
            //if (batchcode == "3")
            //{
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + "   DATEDIFF(d,convert(varchar,admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,admission_date,101), '" + enddate + "')>=0";
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), ' " + enddate + "')>=0";
            }
           
            //}
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            condition1 += "and  (ltrim(rtrim(Batch_Code)) like 'jr%' and batch_code in (" + BatchCodeList + ") )";

            condition += "and  (ltrim(rtrim(Batch_Code)) like 'jr%' and batch_code in (" + BatchCodeList + ") )";


            string selectstatement = string.Format(@"select convert(varchar,Admission_Date,101)date  
from tbladmissionfeemaster  where  {1}
union
select convert(varchar,created_on,101)date  
from tblfeemaster  where  {2} group by created_on
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition,BatchCodeList);



            dtadmission4 = op.GetTable4Command(selectstatement);

            if (dtadmission4.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Date"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("Total"),
                         new DataColumn("online"),
                         new DataColumn("PayOrder"),
                         new DataColumn("UPI")
                        
                    
                    });


                foreach (DataRow row in dtadmission4.Rows)
                {
                    decimal cashadmission = 0;
                    decimal chequeadmission = 0;
                    decimal onlineadmission = 0;
                    decimal DDadmission = 0;
                    decimal Cardadmission = 0;
                    #region
                    //                    sql = string.Format(@"select convert(varchar,admission_date,103)date, 
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where 
//   paymentmode=1   and batch_code like'jr%'  and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'cash',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2   and  batch_code like'jr%'   
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'cheque',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3  and  batch_code like'jr%'   
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'online' ,
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and  batch_code like'jr%'   
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'PayOrder',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5  and  batch_code like'jr%'   
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'UPI' 
// 
//from tbladmissionfeemaster where  
//DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0
//union
//select convert(varchar,created_on,103)date, 
//(select isnull(sum(receipt_amount),0) from tblfeemaster where  
// paymentmode=1   and  batch_code like'jr%'   and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 )as 'cash',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=2   and batch_code like'jr%'  
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'cheque',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=3  and batch_code like'jr%'  
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'online',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=4   and batch_code like'jr%'  
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'PayOrder',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=5  and batch_code like'jr%'  
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'UPI'
//
//from tblfeemaster where  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 group by created_on", Convert.ToInt32(HttpContext.Current.Session["Year"]), row["date"]);
                    //                    data4 = op.GetTable4Command(sql);

                    #endregion
                    string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
                    SqlCommand di_running = null;
                    SqlDataAdapter da = null;
                    SqlConnection _con = null;
                    DataTable data4 = new DataTable();
                    using (_con = new SqlConnection(heartconnected))
                    {
                        _con.Open();
                        di_running = new SqlCommand("Arvind_GetcollectionfeeForJR", _con);
                        di_running.CommandType = CommandType.StoredProcedure;
                        di_running.Parameters.AddWithValue("@Selected_date", row["date"]);
                        da = new SqlDataAdapter(di_running);
                        da.Fill(data4);
                        _con.Close();
                    }
                    if (data4.Rows.Count > 0)
                    {
                       // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque");   //, "total");
                       // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque","total");
                       // HttpContext.Current.Session["dt4"] = data14;
                        BusinessEntities bussiness = null;

                        DataRow rw = dtnew.NewRow();
                        rw[1] = "0"; rw[2] = "0"; rw[0] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0";
                        foreach (DataRow dr1 in data4.Rows)
                        {
                            rw[0] = Convert.ToString(dr1["date"]);
                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["UPI"]);

                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[4] = onlineadmission;
                            rw[5] = DDadmission;
                            rw[6] = Cardadmission;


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
                    bs.Date = Convert.ToString(drr["Date"]);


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


                    bs.DanceType = Convert.ToString(drr["UPI"]);
                    Card += Convert.ToDecimal(drr["UPI"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"]) +
                        Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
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
        Reports_collectionreport dr = new Reports_collectionreport();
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
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");
                
                sb.Append("<td  colspan='2' style='text-align:center;display:none;'><b>DD</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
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
                    sb.Append("<td  colspan='2' style='text-align:right;display:none;'>" + Convert.ToString(dr2["PayOrder"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["UPI"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["online"]) + "</td>");

                    cash2 += Convert.ToDecimal(dr2["cash"]);
                    cheque2 += Convert.ToDecimal(dr2["cheque"]);
                    online2 += Convert.ToDecimal(dr2["online"]);
                    dd2 += Convert.ToDecimal(dr2["PayOrder"]);
                    card2 += Convert.ToDecimal(dr2["UPI"]);

                    total2 = Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) + Convert.ToDecimal(dr2["online"])
                         + Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["UPI"]);

                    sb.Append("<td style='text-align:right;'>" + Convert.ToDecimal(total2) + "</td>");
                    totaltotal2 += Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) + Convert.ToDecimal(dr2["online"])
                         + Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["UPI"]);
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
                sb.Append("<td   colspan='2' style='text-align:right;display:none;'>" + totaldd2 + "</td>");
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
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");
                
                sb.Append("<td  colspan='2' style='text-align:center;display:none;'><b>DD</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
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
                    sb.Append("<td   colspan='2' style='text-align:right;display:none;'>" + Convert.ToString(dr3["PayOrder"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["UPI"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["online"]) + "</td>");

                    cash3 += Convert.ToDecimal(dr3["cash"]);
                    cheque3 += Convert.ToDecimal(dr3["cheque"]);
                    online3 += Convert.ToDecimal(dr3["online"]);
                    dd3 += Convert.ToDecimal(dr3["PayOrder"]);
                    card3 += Convert.ToDecimal(dr3["UPI"]);
                    total3 = Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) + Convert.ToDecimal(dr3["online"])
                         + Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["UPI"]);

                    sb.Append("<td  style='text-align:right;'>" + Convert.ToDecimal(total3) + "</td>");
                    totaltotal3 += Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) + Convert.ToDecimal(dr3["online"])
                         + Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["UPI"]);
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
                sb.Append("<td   colspan='2' style='text-align:right;display:none;'>" + totaldd3 + "</td>");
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
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;display:none;'><b>DD</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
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
                    sb.Append("<td  colspan='2'  style='text-align:right;display:none;'>" + Convert.ToString(dr4["PayOrder"]) + "</td>");
                    sb.Append("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["UPI"]) + "</td>");
                    sb.Append("<td  colspan='2'  style='text-align:right;'>" + Convert.ToString(dr4["online"]) + "</td>");

                    cash4 += Convert.ToDecimal(dr4["cash"]);
                    cheque4 += Convert.ToDecimal(dr4["cheque"]);
                    online4 += Convert.ToDecimal(dr4["online"]);
                    dd4 += Convert.ToDecimal(dr4["PayOrder"]);
                    card4 += Convert.ToDecimal(dr4["UPI"]);

                    total4 = Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) + Convert.ToDecimal(dr4["online"])
                         + Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["UPI"]);

                    sb.Append("<td  style='text-align:right;'>" + Convert.ToDecimal(total4) + "</td>");
                    totaltotal4 += Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) + Convert.ToDecimal(dr4["online"])
                         + Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["UPI"]);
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
                sb.Append("<td   colspan='2' style='text-align:right;display:none;'>" + totaldd4 + "</td>");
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
                sb.Append("<td  colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;display:none;'><b>DD</b></td>");
                sb.Append("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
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
                    sb.Append("<td  colspan='2' style='text-align:right;display:none;'>" + Convert.ToString(dr1["PayOrder"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["UPI"]) + "</td>");
                    sb.Append("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["online"]) + "</td>");

                    cash1 += Convert.ToDecimal(dr1["cash"]);
                    cheque1 += Convert.ToDecimal(dr1["cheque"]);
                    ONLINE1 += Convert.ToDecimal(dr1["online"]);
                    DD1 += Convert.ToDecimal(dr1["PayOrder"]);
                    Card1 += Convert.ToDecimal(dr1["UPI"]);

                    total1 = Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) + Convert.ToDecimal(dr1["online"])
                         + Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["UPI"]);

                    sb.Append("<td style='text-align:right;'>" + Convert.ToDecimal(total1) + "</td>");
                    totaltotal += Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) + Convert.ToDecimal(dr1["online"])
                         + Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["UPI"]);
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
                sb.Append("<td  colspan='2'  style='text-align:right;display:none;'>" + totaldd + "</td>");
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
                    card5 += Convert.ToDecimal(dr5["UPI"]);

                    totaltotal5 += Convert.ToDecimal(dr5["cash"]) + Convert.ToDecimal(dr5["cheque"]) + Convert.ToDecimal(dr5["online"])
                         + Convert.ToDecimal(dr5["PayOrder"]) + Convert.ToDecimal(dr5["UPI"]);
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
                
                sb.Append("<td style='text-align:right;display:none;'><b>DD</b>&nbsp;</td>");
                sb.Append("<td style='text-align:left;display:none;'>" + totaldd5 + "</td>");
                sb.Append("<td style='text-align:right'><b> UPI</b>&nbsp;</td>");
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
    public static List<BusinessEntities> getfinal(string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission5 = new DataTable();
        DataTable dtnew = new DataTable();
        
        DateTime dateend = new DateTime();
        decimal cash = 0; decimal cheque = 0;  decimal DD = 0; decimal Card = 0; 
        decimal online = 0;
        decimal cashfee = 0;
        decimal chequefee = 0;
        decimal onlinefee = 0;
        string condition = "", condition1 = "";
        try
        {
            //if (batchcode == "3")
            //{
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + "  DATEDIFF(d,convert(varchar,admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,admission_date,101), '" + enddate + "')>=0";
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), ' " + enddate + "')>=0";
            }



            //}
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string selectstatement = string.Format(@"select convert(varchar,Admission_Date,101)date  
from tbladmissionfeemaster  where  batch_code in ({3}) and {1}
union
select convert(varchar,created_on,101)date  
from tblfeemaster  where  batch_code in ({3}) and {2} group by created_on
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition,BatchCodeList);



            dtadmission5 = op.GetTable4Command(selectstatement);

            if (dtadmission5.Rows.Count > 0)
            {

                dtnew.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("Date"),
                        new DataColumn("Cash"),
                        new DataColumn("Cheque"),
                        new DataColumn("Total"),
                        new DataColumn("online"),
                        new DataColumn("PayOrder"),
                        new DataColumn("UPI")
                        
                    
                    });


                foreach (DataRow row in dtadmission5.Rows)
                {
                    decimal cashadmission = 0;
                    decimal chequeadmission = 0;
                    decimal onlineadmission = 0;
                    decimal DDadmission = 0;
                    decimal Cardadmission = 0;
                    #region//old
//                    sql = string.Format(@"select convert(varchar,admission_date,103)date,
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=1  and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')   
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as 'cash',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=2  and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE') 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'cheque',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=3  and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'online',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=4  and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE') 
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'PayOrder',
//(select isnull(sum(fee_paid),0) from tbladmissionfeemaster where    paymentmode=5 and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0)as'UPI'  
//  
//from tbladmissionfeemaster where    DATEDIFF(d,convert(varchar,admission_date,101),'{1}')=0
//union
//select convert(varchar,created_on,103)date, 
//(select isnull(sum(receipt_amount),0) from tblfeemaster where   paymentmode=1 and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 )as 'cash',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=2 and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'cheque' ,
//(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=3 and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'online',
//(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=4 and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'PayOrder' ,
//(select isnull(sum(receipt_amount),0) from tblfeemaster where  paymentmode=5 and  batch_code in ('PRIMARY','PRE-PRIMARY','SECONDARY','JR.COLLEGE')
//and  DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0)as'UPI'  
//from tblfeemaster where    
//                    DATEDIFF(d,convert(varchar,created_on,101),'{1}')=0 group by created_on", Convert.ToInt32(HttpContext.Current.Session["Year"]), row["date"]);
//                    data4 = op.GetTable4Command(sql);
                    #endregion
                    string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
                    SqlCommand di_running = null;
                    SqlDataAdapter da = null;
                    SqlConnection _con=null;
                    DataTable data4 = new DataTable();
                    List<BusinessEntities> sectionBatchList1 = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                    List<string> batchCodes1 = sectionBatchList1.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();                    
                    string BatchCodeList1 = string.Join(",", batchCodes1);
                    using (_con = new SqlConnection(heartconnected))
                    {
                        _con.Open();                        
                        di_running = new SqlCommand("Arvind_Getcollectionfee", _con);
                        di_running.CommandType = CommandType.StoredProcedure;
                        di_running.Parameters.AddWithValue("@Selected_date", row["date"]);
                        di_running.Parameters.AddWithValue("@Batch_Code", BatchCodeList1);
                        da = new SqlDataAdapter(di_running);
                        da.Fill(data4);
                        _con.Close();
                    }
                 
                    if (data4.Rows.Count > 0)
                    {
                        // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque");   //, "total");
                        // DataTable data14 = data4.DefaultView.ToTable(true, "Date", "cash", "cheque","total");
                        // HttpContext.Current.Session["dt4"] = data14;
                        BusinessEntities bussiness = null;

                        DataRow rw = dtnew.NewRow();
                        rw[1] = "0"; rw[2] = "0"; rw[0] = "0"; rw[4] = "0"; rw[5] = "0"; rw[6] = "0";
                        foreach (DataRow dr1 in data4.Rows)
                        {
                            rw[0] = Convert.ToString(dr1["date"]);
                            cashadmission += Convert.ToDecimal(dr1["cash"]);
                            chequeadmission += Convert.ToDecimal(dr1["cheque"]);
                            onlineadmission += Convert.ToDecimal(dr1["online"]);
                            DDadmission += Convert.ToDecimal(dr1["PayOrder"]);
                            Cardadmission += Convert.ToDecimal(dr1["UPI"]);

                            rw[1] = cashadmission;
                            rw[2] = chequeadmission;
                            rw[4] = onlineadmission;
                            rw[5] = DDadmission;
                            rw[6] = Cardadmission;


                        }
                        dtnew.Rows.Add(rw);
                    }

                }
            }
            HttpContext.Current.Session["dttotal"] = dtnew;
            if (dtnew.Rows.Count > 0)
            {
                decimal total = 0;
                foreach (DataRow drr in dtnew.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Date = Convert.ToString(drr["Date"]);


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

                    bs.DanceType = Convert.ToString(drr["UPI"]);
                    Card += Convert.ToDecimal(drr["UPI"]);
                    bs.GrandDance = Card;

                    bs.TotalBatchFee = Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
                    total += Convert.ToDecimal(drr["Cash"]) + Convert.ToDecimal(drr["Cheque"]) + Convert.ToDecimal(drr["online"])
                        + Convert.ToDecimal(drr["PayOrder"]) + Convert.ToDecimal(drr["UPI"]);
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
            DataTable dt1=(DataTable)HttpContext.Current.Session["dtkin"];
            DataTable dt2 = (DataTable)HttpContext.Current.Session["dtpre"];
            DataTable dt3 = (DataTable)HttpContext.Current.Session["dtpri"];
            DataTable dt4 = (DataTable)HttpContext.Current.Session["dtsec"];
            DataTable dt5 = (DataTable)HttpContext.Current.Session["dttotal"];
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=TotalCollectionReport_" + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            OperationClass operation = new OperationClass();
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
            context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "</font></div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;'>");
            //context.Response.Write("<tr>");
            //context.Response.Write("<td style='text-align:center;'><b>Sr.No</b></td>");
            //context.Response.Write("<td style='text-align:center;'><b>Date</b></td>");
            //context.Response.Write("<td style='text-align:center;'><b>Cash</b></td>");
            //context.Response.Write("<td style='text-align:center;'><b>Cheque</b></td>");
            //context.Response.Write("<td style='text-align:center;'><b>Total</b></td></tr>");
            
            if (dt2.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center'  colspan='14'><b>Pre-Primary Section</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Date</b></td>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>Cash</b></td>");
                context.Response.Write("<td colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");

                //context.Response.Write("<td   colspan='2' style='text-align:center;'><b>DD</b></td>");
                context.Response.Write("<td   colspan='2' style='text-align:center;'><b>UPI</b></td>");
                context.Response.Write("<td   colspan='2' style='text-align:center;'><b>Online</b></td>");
                context.Response.Write("<td   colspan='2' style='text-align:center;'><b>Total</b></td></tr>");

                decimal total2 = 0, cheque2 = 0, cash2 = 0, online2 = 0, dd2 = 0, card2 = 0;
                decimal totaltotal2 = 0, totalcash2 = 0, totalcheque2 = 0, totalonline2 = 0, totaldd2 = 0, totalcard2 = 0, totaltotalamount2 = 0;
                foreach (DataRow dr2 in dt2.Rows)
                {

                    context.Response.Write("<tr><td style='text-align:center;'>" + count2 + "</td>");
                    context.Response.Write("<td style='text-align:center;'>" + Convert.ToString(dr2["date"]) + "</td>");
                    context.Response.Write("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["cash"]) + "</td>");
                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["cheque"]) + "</td>");
                    //context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["PayOrder"]) + "</td>");
                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["UPI"]) + "</td>");
                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr2["online"]) + "</td>");

                    cash2 += Convert.ToDecimal(dr2["cash"]);
                    cheque2 += Convert.ToDecimal(dr2["cheque"]);
                    online2 += Convert.ToDecimal(dr2["online"]);
                    dd2 += Convert.ToDecimal(dr2["PayOrder"]);
                    card2 += Convert.ToDecimal(dr2["UPI"]);

                    total2 = Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) + Convert.ToDecimal(dr2["online"])
                         + Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["UPI"]);

                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToDecimal(total2) + "</td>");
                    totaltotal2 += Convert.ToDecimal(dr2["cash"]) + Convert.ToDecimal(dr2["cheque"]) + Convert.ToDecimal(dr2["online"])
                         + Convert.ToDecimal(dr2["PayOrder"]) + Convert.ToDecimal(dr2["UPI"]);
                    context.Response.Write("</tr>");
                    count2++;
                }
                totaltotalamount2 = totaltotal2;
                totalcash2 = cash2;
                totalcheque2 = cheque2;
                totalcheque2 = cheque2;
                totalonline2 = online2;
                totaldd2 = dd2;
                totalcard2 = card2;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + totalcash2 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcheque2 + "</td>");
                //context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totaldd2 + "</td>");
                context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + totalcard2 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalonline2 + "</td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'>" + totaltotalamount2 + "</td>");
                context.Response.Write("</tr>");
                context.Response.Write("</br>");
            }

            if (dt3.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center'  colspan='14'><b>Primary Section</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Date</b></td>");
                context.Response.Write("<td colspan='2'style='text-align:center;'><b>Cash</b></td>");
                context.Response.Write("<td colspan='2'style='text-align:center;'><b>Cheque/DD</b></td>");

                //context.Response.Write("<td  colspan='2' style='text-align:center;'><b>DD</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>");

                decimal total3 = 0, cheque3 = 0, online3 = 0, cash3 = 0, dd3 = 0, card3 = 0;
                decimal totaltotal3 = 0, totalcash3 = 0, totalcheque3 = 0, totalonline3 = 0, totaldd3 = 0, totalcard3 = 0, totaltotalamount3 = 0;
                foreach (DataRow dr3 in dt3.Rows)
                {

                    context.Response.Write("<tr><td  style='text-align:center;'>" + count3 + "</td>");
                    context.Response.Write("<td  style='text-align:center;'>" + Convert.ToString(dr3["date"]) + "</td>");
                    context.Response.Write("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["cash"]) + "</td>");
                    context.Response.Write("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["cheque"]) + "</td>");
                    //context.Response.Write("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["PayOrder"]) + "</td>");
                    context.Response.Write("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["UPI"]) + "</td>");
                    context.Response.Write("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr3["online"]) + "</td>");

                    cash3 += Convert.ToDecimal(dr3["cash"]);
                    cheque3 += Convert.ToDecimal(dr3["cheque"]);
                    online3 += Convert.ToDecimal(dr3["online"]);
                    dd3 += Convert.ToDecimal(dr3["PayOrder"]);
                    card3 += Convert.ToDecimal(dr3["UPI"]);
                    total3 = Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) + Convert.ToDecimal(dr3["online"])
                         + Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["UPI"]);

                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToDecimal(total3) + "</td>");
                    totaltotal3 += Convert.ToDecimal(dr3["cash"]) + Convert.ToDecimal(dr3["cheque"]) + Convert.ToDecimal(dr3["online"])
                         + Convert.ToDecimal(dr3["PayOrder"]) + Convert.ToDecimal(dr3["UPI"]);
                    context.Response.Write("</tr>");
                    count3++;
                }
                totaltotalamount3 = totaltotal3;
                totalcash3 = cash3;
                totalcheque3 = cheque3;
                totalonline3 = online3;
                totaldd3 = dd3;
                totalcard3 = card3;
                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td   colspan='2' style='text-align:center;'>" + totalcash3 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcheque3 + "</td>");
                //context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totaldd3 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcard3 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalonline3 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:center;'>" + totaltotalamount3 + "</td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");
            }
            if (dt4.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center'  colspan='14'><b>Secondary Section</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Date</b></td>");
                context.Response.Write("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");

                //context.Response.Write("<td  colspan='2' style='text-align:center;'><b>DD</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>");

                decimal total4 = 0, cheque4 = 0, cash4 = 0, online4 = 0, dd4 = 0, card4 = 0;
                decimal totaltotal4 = 0, totalcash4 = 0, totalcheque4 = 0, totaltotalamount4 = 0, totalonline5 = 0, totaldd4 = 0, totalcard4 = 0;
                foreach (DataRow dr4 in dt4.Rows)
                {

                    context.Response.Write("<tr><td  style='text-align:center;'>" + count4 + "</td>");
                    context.Response.Write("<td  style='text-align:center;'>" + Convert.ToString(dr4["date"]) + "</td>");
                    context.Response.Write("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["cash"]) + "</td>");
                    context.Response.Write("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["cheque"]) + "</td>");
                    //context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + Convert.ToString(dr4["PayOrder"]) + "</td>");
                    context.Response.Write("<td   colspan='2' style='text-align:right;'>" + Convert.ToString(dr4["UPI"]) + "</td>");
                    context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + Convert.ToString(dr4["online"]) + "</td>");

                    cash4 += Convert.ToDecimal(dr4["cash"]);
                    cheque4 += Convert.ToDecimal(dr4["cheque"]);
                    online4 += Convert.ToDecimal(dr4["online"]);
                    dd4 += Convert.ToDecimal(dr4["PayOrder"]);
                    card4 += Convert.ToDecimal(dr4["UPI"]);

                    total4 = Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) + Convert.ToDecimal(dr4["online"])
                         + Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["UPI"]);

                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToDecimal(total4) + "</td>");
                    totaltotal4 += Convert.ToDecimal(dr4["cash"]) + Convert.ToDecimal(dr4["cheque"]) + Convert.ToDecimal(dr4["online"])
                         + Convert.ToDecimal(dr4["PayOrder"]) + Convert.ToDecimal(dr4["UPI"]);
                    context.Response.Write("</tr>");
                    count4++;
                }
                totaltotalamount4 = totaltotal4;
                totalcash4 = cash4;
                totalcheque4 = cheque4;
                totalonline5 = online4;
                totaldd4 = dd4;
                totalcard4 = card4;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2'  style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcash4 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcheque4 + "</td>");
                //context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totaldd4 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcard4 + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalonline5 + "</td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'>" + totaltotalamount4 + "</td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");

            }
            if (dt1.Rows.Count > 0)
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center' colspan='14'><b>JR. COLLEGE</b></td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td style='text-align:center;'><b>Sr.No</b></td>");
                context.Response.Write("<td style='text-align:center;'><b>Date</b></td>");
                context.Response.Write("<td colspan='2' style='text-align:center;'><b>Cash</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Cheque/DD</b></td>");

                //context.Response.Write("<td  colspan='2' style='text-align:center;'><b>DD</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>UPI</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Online</b></td>");
                context.Response.Write("<td  colspan='2' style='text-align:center;'><b>Total</b></td></tr>");

                decimal total1 = 0, cheque1 = 0, ONLINE1 = 0, cash1 = 0, DD1 = 0, Card1 = 0;
                decimal totaltotal = 0, totalcash = 0, totalcheque = 0, totalonline = 0, totaldd = 0, totalcard = 0, totaltotalamount = 0;
                foreach (DataRow dr1 in dt1.Rows)
                {

                    context.Response.Write("<tr><td style='text-align:center;'>" + count1 + "</td>");
                    context.Response.Write("<td style='text-align:center;'>" + Convert.ToString(dr1["date"]) + "</td>");
                    context.Response.Write("<td colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["cash"]) + "</td>");
                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["cheque"]) + "</td>");
                    //context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["PayOrder"]) + "</td>");
                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["UPI"]) + "</td>");
                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToString(dr1["online"]) + "</td>");

                    cash1 += Convert.ToDecimal(dr1["cash"]);
                    cheque1 += Convert.ToDecimal(dr1["cheque"]);
                    ONLINE1 += Convert.ToDecimal(dr1["online"]);
                    DD1 += Convert.ToDecimal(dr1["PayOrder"]);
                    Card1 += Convert.ToDecimal(dr1["UPI"]);

                    total1 = Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) + Convert.ToDecimal(dr1["online"])
                         + Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["UPI"]);

                    context.Response.Write("<td  colspan='2' style='text-align:right;'>" + Convert.ToDecimal(total1) + "</td>");
                    totaltotal += Convert.ToDecimal(dr1["cash"]) + Convert.ToDecimal(dr1["cheque"]) + Convert.ToDecimal(dr1["online"])
                         + Convert.ToDecimal(dr1["PayOrder"]) + Convert.ToDecimal(dr1["UPI"]);
                    context.Response.Write("</tr>");
                    count1++;
                }
                totaltotalamount = totaltotal;
                totalcash = cash1;
                totalcheque = cheque1;
                totalonline = ONLINE1;
                totaldd = DD1;
                totalcard = Card1;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='2' style='text-align:center;'><b>TOTAL</b></td>");
                context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + totalcash + "</td>");
                context.Response.Write("<td   colspan='2' style='text-align:right;'>" + totalcheque + "</td>");
                //context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + totaldd + "</td>");
                context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + totalcard + "</td>");
                context.Response.Write("<td  colspan='2'  style='text-align:right;'>" + totalonline + "</td>");
                context.Response.Write("<td   colspan='2'  style='text-align:center;'>" + totaltotalamount + "</td>");
                context.Response.Write("</tr>");
                context.Response.Write("<br/>");

            }
            if (dt5.Rows.Count>0)
            {
                decimal total5 = 0, cheque5 = 0, online5 = 0, cash5 = 0, dd5 = 0, card5 = 0;
                decimal totaltotal5 = 0, totalcash5 = 0, totalcheque5 = 0, totalonline6 = 0, totaldd5 = 0, totalcard5 = 0, totaltotalamount5 = 0;
        
                foreach (DataRow dr5 in dt5.Rows)
                {

                    cash5 += Convert.ToDecimal(dr5["cash"]);
                    cheque5 += Convert.ToDecimal(dr5["cheque"]);
                    online5 += Convert.ToDecimal(dr5["online"]);
                    dd5 += Convert.ToDecimal(dr5["PayOrder"]);
                    card5 += Convert.ToDecimal(dr5["UPI"]);

                    totaltotal5 += Convert.ToDecimal(dr5["cash"]) + Convert.ToDecimal(dr5["cheque"]) + Convert.ToDecimal(dr5["online"])
                         + Convert.ToDecimal(dr5["PayOrder"]) + Convert.ToDecimal(dr5["UPI"]);
                }
                totaltotalamount5 = totaltotal5;
                totalcash5 = cash5;
                totalcheque5 = cheque5;
                totalonline6 = online5;
                totaldd5 = dd5;
                totalcard5 = card5;

                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='14' style='text-align:center;'><b>TOTAL</b></td></tr>");
                context.Response.Write("<td style='text-align:right'><b> CASH</b>&nbsp;</td>");
                context.Response.Write("<td style='text-align:left'>" + totalcash5 + "</td>");
                context.Response.Write("<td style='text-align:right'><b> CHEQUE/DD</b>&nbsp;</td>");
                context.Response.Write("<td style='text-align:left'>" + totalcheque5 + "</td>");

                //context.Response.Write("<td style='text-align:right'><b>DD</b>&nbsp;</td>");
                //context.Response.Write("<td style='text-align:left'>" + totaldd5 + "</td>");
                context.Response.Write("<td style='text-align:right'><b> UPI</b>&nbsp;</td>");
                context.Response.Write("<td style='text-align:left'>" + totalcard5 + "</td>");
                context.Response.Write("<td style='text-align:right'><b> ONLINE</b>&nbsp;</td>");
                context.Response.Write("<td style='text-align:left'>" + totalonline6 + "</td>");
                context.Response.Write("<td colspan='4' style='text-align:right'><b> TOTAL</b>&emsp;" + totaltotalamount5 + "</td>");
                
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
