using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_FeeChart : System.Web.UI.Page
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

        DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];

        if (Request.QueryString["Name"] == "Summary Report")
            normalexcelfileSummaryReport(dtview, "SummaryReport", "Summary Report");
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeeReceipt(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        decimal discountamount = 0;//percent = 0,
        List<BusinessEntities> ilist = new List<BusinessEntities>();


        try
        {
            decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
            string condition = "", condition1 = "";//student_fee = "";

            //  DateTime datestart = new DateTime();
            // DateTime dateend = new DateTime();

            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and CAST(a.Batch_Code as varchar(50))  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and CAST(a.Batch_Code as varchar(50))   in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToLower() != "yyy")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            //            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
            //upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
            //isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
            //isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1'
            //from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d, tblfeemaster e
            //where  a.applicant_type=e.applicant_no and a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
            //isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
            //d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
            //and applicant_type!='NEW' and a.acadmic_year={0} {1}   
            //order by a.Batch_Code,d.Created_on,Roll_Number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.name+' '+a.father_name+' '+a.surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1'
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
where  a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
 a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={0} {1}   
order by a.Batch_Code,d.Created_on,Roll_Number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dtadmission = operation.GetTable4Command(sqladmission);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    //{
                    //new DataColumn("SR NO"),         new DataColumn("Name"),
                    //new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    //new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    //new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    //new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES"), //9
                    // new DataColumn("CODE") //9
                    //});
                    {
                    new DataColumn("SR NO"),         new DataColumn("STUDENT NAME"),
                    new DataColumn("STANDARDD"),       new DataColumn("ROLL NO"),    //3    
                    new DataColumn("TOTAL AMOUNT"),      new DataColumn("PAID FEE"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATE FEES"), //9
                     new DataColumn("STUDENT CODE"),new DataColumn("ISCANCELLED")  //11
                    });
                DataView dvfilter = new DataView(dtadmission);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;
                    row[10] = "0"; row[11] = "";

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[11] = rr["IsCancelled"];
                        row[10] = rr["code"];
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
                        //                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(latefee),0) latefee from tblfeemaster   
                        //where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3)",
                        //                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));

                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' ",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), Convert.ToString(rr["Batch_Code"]), Convert.ToString(rr["STD"])));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' ",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), Convert.ToString(rr["Batch_Code"]), Convert.ToString(rr["STD"])));

                        row[9] = latefees;


                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }


                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            { row[6] = discountamount; }
                            else
                            {

                                row[6] = discountpercent;

                            }
                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission.Rows.Count > 0)
            {
                data = dtadmission.Clone();

                for (int i = 0; i < dtadmission.Rows.Count; i++)
                {
                    DataRow row = dtadmission.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }

                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"]==DBNull.Value?0:row["latefees"]);
                    //--bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATE FEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATE FEES"].ToString());
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);


                    //Start Aru
                    string ConcessionReason =
                        operation.ExecuteScalar4Command(string.Format(@"select isnull(concession_reason,'-')concession_reason from tbladmissionfeemaster where applicant_Type='{0}'  and Acadmic_Year={1}
union all
select isnull(discount_note,'-')concession_reason from tblfeemaster where applicant_no='{0}'  and Acadmic_Year={1}", Convert.ToString(row["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    //end

                    bussiness.ConcessionNo = ConcessionReason;
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }



                    bussiness.num = Convert.ToInt32(row["isdiscount"]);
                    string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
                Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //{
                    //    discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                    //}
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //{
                    //    discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    //}

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }




                    // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                    bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                    //--  bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //---  decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATE FEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATE FEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATE FEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATE FEES"].ToString());
                    grandlatefee += latefee;





                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //    discount += Convert.ToDecimal(discountamount);
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    //bussiness.GrandDiscount = discount;


                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount = Convert.ToDecimal(discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    if (pament == 1)
                    {

                        bussiness.GrandDiscount += discount;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }
                    }



                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            // bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            //bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            //bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            //bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance = Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        //balance = Convert.ToDecimal(bussiness.balanceamount);
                        balance = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee));

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.DanceFee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }


                }
            }
            //HttpContext.Current.Session["dt"] = ddt1;
            //---==-DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "TOTAL", "PAID", "DISCOUNT", "BALANCE", "DISCOUNTAMT", "LATEFEES");
            //-=---=- WRKING            //DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "CODE", "TOTAL", "PAID", "LATEFEES", "DISCOUNT", "BALANCE");
           // DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "STUDENT NAME", "STANDARDD", "ROLL NO", "STUDENT CODE", "TOTAL AMOUNT", "PAID FEE", "LATE FEES", "DISCOUNT", "BALANCE");

            DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "STUDENT CODE", "STANDARDD", "ROLL NO", "STUDENT NAME", "TOTAL AMOUNT", "PAID FEE", "LATE FEES", "DISCOUNT", "BALANCE", "ISCANCELLED");
           
            HttpContext.Current.Session["dt"] = null;
            HttpContext.Current.Session["dt"] = dta;
            HttpContext.Current.Session["Reportid"] = "4";
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }



    [WebMethod]
    public static void ViewFile(Int32 pament)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["cancel"];
            Reports_FeeChart dfsd = new Reports_FeeChart();
            dfsd.createhtmlFeechartReg(dtadmission, "FeechartRegister", "Fee Chart Register", 0, pament);
        }
        catch (Exception ex)
        {
            throw;
        }
    }



    [WebMethod]
    public static void ViewFile1(string student, string batchcode, string ClassID, string Division, Int32 pament)
    // public static void ViewFile1( string student, string batchcode)
    {
        //  DateTime datestart = new DateTime();
        // DateTime dateend = new DateTime();
        Reports_FeeChart dr = new Reports_FeeChart();
        try
        {

            OperationClass operation = new OperationClass();
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];


            dr.createhtmlFeechartReg1(dtadmission1, dtadmission2, dtadmission3, dtadmission4, "FeechartRegister", "Fee Chart Register", 0, pament);
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    [WebMethod]
    public void createhtmlFeechartReg1(DataTable dt, DataTable dt2, DataTable dt3, DataTable dt4, string FileName, string HearderName, Int32 MinusColumn, Int32 pament)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            decimal Total = 0, Total1 = 0, Total2 = 0, Total3 = 0;
            decimal Paid = 0, Paid2 = 0, Paid3 = 0, Paid4 = 0;
            decimal Discount = 0, Discount2 = 0, Discount3 = 0, Discount4 = 0;
            decimal Balance = 0, Balance2 = 0, Balance3 = 0, Balance4 = 0;
            decimal latefees = 0, latefees2 = 0, latefees3 = 0, latefees4 = 0;

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");

            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; COLOR:BLUE; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:900px;font-weight:bold; color:red; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");


                if (dt4 != null)
                {
                    Int32 columncount1 = dt4.Columns.Count - MinusColumn;
                    sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt4.Rows.Count <= 65536)
                    {
                        int count = 1;


                        sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt4.Rows[0]["Std"] + "</td></tr><TR>");
                        sb.Append("<td>Sr.No.</td>");

                        for (Int32 z = 0; z < columncount; z++)
                        {
                            if (z != 8)
                            {
                                sb.Append("<Td align='center'>");
                                sb.Append("<B>");
                                sb.Append(dt4.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                        }
                        sb.Append("</TR>");
                        foreach (DataRow row in dt4.Rows)
                        {
                            sb.Append("<TR>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i != 8)
                                {
                                    if (i == 1 || i == 2)
                                        sb.Append("<Td align='left'>");
                                    else if (i == 0 || i == 3)
                                        sb.Append("<Td align='center'>");
                                    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                        sb.Append("<Td align='right'>");

                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");
                                }
                                if (i == 4 && Convert.ToString(row[6]) != "RTE")
                                    Total += Convert.ToDecimal(row[4]);
                                else if (i == 5)
                                    Paid += Convert.ToDecimal(row[5]);
                                else if (i == 8)
                                    Discount += Convert.ToDecimal(row[8]);
                                else if (i == 7)
                                    Balance += Convert.ToDecimal(row[7]);
                                else if (i == 9)
                                    latefees += Convert.ToDecimal(row[9]);



                            }
                            sb.Append("</TR>");
                        }
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                    sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + latefees + "</b><td>");
                    sb.Append("</TR>");

                    sb.Append("</Table>");
                    sb.Append("</font>");
                }
                sb.Append("<br/><br/>");

                if (dt != null)
                {
                    Int32 columncount1 = dt.Columns.Count - MinusColumn;
                    sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt.Rows.Count <= 65536)
                    {
                        int count = 1;


                        sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt.Rows[0]["Std"] + "</td></tr><TR>");
                        // sb.Append("<td>Sr.No.</td>");

                        for (Int32 z = 0; z < columncount; z++)
                        {
                            if (z != 8)
                            {
                                sb.Append("<Td align='center'>");
                                sb.Append("<B>");
                                sb.Append(dt.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                        }
                        sb.Append("</TR>");
                        foreach (DataRow row in dt.Rows)
                        {
                            sb.Append("<TR>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i != 8)
                                {
                                    if (i == 1 || i == 2)
                                        sb.Append("<Td align='left'>");
                                    else if (i == 0 || i == 3)
                                        sb.Append("<Td align='center'>");
                                    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                        sb.Append("<Td align='right'>");

                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");
                                }
                                if (i == 4 && Convert.ToString(row[6]) != "RTE")
                                    Total += Convert.ToDecimal(row[4]);
                                else if (i == 5)
                                    Paid += Convert.ToDecimal(row[5]);
                                else if (i == 8)
                                    Discount += Convert.ToDecimal(row[8]);
                                else if (i == 7)
                                    Balance += Convert.ToDecimal(row[7]);
                                else if (i == 9)
                                    latefees += Convert.ToDecimal(row[9]);



                            }
                            sb.Append("</TR>");
                        }
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                    sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + latefees + "</b><td>");
                    sb.Append("</TR>");

                    sb.Append("</Table>");
                    sb.Append("</font>");
                }
                sb.Append("<br/><br/>");



                if (dt2 != null)
                {
                    Int32 columncount1 = dt2.Columns.Count - MinusColumn;
                    sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt2.Rows.Count <= 65536)
                    {
                        int count = 1;


                        sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt2.Rows[0]["Std"] + "</td></tr><TR>");
                        // sb.Append("<td>Sr.No.</td>");

                        for (Int32 z = 0; z < columncount; z++)
                        {
                            if (z != 8)
                            {
                                sb.Append("<Td align='center'>");
                                sb.Append("<B>");
                                sb.Append(dt2.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                        }
                        sb.Append("</TR>");
                        foreach (DataRow row in dt2.Rows)
                        {
                            sb.Append("<TR>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i != 8)
                                {
                                    if (i == 1 || i == 2)
                                        sb.Append("<Td align='left'>");
                                    else if (i == 0 || i == 3)
                                        sb.Append("<Td align='center'>");
                                    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                        sb.Append("<Td align='right'>");

                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");
                                }
                                if (i == 4 && Convert.ToString(row[6]) != "RTE")
                                    Total += Convert.ToDecimal(row[4]);
                                else if (i == 5)
                                    Paid += Convert.ToDecimal(row[5]);
                                else if (i == 8)
                                    Discount += Convert.ToDecimal(row[8]);
                                else if (i == 7)
                                    Balance += Convert.ToDecimal(row[7]);
                                else if (i == 9)
                                    latefees += Convert.ToDecimal(row[9]);



                            }
                            sb.Append("</TR>");
                        }
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                    sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + latefees + "</b><td>");
                    sb.Append("</TR>");

                    sb.Append("</Table>");
                    sb.Append("</font>");
                }
                sb.Append("<br/><br/>");
                if (dt3 != null)
                {
                    Int32 columncount1 = dt3.Columns.Count - MinusColumn;
                    sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt3.Rows.Count <= 65536)
                    {
                        int count = 1;


                        sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt3.Rows[0]["Std"] + "</td></tr><TR>");
                        //  sb.Append("<td>Sr.No.</td>");

                        for (Int32 z = 0; z < columncount; z++)
                        {
                            if (z != 8)
                            {
                                sb.Append("<Td align='center'>");
                                sb.Append("<B>");
                                sb.Append(dt3.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                        }
                        sb.Append("</TR>");
                        foreach (DataRow row in dt3.Rows)
                        {
                            sb.Append("<TR>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i != 8)
                                {
                                    if (i == 1 || i == 2)
                                        sb.Append("<Td align='left'>");
                                    else if (i == 0 || i == 3)
                                        sb.Append("<Td align='center'>");
                                    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                        sb.Append("<Td align='right'>");

                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");
                                }
                                if (i == 4 && Convert.ToString(row[6]) != "RTE")
                                    Total += Convert.ToDecimal(row[4]);
                                else if (i == 5)
                                    Paid += Convert.ToDecimal(row[5]);
                                else if (i == 8)
                                    Discount += Convert.ToDecimal(row[8]);
                                else if (i == 7)
                                    Balance += Convert.ToDecimal(row[7]);
                                else if (i == 9)
                                    latefees += Convert.ToDecimal(row[9]);



                            }
                            sb.Append("</TR>");
                        }
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                    sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
                    sb.Append("<Td align='right'><b>" + latefees + "</b><td>");
                    sb.Append("</TR>");

                    sb.Append("</Table>");
                    sb.Append("</font>");
                }
                sb.Append("<br/><br/>");

            }

            decimal AllTotal = Total1 + Total2 + Total3 + Total;
            decimal AllPaid = Paid + Paid2 + Paid3 + Paid4;
            decimal AllDiscount = Discount2 + Discount3 + Discount4 + Discount;
            decimal AllBalance = Balance2 + Balance3 + Balance + Balance4;
            decimal Alllatefees = latefees2 + latefees3 + latefees4 + latefees;
            //  decimal Cashall = 0, Chequeall = 0;
            // Cashall = Cash + Cash1 + Cash2 + Cash3;
            // Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;

            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");


            sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>" + AllTotal + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>" + AllPaid + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>" + AllDiscount + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>" + AllBalance + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>" + Alllatefees + "</b><td>");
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
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    public static List<BusinessEntities> getkinder(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();

        decimal discountamount = 0; //percent = 0, 
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtadmission1 = new DataTable();
        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;

        string condition = "", condition1 = "";// student_fee = "";
        try
        {



            //DateTime datestart = new DateTime();
            //DateTime dateend = new DateTime();

            //if (student != "" && student.ToLower() != "yyy")
            //{
            //    condition1 += " and applicant_no=" + student.Trim();
            //    condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            //}
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'jr%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'jr%' ";

            //                        string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
            //upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
            //isnull(IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,isdiscount,
            //isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,a.latefees
            //from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
            //where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
            //isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
            //d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
            //and applicant_type!='NEW' and a.acadmic_year={1} {0} 
            //order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
            //upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
            //isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
            //isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,e.latefee,a.latefees
            //from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d, tblfeemaster e
            //where  a.applicant_type=e.applicant_no and a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
            //isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
            //d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
            //and applicant_type!='NEW' and a.acadmic_year={1} {0} 
            //order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
where  a.applicant_type=e.applicant_no and a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={0} {1}  
order by a.Batch_Code,d.Created_on,Roll_Number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            dtadmission1 = operation.GetTable4Command(sqladmission);

            if (dtadmission1.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES") //9

                    });
                DataView dvfilter = new DataView(dtadmission1);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission1, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission1, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];

                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;



                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }


                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission1.Rows.Count > 0)
            {
                data = dtadmission1.Clone();

                for (int i = 0; i < dtadmission1.Rows.Count; i++)
                {
                    DataRow row = dtadmission1.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"]==DBNull.Value?0:row["latefees"]);
                    // bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));


                    if (pament == 1)
                    {

                        bussiness.GrandTotal = total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal = total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal = total;
                        }

                    }

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }



                    bussiness.num = Convert.ToInt32(row["isdiscount"]);
                    string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
               Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }




                    // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                    bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    grandlatefee += latefee;





                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //    discount += Convert.ToDecimal(discountamount);
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    //bussiness.GrandDiscount = discount;


                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount = Convert.ToDecimal(discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    if (pament == 1)
                    {

                        bussiness.GrandDiscount += discount;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }
                    }

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.DanceFee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);


                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                    // ilist.Add(bussiness);

                }
            }
            //HttpContext.Current.Session["dt"] = ddt1;
            DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "TOTAL", "PAID", "DISCOUNT", "BALANCE", "DISCOUNTAMT", "LATEFEES");
            HttpContext.Current.Session["dt4"] = null;
            HttpContext.Current.Session["dt4"] = dta;
            HttpContext.Current.Session["Reportid"] = "4";
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        DataTable dtadmission2 = new DataTable();
        decimal discountamount = 0; //discountamount = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
        string condition = "", condition1 = "";// student_fee = "";

        try
        {




            // datestart = new DateTime();
            //DateTime dateend = new DateTime();

            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

            //            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
            //upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
            //isnull(IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,isdiscount,
            //isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,a.latefees
            //from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
            //where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
            //isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
            //d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
            //and applicant_type!='NEW' and a.acadmic_year={1} {0} 
            //order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d 
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            dtadmission2 = operation.GetTable4Command(sqladmission);

            if (dtadmission2.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES") //9

                    });
                DataView dvfilter = new DataView(dtadmission2);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission2, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission2, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
     Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;



                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else


                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }


                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission2.Rows.Count > 0)
            {
                data = dtadmission2.Clone();

                for (int i = 0; i < dtadmission2.Rows.Count; i++)
                {
                    DataRow row = dtadmission2.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"] == DBNull.Value ? 0 : row["latefees"]);
                    //bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }


                    bussiness.num = Convert.ToInt32(row["isdiscount"]);

                    string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
                 Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }




                    // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                    bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    grandlatefee += latefee;





                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //    discount += Convert.ToDecimal(discountamount);
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    //bussiness.GrandDiscount = discount;


                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount = Convert.ToDecimal(discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    if (pament == 1)
                    {

                        bussiness.GrandDiscount += discount;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }
                    }

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }

                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.DanceFee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);

                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                    // ilist.Add(bussiness);

                }
            }
            //HttpContext.Current.Session["dt"] = ddt1;
            DataTable dta = dtmain.DefaultView.ToTable(true, "code", "SR NO", "Name", "STD", "RN", "TOTAL", "PAID", "DISCOUNT", "BALANCE", "DISCOUNTAMT", "LATEFEES");
             HttpContext.Current.Session["dt1"] = null;
            HttpContext.Current.Session["dt1"] = dta;
            HttpContext.Current.Session["Reportid"] = "4";
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities>getprimary(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        DataTable dtadmission4 = new DataTable();
        decimal discountamount = 0;//percent = 0,
        List<BusinessEntities> ilist = new List<BusinessEntities>();



        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
        string condition = "", condition1 = ""; //student_fee = "";


        try
        {



            // DateTime datestart = new DateTime();
            //DateTime dateend = new DateTime();

            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }

            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";


            //            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
            //upper(a.Name+' '+a.Father_Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
            //isnull(IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,isdiscount,
            //isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,a.latefees
            //from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
            //where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
            //isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
            //d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
            //and applicant_type!='NEW' and a.acadmic_year={1} {0} 
            //order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Name+' '+a.Father_Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d 
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            dtadmission4 = operation.GetTable4Command(sqladmission);

            if (dtadmission4.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES") //9

                    });
                DataView dvfilter = new DataView(dtadmission4);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission4, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission4, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;



                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }



                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission4.Rows.Count > 0)
            {
                data = dtadmission4.Clone();

                for (int i = 0; i < dtadmission4.Rows.Count; i++)
                {
                    DataRow row = dtadmission4.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"] == DBNull.Value ? 0 : row["latefees"]);
                    // bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }


                    bussiness.num = Convert.ToInt32(row["isdiscount"]);

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    }

                    bussiness.DiscountFee = Convert.ToDecimal(row["discount"]);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefee"] == DBNull.Value ? "0" : row["latefee"]);
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount += Convert.ToDecimal(discountamount);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    bussiness.GrandDiscount = discount;

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.DanceFee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                    // ilist.Add(bussiness);

                }
            }
            if (dtmain.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = ddt1;
                DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "TOTAL", "PAID", "DISCOUNT", "BALANCE", "DISCOUNTAMT", "LATEFEES");
                HttpContext.Current.Session["dt2"] = null;
                HttpContext.Current.Session["dt2"] = dta;
                HttpContext.Current.Session["Reportid"] = "4";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getsecondary(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        DataTable dtadmission3 = new DataTable();
        decimal discountamount = 0;//percent = 0,
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
        string condition = "", condition1 = "";// student_fee = "";
        try
        {



            //  DateTime datestart = new DateTime();
            // DateTime dateend = new DateTime();

            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";


            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Name+' '+a.Father_Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d 
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);


            dtadmission3 = operation.GetTable4Command(sqladmission);

            if (dtadmission3.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES") //9

                    });
                DataView dvfilter = new DataView(dtadmission3);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission3, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission3, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;



                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }


                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission3.Rows.Count > 0)
            {
                data = dtadmission3.Clone();

                for (int i = 0; i < dtadmission3.Rows.Count; i++)
                {
                    DataRow row = dtadmission3.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //  bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }


                    bussiness.num = Convert.ToInt32(row["isdiscount"]);
                    string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }




                    // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                    bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    grandlatefee += latefee;





                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //    discount += Convert.ToDecimal(discountamount);
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    //bussiness.GrandDiscount = discount;


                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount = Convert.ToDecimal(discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    if (pament == 1)
                    {

                        bussiness.GrandDiscount += discount;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }
                    }

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }

                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.DanceFee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                    //ilist.Add(bussiness);

                }
            }
            if (dtmain.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = ddt1;
                DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "TOTAL", "PAID", "DISCOUNT", "BALANCE", "DISCOUNTAMT", "LATEFEES");
                HttpContext.Current.Session["dt3"] = null;
                HttpContext.Current.Session["dt3"] = dta;
                HttpContext.Current.Session["Reportid"] = "4";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    public void createhtmlFeechartReg(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, Int32 pament)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefees = 0;
            int count = 1;

            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");

                sb.Append("<td><b>Sr.No</b></td>");
                sb.Append("<td><b>Student Code</b></td>");
                sb.Append("<td><b>Standard/Div</b></td>");
                sb.Append("<td><b>Roll No.</b></td>");
                
                sb.Append("<td><b> Student Name</b></td>");
                sb.Append("<td><b>Total Amount</b></td>");
                sb.Append("<td><b>Paid Fee</b></td>");
                sb.Append("<td><b>Late Fees</b></td>");
                sb.Append("<td><b>Concession Fee</b></td>");
                sb.Append("<td><b>Concession Reasons</b></td>");
                sb.Append("<td><b>Balance Fee</b></td>");

                //for (Int32 z = 0; z < columncount; z++)
                //{
                //    if (z <= 10)
                //    {
                //        sb.Append("<Td align='center'>");
                //        sb.Append("<B>");
                //        sb.Append(dt.Columns[z].ColumnName);
                //        sb.Append("</B>");
                //        sb.Append("</Td>");
                //    }
                //}
                sb.Append("</TR>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='left'>" + count + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["STUDENT CODE"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["STANDARDD"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["ROLL NO"] + "</Td>");

                    if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<Td align='left' style='color:red;'>" + dt.Rows[i]["STUDENT NAME"] + " (Cancelled)</Td>");
                    }
                    else{
                        sb.Append("<Td align='left'>" + dt.Rows[i]["STUDENT NAME"] + "</Td>");
                    }

                    sb.Append("<Td align='right'>" + dt.Rows[i]["TOTAL AMOUNT"] + "</Td>");
                    Total += Convert.ToDecimal(dt.Rows[i]["TOTAL AMOUNT"]);

                    sb.Append("<Td align='right'>" + dt.Rows[i]["PAID FEE"] + "</Td>");
                    Paid += Convert.ToDecimal(dt.Rows[i]["PAID FEE"]);

                    sb.Append("<Td align='right'>" + dt.Rows[i]["LATE FEES"] + "</Td>");
                    latefees += Convert.ToDecimal(dt.Rows[i]["LATE FEES"]);

                    sb.Append("<Td align='right'>" + dt.Rows[i]["DISCOUNT"] + "</Td>");
                    Discount += Convert.ToDecimal(dt.Rows[i]["DISCOUNT"]);

                    //Start Aru
                    string ConcessionReason =
                        operation.ExecuteScalar4Command(string.Format(@"select isnull(concession_reason,'-')concession_reason from tbladmissionfeemaster where applicant_Type='{0}'  and Acadmic_Year={1}
union all
select isnull(discount_note,'-')concession_reason from tblfeemaster where applicant_no='{0}'  and Acadmic_Year={1}", dt.Rows[i]["STUDENT CODE"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    //end

                    sb.Append("<Td align='right'>" + ConcessionReason + "</Td>");

                    sb.Append("<Td align='right'>" + dt.Rows[i]["BALANCE"] + "</Td>");
                    Balance += Convert.ToDecimal(dt.Rows[i]["BALANCE"]);
                    sb.Append("<TR>");
                    count++;
                }
                    

            }
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
            //sb.Append("<Td align='right'></Td>");
            sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
            sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
            sb.Append("<Td align='right'><b>" + latefees + "</b></td>");
            sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
            
            sb.Append("<Td align='right' colspan='2'><b>" + Balance + "</b></Td>");

            sb.Append("</TR>");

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

    private void NormalExcelFileFeeChart(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //string date = (string)HttpContext.Current.Session["date"];
            OperationClass opera = new OperationClass();
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + "_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                DataTable dts = operation.GetTable4Command("select upper(CompanyName) as CompanyName,Address,acadmicyear from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold; font-size:18px; font-family:algerian; margin:0px;'>" + Convert.ToString(dts.Rows[0]["CompanyName"]) + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(dts.Rows[0]["Address"]) + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px; font margin:0px;'> Acadmic Yeat :&emsp;" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;
                int count = 1;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");

                    context.Response.Write("<td><b> Student Name</b></td>");
                    context.Response.Write("<td><b>Total Amount</b></td>");
                    context.Response.Write("<td><b>Paid Fee</b></td>");
                    context.Response.Write("<td><b>Late Fees</b></td>");
                    context.Response.Write("<td><b>Concession Fee</b></td>");
                    context.Response.Write("<td><b>Balance Fee</b></td>");

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td align='left'>" + count + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["STUDENT CODE"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["STANDARDD"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["ROLL NO"] + "</Td>");

                        if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            context.Response.Write("<Td align='left' style='color:red;'>" + dt.Rows[i]["STUDENT NAME"] + " (Cancelled)</Td>");
                        }
                        else
                        {
                            context.Response.Write("<Td align='left'>" + dt.Rows[i]["STUDENT NAME"] + "</Td>");
                        }

                        context.Response.Write("<Td align='right'>" + dt.Rows[i]["TOTAL AMOUNT"] + "</Td>");
                        Total += Convert.ToDecimal(dt.Rows[i]["TOTAL AMOUNT"]);

                        context.Response.Write("<Td align='right'>" + dt.Rows[i]["PAID FEE"] + "</Td>");
                        Paid += Convert.ToDecimal(dt.Rows[i]["PAID FEE"]);

                        context.Response.Write("<Td align='right'>" + dt.Rows[i]["LATE FEES"] + "</Td>");
                        latefee += Convert.ToDecimal(dt.Rows[i]["LATE FEES"]);

                        context.Response.Write("<Td align='right'>" + dt.Rows[i]["DISCOUNT"] + "</Td>");
                        Discount += Convert.ToDecimal(dt.Rows[i]["DISCOUNT"]);

                        context.Response.Write("<Td align='right'>" + dt.Rows[i]["BALANCE"] + "</Td>");
                        Balance += Convert.ToDecimal(dt.Rows[i]["BALANCE"]);
                        context.Response.Write("<TR>");
                        count++;
                    }
                
                }
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");

                context.Response.Write("<Td align='right'><b>" + Total + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Paid + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Discount + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + latefee + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Balance + "</b></Td>");
               

                context.Response.Write("</TR>");

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                HttpContext.Current.Session["Reportid"] = "0";
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

    private void normalexcelfileSummaryReport(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //  DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;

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
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    //if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    //    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    ////for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");

                    context.Response.Write("<td><b> Student Name</b></td>");
                    context.Response.Write("<td><b>Total Amount</b></td>");
                    context.Response.Write("<td><b>Paid Fee</b></td>");
                    context.Response.Write("<td><b>Late Fees</b></td>");
                    context.Response.Write("<td><b>Concession Fee</b></td>");
                    context.Response.Write("<td><b>Concession Reasons</b></td>");
                    context.Response.Write("<td><b>Balance Fee</b></td>");

                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");

                        context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["STUDENT CODE"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["STANDARDD"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["ROLL NO"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["STUDENT NAME"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["TOTAL AMOUNT"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["PAID FEE"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["LATE FEES"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["DISCOUNT"].ToString() + "</td>");
                        //Start Aru
                        string ConcessionReason =
                            operation.ExecuteScalar4Command(string.Format(@"select isnull(concession_reason,'-')concession_reason from tbladmissionfeemaster where applicant_Type='{0}'  and Acadmic_Year={1}
union all
select isnull(discount_note,'-')concession_reason from tblfeemaster where applicant_no='{0}'  and Acadmic_Year={1}", dt.Rows[j]["STUDENT CODE"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        //end


                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + ConcessionReason + "</td>");

                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + (Convert.ToDecimal(dt.Rows[j]["BALANCE"].ToString()) - Convert.ToDecimal(dt.Rows[j]["DISCOUNT"].ToString())) + "</td>");

                            if (dt.Rows[j]["TOTAL AMOUNT"].ToString()!="" && dt.Rows[j]["PAID FEE"].ToString() != "RTE")
                                Total += Convert.ToDecimal(dt.Rows[j]["TOTAL AMOUNT"].ToString());
                            if ((dt.Rows[j]["PAID FEE"].ToString())!="")
                                Paid += Convert.ToDecimal(dt.Rows[j]["PAID FEE"].ToString());
                            if ((dt.Rows[j]["DISCOUNT"].ToString()) != "")
                                Discount += Convert.ToDecimal(dt.Rows[j]["DISCOUNT"].ToString());
                            if ((dt.Rows[j]["BALANCE"].ToString()) != "")
                                Balance += Convert.ToDecimal(dt.Rows[j]["BALANCE"].ToString()) - Convert.ToDecimal(dt.Rows[j]["DISCOUNT"].ToString());
                            if ((dt.Rows[j]["LATE FEES"].ToString()) != "")
                                latefee += Convert.ToDecimal(dt.Rows[j]["LATE FEES"].ToString());


                        //for (int i = 0; i < ColumnNo; i++)
                        //{
                        //    context.Response.Write("<Td>");
                        //    context.Response.Write(row[i].ToString());
                        //    context.Response.Write("</Td>");
                        //}
                        context.Response.Write("</TR>");
                        count++;
                    }
                }

                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                context.Response.Write("<Td><b>" + Total + "</b></Td>");
                context.Response.Write("<Td><b>" + Paid + "</b></Td>");
                context.Response.Write("<Td><b>" + latefee + "</b></Td>");
                context.Response.Write("<Td><b>" + Discount + "</b></Td>");
                
                context.Response.Write("<Td colspan='2'><b>" + Balance + "</b></Td>");


                context.Response.Write("</TR>");

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

}

