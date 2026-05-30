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

public partial class Document_LeavingRequestForm : System.Web.UI.Page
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
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student, string year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                condition += " and c.student_code='" + student + "'";
            }
            //string sql = string.Format("select c.student_code,a.batch_id,BatchCode,upper(a.name) +' '+upper(a.father_name)+' '+upper(a.surname) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and Acadmic_Year={1}) and c.student_code not in (select StudentCode from tblstudentMarksDetails where Acadmic_Year={1} and batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))))) order by c.student_code", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string sql = string.Format(@"select distinct c.student_code,a.batch_code,a.total_fee,isdiscount,isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',b.total_fee 'Total',a.total_fee,ISNULL(a.Net_Fee,0) netfee,isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,
a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)
+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) 
end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and a.Class_name=b.Batch_for and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=d.Acadmic_year  and
applicant_type = convert(varchar,c.student_code) and a.division=d.division and a.batch_code=b.batchcode and a.batch_code = '{0}' and 
isnull(iscancelled,0)=0 {2}", BatchCode, Convert.ToInt32(year), condition);

            DataTable dt = opration.GetTable4Command(sql);
            decimal discountamount = 0, BalanceFee = 0;
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    string totalpaid = opration.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
isnull((select isnull(sum(receipt_amount),0)+ISNULL(Discount,0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0}  and fee_type in (9,3) and isnull(isbounced,0)!=1 group by Discount),0)",
                       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["student_code"])));

                    if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 2)
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);

                    else if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 1)
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    else
                        discountamount = 0;

                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        bussiness.BalanceFee = Convert.ToDecimal(row["total_fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(row["total_fee"]);
                    else
                        bussiness.BalanceFee = decimal.Round(Convert.ToDecimal(row["total_fee"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                    //  bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception a)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string CreateBonafiedRequestForm(string studentcode, string year, int IsType)
    {
        Document_LeavingRequestForm lp = new Document_LeavingRequestForm();
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            if (IsType == 2)
            {
                DataTable dt = operation.GetTable4Command(string.Format(@"
select distinct applicant_type, upper(a.name) name,upper(a.surname) surname,b.total_fee 'Total',a.total_fee,isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'fullname',a.class_name,upper(a.division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,a.roll_number,a.batch_code,Roman_Keyword 'class',d.Father_Mobile_number
from tbladmissionfeemaster a,tblstudentmaster d,tblbatchmaster b,tblcompanymaster c,tblclassmaster e where a.applicant_type=convert(varchar(10),d.student_code) and a.class_name=e.class_name 
and a.Acadmic_Year=b.Acadmic_Year and a.Class_name=b.Batch_for and a.division=e.division and a.acadmic_year = c.CompanyCode and a.batch_code=b.batchcode 
and d.student_code={0} and isnull(iscancelled,0)=0
            ", studentcode, Convert.ToInt32(year)));


               

                if (dt != null)
                    if (dt.Rows.Count > 0)
                    {
//                        string strNo = operation.ExecuteScalar4Command(string.Format(@"insert into tblleavingcertificatedetails(StudentCode,Batchcode,class_name,division,name,roll_number,gr_number,created_by,acadmic_year)
//values({0},'{1}','{2}','{3}','{4}',{5},'{6}',{7},{8}) select @@identity", studentcode, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["class_name"]), Convert.ToString(dt.Rows[0]["division"]), Convert.ToString(dt.Rows[0]["fullname"]), Convert.ToString(dt.Rows[0]["roll_number"]), Convert.ToString(dt.Rows[0]["Gr_Number"]), HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string strNo = "1";

                      strmsg = CreateLeavingRequestForm(dt, strNo);

                        if (strmsg != "" && strmsg != "Error")
                        {
                            Int32 ReceiptNo =
    Convert.ToInt32(
    operation.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

//                            string insertstatement = string.Format(@"insert into tblfeemaster(
//                                        Acadmic_Year, Applicant_No, GR_Number, Batch_Id, Roll_Number, Receipt_Amount, Cheque_Date,
//                                Cheque_DD_No, Bank_Name, Branch, Created_On, Created_By, Class_name,Division,receipt_no,fee_type,Particulars)
// select {0},applicant_type,gr_number,batch_code,roll_number,5.00,null,0,'','',getdate(),{1},class_name,division,{2},8,'LEAVING REQUEST FORM FEE' 
//from tbladmissionfeemaster  where applicant_type='{3}' and acadmic_year={0} and isnull(iscancelled,0)=0
//                                        ", Convert.ToInt32(year),
//                                                          Convert.ToInt32(HttpContext.Current.Session["UserID"]),
//                                                      ReceiptNo, studentcode);
//                            operation.ExecuteScalar4Command(insertstatement);
                        }
                    }
            }
            else if (IsType == 1)
            {
                lp.createLeavingRequestinHtml("Blank_LeavingRequest", "Leaving Request Form");
                strmsg = "Success";
            }
            else if (IsType == 0)
            {
                strmsg = "Error";
            }
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }




    public void createLeavingRequestinHtml(string FileName, string HeaderName)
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
            //sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
            //            sb.Append("<img style='width:120px; margin:0px; height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //            sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
            //<font style='font-size:12.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
            //            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            //            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
            //            sb.Append("</td></tr>");
            //            sb.Append("<tr><td style='height:25px;' colspan='3'></td></tr>");
            //            sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>" + HeaderName + "</u></h1></td></tr>");

            //sb.Append("<br><br>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3' align='right'>Date &nbsp;:&nbsp;" + Convert.ToString(date) + " <br /> <br /></td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;To,</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;The Principal,</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + " </td></tr>");
            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
            sb.Append("<tr><td style='height:15px;' colspan='3'></td></tr>");
            sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>Subject:Request for Leaving Certificate</u></h1></td></tr>");

            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Respected Sir / Madam,</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Please request you to issue School Leaving Certificate of my Son/Daughter.</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;The necessary particulars are given below:</td></tr>");
            sb.Append("</Table>");
            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:30%' colspan='0'>&emsp;&emsp;1. Name</td><td style='font-size:14pt;font-weight: bold;'colspan='3'>" + " : &nbsp;</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:30%' colspan='0'>&emsp;&emsp;2. Standard </td><td style='font-size:14pt;font-weight: bold; width:30%'>" + " : </td><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:20%;' colspan='0'>3. Division </td><td style='font-size:14pt;font-weight: bold; width:20%'>" + " :</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;4. Roll No </td><td style='font-size:14pt;font-weight: bold; '>" + " : </td><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>5. GR No </td><td style='font-size:14pt;font-weight: bold; width:20%;'>" + " : </td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;6. Year of Study </td><td style='font-size:14pt;font-weight: bold; '>" + " :</td><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:20%;' colspan='0'>7. Pending Fees </td><td style='font-size:14pt;font-weight: bold; width:20%;'>" + " :</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;8. Date of Leaving </td><td style='font-size:14pt;font-weight: bold; '>" + " :&nbsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</u></td><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:20%;' colspan='0'>9. Mobile No </td><td style='font-size:14pt;font-weight: bold; width:30%'>" + " : &nbsp;</td></tr>");
            sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;10. Reason of Leaving </td><td style='font-size:14pt;font-weight: bold;'colspan='3'>" + " :&nbsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</u></td></tr>");

            sb.Append("<tr><td style='height:32px;' colspan='4'></td></tr>");
            sb.Append("<br/>");
            //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='3'>&emsp;&emsp;&emsp;&emsp; </u>&emsp;&emsp;&emsp;&emsp;</u>&nbsp;&emsp;&emsp;&emsp;</u>&emsp;&emsp;&emsp;&emsp;</u></td></tr>");

            //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 20px;' colspan='3'>&emsp;&emsp;&emsp; Class Teacher&emsp;&emsp;&emsp;&nbsp;&nbsp;Clerk&emsp;&emsp;&emsp;&nbsp;&nbsp;Principa&emsp;&emsp;&emsp;&nbsp;&nbsp;parent/Guardian <br /><br /></td></tr>");
            sb.Append("<tr><td style='width:20%'>&emsp;&emsp;___________</td><td>_________</td><td>_________</td><td>_____________</td></tr>");
            sb.Append("<tr><td>&emsp;&emsp;Class Teacher</td><td>&nbsp;&nbsp&nbsp;Clerk</td><td>&nbsp;&nbsp;Principal</td><td>Parents/Guardian</td></tr>");

            sb.Append("</Table>");
            sb.Append("<br/><br/>");
            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");

            sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;1. A months notice is to be given before withdrawal of pupil or the will be charged.</td></tr>");
            sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;2. If the name of an absent pupil has, through want of notice been entered in the register for the following</td></tr>");
            sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;&emsp;month, fees of that month are due even of absence continues.</td></tr>");
            sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;3. By order of the inspector of schools, those children who leave school in April must pay fees of May.</td></tr>");
            //sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;&emsp;pay fees of May.</td></tr>");

            sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;4. No leaving Certificate is given until all sums due to the school have been paid in full.</td></tr>");
            //sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;5. The L.C. will be posted to the given address if a stamped envelope is supplied together with the application</td></tr>");
            //sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;&emsp;form.</td></tr>");
            sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;5. If L.C. is taken after 15th May, 1st term fee and fee for the month of June will be charged.</td></tr>");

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
        catch (Exception d)
        {

        }
    }





    [WebMethod]
    public static string CreateLeavingRequestForm(DataTable dt, string strNo)
    {
        Document_LeavingRequestForm po = new Document_LeavingRequestForm();
        string strmsg = "Error"; decimal discountamount = 0, BalanceFee = 0;
        try
        {
            OperationClass operation = new OperationClass();

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Mistress";
            string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";

            if (dt != null)
                if (dt.Rows.Count > 0)
                {
                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)*noofuniformset) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)+isnull(Discount,0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in(3,9,4,12,13) and isnull(isbounced,0)!=1 group by Discount)",
                      Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(dt.Rows[0]["applicant_type"])));

                    if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 2)
                        discountamount = (Convert.ToDecimal(dt.Rows[0]["discount"]) / 100) * Convert.ToDecimal(dt.Rows[0]["Total"]);

                    else if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 1)
                        discountamount = Convert.ToDecimal(dt.Rows[0]["discount"] == "" ? "0.00" : dt.Rows[0]["discount"]);
                    else
                        discountamount = 0;

                    BalanceFee = decimal.Round(Convert.ToDecimal(dt.Rows[0]["total_fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount.ToString() == "" ? "0" : discountamount.ToString()) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)));

                    DataSet ds = new DataSet();
                    ds = new LeavingRequest();
                    DataRow dr1 = ds.Tables["LeavingRequestForm"].NewRow();

                    dr1["RefNo"] = Convert.ToString(strNo);
                    dr1["Surname"] = Convert.ToString(dt.Rows[0]["surname"]).Trim();
                    dr1["Name"] = Convert.ToString(dt.Rows[0]["fullname"]).ToUpper();
                    dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                    dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                    dr1["RollNo"] = Convert.ToString(dt.Rows[0]["roll_number"]);
                    dr1["MobileNo"] = Convert.ToString(dt.Rows[0]["Father_Mobile_number"]);
                    dr1["GrNo"] = Convert.ToString(dt.Rows[0]["Gr_Number"]);
                    dr1["Total"] = "0";
                    dr1["Paid"] = decimal.Round(Convert.ToDecimal(BalanceFee));
                    ds.Tables["LeavingRequestForm"].Rows.Add(dr1);
                    HttpContext.Current.Session["LeavingRequest"] = ds;

                    DataTable dta = ds.Tables[0];
                    HttpContext.Current.Session["LeavingRequestForm"] = dta;
                    if (dta.Rows.Count > 0)
                        po.createLeavingRequestinHtml(dta, "LeavingRequest", "Leaving Request Form");
                    strmsg = "Success";
                }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }


    public void createLeavingRequestinHtml(DataTable dt, string FileName, string HeaderName)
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
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:120px; margin:0px; height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Pragati Educational Trust</font><br/>
                //<font style='font-size:12.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //                sb.Append("</td></tr>");
                //                sb.Append("<tr><td style='height:25px;' colspan='3'></td></tr>");
                //sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>" + HeaderName + "</u></h1></td></tr>");

                //sb.Append("<br><br>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3'>&emsp;&emsp;Ref. No &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["RefNo"]) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + " <br /> <br /></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold; ' colspan='3'>&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + " <br /> <br /></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;To,</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;The Principal,</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + " </td></tr>");
                sb.Append("<tr><td style='height:15px;' colspan='3'></td></tr>");
                sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>Subject:Request for Leaving Certificate</u></h1></td></tr>");

                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Respected Sir / Madam,</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Please request you to issue School Leaving Certificate of my Son/Daughter.</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;The necessary particulars are given below:</td></tr>");
                sb.Append("</Table>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px; ' colspan='0'>&emsp;&emsp;1. Surname</td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Surname"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;2. Name </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;3. Standard </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;4. Date of Leaving </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</u></td></tr>");

                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;5. Reason of Leaving </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</u></td></tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:200px;' colspan='0'>&emsp;&emsp;6. Pending Fee </td><td style='font-size:14pt;font-weight: bold; '>" + " : &nbsp;" + Convert.ToString(dt.Rows[0]["Paid"]) + ".00</td></tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:30%' colspan='0'>&emsp;&emsp;1. Name</td><td style='font-size:14pt;font-weight: bold;'colspan='3'>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:30%' colspan='0'>&emsp;&emsp;2. Standard </td><td style='font-size:14pt;font-weight: bold; width:30%'>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "</td><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:20%;' colspan='0'>3. Division </td><td style='font-size:14pt;font-weight: bold; width:20%'>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["Div"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;4. Roll No </td><td style='font-size:14pt;font-weight: bold; '>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["RollNo"]) + "</td><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>5. GR No </td><td style='font-size:14pt;font-weight: bold; width:20%;'>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["GrNo"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;6. Year of Study </td><td style='font-size:14pt;font-weight: bold; '>" + " :&nbsp;" + Convert.ToString(dtmain.Rows[0]["acadmicyear"]) + "</td><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:20%;' colspan='0'>7. Pending Fees </td><td style='font-size:14pt;font-weight: bold; width:20%;'>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["Paid"]) + ".00</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;8. Date of Leaving </td><td style='font-size:14pt;font-weight: bold; '>" + " :&nbsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</u></td><td style='font-size:14pt;font-weight: bold;line-height: 30px; width:20%;' colspan='0'>9. Mobile No </td><td style='font-size:14pt;font-weight: bold; width:30%'>" + " :&nbsp;" + Convert.ToString(dt.Rows[0]["MobileNo"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='0'>&emsp;&emsp;10. Reason of Leaving </td><td style='font-size:14pt;font-weight: bold;'colspan='3'>" + " :&nbsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</u></td></tr>");

                //sb.Append("<tr><td style='height:32px;' colspan='3'></td></tr>");
                sb.Append("<tr><td style='height:32px;' colspan='4'></td></tr>");
                sb.Append("<br/>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px;' colspan='3'>&emsp;&emsp;&emsp; <u>&emsp;&emsp;&emsp;&emsp;&emsp;</u>&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; <u>&emsp;&emsp;&emsp;&emsp;&emsp;</u>&emsp;&emsp;&emsp;&emsp;&emsp;<u>&emsp;&emsp;&emsp;&emsp;&emsp;</u></td></tr>");

                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 20px;' colspan='3'>&emsp;&emsp;&emsp; Class Teacher&emsp;&emsp;&emsp;&emsp;&emsp; &nbsp;&nbsp;&emsp;&emsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;parent / Guardian <br /><br /></td></tr>");
                sb.Append("<tr><td style='width:20%'>&emsp;&emsp;___________</td><td>_________</td><td>_________</td><td>_____________</td></tr>");
                sb.Append("<tr><td>&emsp;&emsp;Class Teacher</td><td>&nbsp;&nbsp&nbsp;Clerk</td><td>&nbsp;&nbsp;Principal</td><td>Parents/Guardian</td></tr>");
                sb.Append("</Table>");
                sb.Append("<br />");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");

                sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;1. A months notice is to be given before withdrawal of pupil or the will be charged.</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;2. If the name of an absent pupil has, through want of notice been entered in the register for the following</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;&emsp;month, fees of that month are due even of absence continues.</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;3. By order of the inspector of schools, those children who leave school in April must pay fees of May.</td></tr>");
                //sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;&emsp;pay fees of May.</td></tr>");

                sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;4. No leaving Certificate is given until all sums due to the school have been paid in full.</td></tr>");
                //sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;5. The L.C. will be posted to the given address if a stamped envelope is supplied together with the application</td></tr>");
                //sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;&emsp;form.</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 20px; ' colspan='3'>&emsp;&emsp;5. If L.C. is taken after 15th May, 1st term fee and fee for the month of June will be charged.</td></tr>");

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




}
