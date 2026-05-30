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
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',c.gr_number,a.roll_number,Roman_Keyword class,
a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)
+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) 
end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and a.Class_name=b.Batch_for and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=d.Acadmic_year and a.Acadmic_Year={1} and
applicant_type = convert(varchar,c.student_code) and a.division=d.division and a.batch_code=b.batchcode and a.batch_code = '{0}' and 
isnull(iscancelled,0)=0 {2} and c.student_code not in (select distinct StudentCode from tblleavingcertificatedetails
where acadmic_year={1} and Isissued=0 or isissued=1)order by a.roll_number asc", BatchCode, Convert.ToInt32(year), condition);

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

    //public static string CreateWordFile(DataTable dt, string strNo)
    //{
    //    OperationClass operation = new OperationClass();
    //    try
    //    {

    //        StringBuilder strmomreport = new StringBuilder();

    //        string dataLogo = "";
    //        string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
    //        using (FileStream fs = new FileStream(path, FileMode.Open))
    //        {
    //            byte[] byt = new byte[fs.Length];
    //            fs.Read(byt, 0, (int)fs.Length);
    //            dataLogo = HexEncoding.ToString(byt);
    //        }

    //        strmomreport.Append(@"{\rtf1");
    //        strmomreport.Append(@"{\fonttbl{\fswiss Verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
    //        strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
    //        strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
    //        strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
    //        strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

    //        strmomreport.Append(@"\par\fs24\cf0\ql");
    //        string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);


    //        string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
    //        //strmomreport.Append(@"\par\fs26 \b");
    //        strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab");
    //        strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
    //        string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
    //        var strs = Address.Split(','); string a = "", b = "", cc = "";
    //        for (int i = 0; i < strs.Length; i++)
    //        {
    //            if (i > 2)
    //                b = b + " " + strs[i] ;
    //            else if (i < 3)
    //                a = a + " " + strs[i] + ",";
    //        }

    //        strmomreport.Append(@"\par \fs20 \b " + a + @"\b0 \cf0\qc");
    //        strmomreport.Append(@"\par \fs20 \b " + b + @"\b0 \cf0\qc");
    //        strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");


    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par\fs22\ul \b LEAVING REQUEST FORM \b0 \ul0\cf0\qc");
    //        strmomreport.Append(@"\par");
    //        strNo = strNo.Length == 1 ? "0" + strNo : strNo;
    //        strmomreport.Append(@"\par \fs20 No: " + strNo + @"\tab\tab\tab\tab\tab\tab\tab\tab Date: " + SendDate + @" \cf0\ql");
    //        strmomreport.Append(@"\par");

    //        string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Kumar" : "Kumari";
    //        string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "his" : "here";

    //        //string Tense = "is";
    //        //string[] arr = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim().Split('-');
    //        //if (arr.Length > 0)
    //        //    if (arr[0] != Convert.ToString(DateTime.Now.Year))
    //        //        Tense = "was";
    //        strmomreport.Append(@"\par \fs22 To Principal, \cf0\ql");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs22 \tab\tab\tab\ul Subject: Request for Leaving certificate.\ul0 \cf0\ql");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs22 Sir,");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs22 Please furnish me with the Leaving certificate of my child/ward.\cf0\ql");

    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs22 The necessary particulars are given below: \cf0\ql");

    //        //strmomreport.Append(@"\par \fs22 1. Name of Student: " + MrMrs + "  " + Convert.ToString(dt.Rows[0]["Name"]).Trim() + @" \cf0\ql");
    //        strmomreport.Append(@"\par\pard");
    //        strmomreport.Append(@"\par \fs20 1. \b Surname          : \b0 "  + Convert.ToString(dt.Rows[0]["SurName"]).Trim() + @" \cf0\qj");
    //        strmomreport.Append(@"\par \fs20 2. \b Name             : \b0 " + Convert.ToString(dt.Rows[0]["Name"]).Trim() + @" \cf0\qj");
    //        strmomreport.Append(@"\par \fs20 3. \b Standard         : \b0 " + Convert.ToString(dt.Rows[0]["class"]).Trim() + @" \tab\tab \b Division: \b0 " + Convert.ToString(dt.Rows[0]["division"]).Trim() + @"\cf0\qj");
    //        strmomreport.Append(@"\par \fs20 4. \b Date of Leaving  : \b0 " + @"_____/_____/__________ \cf0\qj");
    //        strmomreport.Append(@"\par \fs20 5. \b Reason of Leaving: \b0 " + @"______________________ \cf0\qj");
    //        strmomreport.Append(@"\par \fs20 6. \b Remarks          : \b0 " + @"______________________ \cf0\qj");
    //        strmomreport.Append(@"\par \fs20 7. \b Fee Paid         : \b0 " + @"______________________ \cf0\qj");
    //        strmomreport.Append(@"\par");
    //        //strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par");

    //        strmomreport.Append(@"\par \fs22 Signature of parent / Guardian: __________________ \cf0\qj");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs22 Signature of Clerk               : __________________ \cf0\qj");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs22 Signature of Class Teacher       : __________________ \cf0\qj");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par \fs18 1. A months notice is to be given before withdrawal of pupil or the will be charged.\cf0\ql");
    //        strmomreport.Append(@"\par \fs18 2. If the name of an absent pupil has, through want of notice been entered in the register for the following month, fees of that month are due even of absence continues.\cf0\ql");
    //        strmomreport.Append(@"\par \fs18 3. By order of the inspector of schools, those children who leave school in April must pay fees of May.\cf0\ql");
    //        strmomreport.Append(@"\par \fs18 4. No leaving Certificate is given until all sums due to the school have been paid in full.\cf0\ql");
    //        strmomreport.Append(@"\par \fs18 5. The L.C. will be posted to the given address if a stamped envelope is supplied together with the application form.\cf0\ql");
    //        strmomreport.Append(@"\par \fs18 6. If L.C. is taken after 15th May, 1st term fee and fee for the month of June will be charged.\cf0\ql");

    //        strmomreport.Append("}");
    //        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/LeavingRequestForm.doc"), false))
    //        {
    //            sw.Write(strmomreport);
    //            sw.Close();
    //            strmomreport = null;
    //        }

    //    }
    //    catch (Exception l)
    //    {
    //        return "Error";
    //    }
    //    return "Success";
    //}

    [WebMethod]
    public static string CreateBonafiedRequestForm(string studentcode, string year, int IsType)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            if (IsType == 2)
            {
                DataTable dt = operation.GetTable4Command(string.Format(@"
select distinct applicant_type, upper(a.name) name,upper(a.surname) surname,b.total_fee 'Total',a.total_fee,isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'fullname',a.class_name,upper(a.division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,d.Gr_Number,a.roll_number,a.batch_code,Roman_Keyword 'class',d.Father_Mobile_number
from tbladmissionfeemaster a,tblstudentmaster d,tblbatchmaster b,tblcompanymaster c,tblclassmaster e where a.applicant_type=convert(varchar(10),d.student_code) and a.class_name=e.class_name 
and a.Acadmic_Year=b.Acadmic_Year and a.Class_name=b.Batch_for and a.division=e.division and a.acadmic_year = c.CompanyCode and a.batch_code=b.batchcode and d.student_code={0} and b.acadmic_year={1} and isnull(iscancelled,0)=0
            ", studentcode, Convert.ToInt32(year)));

                if (dt != null)
                    if (dt.Rows.Count > 0)
                    {
                        string strNo = operation.ExecuteScalar4Command(string.Format(@"insert into tblleavingcertificatedetails(StudentCode,Batchcode,class_name,division,name,roll_number,gr_number,created_by,acadmic_year,created_on)
values({0},'{1}','{2}','{3}','{4}',{5},'{6}',{7},{8},getdate()) select @@identity", studentcode, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["class_name"]), Convert.ToString(dt.Rows[0]["division"]), Convert.ToString(dt.Rows[0]["fullname"]), Convert.ToString(dt.Rows[0]["roll_number"]), Convert.ToString(dt.Rows[0]["Gr_Number"]), HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        strmsg = CreateLeavingRequestForm(dt, strNo);

                        if (strmsg != "" && strmsg != "Error")
                        {
                            Int32 ReceiptNo =
    Convert.ToInt32(
    operation.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                            string insertstatement = string.Format(@"insert into tblfeemaster(
                                        Acadmic_Year, Applicant_No, GR_Number, Batch_Id, Roll_Number, Receipt_Amount, Cheque_Date,
                                Cheque_DD_No, Bank_Name, Branch, Created_On, Created_By, Class_name,Division,receipt_no,fee_type,Particulars)
 select {0},applicant_type,gr_number,batch_code,roll_number,5.00,null,0,'','',getdate(),{1},class_name,division,{2},8,'LEAVING REQUEST FORM FEE' 
from tbladmissionfeemaster  where applicant_type='{3}' and acadmic_year={0} and isnull(iscancelled,0)=0
                                        ", Convert.ToInt32(year),
                                                          Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                                      ReceiptNo, studentcode);
                            operation.ExecuteScalar4Command(insertstatement);
                        }
                    }
            }
            else if (IsType == 1)
            {
                operation.createLeavingRequestinHtml("Blank_LeavingRequest", "Leaving Request Form");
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

    [WebMethod]
    public static string CreateLeavingRequestForm(DataTable dt, string strNo)
    {
        string strmsg = "Error"; decimal discountamount = 0, BalanceFee = 0;
        try
        {
            OperationClass operation = new OperationClass();

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Miss";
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
                        operation.createLeavingRequestinHtml(dta, "LeavingRequest", "Leaving Request Form");
                    strmsg = "Success";
                }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

}
