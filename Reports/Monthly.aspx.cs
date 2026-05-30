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

public partial class Reports_Monthly : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string BatchID = "";
        string years = ""; 
        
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

        if (Request.QueryString["BatchId"] != null)
        {
            BatchID = Request.QueryString["semester"].ToString();
        }
        if (Request.QueryString["years"] != null)
        {
            years = Request.QueryString["years"].ToString();
        }
        if (Request.QueryString["Name"] == "Monthly")
        {
             //  NormalExcelFileMonthly("0");
        }
    }



    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetMonthly(string startdate, string enddate, string batchcode, string ClassID, string Division,string month,string year)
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
            decimal t1 = 0, t2 = 0, t3 = 0, t4 = 0;
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, atotal = 0; 



            //if (startdate != "" && enddate == "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //}
            //if (startdate != "" && enddate != "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");

            //    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("MM/dd/yyyy");

            //    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //}
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and  Batch_Code='" + batchcode + "'";
                condition += "and  Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                //condition1 += "and a.class_name='" + ClassID + "'";
                //condition += "and a.class_id='" + ClassID + "'";
                condition1 += "and class_name='" + ClassID + "'";
                condition += "and class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")    
            {
                //condition1 += "and lower(a.division)='" + Division + "'";
                //condition += "and lower(a.division)='" + Division + "'";
               condition1 += "and lower(division)='" + Division + "'";
               condition += "and lower(division)='" + Division + "'";
            }

            

           // DataTable dty = operation.GetTable4Command(string.Format(@"select companycode from tblcompanymaster where acadmicyear='{0}'",year));
            string selectstatement = "";
            if (batchcode.ToUpper() == "YYY")
            {

 //                selectstatement = string.Format(@"select Convert(varchar,created_on,103),Batch_Code,class_name,division, acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}  {2} and acadmic_year={4}
//       union all
//	   select Convert(varchar,created_on,103),Batch_Code,class_id, division,acadmic_year from tblfeemaster where datepart(MM,created_on)={0}  {3} and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);
           

            }
            else
            {

//                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
//                 where datepart(MM,created_on)={0}  and Batch_Code='{1}'and acadmic_year={4}
//                  union 
//                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
//                  where datepart(MM,created_on)={0}  and Batch_Code='{1}' and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0} and datepart(yy,created_on)={4} and Batch_Code='{1}'
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0} and datepart(yy,created_on)={4} and Batch_Code='{1}'", month, batchcode, condition1, condition,year);
            }


            DataTable dtadmission = operation.GetTable4Command(selectstatement);

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                if (dtadmission.Rows.Count > 0)
                {
                  
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6} ),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}   and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dt = operation.GetTable4Command(termfeeselection);

                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}' and Class_name='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                        string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtbus = operation.GetTable4Command(bus);

                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtcomputer = operation.GetTable4Command(computerfee);
                        DataTable dtstr = new DataTable();
                        dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                        // DataView dvfilter = new DataView(dtadmission);
                        DataTable dttr = new DataTable();
                        DataRow row = dtstr.NewRow();

                        row[1] = dt.Rows[0]["Term"].ToString();
                        row[2] = dtbook.Rows[0]["book_fee"].ToString();
                        row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                        row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                        row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                        row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                        row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                        row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                        dtstr.Rows.Add(row);
                        // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                        //DataTable dtstr = new DataTable();
                        //dtstr.Merge(dt);
                        //dtstr.Merge(dtbook);
                        //dtstr.Merge(dtuniform);
                        //dtstr.Merge(dtotherfeee);
                        //dtstr.Merge(dttutionfee);
                        //dtstr.Merge(dtadmissionfeee);
                        //dtstr.Merge(dtcomputer);
                        //dtstr.Merge(dtbus);
                        //dtstr.AcceptChanges();


                        //HttpContext.Current.Session["dt"] = dt;
                        //HttpContext.Current.Session["dt"] = dtbook;
                        //HttpContext.Current.Session["dt"] = dtuniform;
                        //HttpContext.Current.Session["dt"] = dtotherfeee;
                        //HttpContext.Current.Session["dt"] = dttutionfee;
                        //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                        //HttpContext.Current.Session["dt"] = dtcomputer;
                        HttpContext.Current.Session["dt"] = dtstr;

                        decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                        totaltermfee += termfee;
                        bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                        decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                        totalbookfee += bookfee;
                        bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                        decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                        totaluniformfee += uniformfee;
                        bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                        decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                        totalother += otherfee;
                        bussiness.GrandOther = Convert.ToDecimal(totalother);

                        decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                        totaltutionfee += tutionfee;
                        bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                        decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                        totaladmissionfee += admissionfeeexam;
                        bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                        decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                        totaldance += dance;
                        bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                        decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                        totalbus += ExamFee;
                        bussiness.GrandBus = Convert.ToDecimal(totalbus);

                        decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                        atotal = alltotal;
                        bussiness.alltotal = Convert.ToDecimal(atotal);

                      

                        bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                        bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                        bussiness.TermFee1 = Convert.ToDecimal(termfee);
                        bussiness.bookfees = Convert.ToDecimal(bookfee);
                        bussiness.UniformFee = Convert.ToDecimal(uniformfee); ;
                        bussiness.OtherFee = Convert.ToDecimal(otherfee);

                        bussiness.monthfee = Convert.ToDecimal(tutionfee);
                        bussiness.calenderfee = Convert.ToDecimal(dance);
                        bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
                        ilist.Add(bussiness);


                    }

                }
                
                createHTML_Monthly1("Monthly_RRReport", batchcode, month, Division, ClassID,year);

            }
            else
            {
                if (dtadmission.Rows.Count > 0)
                {
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        //                    string feeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_I) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_II) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_II) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ,
                        //
                        //isnull((select sum(book_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	book_fee,
                        //
                        //isnull((select sum(uniform_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	uniform_fee,
                        //
                        //isnull((select sum(other_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	other_fee,
                        //
                        //isnull((select sum(No_Month_Fees) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	No_Month_Fees,
                        //isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee",dtadmission.Rows[0][z]);


                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dt = operation.GetTable4Command(termfeeselection);

                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                        string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbus = operation.GetTable4Command(bus);

                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where  Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode);
                        DataTable dtcomputer = operation.GetTable4Command(computerfee);
                        DataTable dtstr = new DataTable();
                        dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                        // DataView dvfilter = new DataView(dtadmission);
                        DataTable dttr = new DataTable();
                        DataRow row = dtstr.NewRow();

                        row[1] = dt.Rows[0]["Term"].ToString();
                        row[2] = dtbook.Rows[0]["book_fee"].ToString();
                        row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                        row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                        row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                        row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                        row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                        row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                        dtstr.Rows.Add(row);
                        // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                        //DataTable dtstr = new DataTable();
                        //dtstr.Merge(dt);
                        //dtstr.Merge(dtbook);
                        //dtstr.Merge(dtuniform);
                        //dtstr.Merge(dtotherfeee);
                        //dtstr.Merge(dttutionfee);
                        //dtstr.Merge(dtadmissionfeee);
                        //dtstr.Merge(dtcomputer);
                        //dtstr.Merge(dtbus);
                        //dtstr.AcceptChanges();


                        //HttpContext.Current.Session["dt"] = dt;
                        //HttpContext.Current.Session["dt"] = dtbook;
                        //HttpContext.Current.Session["dt"] = dtuniform;
                        //HttpContext.Current.Session["dt"] = dtotherfeee;
                        //HttpContext.Current.Session["dt"] = dttutionfee;
                        //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                        //HttpContext.Current.Session["dt"] = dtcomputer;
                        HttpContext.Current.Session["dt"] = dtstr;

                        decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                        totaltermfee += termfee;
                        bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                        decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                        totalbookfee += bookfee;
                        bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                        decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                        totaluniformfee += uniformfee;
                        bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                        decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                        totalother += otherfee;
                        bussiness.GrandOther = Convert.ToDecimal(totalother);

                        decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                        totaltutionfee += tutionfee;
                        bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                        decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                        totaladmissionfee += admissionfeeexam;
                        bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                        decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                        totaldance += dance;
                        bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                        decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                        totalbus += ExamFee;
                        bussiness.GrandBus = Convert.ToDecimal(totalbus);

                        decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                        atotal = alltotal;
                        bussiness.alltotal = Convert.ToDecimal(atotal);

                        

                        bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                        bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                        bussiness.TermFee1 = Convert.ToDecimal(termfee);
                        bussiness.bookfees = Convert.ToDecimal(bookfee);
                        bussiness.UniformFee = Convert.ToDecimal(uniformfee); ;
                        bussiness.OtherFee = Convert.ToDecimal(otherfee);

                        bussiness.monthfee = Convert.ToDecimal(tutionfee);
                        bussiness.calenderfee = Convert.ToDecimal(dance);
                        bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
                        ilist.Add(bussiness);


                    }

                }
               
                createHTML_Monthly("Monthly_RRReport", batchcode, month, Division, ClassID);
            }

            
          

          
           

              
            }

    
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

     [WebMethod]
    public static List<BusinessEntities> GetMonthly1(string startdate, string enddate, string batchcode, string ClassID, string Division, string month,string year)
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
            decimal t1 = 0, t2 = 0, t3 = 0, t4 = 0;
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, atotal = 0;



            //if (startdate != "" && enddate == "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //}
            //if (startdate != "" && enddate != "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");

            //    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("MM/dd/yyyy");

            //    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //}
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and  Batch_Code='" + batchcode + "'";
                condition += "and  Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                //condition1 += "and a.class_name='" + ClassID + "'";
                //condition += "and a.class_id='" + ClassID + "'";
                condition1 += "and class_name='" + ClassID + "'";
                condition += "and class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                //condition1 += "and lower(a.division)='" + Division + "'";
                //condition += "and lower(a.division)='" + Division + "'";
                condition1 += "and lower(division)='" + Division + "'";
                condition += "and lower(division)='" + Division + "'";
            }
            string selectstatement = "";
            if (batchcode.ToUpper() == "YYY")
            {

                //                selectstatement = string.Format(@"select Convert(varchar,created_on,103),Batch_Code,class_name,division, acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}  {2} and acadmic_year={4}
                //       union all
                //	   select Convert(varchar,created_on,103),Batch_Code,class_id, division,acadmic_year from tblfeemaster where datepart(MM,created_on)={0}  {3} and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {

                //                selectstatement = string.Format(@"select Convert(varchar,created_on,103),Batch_Code,class_name,division, acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0} 
                // and Batch_Code='{1}'  {2} and acadmic_year={4}
                //       union all
                //	   select Convert(varchar,created_on,103),Batch_Code,class_id, division,acadmic_year from tblfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}' {3}
                //and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0}  and Batch_Code='{1}'and acadmic_year={4}
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0}  and Batch_Code='{1}' and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);
            }


            DataTable dtadmission = operation.GetTable4Command(selectstatement);

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                if (dtadmission.Rows.Count > 0)
                {
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        //                    string feeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_I) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_II) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_II) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ,
                        //
                        //isnull((select sum(book_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	book_fee,
                        //
                        //isnull((select sum(uniform_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	uniform_fee,
                        //
                        //isnull((select sum(other_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	other_fee,
                        //
                        //isnull((select sum(No_Month_Fees) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	No_Month_Fees,
                        //isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee",dtadmission.Rows[0][z]);


                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dt = operation.GetTable4Command(termfeeselection);

                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}' and Class_name='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                        string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbus = operation.GetTable4Command(bus);

                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtcomputer = operation.GetTable4Command(computerfee);
                        DataTable dtstr = new DataTable();
                        dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                        // DataView dvfilter = new DataView(dtadmission);
                        DataTable dttr = new DataTable();
                        DataRow row = dtstr.NewRow();

                        row[1] = dt.Rows[0]["Term"].ToString();
                        row[2] = dtbook.Rows[0]["book_fee"].ToString();
                        row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                        row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                        row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                        row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                        row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                        row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                        dtstr.Rows.Add(row);
                        // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                        //DataTable dtstr = new DataTable();
                        //dtstr.Merge(dt);
                        //dtstr.Merge(dtbook);
                        //dtstr.Merge(dtuniform);
                        //dtstr.Merge(dtotherfeee);
                        //dtstr.Merge(dttutionfee);
                        //dtstr.Merge(dtadmissionfeee);
                        //dtstr.Merge(dtcomputer);
                        //dtstr.Merge(dtbus);
                        //dtstr.AcceptChanges();


                        //HttpContext.Current.Session["dt"] = dt;
                        //HttpContext.Current.Session["dt"] = dtbook;
                        //HttpContext.Current.Session["dt"] = dtuniform;
                        //HttpContext.Current.Session["dt"] = dtotherfeee;
                        //HttpContext.Current.Session["dt"] = dttutionfee;
                        //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                        //HttpContext.Current.Session["dt"] = dtcomputer;
                        HttpContext.Current.Session["dt"] = dtstr;

                        decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                        totaltermfee += termfee;
                        bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                        decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                        totalbookfee += bookfee;
                        bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                        decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                        totaluniformfee += uniformfee;
                        bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                        decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                        totalother += otherfee;
                        bussiness.GrandOther = Convert.ToDecimal(totalother);

                        decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                        totaltutionfee += tutionfee;
                        bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                        decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                        totaladmissionfee += admissionfeeexam;
                        bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                        decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                        totaldance += dance;
                        bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                        decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                        totalbus += ExamFee;
                        bussiness.GrandBus = Convert.ToDecimal(totalbus);

                        decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                        atotal = alltotal;
                        bussiness.alltotal = Convert.ToDecimal(atotal);



                        bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                        bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                        bussiness.TermFee1 = Convert.ToDecimal(termfee);
                        bussiness.bookfees = Convert.ToDecimal(bookfee);
                        bussiness.UniformFee = Convert.ToDecimal(uniformfee); ;
                        bussiness.OtherFee = Convert.ToDecimal(otherfee);

                        bussiness.monthfee = Convert.ToDecimal(tutionfee);
                        bussiness.calenderfee = Convert.ToDecimal(dance);
                        bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
                        ilist.Add(bussiness);


                    }

                }

                createHTML_Monthly1("Monthly_RRReport", batchcode, month, Division, ClassID,year);

            }
            else
            {
                if (dtadmission.Rows.Count > 0)
                {
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        //                    string feeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_I) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_II) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)+
                        //isnull((select sum(term_fee_II) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ,
                        //
                        //isnull((select sum(book_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	book_fee,
                        //
                        //isnull((select sum(uniform_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	uniform_fee,
                        //
                        //isnull((select sum(other_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	other_fee,
                        //
                        //isnull((select sum(No_Month_Fees) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)	No_Month_Fees,
                        //isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee",dtadmission.Rows[0][z]);


                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dt = operation.GetTable4Command(termfeeselection);

                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                        string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbus = operation.GetTable4Command(bus);

                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where  Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode);
                        DataTable dtcomputer = operation.GetTable4Command(computerfee);
                        DataTable dtstr = new DataTable();
                        dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                        // DataView dvfilter = new DataView(dtadmission);
                        DataTable dttr = new DataTable();
                        DataRow row = dtstr.NewRow();

                        row[1] = dt.Rows[0]["Term"].ToString();
                        row[2] = dtbook.Rows[0]["book_fee"].ToString();
                        row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                        row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                        row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                        row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                        row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                        row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                        dtstr.Rows.Add(row);
                        // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                        //DataTable dtstr = new DataTable();
                        //dtstr.Merge(dt);
                        //dtstr.Merge(dtbook);
                        //dtstr.Merge(dtuniform);
                        //dtstr.Merge(dtotherfeee);
                        //dtstr.Merge(dttutionfee);
                        //dtstr.Merge(dtadmissionfeee);
                        //dtstr.Merge(dtcomputer);
                        //dtstr.Merge(dtbus);
                        //dtstr.AcceptChanges();


                        //HttpContext.Current.Session["dt"] = dt;
                        //HttpContext.Current.Session["dt"] = dtbook;
                        //HttpContext.Current.Session["dt"] = dtuniform;
                        //HttpContext.Current.Session["dt"] = dtotherfeee;
                        //HttpContext.Current.Session["dt"] = dttutionfee;
                        //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                        //HttpContext.Current.Session["dt"] = dtcomputer;
                        HttpContext.Current.Session["dt"] = dtstr;

                        decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                        totaltermfee += termfee;
                        bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                        decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                        totalbookfee += bookfee;
                        bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                        decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                        totaluniformfee += uniformfee;
                        bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                        decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                        totalother += otherfee;
                        bussiness.GrandOther = Convert.ToDecimal(totalother);

                        decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                        totaltutionfee += tutionfee;
                        bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                        decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                        totaladmissionfee += admissionfeeexam;
                        bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                        decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                        totaldance += dance;
                        bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                        decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                        totalbus += ExamFee;
                        bussiness.GrandBus = Convert.ToDecimal(totalbus);

                        decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                        atotal = alltotal;
                        bussiness.alltotal = Convert.ToDecimal(atotal);

                        t1 = (decimal)HttpContext.Current.Session["totpre"];
                        t2 = (decimal)HttpContext.Current.Session["totpri"];
                        t3 = (decimal)HttpContext.Current.Session["totsec"];
                        t4 = (decimal)HttpContext.Current.Session["totjr"];

                        decimal tall = t1 + t2 + t3 + t4;
                        bussiness.TotalFee = Convert.ToDecimal(tall);



                        bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                        bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                        bussiness.TermFee1 = Convert.ToDecimal(termfee);
                        bussiness.bookfees = Convert.ToDecimal(bookfee);
                        bussiness.UniformFee = Convert.ToDecimal(uniformfee); ;
                        bussiness.OtherFee = Convert.ToDecimal(otherfee);

                        bussiness.monthfee = Convert.ToDecimal(tutionfee);
                        bussiness.calenderfee = Convert.ToDecimal(dance);
                        bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
                        ilist.Add(bussiness);


                    }

                }

                createHTML_Monthly("Monthly_RRReport", batchcode, month, Division, ClassID);
            }








        }


        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

     [WebMethod]
     public static List<BusinessEntities> getyear()
     {
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         OperationClass operation = new OperationClass();
       

         try
         {
             string year = "";
             DataTable dtyear = operation.GetTable4Command(string.Format(@"select top 3 acadmicyear as year from tblcompanymaster order by companycode desc"));
             for (int i = 0; i < dtyear.Rows.Count; i++)
             {
                 BusinessEntities business = new BusinessEntities();

                 business.BatchCode = Convert.ToString(dtyear.Rows[i]["year"]);
               //  business.ID = Convert.ToInt32(dtyear.Rows[i]["teacher_code"]);
                 ilist.Add(business);
             }
         }
         catch (Exception ex)
         {
 
         }
         return ilist;
     }
   

    public static void createHTML_Monthly(string filename, string batchcode, string month,string Division,string ClassID)
    {
        decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0;
        string condition1 = "";
        string condition = "";

        string date = (string)HttpContext.Current.Session["date"];
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();


        if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
        {
            condition1 += "and  Batch_Code='" + batchcode + "'";
            condition += "and  Batch_Code='" + batchcode + "'";
        }
        if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
        {
            //condition1 += "and a.class_name='" + ClassID + "'";
            //condition += "and a.class_id='" + ClassID + "'";
            condition1 += "and class_name='" + ClassID + "'";
            condition += "and class_id='" + ClassID + "'";
        }
        if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
        {
            //condition1 += "and lower(a.division)='" + Division + "'";
            //condition += "and lower(a.division)='" + Division + "'";
            condition1 += "and lower(division)='" + Division + "'";
            condition += "and lower(division)='" + Division + "'";
        }

        string selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster where datepart(MM,created_on)={0}    {2} and acadmic_year={4}
       union 
	   select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster where datepart(MM,created_on)={0}   {3} and acadmic_year={4} order by batch_code", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);



        DataTable dtadmission = operation.GetTable4Command(selectstatement);
        if (dtadmission.Rows.Count > 0)
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");

            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            var str = Address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
//            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
//            {
//                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
//                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
//                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
//                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td><br/>");
//                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                sb.Append("</td></tr></Table>");
//            }
//            else
//            {
                //sb.Append("<Table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'>");
                //sb.Append("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
                //sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                ////sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //sb.Append("<div align='center' style='width:900px; font-size:21px; color:blue; font-weight:bold; font-family:algerian;'>&emsp;&emsp;" + SchoolName + "</div>");
                //sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>&emsp;" + Address + "</div>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //sb.Append("</td></tr></Table>");


                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
                sb.Append("<td>");
                sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian; '>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;  '>" + Address + "</div>");
                sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;  '><font size='3px'>" + filename + "-" + date + "</font></div></td></tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
         //   }
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:14.0pt; width:80%; font-family:Calibri; background:white; margin:0px auto;'><br/>");
            sb.Append("<tr>");

            sb.Append("<td>Date</td>");
            sb.Append("<td>Admission Fee</td>");
            sb.Append("<td>Term Fee</td>");
            sb.Append("<td>Tution Fee</td>");
            sb.Append("<td>Uniform Fee</td>");
            sb.Append("<td>Book Fee</td>");
            sb.Append("<td>Computer Fee</td>");
            sb.Append("<td>Section</td>");
            sb.Append("</tr>");

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                if (dtadmission.Rows.Count > 0)
                {
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {

                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dt = operation.GetTable4Command(termfeeselection);

                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'  and Class_name='{2}' and Division='{3}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                        DataTable dtcomputer = operation.GetTable4Command(computerfee);


                        decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                        totaltermfee += termfee;

                        decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                        totalbookfee += bookfee;

                        decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                        totaluniformfee += uniformfee;

                        decimal otherfee = Convert.ToDecimal(dtotherfeee.Rows[0][0]);
                        totalother += otherfee;

                        decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                        totaltutionfee += tutionfee;

                        decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                        totaladmissionfee += admissionfeeexam;


                        sb.Append("<tr>");
                        sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                        sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                        sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                        sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                        sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                        sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                        sb.Append("<td>" + dtcomputer.Rows[0][0] + "</td>");
                        sb.Append("</tr>");
                    }
                }

            }
            else
            {
                if (dtadmission.Rows.Count > 0)
                {
                     
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {

                        if (Convert.ToString(dtadmission.Rows[z]["Batch_Code"]) == "PRE-PRIMARY")
                        {
                            batchcode = "PRE-PRIMARY";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            sb.Append("<tr>");
                            sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                            sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            sb.Append("<td>" + batchcode + "</td>");
                            sb.Append("</tr>");

                           
                        }
                        
                        else if (Convert.ToString(dtadmission.Rows[z]["Batch_Code"]) == "PRIMARY")
                        {
                            batchcode = "PRIMARY";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            sb.Append("<tr>");
                            sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                            sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            sb.Append("<td>" + batchcode + "</td>");
                            sb.Append("</tr>");


                         
                        }
                        else if (Convert.ToString(dtadmission.Rows[z]["Batch_Code"]) == "SECONDARY")
                        {
                            batchcode = "SECONDARY";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            sb.Append("<tr>");
                            sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                            sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            sb.Append("<td>" + batchcode + "</td>");
                            sb.Append("</tr>");

                          
                        }
                        
                        else
                        {
                            batchcode = "JR.COLLEGE";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            sb.Append("<tr>");
                            sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                            sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                            sb.Append("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            sb.Append("<td>" + batchcode + "</td>");
                            sb.Append("</tr>");
                        }

                        
                    }
                }


            }


            sb.Append("<tr>");
            sb.Append("<td>TOTAL</td>");
            sb.Append("<td>" + totaladmissionfee + "</td>");
            sb.Append("<td>" + totaltermfee + "</td>");
            sb.Append("<td>" + totaltutionfee + "</td>");
            sb.Append("<td>" + totaluniformfee + "</td>");
            sb.Append("<td>" + totalbookfee + "</td>");
            sb.Append("<td>" + totalother + "</td>");

            sb.Append("</tr>");

            sb.Append("</table>");

            decimal tot=  totaladmissionfee + totaltermfee +totaltutionfee +totaluniformfee + totalbookfee +totalother;

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;width:80%; font-family:Calibri; background:white; margin:0px auto;'><br/>");
            sb.Append("<tr>");
            sb.Append("<td colspan='5'>GRAND TOTAL</td>");
            sb.Append("<td>" + tot + "</td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + filename + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + filename + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + filename + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + filename + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;

        }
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


            DataTable data = dtTFCF.DefaultView.ToTable(true, "Sr", "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Amount");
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
    //[WebMethod]
    //public static void ViewFile()
    //{
    //    try
    //    {
    //        OperationClass operation = new OperationClass();
    //        DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
    //        DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];
    //        Reports_Monthly dr = new Reports_Monthly();


    //        dr.createHTML_Monthly(dtadmission,, "MonthlyRegister", "Monthly", 0);

    //        //  operation.createhtmlDailyCollection(dtadmission, dtnew, "DailyCollectionRegister", "Daily Collection Register", 0);
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }

    //}
    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate, string month, string year)
    {
        OperationClass operation = new OperationClass();
       // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
          DataTable dtadmission1 =new DataTable ();
          string Month = "";
          string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", selectstatement1="";
        decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, atotal = 0;
        decimal Cash = 0, Cheque = 0;
        try
        {
            if (batchcode == "1")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                   // condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                   // condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    //condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(Batch_Code)) like 'pre%' ";

                condition += " ltrim(rtrim(Batch_Code)) like 'pre%' ";

            }
           // DataTable dty = operation.GetTable4Command(string.Format(@"select companycode from tblcompanymaster where acadmicyear='{0}'", year));
            if (batchcode.ToUpper() == "YYY")
            {



                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {


                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0} and datepart(yy,created_on)={4}   {2}
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0} and  datepart(yy,created_on)={4}  {2}", month, batchcode, condition1, condition, year);
            }


            DataTable dtadmission = operation.GetTable4Command(selectstatement1);
            if (dtadmission.Rows.Count > 0)
            {
                for (int z = 0; z < dtadmission.Rows.Count; z++)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where {1} and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], condition);
                    DataTable dt = operation.GetTable4Command(termfeeselection);

                    string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                    string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where  {1}   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                    string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                    string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], condition);
                    DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                    string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where {1}    and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                    string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbus = operation.GetTable4Command(bus);

                    string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtcomputer = operation.GetTable4Command(computerfee);
                    DataTable dtstr = new DataTable();
                    dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                    // DataView dvfilter = new DataView(dtadmission);
                    DataTable dttr = new DataTable();
                    DataRow row = dtstr.NewRow();

                    row[1] = dt.Rows[0]["Term"].ToString();
                    row[2] = dtbook.Rows[0]["book_fee"].ToString();
                    row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                    row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                    row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                    row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                    row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                    row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                    dtstr.Rows.Add(row);

                    //HttpContext.Current.Session["dtpp"] = dtstr;

                   // passdt(dtstr);
                    



                    // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                    //DataTable dtstr = new DataTable();
                    //dtstr.Merge(dt);
                    //dtstr.Merge(dtbook);
                    //dtstr.Merge(dtuniform);
                    //dtstr.Merge(dtotherfeee);
                    //dtstr.Merge(dttutionfee);
                    //dtstr.Merge(dtadmissionfeee);
                    //dtstr.Merge(dtcomputer);
                    //dtstr.Merge(dtbus);
                    //dtstr.AcceptChanges();


                    //HttpContext.Current.Session["dt"] = dt;
                    //HttpContext.Current.Session["dt"] = dtbook;
                    //HttpContext.Current.Session["dt"] = dtuniform;
                    //HttpContext.Current.Session["dt"] = dtotherfeee;
                    //HttpContext.Current.Session["dt"] = dttutionfee;
                    //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                    //HttpContext.Current.Session["dt"] = dtcomputer;
                    HttpContext.Current.Session["dt"] = dtstr;

                    decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                    totaltermfee += termfee;
                    bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                    decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                    totalbookfee += bookfee;
                    bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                    decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                    totaluniformfee += uniformfee;
                    bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                    decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                    totalother += otherfee;
                    bussiness.GrandOther = Convert.ToDecimal(totalother);

                    decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                    totaltutionfee += tutionfee;
                    bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                    decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                    totaladmissionfee += admissionfeeexam;
                    bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                    decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                    totaldance += dance;
                    bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                    decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                    totalbus += ExamFee;
                    bussiness.GrandBus = Convert.ToDecimal(totalbus);


                    decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                    atotal = alltotal;
                    bussiness.alltotal = Convert.ToDecimal(atotal);

                    HttpContext.Current.Session["totpre"] = atotal;

                    bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                    bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                    bussiness.TermFee1 = Convert.ToDecimal(termfee);
                    bussiness.bookfees = Convert.ToDecimal(bookfee);
                    bussiness.UniformFee = Convert.ToDecimal(uniformfee);
                    bussiness.OtherFee = Convert.ToDecimal(otherfee);

                    bussiness.monthfee = Convert.ToDecimal(tutionfee);
                    bussiness.calenderfee = Convert.ToDecimal(dance);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
                    ilist.Add(bussiness);
                
                }
               
            }
        }

        catch (Exception ex)
        {

        }
        return ilist;
    }
//    public void createhtmlMonthly(DataTable dtadmission, DataTable dt1, DataTable dt2, DataTable dt3, DataTable dt4, string FileName, string HearderName, Int32 MinusColumn)
//    {
//        try
//        {
//            StringBuilder sb = new StringBuilder();
//            string date = (string)HttpContext.Current.Session["date"];
//            decimal Cash3 = 0, Cheque3 = 0;
//            decimal Cash = 0, Cheque = 0;
//            decimal Cash1 = 0, Cheque1 = 0;
//            decimal Cash2 = 0, Cheque2 = 0;
//            string strg = "";
//            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
//            sb.Append("<BR><BR><BR>");
//            //decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
//           // int count = 1;
//            decimal total = 0, admission = 0, term = 0, month = 0, uniform = 0, book = 0, other = 0;
//            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
//            OperationClass operation = new OperationClass();
//            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
//            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
//            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
//            var str = Address.Split(','); string a = "", b = "";
//            for (int ie = 0; ie < str.Length; ie++)
//            {
//                if (ie > 2)
//                    b = b + " " + str[ie];
//                else if (ie < 3)
//                    a = a + " " + str[ie];
//            }
//         //   if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
////            {
////                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
////                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
////                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
////                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
////                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
////               // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
////             //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
////                sb.Append("</td></tr></Table>");
////            }
////            else
////            {
////                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
////                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
////               // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
////                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
////                sb.Append("<div align='center' style='width:900px; font-size:21px; color:blue font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
////                sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
////                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
////                sb.Append("</td></tr></Table>");
////            }
           
//            sb.Append("<td>");
          
//           // sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");
          
//            if (dt4 != null)
//            {
//                Int32 columncount = dt4.Columns.Count - MinusColumn;
//                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
//                if (dt4.Rows.Count <= 65536)
//                {
//                    int count = 1;
//                   // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");
                  

//             //   sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt4.Rows[0]["Batch_Code"] + "</td></tr><TR>");
//                    sb.Append("<td>Sr.No.</td>");
//                    for (Int32 z = 0; z < columncount - 1; z++)
//                    {
//                        sb.Append("<Td align='center' style='font-weight:bold;'>");
//                        sb.Append("<B>");
//                        sb.Append(dt4.Columns[z].ColumnName);
//                        sb.Append("</B>");
//                        sb.Append("</Td>");
//                    }
//                    sb.Append("</TR>");
            
//                    // Get DataTable Column's Row 
//                    foreach (DataRow row in dt4.Rows)
//                    {
//                        //Write in new row 
//                        sb.Append("<TR>");
//                        sb.Append("<td>" + count + "</td>");
//                        for (int i = 0; i <= columncount - 2; i++)
//                        {
//                            if (i == 11)
//                            {
//                                sb.Append("<Td align='right'>");
//                               // Total += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                sb.Append("<Td align='left'>");
//                            if (i == 6)
//                            {
//                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

//                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
//                            }
//                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                                Cash += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            else if (i == 7)
//                                Cheque += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            if (i == 6)
//                            {
//                                sb.Append(strg);
//                            }
//                            else
//                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
//                            sb.Append("</Td>");

//                        }
//                        sb.Append("</TR>");
//                        count++;
//                    }
//                    //sb.Append("<TR>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total + "</Td>");
//                    //sb.Append("</TR>");
//                }
//                sb.Append("</Table>");
//                sb.Append("</font>");
//            }
//            sb.Append("<br/><br/>");
//            if (dtadmission != null)
//            {
//                Int32 columncount = dtadmission.Columns.Count - MinusColumn;
//                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
//                if (dtadmission.Rows.Count <= 65536)
//                {
//                    int count = 1;
//                   // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



//                  //sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dtadmission.Rows[0]["Batch_code"] + "</td></tr><TR>");
//                    sb.Append("<td>Sr.No.</td>");
//                    for (Int32 z = 0; z < columncount - 1; z++)
//                    {
//                        sb.Append("<Td align='center' style='font-weight:bold;'>");
//                        sb.Append("<B>");
//                        sb.Append(dtadmission.Columns[z].ColumnName);
//                        sb.Append("</B>");
//                        sb.Append("</Td>");
//                    }
//                    sb.Append("</TR>");
             
//                    // Get DataTable Column's Row 
//                    foreach (DataRow row in dtadmission.Rows)
//                    {
//                        //Write in new row 
//                        sb.Append("<TR>");
//                        sb.Append("<td>" + count + "</td>");
//                        for (int i = 0; i <= columncount - 2; i++)
//                        {
//                            if (i == 6)
//                            {
//                                sb.Append("<Td align='right'>");
//                                //Total2 += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                sb.Append("<Td align='left'>");
//                            //if (i == 6)
//                            //{
//                            //    DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

//                            //    strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
//                            //}
//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                            //    Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            //else if (i == 7)
//                            //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            if (i == 6)
//                            {
//                                admission += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 7)
//                            {
//                                term += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 8)
//                            {
//                                month += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 9)
//                            {
//                                uniform += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 10)
//                            {
//                                book += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 11)
//                            {
//                                other += Convert.ToDecimal(row[i]);
//                            }
//                          //  total = admission + term + month + uniform + book + other;
                        
//                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
//                            sb.Append("</Td>");

//                        }
//                        sb.Append("</TR>");
//                        count++;
//                    }
//                    sb.Append("<TR>");
//                    sb.Append("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD>");

//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total2 + "</Td>");
//                    sb.Append("</TR>");
//                }
//                sb.Append("</Table>");
//                sb.Append("</font>");
//            }
//            sb.Append("<br/><br/>");
//            if (dt2 != null)
//            {
//                Int32 columncount = dt2.Columns.Count - MinusColumn;
//                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
//                if (dt2.Rows.Count <= 65536)
//                {
//                    int count = 1;
//                   // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


//                  //  sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt2.Rows[0]["Batch_code"] + "</td></tr><TR>");
//                    sb.Append("<td>Sr.No.</td>");
//                    for (Int32 z = 0; z < columncount - 1; z++)
//                    {
//                        sb.Append("<Td align='center' style='font-weight:bold;'>");
//                        sb.Append("<B>");
//                        sb.Append(dt2.Columns[z].ColumnName);
//                        sb.Append("</B>");
//                        sb.Append("</Td>");
//                    }
//                    sb.Append("</TR>");
        
//                    // Get DataTable Column's Row 
//                    foreach (DataRow row in dt2.Rows)
//                    {
//                        //Write in new row 
//                        sb.Append("<TR>");
//                        sb.Append("<td>" + count + "</td>");
//                        for (int i = 0; i <= columncount - 2; i++)
//                        {
//                            if (i == 11)
//                            {
//                                sb.Append("<Td align='right'>");
//                               // Total3 += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                sb.Append("<Td align='left'>");
//                            if (i == 6)
//                            {
//                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

//                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
//                            }
//                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                                Cash2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            else if (i == 7)
//                                Cheque2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            if (i == 6)
//                            {
//                                sb.Append(strg);
//                            }
//                            else
//                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
//                            sb.Append("</Td>");

//                        }
//                        sb.Append("</TR>");
//                        count++;
//                    }
//                    //sb.Append("<TR>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total3 + "</Td>");
//                    //sb.Append("</TR>");
//                }
//                sb.Append("</Table>");
//                sb.Append("</font>");
//            }
//            sb.Append("<br/><br/>");
//            if (dt3 != null)
//            {
//                Int32 columncount = dt3.Columns.Count - MinusColumn;
//                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
//                if (dt3.Rows.Count <= 65536)
//                {
//                    int count = 1;
//                 //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");


//            //  sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt3.Rows[0]["Batch_code"] + "</td></tr><TR>");
//                    sb.Append("<td>Sr.No.</td>");
//                    for (Int32 z = 0; z < columncount - 1; z++)
//                    {
//                        sb.Append("<Td align='center' style='font-weight:bold;'>");
//                        sb.Append("<B>");
//                        sb.Append(dt3.Columns[z].ColumnName);
//                        sb.Append("</B>");
//                        sb.Append("</Td>");
//                    }
//                    sb.Append("</TR>");
          
//                    // Get DataTable Column's Row 
//                    foreach (DataRow row in dt3.Rows)
//                    {
//                        //Write in new row 
//                        sb.Append("<TR>");
//                        sb.Append("<td>" + count + "</td>");
//                        for (int i = 0; i <= columncount - 2; i++)
//                        {
//                            if (i == 11)
//                            {
//                                sb.Append("<Td align='right'>");
//                               // Total4 += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                sb.Append("<Td align='left'>");
//                            if (i == 6)
//                            {
//                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

//                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
//                            }
//                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                                Cash3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            else if (i == 7)
//                                Cheque3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            if (i == 6)
//                            {
//                                sb.Append(strg);
//                            }
//                            else
//                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
//                            sb.Append("</Td>");

//                        }
//                        sb.Append("</TR>");
//                        count++;
//                    }
//                    //sb.Append("<TR>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
//                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total4 + "</Td>");
//                    //sb.Append("</TR>");
//                }
//                sb.Append("</Table>");
//                sb.Append("</font>");
//            }
//           // decimal alltotal = Total + Total2 + Total3 + Total4;
//            decimal Cashall = 0, Chequeall = 0;
//            Cashall = Cash + Cash1 + Cash2 + Cash3;
//            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
//            //sb.Append("<br/><br/>");
//            //sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
//            //sb.Append("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD>");
//           //sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
//            //sb.Append("<TR>");
//            //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cashall + "</Td>");
//            //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
//            //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + alltotal + "</Td>");
//            //sb.Append("</TR>");
//            sb.Append("</Table>");
        
//            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
//                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

//            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
//            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
//            if (ff.Exists)
//                ff.Delete();
//            if (ff1.Exists)
//                ff1.Delete();

//            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
//            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
//            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
//            sw.WriteLine(sb);
//            sw.Close();

//            sw1.WriteLine(sb);
//            sw1.Close();
//            sb = null;
//        }
//        catch (Exception m)
//        {

//        }
//    }
    [WebMethod]
    public static void ViewFile1(string startdate, string enddate)
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        Reports_Monthly dr = new Reports_Monthly();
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
            
        }
        catch (Exception)
        {
            throw;
        }

    }


    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate, string enddate, string month, string year)
    {
        OperationClass operation = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", selectstatement1 = "";
        decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, atotal = 0;
        decimal Cash = 0, Cheque = 0;
        try
        {
            if (batchcode == "2")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    // condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    // condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    //condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(Batch_Code)) like 'pri%' ";

                condition += " ltrim(rtrim(Batch_Code)) like 'pri%' ";

            }
          //  DataTable dty = operation.GetTable4Command(string.Format(@"select companycode from tblcompanymaster where acadmicyear='{0}'", year));
            if (batchcode.ToUpper() == "YYY")
            {



                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {


                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0}  and datepart(yy,created_on)={4}  {2}
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0}  and datepart(yy,created_on)={4}  {2}", month, batchcode, condition1, condition, year);
            }


            DataTable dtadmission = operation.GetTable4Command(selectstatement1);
            if (dtadmission.Rows.Count > 0)
            {
                for (int z = 0; z < dtadmission.Rows.Count; z++)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where {1} and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], condition);
                    DataTable dt = operation.GetTable4Command(termfeeselection);

                    string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                    string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where  {1}   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                    string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                    string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], condition);
                    DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                    string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where {1}    and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                    string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbus = operation.GetTable4Command(bus);

                    string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtcomputer = operation.GetTable4Command(computerfee);
                    DataTable dtstr = new DataTable();
                    dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                    // DataView dvfilter = new DataView(dtadmission);
                    DataTable dttr = new DataTable();
                    DataRow row = dtstr.NewRow();

                    row[1] = dt.Rows[0]["Term"].ToString();
                    row[2] = dtbook.Rows[0]["book_fee"].ToString();
                    row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                    row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                    row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                    row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                    row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                    row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                    dtstr.Rows.Add(row);
                    // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                    //DataTable dtstr = new DataTable();
                    //dtstr.Merge(dt);
                    //dtstr.Merge(dtbook);
                    //dtstr.Merge(dtuniform);
                    //dtstr.Merge(dtotherfeee);
                    //dtstr.Merge(dttutionfee);
                    //dtstr.Merge(dtadmissionfeee);
                    //dtstr.Merge(dtcomputer);
                    //dtstr.Merge(dtbus);
                    //dtstr.AcceptChanges();


                    //HttpContext.Current.Session["dt"] = dt;
                    //HttpContext.Current.Session["dt"] = dtbook;
                    //HttpContext.Current.Session["dt"] = dtuniform;
                    //HttpContext.Current.Session["dt"] = dtotherfeee;
                    //HttpContext.Current.Session["dt"] = dttutionfee;
                    //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                    //HttpContext.Current.Session["dt"] = dtcomputer;
                    HttpContext.Current.Session["dt"] = dtstr;

                    decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                    totaltermfee += termfee;
                    bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                    decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                    totalbookfee += bookfee;
                    bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                    decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                    totaluniformfee += uniformfee;
                    bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                    decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                    totalother += otherfee;
                    bussiness.GrandOther = Convert.ToDecimal(totalother);

                    decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                    totaltutionfee += tutionfee;
                    bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                    decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                    totaladmissionfee += admissionfeeexam;
                    bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                    decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                    totaldance += dance;
                    bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                    decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                    totalbus += ExamFee;
                    bussiness.GrandBus = Convert.ToDecimal(totalbus);

                    decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                    atotal = alltotal;
                    bussiness.alltotal = Convert.ToDecimal(atotal);

                    HttpContext.Current.Session["totpri"] = atotal;

                    bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                    bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                    bussiness.TermFee1 = Convert.ToDecimal(termfee);
                    bussiness.bookfees = Convert.ToDecimal(bookfee);
                    bussiness.UniformFee = Convert.ToDecimal(uniformfee);
                    bussiness.OtherFee = Convert.ToDecimal(otherfee);

                    bussiness.monthfee = Convert.ToDecimal(tutionfee);
                    bussiness.calenderfee = Convert.ToDecimal(dance);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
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
    public static List<BusinessEntities> getjrcollege(string batchcode, string startdate, string enddate, string month, string year)
    {
        OperationClass operation = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", selectstatement1 = "";
        decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, atotal = 0;
        decimal Cash = 0, Cheque = 0;
        try
        {
            if (batchcode == "5")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    // condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    // condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    //condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(Batch_Code)) like 'JR%' ";

                condition += " ltrim(rtrim(Batch_Code)) like 'JR%' ";

            }
           // DataTable dty = operation.GetTable4Command(string.Format(@"select companycode from tblcompanymaster where acadmicyear='{0}'", year));
            if (batchcode.ToUpper() == "YYY")
            {



                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {


                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0}  and datepart(yy,created_on)={4}   {2}
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0}  and datepart(yy,created_on)={4}   {2}", month, batchcode, condition1, condition, year);
            }


            DataTable dtadmission = operation.GetTable4Command(selectstatement1);
            if (dtadmission.Rows.Count > 0)
            {
                for (int z = 0; z < dtadmission.Rows.Count; z++)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where {1} and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], condition);
                    DataTable dt = operation.GetTable4Command(termfeeselection);

                    string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                    string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where  {1}   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                    string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                    string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], condition);
                    DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                    string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where {1}    and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                    string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbus = operation.GetTable4Command(bus);

                    string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtcomputer = operation.GetTable4Command(computerfee);
                    DataTable dtstr = new DataTable();
                    dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                    // DataView dvfilter = new DataView(dtadmission);
                    DataTable dttr = new DataTable();
                    DataRow row = dtstr.NewRow();

                    row[1] = dt.Rows[0]["Term"].ToString();
                    row[2] = dtbook.Rows[0]["book_fee"].ToString();
                    row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                    row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                    row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                    row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                    row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                    row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                    dtstr.Rows.Add(row);
                    // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                    //DataTable dtstr = new DataTable();
                    //dtstr.Merge(dt);
                    //dtstr.Merge(dtbook);
                    //dtstr.Merge(dtuniform);
                    //dtstr.Merge(dtotherfeee);
                    //dtstr.Merge(dttutionfee);
                    //dtstr.Merge(dtadmissionfeee);
                    //dtstr.Merge(dtcomputer);
                    //dtstr.Merge(dtbus);
                    //dtstr.AcceptChanges();


                    //HttpContext.Current.Session["dt"] = dt;
                    //HttpContext.Current.Session["dt"] = dtbook;
                    //HttpContext.Current.Session["dt"] = dtuniform;
                    //HttpContext.Current.Session["dt"] = dtotherfeee;
                    //HttpContext.Current.Session["dt"] = dttutionfee;
                    //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                    //HttpContext.Current.Session["dt"] = dtcomputer;
                    HttpContext.Current.Session["dt"] = dtstr;

                    decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                    totaltermfee += termfee;
                    bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                    decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                    totalbookfee += bookfee;
                    bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                    decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                    totaluniformfee += uniformfee;
                    bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                    decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                    totalother += otherfee;
                    bussiness.GrandOther = Convert.ToDecimal(totalother);

                    decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                    totaltutionfee += tutionfee;
                    bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                    decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                    totaladmissionfee += admissionfeeexam;
                    bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                    decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                    totaldance += dance;
                    bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                    decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                    totalbus += ExamFee;
                    bussiness.GrandBus = Convert.ToDecimal(totalbus);

                    decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                    atotal = alltotal;
                    bussiness.alltotal = Convert.ToDecimal(atotal);

                    HttpContext.Current.Session["totjr"] = atotal;


                    bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                    bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                    bussiness.TermFee1 = Convert.ToDecimal(termfee);
                    bussiness.bookfees = Convert.ToDecimal(bookfee);
                    bussiness.UniformFee = Convert.ToDecimal(uniformfee);
                    bussiness.OtherFee = Convert.ToDecimal(otherfee);

                    bussiness.monthfee = Convert.ToDecimal(tutionfee);
                    bussiness.calenderfee = Convert.ToDecimal(dance);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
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
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate, string enddate, string month, string year)
    {
        OperationClass operation = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", selectstatement1 = "";
        decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, atotal = 0;
        decimal Cash = 0, Cheque = 0;
        try
        {
            if (batchcode == "3")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    // condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    // condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    //condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(Batch_Code)) like 'sec%' ";

                condition += " ltrim(rtrim(Batch_Code)) like 'sec%' ";

            }
            //DataTable dty = operation.GetTable4Command(string.Format(@"select companycode from tblcompanymaster where acadmicyear='{0}'", year));
            if (batchcode.ToUpper() == "YYY")
            {



                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {


                selectstatement1 = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0}  and datepart(yy,created_on)={4}  {2}
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0}  and datepart(yy,created_on)={4}  {2}", month, batchcode, condition1, condition, year);
            }


            DataTable dtadmission = operation.GetTable4Command(selectstatement1);
            if (dtadmission.Rows.Count > 0)
            {
                for (int z = 0; z < dtadmission.Rows.Count; z++)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where {1} and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where {1} and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], condition);
                    DataTable dt = operation.GetTable4Command(termfeeselection);

                    string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where {1}   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                    string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where  {1}   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                    string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                    string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where {1}  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], condition);
                    DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                    string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where {1}    and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                    string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], condition);
                    DataTable dtbus = operation.GetTable4Command(bus);

                    string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where {1}  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], condition);
                    DataTable dtcomputer = operation.GetTable4Command(computerfee);
                    DataTable dtstr = new DataTable();
                    dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });
                    // DataView dvfilter = new DataView(dtadmission);
                    DataTable dttr = new DataTable();
                    DataRow row = dtstr.NewRow();

                    row[1] = dt.Rows[0]["Term"].ToString();
                    row[2] = dtbook.Rows[0]["book_fee"].ToString();
                    row[3] = dtuniform.Rows[0]["uniform_fee"].ToString();
                    row[4] = dtotherfeee.Rows[0]["other_fee"].ToString();
                    row[5] = dttutionfee.Rows[0]["Tutionfee"].ToString();
                    row[6] = dtadmissionfeee.Rows[0]["Addmission_Fee"].ToString();
                    row[7] = dtcomputer.Rows[0]["computer_fee"].ToString();
                    row[8] = dtbus.Rows[0]["bus_Fee"].ToString();

                    dtstr.Rows.Add(row);
                    // DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                    //DataTable dtstr = new DataTable();
                    //dtstr.Merge(dt);
                    //dtstr.Merge(dtbook);
                    //dtstr.Merge(dtuniform);
                    //dtstr.Merge(dtotherfeee);
                    //dtstr.Merge(dttutionfee);
                    //dtstr.Merge(dtadmissionfeee);
                    //dtstr.Merge(dtcomputer);
                    //dtstr.Merge(dtbus);
                    //dtstr.AcceptChanges();


                    //HttpContext.Current.Session["dt"] = dt;
                    //HttpContext.Current.Session["dt"] = dtbook;
                    //HttpContext.Current.Session["dt"] = dtuniform;
                    //HttpContext.Current.Session["dt"] = dtotherfeee;
                    //HttpContext.Current.Session["dt"] = dttutionfee;
                    //HttpContext.Current.Session["dt"] = dtadmissionfeee;
                    //HttpContext.Current.Session["dt"] = dtcomputer;
                    HttpContext.Current.Session["dt"] = dtstr;

                    decimal termfee = Convert.ToDecimal(dtstr.Rows[0]["dt"].ToString());
                    totaltermfee += termfee;
                    bussiness.GrandTermI = Convert.ToDecimal(totaltermfee);

                    decimal bookfee = Convert.ToDecimal(dtstr.Rows[0]["book"].ToString());
                    totalbookfee += bookfee;
                    bussiness.GrandBook = Convert.ToDecimal(totalbookfee);

                    decimal uniformfee = Convert.ToDecimal(dtstr.Rows[0]["uniform"].ToString());
                    totaluniformfee += uniformfee;
                    bussiness.GrandUniform = Convert.ToDecimal(totaluniformfee);

                    decimal otherfee = Convert.ToDecimal(dtstr.Rows[0]["otherfee"].ToString());
                    totalother += otherfee;
                    bussiness.GrandOther = Convert.ToDecimal(totalother);

                    decimal tutionfee = Convert.ToDecimal(dtstr.Rows[0]["Tuition Fee"].ToString());
                    totaltutionfee += tutionfee;
                    bussiness.GrandMonth = Convert.ToDecimal(totaltutionfee);


                    decimal admissionfeeexam = Convert.ToDecimal(dtstr.Rows[0]["admissionfeee"].ToString());
                    totaladmissionfee += admissionfeeexam;
                    bussiness.GrandAdmission = Convert.ToDecimal(totaladmissionfee);

                    decimal dance = Convert.ToDecimal(dtstr.Rows[0]["Computer Fee"].ToString());
                    totaldance += dance;
                    bussiness.GrandComputer = Convert.ToDecimal(totaldance);

                    decimal ExamFee = Convert.ToDecimal(dtstr.Rows[0]["buss"].ToString());
                    totalbus += ExamFee;
                    bussiness.GrandBus = Convert.ToDecimal(totalbus);

                    decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                    atotal = alltotal;
                    bussiness.alltotal = Convert.ToDecimal(atotal);

                    HttpContext.Current.Session["totsec"] = atotal;


                    bussiness.Date = Convert.ToString(dtadmission.Rows[z][0]);
                    bussiness.AdmissionFee = Convert.ToDecimal(admissionfeeexam);
                    bussiness.TermFee1 = Convert.ToDecimal(termfee);
                    bussiness.bookfees = Convert.ToDecimal(bookfee);
                    bussiness.UniformFee = Convert.ToDecimal(uniformfee);
                    bussiness.OtherFee = Convert.ToDecimal(otherfee);

                    bussiness.monthfee = Convert.ToDecimal(tutionfee);
                    bussiness.calenderfee = Convert.ToDecimal(dance);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(ExamFee);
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
        DataTable dtadmission4 = new DataTable();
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

            

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term'    ,
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term'  ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;


            dtadmission4 = op.GetTable4Command(selectstatement);

            if (dtadmission4.Rows.Count > 0)
            //{
            //    dtadmission4.Columns.AddRange(new DataColumn[]{
            //        new DataColumn("Month"),
            //        });
            //    DataRow row1 = dtadmission4.NewRow();

            //    foreach (DataRow dr in dtadmission4.Rows)
            //    {

            //        if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
            //        {
            //            Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
            //            if (intMonth != 0)
            //                Month = op.GetMonth(6);
            //            for (int i = 0; i < intMonth; i++)
            //            {
            //                if (i == intMonth - 1)
            //                    if (intMonth <= 6)
            //                    {
            //                        if ((i + 6) != 6)
            //                            Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
            //                    }
            //                    else
            //                        Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
            //            }
            //        }
            //        else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
            //        {
            //            string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //            string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
            //            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
            //            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
            //            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

            //            if (intMonth <= 6)
            //            {
            //                Month = op.GetMonth(PMonth + 6);
            //                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
            //                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
            //            }
            //            else
            //            {
            //                intMonth = PMonth + 6;
            //                if (intMonth <= 6)
            //                {
            //                    Month = op.GetMonth(PMonth + 6);
            //                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
            //                        Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
            //                }
            //                else
            //                {
            //                    if (intMonth > 12)
            //                        Month = op.GetMonth(intMonth - 12);
            //                    else
            //                        Month = op.GetMonth(intMonth);
            //                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
            //                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
            //                    {
            //                        if (i == (MonthNew + intMonth) - 1)
            //                        {
            //                            if (i > 12)
            //                                Month = Month + "-" + op.GetMonth(i - 12);
            //                            else
            //                                Month = Month + "-" + op.GetMonth(i);

            //                        }
            //                    }
            //                }
            //            }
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
                //    }
                //    if (Month.Length == 6)
                //        Month = Month.Remove(0, 1);

                //    dr["Month"] = Month;
                //    Month = "";
                //}

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission4.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Date", "Term", "month_fee", "Addmission_Fee", "book_Fee", "uniform_Fee", "other_Fee","GR No");
                HttpContext.Current.Session["dt4"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission4.Rows)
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
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission Fee"]);
                    bussiness.GrandIDCard = Convert.ToDecimal(row["book_Fee"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["uniform_Fee"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["other_Fee"]);
                    bussiness.TermFee1 = Convert.ToDecimal(row["Term"]);
                    bussiness.monthfee = Convert.ToDecimal(row["month_fee"] == "" ? "0" : row["month_fee"]);
                    //if (Convert.ToString(row["fee type"]) == "Admission")
                    //{
                    //    if (Convert.ToInt32(row["isrenewed"]) == 0)
                    //    {
                    //        admin_type = "New";
                    //    }
                    //    else
                    //    {
                    //        admin_type = "ReNew";
                    //    }
                    //}
                    //else
                    //{
                    //    admin_type = "-";
                    //}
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

                    bussiness.NewAmount = Cash;
                   // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NEWAmount = Cheque;
                   // bussiness.Address = terms;
                   // bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["payment"]);
                    ilist.Add(bussiness);

                }
            }
        
        catch (Exception ex)
        {

        }
        return ilist;
    }


    public static void createHTML_Monthly1(string filename, string batchcode, string month, string Division, string ClassID,string year)
    {


        try
        {
            decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totalbus = 0, totaldance = 0;
            string condition1 = "";
            string condition = "";
            decimal grandtotaldsdsd = 0;
            decimal counter = 1;

            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();


            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and  Batch_Code='" + batchcode + "'";
                condition += "and  Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                //condition1 += "and a.class_name='" + ClassID + "'";
                //condition += "and a.class_id='" + ClassID + "'";
                condition1 += "and class_name='" + ClassID + "'";
                condition += "and class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                //condition1 += "and lower(a.division)='" + Division + "'";
                //condition += "and lower(a.division)='" + Division + "'";
                condition1 += "and lower(division)='" + Division + "'";
                condition += "and lower(division)='" + Division + "'";
            }



            //         string selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code,class_name,division from tbladmissionfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}'  {2}
            //       union 
            //	   select distinct Convert(varchar,created_on,103),Batch_Code,class_id, division from tblfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}' {3}", month, batchcode, condition1, condition);


//            string selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}'  {2}
//       union 
//	   select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}' {3}", month, batchcode, condition1, condition,year);
            string selectstatement = "";
            if (batchcode.ToUpper() == "YYY")
            {

                //                selectstatement = string.Format(@"select Convert(varchar,created_on,103),Batch_Code,class_name,division, acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}  {2} and acadmic_year={4}
                //       union all
                //	   select Convert(varchar,created_on,103),Batch_Code,class_id, division,acadmic_year from tblfeemaster where datepart(MM,created_on)={0}  {3} and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {

                //                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                //                 where datepart(MM,created_on)={0}  and Batch_Code='{1}'and acadmic_year={4}
                //                  union 
                //                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                //                  where datepart(MM,created_on)={0}  and Batch_Code='{1}' and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0} and datepart(yy,created_on)={4} and Batch_Code='{1}'
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0} and datepart(yy,created_on)={4} and Batch_Code='{1}'", month, batchcode, condition1, condition, year);
            }
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");

                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                var str = Address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
                {
                    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                    sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
                    //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;</font></Td><br/>");
                    // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                    //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                    sb.Append("</td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'>");
                    sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                    sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                    //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    sb.Append("<div align='center' style='width:900px; font-size:21px; color:blue; font-weight:bold; font-family:algerian;'>&emsp;&emsp;" + SchoolName + "</div>");
                    sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>&emsp;" + Address + "</div>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                    sb.Append("</td></tr></Table>");
                }
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'><br/>");
                sb.Append("<tr style='/* background-color: blue; */color: blue;'>");
                sb.Append("<td>Sr.No.</td>");
                sb.Append("<td>Date</td>");
                sb.Append("<td>Admission Fee</td>");
                sb.Append("<td>Term Fee</td>");
                sb.Append("<td>Tution Fee</td>");
                sb.Append("<td>Uniform Fee</td>");
                sb.Append("<td>Book Fee</td>");
                sb.Append("<td>Computer fees</td>");
                sb.Append("</tr>");

                if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
                {
                    if (dtadmission.Rows.Count > 0)
                    {
                        DataTable dtstr = new DataTable();
                        dtstr.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("dt"),     
                                new DataColumn("book"),
                                new DataColumn("uniform"),  
                                new DataColumn("otherfee"),    //4                      
                                new DataColumn("Tuition Fee"),   
                                new DataColumn("admissionfeee"),     //7        
                                new DataColumn("Computer Fee"),       
                                new DataColumn("buss"),//9
                             
                                });

                        DataTable dttr = new DataTable();

                        for (int z = 0; z < dtadmission.Rows.Count; z++)
                          {

//                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dt = operation.GetTable4Command(termfeeselection);

//                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


//                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

//                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

//                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

//                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

//                            string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                            DataTable dtbus = operation.GetTable4Command(bus);

//                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where  Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode);
//                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


//                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
//                            totaltermfee += termfee;

//                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
//                            totalbookfee += bookfee;

//                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
//                            totaluniformfee += uniformfee;

//                            decimal otherfee = Convert.ToDecimal(dtotherfeee.Rows[0][0]);
//                            totalother += otherfee;

//                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
//                            totaltutionfee += tutionfee;

//                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
//                            totaladmissionfee += admissionfeeexam;

//                              string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dt = operation.GetTable4Command(termfeeselection);

//                              string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dtbook = operation.GetTable4Command(bookfeeselection);


//                              string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

//                              string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

//                              string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

//                              string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

//                              string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                              DataTable dtcomputer = operation.GetTable4Command(computerfee);



                              string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6} ),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}   and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dt = operation.GetTable4Command(termfeeselection);

                              string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                              string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                              string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                              string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                              string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}' and Class_name='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                              string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dtbus = operation.GetTable4Command(bus);

                              string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                              DataTable dtcomputer = operation.GetTable4Command(computerfee);


                              decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                              totaltermfee += termfee;

                              decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                              totalbookfee += bookfee;

                              decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                              totaluniformfee += uniformfee;

                              decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                              totalother += otherfee;

                              decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                              totaltutionfee += tutionfee;

                              decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                              totaladmissionfee += admissionfeeexam;


                              sb.Append("<tr>");
                              sb.Append("<td>" + counter + "</td>");  
                              sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                              sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                              sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                              sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                              sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                              sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                              sb.Append("<td>" + dtcomputer.Rows[0][0] + "</td>");
                             // sb.Append("<td>" + batchcode + "</td>");
                              sb.Append("</tr>");

                              counter += 1;
                      

                            //sb.Append("<tr>");
                            //sb.Append("<td>" + dtadmission.Rows[z][0] + "</td>");
                            //sb.Append("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            //sb.Append("<td>" + dt.Rows[0][0] + "</td>");
                            //sb.Append("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            //sb.Append("<td>" + dtuniform.Rows[0][0] + "</td>");
                            //sb.Append("<td>" + dtbook.Rows[0][0] + "</td>");
                            //sb.Append("<td>" + dtotherfeee.Rows[0][0] + "</td>");
                            //sb.Append("</tr>");
                        }
                    }

                }
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<tr style='background-color: cornsilk;'>");
                sb.Append("<td colspan='2'><b>TOTAL</b></td>");
                sb.Append("<td> <b>" + totaladmissionfee + "</b></td>");
                sb.Append("<td><b>" + totaltermfee + "</b></td>");
                sb.Append("<td><b>" + totaltutionfee + "</b></td>");
                sb.Append("<td><b>" + totaluniformfee + "</b></td>");
                sb.Append("<td><b>" + totalbookfee + "</b></td>");
                sb.Append("<td><b>" + totalother + "</b></td>");

            //    decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                grandtotaldsdsd = Convert.ToDecimal(totaladmissionfee + totaltermfee + totaltutionfee + totaluniformfee + totalbookfee + totalother);

                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width: 88%;'><br/>");
                sb.Append("<tr style='background-color: cornsilk;'>");
                sb.Append("<td colspan='5'> <b>GRAND TOTAL</b></td>");
                sb.Append("<td><b>" + grandtotaldsdsd + "</b></td>");

                sb.Append("</tr>");
                sb.Append("</table>");
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + filename + ".xls");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + filename + ".html");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + filename + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + filename + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {

        }
    }
}


