using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;
using System.Net.Mail;

public partial class Rfid : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static string InsertupdateCompanyDetails(List<string> ilist)
    {
        string strResult = "", sqlDuplicate_chk_div = "", transferResult = "";
        OperationClass operationclass = new OperationClass();
        DataTable count = new DataTable();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        try
        {
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                datestart = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[13] = datestart.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[13] = null;
            }


            if (ilist[14] != "null" && ilist[14] != "" && ilist[14] != "dd/MM/yyyy" && ilist[14] != null)
            {
                dateend = DateTime.ParseExact(ilist[14], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[14] = dateend.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[14] = null;
            }          
            string insertstatement = "";
            if (ilist[11] == "1")
            {
                if (ilist[2] != "")//Acadmic duplicate checks
                {
                    sqlDuplicate_chk_div = string.Format(@"if exists(select * from tblcompanymaster where acadmicyear='{0}' and rtrim(ltrim(LOWER(CompanyName)))='{1}') 
                                                            begin select -2 end else begin select 0 end", ilist[2], ilist[0].Replace("'", "''"));
                    strResult = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_div);
                }



                if (strResult != "-2")
                {                   
                    if (strResult != "" && strResult != "null" && strResult != null)
                    {
                        operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=0,rfid=0 "));
                        operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=1,rfid=1 where CompanyCode={0}", strResult));
                    }

                    string current = operationclass.ExecuteScalar4Command(string.Format(@"select top 1 companycode from tblcompanymaster order by companycode desc"));
                    string previous = operationclass.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)"));                  
                }
                else
                {
                    return "-2";
                }
            }
            else
            {
                string schoolname = ilist[0].Replace("'", "''").ToString();
//                insertstatement = string.Format(@"if not exists(select * from tblcompanymaster where 
//rtrim(ltrim(LOWER(CompanyName)))='{0}'  and rtrim(ltrim(LOWER(acadmicyear)))='{1}' and CompanyCode!={4})
//begin
//update tblcompanymaster
//set CompanyName='{0}',
//Address='{1}',
//acadmicyear='{2}',
//phonenumber='{3}',
//faxnumber='{4}',
//emailaddress='{5}',
//servicetax='{6}',
//rate='{7}',
//studentlink='{8}',
//receiptnumber='{9}',
//modified_on=GETDATE(),
//modified_by={10},
//Financial_start='{13}',
//Financial_end='{14}',
//HRPassword='{15}'
//where CompanyCode={11} select {11}
//end else begin select -2 end", schoolname, ilist[1], ilist[2], Convert.ToInt64(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
// Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
//  Convert.ToString(ilist[5] == "" ? "" : ilist[5].ToLower() == "NULL" ? "" : ilist[5].ToLower() == "0" ? "" : ilist[5]),
//  Convert.ToString(ilist[6] == "" ? "" : ilist[6].ToUpper() == "NULL" ? "" : ilist[6].ToUpper() == "0" ? "" : ilist[6]),
//  Convert.ToString(ilist[7] == "" ? "" : ilist[7].ToLower() == "NULL" ? "" : ilist[7].ToLower() == "0" ? "" : ilist[7]),
//  Convert.ToString(ilist[8] == "" ? "" : ilist[8].ToUpper() == "NULL" ? "" : ilist[8].ToUpper() == "0" ? "" : ilist[8]),
// Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
// ilist[10], ilist[12] == null ? "0" : ilist[12], ilist[13], ilist[14], ilist[15]);

//                strResult = operationclass.ExecuteScalar4Command(insertstatement);


                //operationclass.ExecuteScalar4Command(string.Format(@"update ForEmailConfig set mai_id='{0}',password='{1}' ", ilist[5], ilist[15]));


            }

            if (strResult != "-2" && strResult != "null" && strResult != null)
            {

                string previous = operationclass.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)"));

                Int32 IsSelected = Convert.ToInt32(ilist[12] == null ? "0" : ilist[12]);
                if (IsSelected == 1)
                {

                    string current = operationclass.ExecuteScalar4Command(string.Format(@"if  exists (select   CompanyCode from tblcompanymaster where rfid=1) begin update tblcompanymaster set  rfid=0,isselected=1  where rfid=1 and companycode={0}select -800
end else begin select 800 end", previous));

                    if(current =="-800")
                    {
                        string motimax = operationclass.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster "));
                        operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set  rfid=1 , acadmicyear='{1}', isselected=1, modified_on=GETDATE(),modified_by={2}  where created_by={2} and companycode={3}", ilist[10], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]), motimax));
                       strResult = "-800";
                   }
                    strResult = "800";
                }

            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingCompanyDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";

            if (code == "0")
                sql = string.Format("select * from tblcompanymaster order by companycode desc");
            else
                sql = string.Format("select convert(varchar,financial_start,103) financial_start,convert(varchar,financial_end,103) financial_end,* from tblcompanymaster where companycode={0} order by companycode desc", code);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    DataTable dtuser = opration.GetTable4Command(string.Format("select * from tblusermaster  where UserId={0} and CompanyCode={1}",
                        Convert.ToInt32(HttpContext.Current.Session["UserID"]), row["CompanyCode"]));

                    bool userselected;
                    if (dtuser.Rows.Count == 0)
                    {
                        userselected = Convert.ToBoolean(0);
                    }
                    else
                    {
                        userselected = Convert.ToBoolean(dtuser.Rows[0]["isselected"]);
                    }

                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyCode"]);
                    bussiness.School = Convert.ToString(row["Companyname"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Address"]).ToUpper();
                    bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]);
                    bussiness.Tele_No = Convert.ToString(Convert.ToString(row["phonenumber"]) == "" ? "0" : row["phonenumber"] == "null" ? "0" : row["phonenumber"]);
                    bussiness.Source = Convert.ToString(Convert.ToString(row["faxnumber"]) == "" ? "0" : row["faxnumber"] == "null" ? "0" : row["faxnumber"]);
                    //Convert.ToInt32(row["faxnumber"]);
                    bussiness.Email = Convert.ToString(row["emailaddress"]).ToLower() == "NULL" ? "" : Convert.ToString(row["emailaddress"]).ToLower();
                    bussiness.ServiceTax = Convert.ToString(row["ServiceTax"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ServiceTax"]).ToUpper();
                    bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToLower() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToLower();
                    bussiness.Category = Convert.ToString(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);
                    bussiness.Isselected = Convert.ToBoolean(row["isselected"]);
                    bussiness.AgencyName = "01/04" + Convert.ToString(row["financial_start"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["financial_start"]).ToUpper();
                    bussiness.BirthPlace = "31/03" + Convert.ToString(row["financial_end"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["financial_end"]).ToUpper();
                    bussiness.Password = Convert.ToString(row["HRPassword"]);
                    bussiness.Isrule = userselected;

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
    public static string DeleteAcadmicYear(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string val = "0";
        string sql = "";
        try
        {
            if (code == "0")
                val = "0";

            if (Convert.ToInt32(HttpContext.Current.Session["year"]) != Convert.ToInt32(code))
            {
                sql = string.Format(@"if not exists(select * from tbladmissionfeemaster where Acadmic_Year={0})  
begin 
delete from tblcompanymaster where companycode={0} select 100
end else begin select 150 end", code);
                val = opration.ExecuteScalar4Command(sql);
            }
            else
                return "155";
        }
        catch (Exception)
        {
        }
        return val;
    }

    [WebMethod]
    public static List<BusinessEntities> getcompanyname(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string sql = "";
        try
        {
            if (code == "0")
                sql = string.Format(@"select orgname,address,telephoneno,faxno,emailid,servicetax,rate,schoolregistration,(select CompanyCode+1 from tblcompanymaster WHERE Isselected=1 )'orgid',link from tblorgmaster");
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["orgid"]);
                    bussiness.ID = Convert.ToInt32(Convert.ToString(row["orgid"]) == "" ? "0" : row["orgid"] == "null" ? "0" : row["orgid"]);


                    bussiness.School = Convert.ToString(row["orgname"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Address"]).ToUpper();
                    bussiness.Tele_No = Convert.ToString(Convert.ToString(row["telephoneno"]) == "" ? "0" : row["telephoneno"] == "null" ? "0" : row["telephoneno"]);
                    bussiness.Source = Convert.ToString(row["faxno"] == "" ? "0" : row["faxno"] == "null" ? "0" : row["faxno"]);
                    //Convert.ToInt32(row["faxnumber"]);
                    bussiness.Email = Convert.ToString(row["emailid"]).ToLower() == "NULL" ? "" : Convert.ToString(row["emailid"]).ToLower();
                    bussiness.ServiceTax = Convert.ToString(row["servicetax"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["servicetax"]).ToUpper();
                    bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.StudentLink = Convert.ToString(row["link"]).ToLower() == "NULL" ? "" : Convert.ToString(row["link"]).ToLower();
                    bussiness.Category = Convert.ToString(Convert.ToString(row["schoolregistration"]) == "" ? "0" : row["schoolregistration"] == "null" ? "0" : row["schoolregistration"]);

                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}