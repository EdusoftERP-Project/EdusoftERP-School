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
using System.Text;
using System.IO;

public partial class Reports_Default : System.Web.UI.Page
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
            HttpContext.Current.Session["Access"] = Access;
        }
    }

[WebMethod]
    public static List<BusinessEntities> getbusfeedetails(string busno, string aai)

{
    List<BusinessEntities> ilist = new List<BusinessEntities>();
    OperationClass operation = new OperationClass();
   
    try
    {
            //string sql1 = string.Format(@"select * from tblStudentRegisterforBus where Acadmic_year={0} ",HttpContext.Current.Session["Year"]);
            //DataTable dt = new DataTable();
            //dt = operation.GetTable4Command(sql1);

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string condition = "";
        if (aai == "1") { condition += "and IsCanceled=1"; }
        else if(aai=="0") { condition += "and IsCanceled=0"; }
        else  { condition += " "; }
        string ssql = "";

        if (busno == "0")
             {
                 if (aai == "9")
                 {
                     ssql = string.Format(@"select distinct a.applicant_type,upper(a.class_name)+'/'+upper(division)+'/'+upper(a.roll_number) class_name,
upper(Name)+' '+upper(Father_Name)+' '+upper(SurName) Name,
upper(Self_Moblie_Number)Self_Moblie_Number,upper(Mother_Mobile_Number)Mother_Mobile_Number,upper(Father_Mobile_number)Father_Mobile_number,Convert(varchar,a.ServiceStart,103)ServiceStart,
upper(a.Smonth)Smonth,upper(a.emonth)emonth,a.Totalmonth,a.BusFee,a.BFees,Serialno,endmonth,startmonth ,IsCanceled 
from tblStudentRegisterforbus a, tblstudentmaster b where   a.Acadmic_Year={0}  and Student_Code=applicant_type and a.batch_code in ({1})", HttpContext.Current.Session["Year"],BatchCodeList);
                 }
                 else
                 {
                     ssql = string.Format(@"select distinct a.applicant_type,upper(a.class_name)+'/'+upper(division)+'/'+upper(a.roll_number) class_name,
upper(Name)+' '+upper(Father_Name)+' '+upper(SurName) Name,
upper(Self_Moblie_Number)Self_Moblie_Number,upper(Mother_Mobile_Number)Mother_Mobile_Number,upper(Father_Mobile_number)Father_Mobile_number,Convert(varchar,a.ServiceStart,103)ServiceStart,
upper(a.Smonth)Smonth,upper(a.emonth)emonth,a.Totalmonth,a.BusFee,a.BFees,Serialno,endmonth,startmonth ,IsCanceled 
from tblStudentRegisterforbus a, tblstudentmaster b where   a.Acadmic_Year={0} and a.batch_code in ({2})  and Student_Code=applicant_type {1} ", HttpContext.Current.Session["Year"],condition, BatchCodeList);
                 }
             }
        else {
             ssql = string.Format(@"select distinct a.applicant_type,upper(a.class_name)+'/'+upper(division)+'/'+upper(a.roll_number) class_name,
upper(Name)+' '+upper(Father_Name)+' '+upper(SurName) Name,
upper(Self_Moblie_Number)Self_Moblie_Number,upper(Mother_Mobile_Number)Mother_Mobile_Number,upper(Father_Mobile_number)Father_Mobile_number,Convert(varchar,a.ServiceStart,103)ServiceStart,
upper(a.Smonth)Smonth,upper(a.emonth)emonth,a.Totalmonth,a.BusFee,a.BFees,Serialno,endmonth,startmonth ,IsCanceled 
from tblStudentRegisterforbus a, tblstudentmaster b where   a.Acadmic_Year={0} and a.batch_code in ({3}) and Serialno={1} and Student_Code=applicant_type {2}", HttpContext.Current.Session["Year"], busno, condition, BatchCodeList);
             }
        DataTable dtstandard = operation.GetTable4Command(ssql);
        for (int i = 0; i < dtstandard.Rows.Count; i++)
        {


            string sql = string.Format("select isnull(Applicant_No,0) Applicant_No,isnull(sum (Receipt_Amount),0)Receipt_Amount,sum(No_month_fees) as Totalpaidmonth from tblfeemaster where Acadmic_Year={1} and Fee_Type=11 and   Applicant_No in({2}) group by Applicant_No  ", Convert.ToInt16(busno), HttpContext.Current.Session["Year"], dtstandard.Rows[i]["applicant_type"]);
            DataTable sdetails=operation.GetTable4Command(sql);
            BusinessEntities business = new BusinessEntities();
            if (sdetails.Rows.Count > 0)
            {
                foreach (DataRow dr in sdetails.Rows)
                {

                    string sd = string.Format("select convert(varchar,Admission_Date,103)Admission_Date from tbladmissionfeemaster where Acadmic_Year={1} and Applicant_type={2} ", Convert.ToInt16(busno), HttpContext.Current.Session["Year"], dtstandard.Rows[i]["applicant_type"]);
                    string dateofadms = operation.ExecuteScalar4Command(sd);
                    
                    business.StudentCode = Convert.ToString(dr["Applicant_No"] == "DBNull" ? "0" : dr["Applicant_No"] == "Null" ? "0" : dr["Applicant_No"]);
                    business.ReNEWAmount = Convert.ToDecimal(dr["Receipt_Amount"] == "DBNull" ? "0" : dr["Receipt_Amount"] == " " ? "0" : dr["Receipt_Amount"]);
                    business.BatchCode1 = Convert.ToString(dtstandard.Rows[i]["class_name"]);
                    string sm = "", fm = "", mm = "";
                    if (Convert.ToString(dtstandard.Rows[i]["Self_Moblie_Number"]) != "0")
                    {
                        business.ContactNo = Convert.ToString(dtstandard.Rows[i]["Self_Moblie_Number"]);
                        sm = Convert.ToString(dtstandard.Rows[i]["Self_Moblie_Number"]);
                    }
                    else business.ContactNo = " ";
                    if (Convert.ToString(dtstandard.Rows[i]["Father_Mobile_number"]) != "0")
                    {
                        business.FatherMobile = Convert.ToString(dtstandard.Rows[i]["Father_Mobile_number"]);
                        fm = Convert.ToString(dtstandard.Rows[i]["Father_Mobile_number"]);
                    }
                    else { business.FatherMobile = ""; }
                    if (Convert.ToString(dtstandard.Rows[i]["Mother_Mobile_Number"]) != "0")
                    {
                        business.MotherMobile = Convert.ToString(dtstandard.Rows[i]["Mother_Mobile_Number"]);
                        mm = Convert.ToString(dtstandard.Rows[i]["Mother_Mobile_Number"]);
                    }
                    else { business.MotherMobile = ""; }
                    business.ColContactNo = Convert.ToString(sm +" "+ fm +" "+ mm).Trim();
                    business.ServiceTax = Convert.ToString(dtstandard.Rows[i]["ServiceStart"]);
                    business.Month_String = Convert.ToString(dtstandard.Rows[i]["Smonth"]);
                    business.EndTime = Convert.ToString(dtstandard.Rows[i]["emonth"]);
                    business.GrandTotalFee = Convert.ToDecimal(dtstandard.Rows[i]["Totalmonth"]);
                    business.Busfee = Convert.ToDecimal(dtstandard.Rows[i]["BusFee"]);
                    business.Name = Convert.ToString(dtstandard.Rows[i]["Name"]);
                    business.Applicant = Convert.ToString(dtstandard.Rows[i]["applicant_type"]);
                    business.Answer = dateofadms;
                    business.GrandBus = Convert.ToDecimal(dtstandard.Rows[i]["BFees"]);

                    business.Enqid = Convert.ToInt16(dtstandard.Rows[i]["endmonth"]);
                    business.ChequeNo = Convert.ToInt16(dtstandard.Rows[i]["startmonth"]);
                    business.BPL_No = Convert.ToString(dtstandard.Rows[i]["Serialno"]);
                    business.NO = Convert.ToInt16(dr["Totalpaidmonth"]);
                    business.isbounced = Convert.ToInt16(dtstandard.Rows[i]["IsCanceled"]);
              
                   
                    ilist.Add(business);
                }
            }
            else {                                                  //condition for student who has not paid fees single month
                string sd = string.Format("select convert(varchar,Admission_Date,103)Admission_Date from tbladmissionfeemaster where Acadmic_Year={1} and Applicant_type={2} ", Convert.ToInt16(busno), HttpContext.Current.Session["Year"], dtstandard.Rows[i]["applicant_type"]);
                string dateofadms = operation.ExecuteScalar4Command(sd);

                business.StudentCode = Convert.ToString(dtstandard.Rows[i]["applicant_type"]);
                business.result = "0";
                business.BatchCode1 = Convert.ToString(dtstandard.Rows[i]["class_name"]);
                business.ContactNo = Convert.ToString(dtstandard.Rows[i]["Self_Moblie_Number"]);
                business.MotherMobile = Convert.ToString(dtstandard.Rows[i]["Mother_Mobile_Number"]);
                business.FatherMobile = Convert.ToString(dtstandard.Rows[i]["Father_Mobile_number"]);
                business.ServiceTax = Convert.ToString(dtstandard.Rows[i]["ServiceStart"]);
                business.Month_String = Convert.ToString(dtstandard.Rows[i]["Smonth"]);
                business.EndTime = Convert.ToString(dtstandard.Rows[i]["emonth"]);
                business.GrandTotalFee = Convert.ToDecimal(dtstandard.Rows[i]["Totalmonth"]);
                business.Busfee = Convert.ToDecimal(dtstandard.Rows[i]["BusFee"]);
                business.Name = Convert.ToString(dtstandard.Rows[i]["Name"]);
                business.Applicant = Convert.ToString(dtstandard.Rows[i]["applicant_type"]);
                business.Answer = dateofadms;
                business.GrandBus = Convert.ToDecimal(dtstandard.Rows[i]["BFees"]);

                business.Enqid = Convert.ToInt16(dtstandard.Rows[i]["endmonth"]);
                business.ChequeNo = Convert.ToInt16(dtstandard.Rows[i]["startmonth"]);
                business.BPL_No = Convert.ToString(dtstandard.Rows[i]["Serialno"]);
                business.NO = 0;
                business.isbounced = Convert.ToInt16(dtstandard.Rows[i]["IsCanceled"]);

                ilist.Add(business);
            
            }
        }
    }
    catch (Exception ex)
    {
    }
    return ilist;


}
[WebMethod]
public static string addTOSessionMobile(string data)
{
    string returnStr = "a";
    try
    {

        string data1 = data.Replace(" ", ",");
        // data1 = data1.Replace(",,", ",");
        //string[] array=data.Split();
        if (data1.Trim() == "")
        {
            returnStr = "100";
        }
        else
            HttpContext.Current.Session["phonedata"] = data1;
    }
    catch (Exception ex)
    { }
    return returnStr;
}

    }
