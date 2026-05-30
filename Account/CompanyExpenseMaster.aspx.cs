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
using System.Web.Services;
using System.Collections.Generic;

public partial class Account_CompanyExpenseMaster : System.Web.UI.Page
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
    //insert company details
    [WebMethod]
    public static string InsertupdateCompanyExpenseDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[12] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblCompanyExpenseMaster where lower(rtrim(ltrim(CompanyExpense_Name)))=lower(rtrim(ltrim('{0}')))  and Acadamic_Year={12}) begin insert into tblCompanyExpenseMaster 
                       (CompanyExpense_Name,CompanyExpense_Address,[State],CompanyExpense_PhoneNo,CompanyExpense_FaxNo,CompanyExpense_EmailID,Job_Of_Company,Proprieter_Name,Proprieter_Address,
Proprieter_MobileNo,Proprieter_EmailID,Proprieter_Panno,Acadamic_Year,Created_On,ServiceTax_RegNo,gst_no,Is_Cancel_Company)
                    values(
                    '{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}',{12},GETDATE(),'','{13}','{14}'
                    ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2], 
                    ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], 
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[14],ilist[15]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblCompanyExpenseMaster where lower(rtrim(ltrim(CompanyExpense_Name)))=lower(rtrim(ltrim('{0}'))) and CompanyExpense_Code={13}) 
    begin update tblCompanyExpenseMaster  
    set CompanyExpense_Name='{0}',CompanyExpense_Address='{1}',[State]='{2}',CompanyExpense_PhoneNo='{3}',CompanyExpense_FaxNo= '{4}',CompanyExpense_EmailID='{5}',      
     Job_Of_Company='{6}',Proprieter_Name='{7}',Proprieter_Address='{8}',Proprieter_MobileNo='{9}',Proprieter_EmailID='{10}',Proprieter_Panno = '{11}',Acadamic_Year = {12} ,Created_On= GETDATE(),gst_no ='{14}',Is_Cancel_Company='{15}'
 
                                    where CompanyExpense_Code={13} select 50 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[13], ilist[14], ilist[15]);

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
    //[WebMethod]
    //public static List<string> GetExistingCompanyDetails(string CompanyExpense_Name)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        //string sql = string.Format("select * from tblProfessordetails where lower(ltrim(rtrim(Professor_Name)))=lower(ltrim(rtrim('{0}'))) and Acadamic_Year={1}", Professor_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        string sql = string.Format("select * from tblCompanyExpenseMaster where lower(ltrim(rtrim(CompanyExpense_Name))) like '{0}%' and Acadamic_Year={1} and Is_Cancel_Company!=1 ", CompanyExpense_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        DataTable dt = opration.GetTable4Command(sql);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                ilist.Add(Convert.ToInt32(row["CompanyExpense_Code"]) + "|" + (Convert.ToString(row["CompanyExpense_Name"])).ToUpper() + "|" + (Convert.ToString(row["CompanyExpense_Address"])).ToUpper() + "|" + Convert.ToString(row["CompanyExpense_PhoneNo"]) + "|" + Convert.ToString(row["CompanyExpense_FaxNo"]) + "|" + Convert.ToString(row["CompanyExpense_EmailID"]) + "|" + Convert.ToString(row["ServiceTax_RegNo"]) + "|" + Convert.ToString(row["Job_Of_Company"]) + "|" + (Convert.ToString(row["Proprieter_Name"])).ToUpper() + "|" + (Convert.ToString(row["Proprieter_Address"])).ToUpper() + "|" + Convert.ToString(row["Proprieter_MobileNo"]) + "|" + Convert.ToString(row["Proprieter_EmailID"]) + "|" + Convert.ToString(row["Is_Cancel_Company"]));

    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}
    [WebMethod]
    public static List<BusinessEntities> GetExistingCompanyDetailsForaddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
         //   string sql = string.Format("select * from tblCompanyExpenseMaster where Acadamic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format("select * from tblCompanyExpenseMaster where Acadamic_Year={0} order by CompanyExpense_Name ", Convert.ToInt32(HttpContext.Current.Session["Year"])); // changes
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyExpense_Code"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["CompanyExpense_Address"]).ToUpper();
                    //bussiness.Acadmicyear = Convert.ToString(row["Acadamic_Year"]);
                    bussiness.FatherMobile = Convert.ToString(row["CompanyExpense_PhoneNo"]) == "" ? "0" : Convert.ToString(row["CompanyExpense_PhoneNo"]) == "null" ? "0" : Convert.ToString(row["CompanyExpense_PhoneNo"]);
                    bussiness.DD= Convert.ToString(row["CompanyExpense_FaxNo"]) == "" ? "0" : Convert.ToString(row["CompanyExpense_FaxNo"]) == "null" ? "0" : Convert.ToString(row["CompanyExpense_FaxNo"]);
                    bussiness.Email = Convert.ToString(row["CompanyExpense_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["CompanyExpense_EmailID"]).ToUpper();
                    bussiness.ServiceTax = Convert.ToString(row["ServiceTax_RegNo"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ServiceTax_RegNo"]).ToUpper();
                    bussiness.Remarks= Convert.ToString(row["Job_Of_Company"]);
                    //bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Proprieter_Name"]).ToUpper();
                    bussiness.CompanyAddress = Convert.ToString(row["Proprieter_Address"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["Proprieter_MobileNo"]) == "" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]) == "null" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]);
                    bussiness.FatherMail = Convert.ToString(row["Proprieter_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Proprieter_EmailID"]).ToUpper();
                    //bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToUpper();
                    //bussiness.ReceiptNo = Convert.ToInt32(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Company"]);
                    bussiness.grades = Convert.ToString(row["gst_no"]) == "NULL" ? "-" : Convert.ToString(row["gst_no"]); ;
                   


                    bussiness.Access = Convert.ToString(row["TDS_Avalibility"]);
                    bussiness.Rate = Convert.ToString(row["RATE"]) == "" ? "NO" : Convert.ToString(row["RATE"]) == "null" ? "NO" : Convert.ToString(row["RATE"]) == "0" ? "NO" : Convert.ToString(row["RATE"]);


                     //== "" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]) == "null" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]);

                    //bussiness.FormNumber = Convert.ToString(row["Proprieter_Panno"]);

                    bussiness.FormNumber = Convert.ToString(row["Proprieter_Panno"]).ToUpper() == "" ? "-" : Convert.ToString(row["Proprieter_Panno"]).ToUpper() == "null" ? "-" : Convert.ToString(row["Proprieter_Panno"]).ToUpper();
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingCompanyDetails(int CompanyExpense_Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblCompanyExpenseMaster where CompanyExpense_Code={0} and Acadamic_Year={1}", CompanyExpense_Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyExpense_Code"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["CompanyExpense_Address"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Job_Of_Company"]);
                    bussiness.FatherMobile =Convert.ToString(row["CompanyExpense_PhoneNo"]) == "" ? "0" :Convert.ToString( row["CompanyExpense_PhoneNo"]) == "null" ? "0" :Convert.ToString(row["CompanyExpense_PhoneNo"]);
                    bussiness.DD = Convert.ToString(row["CompanyExpense_FaxNo"]) == "" ? "0" : Convert.ToString(row["CompanyExpense_FaxNo"]) == "null" ? "0" : Convert.ToString(row["CompanyExpense_FaxNo"]);
                    bussiness.Email = Convert.ToString(row["CompanyExpense_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["CompanyExpense_EmailID"]).ToUpper();
                    bussiness.ServiceTax = Convert.ToString(row["ServiceTax_RegNo"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ServiceTax_RegNo"]).ToUpper();
                    //bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Proprieter_Name"]).ToUpper();
                    bussiness.CompanyAddress = Convert.ToString(row["Proprieter_Address"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["Proprieter_MobileNo"]) == "" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]) == "null" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]);
                    bussiness.FatherMail = Convert.ToString(row["Proprieter_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Proprieter_EmailID"]).ToUpper();
                    //bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToUpper();
                    //bussiness.ReceiptNo = Convert.ToInt32(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Company"]);
                    // bussiness.CollgCode = Convert.ToString(row["colgcode"]);
                    bussiness.CollgCode = Convert.ToString(row["State"]);
                    bussiness.Access = Convert.ToString(row["TDS_Avalibility"]);
                    bussiness.Rate = Convert.ToString(row["RATE"]) == "" ? "00.00" : Convert.ToString(row["RATE"]) == "null" ? "00.00" : Convert.ToString(row["RATE"]);
                    bussiness.FormNumber = Convert.ToString(row["Proprieter_Panno"]).ToUpper();
                    bussiness.grades = Convert.ToString(row["gst_no"]) == "NULL" ? "" : Convert.ToString(row["gst_no"]);
                    bussiness.Rate = Convert.ToString(row["Is_Cancel_Company"]) == "" ? "NO" : Convert.ToString(row["RATE"]) == "null" ? "NO" : Convert.ToString(row["RATE"]) == "0" ? "NO" : Convert.ToString(row["RATE"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string ValidateCompanyPhoneNumOnAddition(string CompanyExpense_PhoneNo, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidatePhoneNo = "0";
        try
        {
            if (radiobtnval == 1)
            {
                ValidatePhoneNo = string.Format(@"select CompanyExpense_PhoneNo from tblCompanyExpenseMaster where CompanyExpense_PhoneNo={0} and Acadamic_Year={1}", CompanyExpense_PhoneNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            strresult = operationclass.ExecuteScalar4Command(ValidatePhoneNo);

            if (strresult == CompanyExpense_PhoneNo)
            {
                strresult = "0";
            }
            else
            {
                strresult = "1";
            }
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }
    [WebMethod]
    public static string ValidateCompanyPhoneNumOnUpdation(string CompanyExpense_PhoneNo, int CompanyExpense_Code, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidatePhoneNo = "0";
        try
        {
            if (radiobtnval == 2)
            {
                ValidatePhoneNo = string.Format(@"select CompanyExpense_PhoneNo from tblCompanyExpenseMaster where CompanyExpense_PhoneNo!={0} and Acadamic_Year={1} ", CompanyExpense_PhoneNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), radiobtnval);
            }

            strresult = operationclass.ExecuteScalar4Command(ValidatePhoneNo);

            if (strresult == CompanyExpense_PhoneNo)
            {
                strresult = "0";
            }
            else
            {
                strresult = "1";
            }
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }

    [WebMethod]
    public static string ValidateCompanyEmailIdOnAddition(string CompanyExpense_EmailID, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidateEmailId = "";
        try
        {
            if (radiobtnval == 1)
            {
                ValidateEmailId = string.Format(@"if not exists 
(select CompanyExpense_EmailID from tblCompanyExpenseMaster where CompanyExpense_EmailID='{0}')
begin select 0 end
else begin
select -2 end", CompanyExpense_EmailID);
            }
            strresult = operationclass.ExecuteScalar4Command(ValidateEmailId);
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }
    [WebMethod]
    public static string ValidateCompanyEmailIdOnUpdation(string CompanyExpense_EmailID, int CompanyExpense_Code, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidateEmailId = "";
        try
        {
            if (radiobtnval == 2)
            {
                ValidateEmailId = string.Format(@"if not exists 
(select CompanyExpense_EmailID from tblCompanyExpenseMaster where CompanyExpense_EmailID='{0}' and CompanyExpense_Code !={1})
begin select 0 end
else begin
select -2 end", CompanyExpense_EmailID, CompanyExpense_Code);
            }
            strresult = operationclass.ExecuteScalar4Command(ValidateEmailId);
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }
    [WebMethod]
    public static string ValidateProprieterMobileNumOnAddition(string Proprieter_MobileNo, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidateMobileNo = "0";
        try
        {
            if (radiobtnval == 1)
            {
                ValidateMobileNo = string.Format(@"select Proprieter_MobileNo from tblCompanyExpenseMaster where Proprieter_MobileNo={0} and Acadamic_Year={1}", Proprieter_MobileNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }

            strresult = operationclass.ExecuteScalar4Command(ValidateMobileNo);

            if (strresult == Proprieter_MobileNo)
            {
                strresult = "0";
            }
            else
            {
                strresult = "1";
            }
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }

    [WebMethod]
    public static string ValidateProprieterPAnNumOnAddition(string Proprieter_PanNo, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidatePAnNo = "0";
        try
        {
            if (radiobtnval == 1)
            {
                ValidatePAnNo = string.Format(@"select Proprieter_Panno from tblCompanyExpenseMaster where Proprieter_Panno={0} and Acadamic_Year={1}", Proprieter_PanNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }

            strresult = operationclass.ExecuteScalar4Command(ValidatePAnNo);

            if (strresult == Proprieter_PanNo)
            {
                strresult = "0";
            }
            else
            {
                strresult = "1";
            }
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }
    [WebMethod]
    public static string fnValidateProprieterMobileNumOnUpdation(string Proprieter_MobileNo, int CompanyExpense_Code, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidateMobileNo = "0";
        try
        {
            if (radiobtnval == 2)
            {
                ValidateMobileNo = string.Format(@"select Proprieter_MobileNo from tblCompanyExpenseMaster where Proprieter_MobileNo={0} and Acadamic_Year={1} and CompanyExpense_Code !={2}", Proprieter_MobileNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), CompanyExpense_Code);
            }

            strresult = operationclass.ExecuteScalar4Command(ValidateMobileNo);

            if (strresult == Proprieter_MobileNo)
            {
                strresult = "0";
            }
            else
            {
                strresult = "1";
            }
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }

    [WebMethod]
    public static string ValidateProprieterEmailIdOnAddition(string Proprieter_EmailID, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidateEmailId = "";
        try
        {
            if (radiobtnval == 1)
            {
                ValidateEmailId = string.Format(@"if not exists 
(select Proprieter_EmailID from tblCompanyExpenseMaster where Proprieter_EmailID='{0}')
begin select 0 end
else begin
select -2 end", Proprieter_EmailID);
            }
            strresult = operationclass.ExecuteScalar4Command(ValidateEmailId);
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }
    [WebMethod]
    public static string ValidateProprieterEmailIdOnUpdation(string Proprieter_EmailID, int CompanyExpense_Code, int radiobtnval)
    {
        OperationClass operationclass = new OperationClass();
        string strresult = "";
        string ValidateEmailId = "";
        try
        {
            if (radiobtnval == 2)
            {
                ValidateEmailId = string.Format(@"if not exists 
(select Proprieter_EmailID from tblCompanyExpenseMaster where Proprieter_EmailID='{0}' and CompanyExpense_Code !={1})
begin select 0 end
else begin
select -2 end", Proprieter_EmailID, CompanyExpense_Code);
            }
            strresult = operationclass.ExecuteScalar4Command(ValidateEmailId);
        }
        catch (Exception ex)
        {

        }
        return strresult;
    }

    [WebMethod]
    public static string Deletebatch(string CompCode)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(select * from tblbillentry where company_expense_code={0}) 
                            begin 
                                delete from tblcompanyexpensemaster where companyexpense_code={0} and Acadamic_Year={1}
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", CompCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }


    [WebMethod]
    public static string GetStates()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select  distinct Id,States from tblStates order by id ASC;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }





}
