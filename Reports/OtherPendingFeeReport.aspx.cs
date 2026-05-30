using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

public partial class Reports_OtherPendingFeeReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetPendingfees(string batchcode, string classid, string division, string Applicant)
    {

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        DataTable dt = new DataTable();
        try
        {


            string condition = "", sqlstatement = ""; string dtadmission = "";

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            if (classid != "" && classid != "0" && classid.Trim() != "select")
                condition += " and a.class_name='" + classid + "'";
            if (division != "" && division != "0" && division.ToLower() != "select")
                condition += " and lower(a.division)='" + division + "'";
            if (Applicant != "" && Applicant.ToLower() != "yyy")
                condition = condition + " and applicant_type='" + Applicant.Trim() + "'";


              sqlstatement = string.Format(@"select cast(Applicant_type as int) Code, Upper(Name+' '+Father_Name+' '+Surname) Name, Class_name+'/'+Division [Class],
Class_name, Division, Roll_Number from tbladmissionfeemaster a where Acadmic_Year=3 and applicant_type not in(select convert(varchar,applicant_no) as Applicant_no from tblotherfee where
Acadmic_Year=3) and Applicant_type!='New' {0}", condition);


//            sqlstatement = string.Format(@"select  Upper(Name+' '+Father_Name+' '+Surname) Name,Roll_Number,
//Class_name, Division from tbladmissionfeemaster a where Acadmic_Year=3 and applicant_type not in(select convert(varchar,applicant_no) as Applicant_no from tblotherfee where
//Acadmic_Year=3) and Applicant_type!='New' {0}", condition);


            dt = operation.GetTable4Command(sqlstatement);
            decimal TotalFee = 0;    
            foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Code = Convert.ToString(dr["Code"]);
                    business.Name = Convert.ToString(dr["Name"]);
                    business.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
                    DataTable dts = operation.GetTable4Command(string.Format(@"select Other_Type,Other_Type_ID,a.ID,Fee_Amount from tblothertypemaster a, tblotherfeemaster b 
                    where a.id=b.other_type_id and a.Acadmic_Year=b.Acadmic_Year and Class_name='{0}'", dr["Class_name"]));
                    business.Amount = Convert.ToDecimal(dts.Rows[0]["Fee_Amount"]);
                    business.Other_G_Name = Convert.ToString(dts.Rows[0]["Other_Type"]);
                    business.ClassFor = Convert.ToString(dr["Class"]);
                    TotalFee += Convert.ToDecimal(dts.Rows[0]["Fee_Amount"]);
                    business.GrandTotal = TotalFee;
                    ilist.Add(business);
                }
            }

        
        catch (Exception ed)
        {

        }
        return ilist;
    }

}