using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Services;
using System.Globalization;
using System.Web.UI.WebControls;


public partial class Client_Start_Date_entry : System.Web.UI.Page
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
    public static string InsertUpdateWeeklyEntry(List<string> ilist)
    {
        string strResult = string.Empty;
        string qry = "";
        string Date3 = "";
        string Date5 = "";

        string dateString = ilist[0];
        
        DateTime Date1 = DateTime.Now;
        DateTime Date2 = DateTime.Now;
        DateTime Date4 = DateTime.Now;

        OperationClass operation = new OperationClass();

        try
        {

            try
            {
               
                Date2 = DateTime.ParseExact(ilist[3], "dd-MM-yyyy", CultureInfo.InvariantCulture);
                Date3 = Date2.ToString("MM/dd/yyyy");
            }
            catch (FormatException)
            {
                
                    Date2 = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Date3 = Date2.ToString("MM/dd/yyyy");
                }
            try
            {
                Date4 = DateTime.ParseExact(ilist[4], "dd-MM-yyyy", CultureInfo.InvariantCulture);
                Date5 = Date4.ToString("MM/dd/yyyy");
            }
            catch (FormatException)
            {
                Date4 = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Date5 = Date4.ToString("MM/dd/yyyy");
            }


            string[] paramName = { "@ClientId", "@ClientName" , "@ProductId", "@ProductNname", "@Contract_Start_date", "@Contract_End_date",
                "@Academic_year","@Id ","@UserId","@Password","@SchoolURL"};
            object[] paramValue = { ilist[1],ilist[6], ilist[2], ilist[7], Date3, Date5, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                Convert.ToInt32(HttpContext.Current.Session["ID"]),ilist[9],ilist[10],ilist[8] };
            DataTable abc = operation.Arvind_Returndt("Sp_ClientDueDateEntry", paramName, paramValue);           
            strResult = Convert.ToString(abc.Rows[0]["msg"]);
        }
        catch (Exception ex)
        {
            //throw ex;
            strResult = "-2";
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingCompanyDetails(int CompanyExpense_Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
                      string sql = string.Format(@"SELECT a.ID,a.ClientId,b.CompanyIncome_Name,a.ProductId,c.Class_Name, b.CompanyIncome_PhoneNo,b.CompanyIncome_EmailID,isnull(a.SchoolURL,'-')SchoolURL,isnull(a.Userid,'-')Userid,isnull(a.Password,'-')Password,convert(varchar,a.Contract_Start_date,103)as Contract_Start_date ,convert(varchar,a.Contract_End_date,103)as Contract_End_date
            FROM tblClientDueDateEntry a JOIN tblCompanyIncomeMaster b ON a.ClientId = b.CompanyIncome_Code AND a.Acadmic_year = b.Acadamic_Year
            JOIN Enquiryclass c ON a.ProductId = c.Id --AND a.Acadmic_year = c.Acadmic_year
where a.Acadmic_year= {0} and a.ID={1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), CompanyExpense_Code);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.num = Convert.ToInt32(row["ClientId"]);
                    bussiness.LastRollNumber = Convert.ToInt32(row["ProductId"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyIncome_Name"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Class_Name"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["CompanyIncome_PhoneNo"]);
                    bussiness.Email = Convert.ToString(row["CompanyIncome_EmailID"]);
                    bussiness.FatherMobile = Convert.ToString(row["Contract_Start_date"]) == "" ? "0" : Convert.ToString(row["Contract_Start_date"]) == "null" ? "0" : Convert.ToString(row["Contract_Start_date"]);
                    bussiness.DD = Convert.ToString(row["Contract_End_date"]) == "" ? "0" : Convert.ToString(row["Contract_End_date"]) == "null" ? "0" : Convert.ToString(row["Contract_End_date"]);
                    bussiness.School = Convert.ToString(row["schoolUrl"]).ToLower();
                    bussiness.Password = Convert.ToString(row["password"])==null?"": Convert.ToString(row["password"]);
                    bussiness.UserName = Convert.ToString(row["UserId"])==null?"": Convert.ToString(row["UserId"]);


                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["ID"] = CompanyExpense_Code;
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> DisplayEntryData( string ClientId,string ProductId,string monthno)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
    {
                        string sql = string.Format(@"select distinct* from (
SELECT a.ID,b.CompanyIncome_Name,c.Class_Name, b.CompanyIncome_PhoneNo,b.CompanyIncome_EmailID,isnull(a.SchoolURL,'-')SchoolURL,isnull(a.Userid,'-')Userid,isnull(a.Password,'-')Password,FORMAT(a.Contract_Start_date, 'MMMM') AS month_name,convert(varchar,a.Contract_Start_date,103)as Contract_Start_date ,convert(varchar,a.Contract_End_date,103)as Contract_End_date
            FROM tblClientDueDateEntry a JOIN tblCompanyIncomeMaster b ON a.ClientId = b.CompanyIncome_Code AND a.Acadmic_year = b.Acadamic_Year
            JOIN Enquiryclass c ON a.ProductId = c.Id ---AND a.Acadmic_year = c.Acadmic_year
WHERE
    isnull(Is_Cancel_Company,0) <> 1 and Acadamic_Year= {0} 
	and 	a.ClientId=case when '{1}'='0' then a.ClientId else '{1}' end
 and a.ProductId =case when '{2}'='0' then a.ProductId else '{2}' end
 and month(a.Contract_Start_date) =case when '{3}'='0' then month(a.Contract_Start_date) else '{3}' end
 )a
order by Contract_End_date", HttpContext.Current.Session["Year"], ClientId, ProductId, monthno
                                                );


            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Enqid = Convert.ToInt32(row["ID"]);
                    business.EnqDate = Convert.ToString(row["CompanyIncome_Name"]);
                    business.EnyStuName = Convert.ToString(row["Class_Name"]).ToUpper();
                    business.Stdand = Convert.ToString(row["CompanyIncome_PhoneNo"]);
                    business.StuSchool = Convert.ToString(row["CompanyIncome_EmailID"]).ToLowerInvariant();
                    business.ParentName = Convert.ToString(row["Contract_Start_date"]);
                    business.ColGrouDescription = Convert.ToString(row["Contract_End_date"]);
                    business.School = Convert.ToString(row["schoolurl"]);
                    business.UserName = Convert.ToString(row["UserId"]);
                    business.Password= Convert.ToString(row["Password"]);
                    business.Month_String = Convert.ToString(row["month_name"]);


                    ilist.Add(business);

                }
            }
        }
        catch (Exception)
        {
            return null;
        }
       return ilist;

       

    }


    [WebMethod]
    public static string getschoolandclg1()
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        string result = string.Format(@"select distinct CompanyIncome_Code,CompanyIncome_Name from tblCompanyIncomeMaster where  CompanyIncome_Code  in(select  ClientId from tblClientDueDateEntry where Acadmic_year={0} ) and Acadamic_Year={0}  order by  CompanyIncome_Name asc", HttpContext.Current.Session["Year"]);


        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }



    [WebMethod]
    public static string getschoolandclg(string ProductId)
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        string result = string.Format(@"select Distinct CompanyIncome_Code,CompanyIncome_Name from tblCompanyIncomeMaster where Acadamic_Year={0} and CompanyIncome_Code 
not in(select ClientId from tblClientDueDateEntry where ProductId={1} and Acadmic_year={0})
order by CompanyIncome_Name", HttpContext.Current.Session["Year"], ProductId);
  

        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }


    [WebMethod]
    public static string getpersons()
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        string result = string.Format(@"select Id,Class_Name from Enquiryclass");

        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);

        return result;
    }


    class compliment
    {
        public String ConvertDataTableTojSonString(DataTable dataTable)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer =
                   new System.Web.Script.Serialization.JavaScriptSerializer();

            List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

            Dictionary<String, Object> row;

            foreach (DataRow dr in dataTable.Rows)
            {
                row = new Dictionary<String, Object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                tableRows.Add(row);
            }
            return serializer.Serialize(tableRows);
        }
    }

}