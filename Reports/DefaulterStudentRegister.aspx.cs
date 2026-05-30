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

public partial class Reports_FeePendingRegister : System.Web.UI.Page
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

    }
    
    [WebMethod]
    public static List<BusinessEntities> GetFeeReceipt(string student, string batchcode, string Class_Id, string division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";

            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and applicant_type='" + student.Trim() + "'";
                }
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(batch_code)))='" + batchcode.ToLower().Trim() + "'";
                }
            }
            if (Class_Id != "" && Class_Id != "0")
            {
                condition += " and a.class_name='" + Class_Id+"'";
            }
            if (division != "" && division != "0" && division != "null")
            {
                condition += " and lower(a.division)='" + division + "'";
            }

            
string sqlpending = string.Format(@"select distinct isnull(a.Roll_Number,0) RN,convert(varchar,Applicant_type) as Code,d.class_name,
a.Surname +' '+a.Name+' '+ a.Father_Name as 'Name',a.GR_Number GR,a.Batch_Code,a.Term_Fee_II,isnull(a.division,'') division,
Roman_Keyword Class,Discount_Month
from tbladmissionfeemaster a  left outer join tblstudentmaster c on Applicant_type=convert(varchar,student_code)
inner join tblbatchmaster b on  convert(varchar,a.batch_code)  = convert(varchar,b.batchcode)  
inner join tblclassmaster d on a.class_name=d.CLASS_Name where  a.acadmic_year={0} and 
isnull(iscancelled,0) = 0 and isnull(Discount_type,0)=0 {1} {2} and a.class_name=batch_for and a.Term_Fee_II=0 and 
a.acadmic_year=d.acadmic_year ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause);
            DataTable dtadmission = operation.GetTable4Command(sqlpending);
           
            if (dtadmission.Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = dtadmission.Clone();

                //save datatable for download

                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.strClass = Convert.ToString(row["division"]) != "" ? Convert.ToString(row["class"]) + "/" + Convert.ToString(row["division"]) : Convert.ToString(row["class"]);
                    string termFEE = operation.ExecuteScalar4Command(string.Format(@" 
select isnull(term_fee_II,0) term2 from tblfeemaster 
where acadmic_year={1} and convert(varchar,applicant_no)='{0}' and fee_type=4",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string termfee2 = operation.ExecuteScalar4Command(string.Format(@" 
select isnull(term_feeII,0) term2 from tblbatchmaster 
where acadmic_year={0} and batchcode='{1}' and batch_for='{2}'",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.BatchCode, Convert.ToString(row["class_name"])));

                    bussiness.TermFee = Convert.ToDecimal(termfee2 == "" ? "0" : termfee2 == "null" ? "0" : termfee2) - Convert.ToDecimal(termFEE == "" ? "0" : termFEE == "null" ? "0" : termFEE);
                    
                    if (Convert.ToInt32(bussiness.TermFee) != 0)
                    {
                        BusinessEntities bussines = new BusinessEntities();

                        bussines.RollNumber1 = Convert.ToInt32(row["RN"]);
                        bussines.StudentCode1 = Convert.ToString(row["code"]);
                        bussines.Name1 = Convert.ToString(row["Name"]);
                        bussines.BatchCode1 = Convert.ToString(row["Batch_Code"]);
                        bussines.GRNumber1 = Convert.ToString(row["GR"]);
                        bussines.strClass1 = Convert.ToString(row["division"]) != "" ? Convert.ToString(row["class"]) + "/" + Convert.ToString(row["division"]) : Convert.ToString(row["class"]);
                        
                        string termFEE1 = operation.ExecuteScalar4Command(string.Format(@" 
                        select isnull(term_fee_II,0) term2 from tblfeemaster 
                        where acadmic_year={1} and convert(varchar,applicant_no)='{0}' and fee_type=4",
                        bussines.StudentCode1, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        string termfee11 = operation.ExecuteScalar4Command(string.Format(@" 
                        select isnull(term_feeII,0) term2 from tblbatchmaster 
                        where acadmic_year={0} and batchcode='{1}' and batch_for='{2}'",
                        Convert.ToInt32(HttpContext.Current.Session["Year"]), bussines.BatchCode1, Convert.ToString(row["class_name"])));

                        bussines.TermFee1 = Convert.ToDecimal(termfee11 == "" ? "0" : termfee11 == "null" ? "0" : termfee11) - Convert.ToDecimal(termFEE1 == "" ? "0" : termFEE1 == "null" ? "0" : termFEE1);
                        
                        dt.ImportRow(row);
                        ilist.Add(bussines);
                    }
                }
                HttpContext.Current.Session["dt"] = dt;
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtml_Termfeepending(dtadmission, "Termfeeregister", "Pending Fee Register");

        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod]
    public static string ViewFile1()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtml_Termfeepending(dtadmission, "Termfeeregister", "Pending Fee Register");
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

}
