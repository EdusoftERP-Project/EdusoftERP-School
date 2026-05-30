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

public partial class Document_RequestForm : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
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
and a.division=d.division and a.batch_code=b.batchcode and a.batch_code = '{0}' and isnull(iscancelled,0)=0 {2} and c.student_code not in (select distinct StudentCode from tblbonafieddetails where 
acadmic_year={1} and Isissued=0 or Isissued=1)order by a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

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

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        bussiness.BalanceFee = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(row["Total"]);
                    else
                        bussiness.BalanceFee = decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);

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
convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,a.roll_number,Roman_Keyword 'class'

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
                        string strNo = operation.ExecuteScalar4Command(string.Format(@"insert into tblbonafieddetails(StudentCode,Batch_Id,class_name,division,name,roll_number,gr_number,created_by,acadmic_year,bonafied_type)
values({0},'{1}','{2}','{3}','{4}',{5},'{6}',{7},{8},{9}) select @@identity", studentcode, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["class_name"]), Convert.ToString(dt.Rows[0]["division"]), Convert.ToString(dt.Rows[0]["name"]), Convert.ToString(dt.Rows[0]["roll_number"]), Convert.ToString(dt.Rows[0]["Gr_Number"]), HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"]), type));

                        //strmsg = CreateWordFile(dt, type, strNo);

                        //if (strmsg != "" && strmsg != "Error") 
                        //{

                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type=9 and isnull(isbounced,0)!=1)",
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
                        dr1["SrNo"] = strNo;
                        dr1["PendingFee"] = decimal.Round(Convert.ToDecimal(BalanceFee), 2, MidpointRounding.AwayFromZero);
                        dr1["RollNo"] = Convert.ToInt32(dt.Rows[0]["roll_number"]);
                        dr1["Gr_No"] = Convert.ToInt32(dt.Rows[0]["gr_number"]);
                        ds.Tables["BonafiedRequest"].Rows.Add(dr1);
                        HttpContext.Current.Session["BonafiedRequestForm"] = ds;
                        //DataTable dta = (DataTable)HttpContext.Current.Session["BonafiedRequestForm"];

                        DataTable dta = ds.Tables[0];
                        HttpContext.Current.Session["BonafiedReqstForm"] = dta;
                        if (dta.Rows.Count > 0)
                        {
                            //operation.createBonafiedRequestinHtml_New(dta, "BonafiedRequest", "Bonafied Request Form");
                            operation.createBonafiedRequestinHtml(dta, "BonafiedRequest", "Bonafied Request Form",count);

                        }

                        strmsg = "Success";
                        Int32 ReceiptNo = Convert.ToInt32(
    operation.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));
                        string insertstatement = string.Format(@"insert into tblfeemaster(Acadmic_Year,Applicant_No,GR_Number,
                                        Batchcode,Roll_Number,Receipt_Amount,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,
                                        Created_By,
                                        Class_name,
                                        Division,
                                        receipt_no,fee_type,Particulars)
                                        select {0},applicant_type,gr_number,batchcode,roll_number,5.00,null,0,'','',getdate(),{1},class_id,division,{2},8,'BONAFIED REQUEST FORM FEE' from tbladmissionfeemaster  where applicant_type='{3}' and acadmic_year={0} and isnull(iscancelled,0)=0
                                        ", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                      Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                                  ReceiptNo, studentcode);
                        operation.ExecuteScalar4Command(insertstatement);

                    }
            }
            else if (IsType == 1)
            {
                strmsg = "Success";
                operation.createBonafiedRequestinHtml_Balnk("Balnk_BonafiedRequest", "Blank Bonafied Request Form");
            }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }



}
