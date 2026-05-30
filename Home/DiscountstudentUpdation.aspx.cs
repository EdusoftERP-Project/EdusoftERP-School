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

public partial class Entry_DiscountstudentUpdation : System.Web.UI.Page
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
    public static List<BusinessEntities> Getdataforgrnumber(string BatchCode, string ClassID, string Division, Int32 Isupdate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            string condition = "";
            if (BatchCode != "" && BatchCode != "0" && BatchCode.ToUpper() != "YYY")
                condition += " and a.batch_id in (select distinct batch_id from tblbatchmaster where lower(batchCode)=lower('" + BatchCode + "'))";
            if (ClassID != "" && ClassID != "0")
                condition += " and a.class_id=" + ClassID;

            if (Division.Trim() != "" && Division != "0" && Division.ToLower() != "null" && Division != null)
                condition += " and lower(a.division)='" + Division.Trim().ToLower()+"'";

            string sql = string.Format(@"select applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',isnull(Roll_Number,0) RN,upper(Applicant_type) as ID,Name +' '+Father_Name+' '+ Surname as 'Name',upper(BatchCode) BatchCode,upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'STD',a.Division,a.batch_id,isnull(Isdiscount,0) Isdiscount,isnull(Discount_Month,0) Discount_Month from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d where a.acadmic_year=d.CompanyCode and a.class_id=c.class_id and a.batch_id = b.batch_id and a.acadmic_year={0} and isnull(iscancelled,0)=0 {1} {2} and isnull(Discount_Month,0)!=12 order by Roll_Number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Isupdate == 2 ? " and isnull(a.Isdiscount,0)=1" : " and isnull(a.Isdiscount,0)=0");
            DataTable dtadmission = operation.GetTable4Command(sql);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["batch_id"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToUpper() ;
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);

                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    bussiness.NO = Convert.ToInt32(row["Discount_Month"]);
                    bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
            throw;
        }
        return ilist;
    }
    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            //get class_id and division
            string Class = operationclass.ExecuteScalar4Command(string.Format(@"select class_id from tbladmissionfeemaster where receipt_no={0} and acadmic_year={1}", ilist[2], Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string Division = operationclass.ExecuteScalar4Command(string.Format(@"select isnull(division,'') from tbladmissionfeemaster where receipt_no={0} and acadmic_year={1}", ilist[2], Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string insertstatement =             string.Format(@"update tbladmissionfeemaster set Isdiscount={0},Discount_Month={1} where receipt_no={2} and acadmic_year={3} select {2}",ilist[0],ilist[1],ilist[2],Convert.ToInt32(HttpContext.Current.Session["Year"]));
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
}
