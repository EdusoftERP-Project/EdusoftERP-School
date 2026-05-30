using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Document_BonafiedRequestForm : System.Web.UI.Page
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
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string condition = "";
            if (BatchCode != "" && BatchCode != "SELECT" && BatchCode.ToLower() != "select")
            {
                condition += " and a.batch_code='" + BatchCode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                condition += " and c.student_code='" + student + "'";
            }


            string sql = string.Format(@"select distinct c.student_code,b.BatchCode,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,
Roman_Keyword class,b.total_fee 'Total',a.total_fee,ISNULL(a.Net_Fee,0) netfee,(Fee_Paid-(isnull(uniform_fee,0) - (ISNULL(book_fee,0)*(noofbookset)))) paidfee,
isdiscount,isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+',
'+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' 
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and a.Class_name=b.Batch_for and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=d.Acadmic_year and applicant_type = convert(varchar,c.student_code) and a.Acadmic_Year={1}
and a.division=d.division and a.batch_code=b.batchcode --and a.batch_code = '{0}' 
and isnull(iscancelled,0)=0 {2} 
", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    string discountpercent = "0"; decimal discountamount = 0;

                    string totalpaid = opration.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(row["student_code"])));

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                        discountpercent = Convert.ToInt32(row["discount"]).ToString() + "%";
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    else
                        discountamount = 0;

                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);

                    //if (Convert.ToInt32(row["isdiscount"]) == 1)
                    //    bussiness.BalanceFee = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(row["Total"]);
                    //else
                    //    bussiness.BalanceFee = decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);


                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        bussiness.BalanceFee = Convert.ToDecimal(row["total_fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(row["total_fee"]);
                    else
                        bussiness.BalanceFee = decimal.Round(Convert.ToDecimal(row["total_fee"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);

                    ilist.Add(bussiness);
                }
            }


        }
        catch (Exception)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string CreateBonafiedRequestForm(string studentcode, string type, int IsType,string count)
    {

        Document_BonafiedRequestForm gb = new Document_BonafiedRequestForm();

        string strmsg = "Error"; decimal discountamount = 0, BalanceFee = 0;
        OperationClass operation = new OperationClass();
        try
        {
            if (IsType == 2)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            
            {

                DataTable dt = operation.GetTable4Command(string.Format(@"
select distinct applicant_type, upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.class_name,upper(a.division) division,acadmicyear,b.BatchCode,b.total_fee 'Total',
a.total_fee,isdiscount,isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',b.total_fee 'Total',a.total_fee,ISNULL(a.Net_Fee,0) netfee,isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',
convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,ISNULL(a.Gr_Number,0)Gr_Number,a.roll_number,Roman_Keyword 'class'

from tbladmissionfeemaster a,tblstudentmaster d,tblbatchmaster b,tblcompanymaster c,tblclassmaster e 
where a.applicant_type=convert(varchar(10),d.student_code) and a.batch_code=b.batchCode and a.division=e.division and  
a.class_name=e.class_name and a.acadmic_year = c.CompanyCode and a.Acadmic_Year=b.Acadmic_Year and a.Class_name=b.Batch_for and d.student_code={0} and b.acadmic_year={1} and 
isnull(iscancelled,0)=0
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Miss";
                string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";

                if (dt != null)
                    if (dt.Rows.Count > 0)
                    {


                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)!=1)",
                           Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(dt.Rows[0]["applicant_type"])));

                        if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 2)
                            discountamount = (Convert.ToDecimal(dt.Rows[0]["discount"]) / 100) * Convert.ToDecimal(dt.Rows[0]["Total"]);

                        else if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(dt.Rows[0]["discount"] == "" ? "0.00" : dt.Rows[0]["discount"]);
                        else
                            discountamount = 0;
                        if (Convert.ToInt32(dt.Rows[0]["isdiscount"]) == 1)
                            BalanceFee = Convert.ToDecimal(dt.Rows[0]["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(dt.Rows[0]["Total"]);
                        else
                            BalanceFee = decimal.Round(Convert.ToDecimal(dt.Rows[0]["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount.ToString() == "" ? "0" : discountamount.ToString()) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)));

                        DataSet ds = new DataSet();
                        ds = new BonafiedRequestForm();
                        DataRow dr1 = ds.Tables["BonafiedRequest"].NewRow();
                        //dr1["Name"] = (MrMrs).ToUpper() + ". " + Convert.ToString(dt.Rows[0]["name"]).Trim();
                        dr1["Name"] =  Convert.ToString(dt.Rows[0]["name"]).Trim();
                        dr1["Acadamic_Year"] = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim();
                        dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                        dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                        dr1["MrMrs"] = MrMrs + ".";
                        dr1["SrNo"] = 1;
                        dr1["PendingFee"] = decimal.Round(Convert.ToDecimal(BalanceFee), 2, MidpointRounding.AwayFromZero);
                        dr1["RollNo"] = Convert.ToInt32(dt.Rows[0]["roll_number"]);
                        dr1["Gr_No"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"] == "" ? "0" : dt.Rows[0]["Gr_Number"]);
                        ds.Tables["BonafiedRequest"].Rows.Add(dr1);
                        HttpContext.Current.Session["BonafiedRequestForm"] = ds;
                        //DataTable dta = (DataTable)HttpContext.Current.Session["BonafiedRequestForm"];

                        

                        DataTable dta = ds.Tables[0];
                        HttpContext.Current.Session["BonafiedReqstForm"] = dta;
                        if (dta.Rows.Count > 0)
                        {
                            //operation.createBonafiedRequestinHtml_New(dta, "BonafiedRequest", "Bonafied Request Form");
                             gb.createBonafiedRequestinHtml(dta, "BonafiedRequest", "Bonafied Request Form", count);

                        }

                        strmsg = "Success";
                        Int32 ReceiptNo = Convert.ToInt32(
    operation.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));


                    }
            }
            else if (IsType == 1)
            {
                strmsg = "Success";
                gb.createBonafiedRequestinHtml_Balnk("Balnk_BonafiedRequest", "Blank Bonafied Request Form");
            }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    
    public void createBonafiedRequestinHtml_Balnk(string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            //if (dt.Rows.Count < 65536)
            //{
            OperationClass operation = new OperationClass();

            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            var str = address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
            //            sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
            //            sb.Append("<img style='width:120px; margin:0px; height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //            sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; </font><br/>
            //<font style='font-size:12.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
            //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
            //            sb.Append("</td></tr>");
            //            sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
            //            sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>" + HeaderName + "</u></h1></td></tr>");
            //sb.Append("<br><br>");
            // sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3' align='left'>Sr.No &nbsp;:&nbsp;" + count + " <br /></td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3' align='right'>Date:" + Convert.ToString(date) + " <br /> <br /></td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;To,</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;The Principal,</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + " </td></tr>");
            //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
            sb.Append("<tr><td style='height:20px;' colspan='3'></td></tr>");
            sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>Subject:Request for BonafideCertificate</u></h1></td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Respected Sir / Madam,</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;You are requested to kindly issue the bonafide certificate in the favour of :</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;</td></tr>");
            sb.Append("</Table>");
            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px; ' colspan='0'>&emsp;&emsp;1. Name of Student</td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;2. Standard </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;3. Division </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;4. Roll No </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;5. GR No </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;6. Year of study </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "</td></tr>");
            //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;7. Pending Fee </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + "<br /><br /></td></tr>");

            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='3'>&emsp;&emsp;Kindly do the needful. <br /></td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='3'>&emsp;&emsp;Reason For Applying: </td></tr>");
            sb.Append("<tr><td colspan='2'>&emsp;&emsp;&emsp;_________________________________________________________________________________________________________________________________________________________<br /><br /></td></tr>");
            sb.Append("<tr><td colspan='2'>&emsp;&emsp;&emsp;_________________________________________________________________________________________________________________________________________________________<br /><br /></td></tr>");
            sb.Append("<tr><td colspan='2'>&emsp;&emsp;&emsp;_________________________________________________________________________________________________________________________________________________________<br /><br /><br /></td></tr>");
            sb.Append("</Table>");
            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
            sb.Append("<tr><td style='font-size:17pt;font-weight: bold;line-height: 25px; ' colspan='3' align='right'>Your's Faithfully,&emsp;<br /><br /><br /></td></tr>");

            sb.Append("<br /><br /><tr><td colspan='1'>&emsp;__________________________________  </td><td style='font-size:17pt;font-weight: bold;line-height: 25px; ' colspan='3' align='right'>Guardian / Parent's</td></tr>");
            sb.Append("<br /><br /><tr><td style='font-size:17pt;font-weight: bold;line-height: 25px; colspan='1'>&emsp;Name Of The Applicant</td><td style='font-size:17pt;font-weight: bold;line-height: 25px; ' colspan='3' align='right'> </td></tr>");
            sb.Append("<tr><td style='font-size:17pt;font-weight: bold; ' colspan='3'>&emsp; &nbsp; </td></tr>");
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
            //}
        }
        catch (Exception d)
        {

        }
    }


    public void createBonafiedRequestinHtml(DataTable dt, string FileName, string HeaderName, string count)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string address = Convert.ToString(dtmain.Rows[0]["Address"]);               
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri;  width:100%;background:white; margin:0px auto;'>");
                //                sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:120px; margin:0px; height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:13.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //<font style='font-size:17.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp; &emsp; &emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //                sb.Append("</td></tr>");
                //                sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                //sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>" + HeaderName + "</u></h1></td></tr>");
                sb.Append("<br><br>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3' align='left'> &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;<br /></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3' align='right'>&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + " <br /> <br /></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;To,</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;The Principal,</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + " </td></tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<br /><br /><tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "<br /><br /></Td></Tr>");
                //QR Code Start                
                string moti = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name+of+Student%3A{0}%0AStd/Div%3A{1}+/+{2}%0ARoll+No%3A+{3}%0AGR+No%3A+{4}%0AYear+of+study%3A+{5}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["name"], dt.Rows[0]["Std"], dt.Rows[0]["div"], dt.Rows[0]["Rollno"], dt.Rows[0]["Gr_No"], dt.Rows[0]["Acadamic_Year"]);
                sb.Append("<tr><Td style='text-align:right;'><img style='width:85px;height:78px;margin-top: -135px;margin-right: 20px;' src=\"" + moti + "\"/></td></tr>");
                //QR Code close
                sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>Subject : Request for Bonafide Certificate</u></h1></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Respected Sir / Madam,</td></tr>");

                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;You are requested to kindly issue the Bonafide Certificate in the favour of :</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;</td></tr>");
                sb.Append("</Table>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px; ' colspan='0'>&emsp;&emsp;1. Name of Student</td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;2. Standard </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;3. Division </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Div"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;4. Roll No </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["RollNo"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;5. GR No </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Gr_No"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;6. Year of study </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Acadamic_Year"]) + "</td></tr>");
                //if (Convert.ToString(dt.Rows[0]["PendingFee"]) != "0" && Convert.ToString(dt.Rows[0]["PendingFee"]) != "" && Convert.ToString(dt.Rows[0]["PendingFee"]) != "0.00")
                //    sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;7. Pending Fee </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToDecimal(dt.Rows[0]["PendingFee"]) + ".00<br /><br /></td></tr>");

                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='3'>&emsp;&emsp;Kindly do the needful. <br /></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='3'>&emsp;&emsp;Reason For Applying: </td></tr>");
                sb.Append("<tr><td colspan='3'>&emsp;&emsp;&emsp;_____________________________________________________________________________________________________________________________________________________________<br /><br /></td></tr>");
                sb.Append("<tr><td colspan='3'>&emsp;&emsp;&emsp;_____________________________________________________________________________________________________________________________________________________________<br /><br /></td></tr>");
                sb.Append("<tr><td colspan='3'>&emsp;&emsp;&emsp;_____________________________________________________________________________________________________________________________________________________________<br /><br /><br /></td></tr>");
                sb.Append("</Table>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<tr><td style='font-size:17pt;font-weight: bold;line-height: 25px; ' colspan='3' align='right'>Your's Faithfully,&emsp;<br /></td></tr>");
                sb.Append("<br /><br /><tr><td colspan='1'>&emsp;__________________________________  </td><td style='font-size:17pt;font-weight: bold;line-height: 25px; ' colspan='3' align='right'>Guardian / Parent's</td></tr>");
                sb.Append("<br /><br /><tr><td style='font-size:17pt;font-weight: bold;line-height: 25px; colspan='1'>&emsp;Name of The Applicant</td><td style='font-size:17pt;font-weight: bold;line-height: 25px; ' colspan='3' align='right'> </td></tr>");
                sb.Append("<tr><td style='font-size:17pt;font-weight: bold; ' colspan='3'>&emsp; &nbsp; </td></tr>");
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
        }
        catch (Exception d)
        {

        }
    }


    [WebMethod]
    public static List<string> GetstudentCodeByBatch(string surname, string Batch, string std)
    {
        List<string> ilist = new List<string>(); string condition = "", selectstatment = "";
        OperationClass opration = new OperationClass();
        try
        {

            selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,class_name,Division 
from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%' or rtrim(ltrim(a.name)) like '%{1}%'
 or rtrim(ltrim(a.applicant_type)) = '{1}') and a.batch_Code='{2}' and class_name like'%{3}%'
order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Batch, std);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["class_name"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}
