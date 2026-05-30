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

public partial class Account_BankMaster1 : System.Web.UI.Page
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
    //insert bank details
    [WebMethod]
    public static string InsertupdateBankDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[9] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblBankMaster where lower(rtrim(ltrim(Bank_IFSC_Code)))=lower(rtrim(ltrim('{0}')))  and Acadamic_Year={10}) begin insert into tblBankMaster 
                        (Bank_IFSC_Code,Bank_Name,Type_of_Account,Account_No,Branch,Location,Contact_No,Mobile_No,Address,Is_Cancel_Bank,Acadamic_Year,Created_On,Created_By)
                    values(
                    '{0}','{1}','{2}',{3},'{4}','{5}','{6}',{7},'{8}',{9},{10},GETDATE(),
                    '{11}'
                        ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4].ToUpper(), ilist[5].ToUpper(), ilist[6], ilist[11], ilist[7].ToUpper(), ilist[8], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblBankMaster where lower(rtrim(ltrim(Bank_IFSC_Code)))=lower(rtrim(ltrim('{0}'))) and Bank_Id={11}) 
    begin update tblBankMaster  
    set Bank_IFSC_Code='{0}',Bank_Name = '{1}',Type_of_Account='{2}',Account_No={3},Branch='{4}',Location='{5}',Contact_No='{6}',Mobile_No={7},Address='{8}' , Is_Cancel_Bank={9},Acadamic_Year={10},Modified_On= GETDATE(),
                                    Modified_By= {12}
                                   where Bank_Id={11} select 50 end else begin select 150 end ", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[11], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[10], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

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
    //public static List<string> GetExistingBankDetails(string Bank_IFSC_Code)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        //string sql = string.Format("select * from tblProfessordetails where lower(ltrim(rtrim(Professor_Name)))=lower(ltrim(rtrim('{0}'))) and Acadamic_Year={1}", Professor_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        string sql = string.Format("select * from tblBankMaster where lower(ltrim(rtrim(Bank_IFSC_Code))) like '{0}%' and Acadamic_Year={1} and Is_Cancel_Bank!=1 ", Bank_IFSC_Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        DataTable dt = opration.GetTable4Command(sql);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                ilist.Add(Convert.ToInt32(row["Bank_Id"]) + "|" + (Convert.ToString(row["Bank_IFSC_Code"])).ToUpper() + "|" + (Convert.ToString(row["Bank_Name"])) + "|" + Convert.ToString(row["Type_of_Account"]) + "|" + Convert.ToString(row["Account_No"]) + "|" + (Convert.ToString(row["Branch"])).ToUpper() + "|" + (Convert.ToString(row["Location"])).ToUpper() + "|" + Convert.ToString(row["Contact_No"]) + "|" + Convert.ToString(row["Mobile_No"]) + "|" + (Convert.ToString(row["Address"])).ToUpper() + "|" + Convert.ToString(row["Is_Cancel_Bank"]));

    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}
    [WebMethod]
    public static List<BusinessEntities> GetExistingBankDetailsForaddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblBankMaster order by Bank_Id");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Bank_Id"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["Bank_IFSC_Code"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.FatherMobile = Convert.ToString(row["Type_of_Account"]);
                    bussiness.Acadmicyear = Convert.ToString(row["Account_No"]);
                    bussiness.DD = Convert.ToString(row["Branch"]);
                    bussiness.Email = Convert.ToString(row["Location"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Location"]).ToUpper();
                    bussiness.ServiceTax = Convert.ToString(row["Contact_No"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Contact_No"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["Mobile_No"]) == "" ? "0" : Convert.ToString(row["Mobile_No"]) == "null" ? "0" : Convert.ToString(row["Mobile_No"]);
                    bussiness.CompanyAddress = Convert.ToString(row["Address"]).ToUpper();
                    //bussiness.Remarks = Convert.ToString(row["Address"]);
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Bank"]);
                    ////bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    //bussiness.Name = Convert.ToString(row["Proprieter_Name"]).ToUpper();


                    //bussiness.FatherMail = Convert.ToString(row["Proprieter_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Proprieter_EmailID"]).ToUpper();
                    ////bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToUpper();
                    ////bussiness.ReceiptNo = Convert.ToInt32(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);

                    //// bussiness.CollgCode = Convert.ToString(row["colgcode"]);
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
    public static List<BusinessEntities> GetExistingBankDetails(int Bank_Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblBankMaster where Bank_Id={0}", Bank_Id);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Bank_Id"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["Bank_IFSC_Code"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.FatherMobile = Convert.ToString(row["Type_of_Account"]);
                    bussiness.Acadmicyear = Convert.ToString(row["Account_No"]);
                    bussiness.DD = Convert.ToString(row["Branch"]);
                    bussiness.Email = Convert.ToString(row["Location"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Location"]).ToUpper();
                    bussiness.ServiceTax = Convert.ToString(row["Contact_No"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Contact_No"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["Mobile_No"]) == "" ? "0" : Convert.ToString(row["Mobile_No"]) == "null" ? "0" : Convert.ToString(row["Mobile_No"]);
                    bussiness.CompanyAddress = Convert.ToString(row["Address"]).ToUpper();
                    //bussiness.Remarks = Convert.ToString(row["Address"]);
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Bank"]);
                    ////bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    //bussiness.Name = Convert.ToString(row["Proprieter_Name"]).ToUpper();


                    //bussiness.FatherMail = Convert.ToString(row["Proprieter_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Proprieter_EmailID"]).ToUpper();
                    ////bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToUpper();
                    ////bussiness.ReceiptNo = Convert.ToInt32(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);

                    //// bussiness.CollgCode = Convert.ToString(row["colgcode"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    //[WebMethod]
    //public static string ValidateContactNumOnAddition(string Contact_No, int radiobtnval)
    //{
    //    OperationClass operationclass = new OperationClass();
    //    string strresult = "";
    //    string ValidateContactNo = "0";
    //    try
    //    {
    //        if (radiobtnval == 1)
    //        {
    //            ValidateContactNo = string.Format(@"select Contact_No from tblBankMaster where Contact_No={0} and Acadamic_Year={1}", Contact_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        }

    //        strresult = operationclass.ExecuteScalar4Command(ValidateContactNo);

    //        if (strresult == Contact_No)
    //        {
    //            strresult = "0";
    //        }
    //        else
    //        {
    //            strresult = "1";
    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //    return strresult;
    //}
    //[WebMethod]
    //public static string ValidateContactNumOnUpdation(string Contact_No, int BankId, int radiobtnval)
    //{
    //    OperationClass operationclass = new OperationClass();
    //    string strresult = "";
    //    string ValidateContactNo = "0";
    //    try
    //    {
    //        if (radiobtnval == 2)
    //        {
    //            ValidateContactNo = string.Format(@"select Contact_No from tblBankMaster where Contact_No={0} and Acadamic_Year={1} and Bank_Id!=1", Contact_No, Convert.ToInt32(HttpContext.Current.Session["Year"]), radiobtnval);
    //        }

    //        strresult = operationclass.ExecuteScalar4Command(ValidateContactNo);

    //        if (strresult == Contact_No)
    //        {
    //            strresult = "0";
    //        }
    //        else
    //        {
    //            strresult = "1";
    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //    return strresult;
    //}


}