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
using System.Globalization;






public partial class CompanyIncomeMaster : System.Web.UI.Page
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

            if (ilist[15] != "null" && ilist[15] != "" && ilist[15] != "DD/MM/YYYY")
            {
                DateTime date = DateTime.ParseExact(ilist[15], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[15] = date.ToString("MM/dd/yyyy");
            }
            else
            {

                ilist[15] = null;
            }
            ilist[0] = ilist[0].ToUpper().Replace("'", "''").Trim();

            if (ilist[11] != "2")
            {
                string code= operationclass.ExecuteScalar4Command(string.Format(@" select isnull(MAX(CompanyIncome_Code),0)+1 from tblCompanyIncomeMaster where Acadamic_Year={0}",Convert.ToInt32(HttpContext.Current.Session["Year"])));
                insertstatement = string.Format(@"if not exists(select * from tblCompanyIncomeMaster where lower(rtrim(ltrim(CompanyIncome_Name)))=lower(rtrim(ltrim('{0}')))  and Acadamic_Year={11}) begin insert into tblCompanyIncomeMaster 
                        (
CompanyIncome_Code,CompanyIncome_Name,CompanyIncome_Address,CompanyIncome_PhoneNo,CompanyIncome_FaxNo,CompanyIncome_EmailID,Job_Of_Company,Proprieter_Name,
Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company,Acadamic_Year,Created_On,Created_By,Proprieter_Panno,Expirydate,SchoolURL,Userid,Password,OwnProject
)
values(
{19},N'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}',GETDATE(),'{12}','{13}','{14}','{15}','{16}','{17}','{18}'
      ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2], ilist[3], ilist[4], ilist[5].ToUpper(), 
                                                  ilist[6].ToUpper(), ilist[7].ToUpper(), ilist[8].ToUpper(), ilist[9], ilist[10],
                                                  Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], ilist[13],ilist[15],ilist[16],
                                                  ilist[17],ilist[18], ilist[19], code);
            }
            else
            {
//                insertstatement = string.Format(@"if not exists(select * from tblCompanyIncomeMaster where lower(rtrim(ltrim(CompanyIncome_Name)))=lower(rtrim(ltrim('{0}'))) and CompanyIncome_Code={14}) 
//                    begin update tblCompanyIncomeMaster  
//                    set CompanyIncome_Name = N'{0}' 
//                ,CompanyIncome_Address= '{1}',
//                CompanyIncome_PhoneNo={2},
//                CompanyIncome_FaxNo='{3}',
//                CompanyIncome_EmailID='{4}',
//
//                Job_Of_Company='{5}',
//                Proprieter_Name='{6}',
//                Proprieter_Address='{7}',
//                Proprieter_MobileNo={8} ,
//                Proprieter_EmailID='{9}',
//                Is_Cancel_Company={10},
//                Acadamic_Year={11},
//                Modified_On= GETDATE(),
//                Modified_By= {12},
//                Proprieter_Panno='{13}',
//                Expirydate = '{15}' where CompanyIncome_Code={14} and Acadamic_Year={11}  select 50 end else begin select 150 end ", ilist[0], ilist[1], ilist[2], Convert.ToString(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3].ToUpper()),
//                                                                         ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
//                                                                         Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[13], ilist[12],ilist[15]
//                                                                        );
                insertstatement = string.Format(@"update tblCompanyIncomeMaster  
                    set CompanyIncome_Name = N'{0}' 
                ,CompanyIncome_Address= '{1}',
                CompanyIncome_PhoneNo={2},
                CompanyIncome_FaxNo='{3}',
                CompanyIncome_EmailID='{4}',
                Job_Of_Company='{5}',
                Proprieter_Name='{6}',
                Proprieter_Address='{7}',
                Proprieter_MobileNo='{8}' ,
                Proprieter_EmailID='{9}',
                Is_Cancel_Company={10},
                Acadamic_Year={11},
                Modified_On= GETDATE(),
                Modified_By= {12},
                Proprieter_Panno='{13}',
                Expirydate = '{15}',
                SchoolURL = '{16}',
                Userid = '{17}',
                Password = '{18}',
                OwnProject={19}
                      where CompanyIncome_Code={14} and Acadamic_Year={11}  select 50 ", ilist[0], ilist[1], ilist[2], Convert.ToString(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3].ToUpper()),
                                                                       ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
                                                                       Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[13], ilist[12], ilist[15],ilist[16],
                                                                       ilist[17],ilist[18], ilist[19]
                                                                      );
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch(Exception ex)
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
            //   string sql = string.Format("select * from tbl
            //   where Acadamic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select distinct isnull( CompanyIncome_Code,0)CompanyIncome_Code,
isnull( CompanyIncome_Name,0)CompanyIncome_Name,isnull( CompanyIncome_Address,0)CompanyIncome_Address,upper(isnull (Job_Of_Company,0))Job_Of_Company,
isnull( CompanyIncome_PhoneNo,0)CompanyIncome_PhoneNo,isnull( CompanyIncome_FaxNo,0)CompanyIncome_FaxNo,isnull( CompanyIncome_EmailID,'-')CompanyIncome_EmailID,
isnull( ServiceTax_RegNo,0)ServiceTax_RegNo,isnull( Proprieter_Name,0)Proprieter_Name,isnull( Proprieter_Address,0)Proprieter_Address,isnull( Proprieter_MobileNo,0)Proprieter_MobileNo,
isnull( Proprieter_EmailID,0)Proprieter_EmailID,isnull( Acadamic_Year,0)Acadamic_Year,isnull( Created_On,0)Created_On,isnull( Created_By,0)Created_By,isnull( Modified_On,0)Modified_On,
isnull( Modified_By,0)Modified_By,isnull( Is_Cancel_Company,0)Is_Cancel_Company,isnull( Rate,0)Rate,isnull( PanNO,0)PanNO,isnull( TDS,0)TDS,isnull( proprieter_panno,0)proprieter_panno,
isnull( TDS_Avalibility,0)TDS_Avalibility,isnull( Expirydate,0)Expirydate,isnull(SchoolURL,'-')SchoolURL,isnull(Userid,'-')Userid,isnull(Password,'-')Password,isnull(OwnProject,0)OwnProject  from tblCompanyIncomeMaster where  Acadamic_year={0} order by  Acadamic_Year,CompanyIncome_Code", Convert.ToInt32(HttpContext.Current.Session["Year"])
                                                );
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyIncome_Code"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyIncome_Name"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["CompanyIncome_Address"]).ToUpper();
                    //bussiness.Acadmicyear = Convert.ToString(row["Acadamic_Year"]);
                    bussiness.FatherMobile = Convert.ToString(row["CompanyIncome_PhoneNo"]) == "" ? "0" : Convert.ToString(row["CompanyIncome_PhoneNo"]) == "null" ? "0" : Convert.ToString(row["CompanyIncome_PhoneNo"]);
                    bussiness.DD = Convert.ToString(row["CompanyIncome_FaxNo"]) == "" ? "0" : Convert.ToString(row["CompanyIncome_FaxNo"]) == "null" ? "0" : Convert.ToString(row["CompanyIncome_FaxNo"]);
                    bussiness.Email = Convert.ToString(row["CompanyIncome_EmailID"]) == "NULL" ? "" : Convert.ToString(row["CompanyIncome_EmailID"]);
                    bussiness.ServiceTax = Convert.ToString(row["ServiceTax_RegNo"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ServiceTax_RegNo"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Job_Of_Company"]);
                    //bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Proprieter_Name"]).ToUpper();
                    bussiness.CompanyAddress = Convert.ToString(row["Proprieter_Address"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["Proprieter_MobileNo"]) == "" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]) == "null" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]);
                    bussiness.FatherMail = Convert.ToString(row["Proprieter_EmailID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Proprieter_EmailID"]).ToUpper();
                    //bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToUpper();
                    //bussiness.ReceiptNo = Convert.ToInt32(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Company"]);
                    // bussiness.CollgCode = Convert.ToString(row["colgcode"]);
                    bussiness.uniform = Convert.ToString(row["SchoolURL"]);
                    bussiness.MenuID = Convert.ToString(row["Userid"]);
                    bussiness.Password = Convert.ToString(row["Password"]);


                    bussiness.Access = Convert.ToString(row["TDS_Avalibility"]);
                    bussiness.Rate = Convert.ToString(row["RATE"]) == "" ? "NO" : Convert.ToString(row["RATE"]) == "null" ? "NO" : Convert.ToString(row["RATE"]) == "0" ? "NO" : Convert.ToString(row["RATE"]);


                    //== "" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]) == "null" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]);

                    bussiness.ORAL = Convert.ToString(row["OwnProject"]);

                    bussiness.FormNumber = Convert.ToString(row["Proprieter_Panno"]).ToUpper() == "" ? "-" : Convert.ToString(row["Proprieter_Panno"]).ToUpper() == "null" ? "-" : Convert.ToString(row["Proprieter_Panno"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["Expirydate"]);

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
    public static string getpersons()
    {
        string strresult = string.Empty;
        
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        compliment p = new compliment();

        string result = string.Format(@"select Id,Class_Name from Enquiryclass  ");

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
 
    [WebMethod]
    public static List<BusinessEntities> GetExistingCompanyDetails(int CompanyExpense_Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string sql = string.Format(@"select distinct isnull(a.CompanyIncome_Code,0)CompanyIncome_Code,
isnull(a.CompanyIncome_Name,0)CompanyIncome_Name,isnull(a.CompanyIncome_Address,0)CompanyIncome_Address,upper (isnull (a.Job_Of_Company,0)) as MyId,
isnull(a.CompanyIncome_PhoneNo,0)CompanyIncome_PhoneNo,isnull(a.CompanyIncome_FaxNo,0)CompanyIncome_FaxNo,isnull(a.CompanyIncome_EmailID,0)CompanyIncome_EmailID,
isnull(a.ServiceTax_RegNo,0)ServiceTax_RegNo,isnull(a.Proprieter_Name,0)Proprieter_Name,isnull(a.Proprieter_Address,0)Proprieter_Address,isnull(a.Proprieter_MobileNo,0)Proprieter_MobileNo,
isnull(a.Proprieter_EmailID,0)Proprieter_EmailID,isnull(a.Acadamic_Year,0)Acadamic_Year,isnull(a.Created_On,0)Created_On,isnull(a.Created_By,0)Created_By,isnull(a.Modified_On,0)Modified_On,
isnull(a.Modified_By,0)Modified_By,isnull(a.Is_Cancel_Company,0)Is_Cancel_Company,isnull(a.Rate,0)Rate,isnull(a.PanNO,0)PanNO,isnull(a.TDS,0)TDS,isnull(a.proprieter_panno,0)proprieter_panno,
isnull(a.TDS_Avalibility,0)TDS_Avalibility,isnull(a.Expirydate,0)Expirydate,isnull(a.SchoolURL,'')SchoolURL,isnull(a.Userid,'')Userid,isnull(a.Password,'')Password,isnull(OwnProject,0)OwnProject from tblCompanyIncomeMaster a  where  CompanyIncome_Code={0} and Acadamic_Year={1}", CompanyExpense_Code, HttpContext.Current.Session["Year"]);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["CompanyIncome_Code"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyIncome_Name"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["CompanyIncome_Address"]).ToUpper();
                   // bussiness.Remarks = Convert.ToString(row["Job_Of_Company"]);
                   // bussiness.FeeTypeint = Convert.ToInt32(row["MyId"]);
                    bussiness.FatherMobile = Convert.ToString(row["CompanyIncome_PhoneNo"]) == "" ? "0" : Convert.ToString(row["CompanyIncome_PhoneNo"]) == "null" ? "0" : Convert.ToString(row["CompanyIncome_PhoneNo"]);
                    bussiness.DD = Convert.ToString(row["CompanyIncome_FaxNo"]) == "" ? "0" : Convert.ToString(row["CompanyIncome_FaxNo"]) == "null" ? "0" : Convert.ToString(row["CompanyIncome_FaxNo"]);
                    bussiness.Email = Convert.ToString(row["CompanyIncome_EmailID"]).ToLower() == "NULL" ? "" : Convert.ToString(row["CompanyIncome_EmailID"]).ToLower();
                    bussiness.ServiceTax = Convert.ToString(row["ServiceTax_RegNo"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ServiceTax_RegNo"]).ToUpper();
                    //bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Proprieter_Name"]).ToUpper();
                    bussiness.CompanyAddress = Convert.ToString(row["Proprieter_Address"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["Proprieter_MobileNo"]) == "" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]) == "null" ? "0" : Convert.ToString(row["Proprieter_MobileNo"]);
                    bussiness.FatherMail = Convert.ToString(row["Proprieter_EmailID"]).ToLower() == "NULL" ? "" : Convert.ToString(row["Proprieter_EmailID"]).ToLower();
                    //bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToUpper();
                    //bussiness.ReceiptNo = Convert.ToInt32(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Company"]);
                    // bussiness.CollgCode = Convert.ToString(row["colgcode"]);
                    bussiness.uniform = Convert.ToString(row["SchoolURL"]);
                    bussiness.MenuID = Convert.ToString(row["Userid"]);
                    bussiness.Password = Convert.ToString(row["Password"]);
                    bussiness.OW= Convert.ToString(row["OwnProject"]);
                    bussiness.Access = Convert.ToString(row["TDS_Avalibility"]);
                    bussiness.Rate = Convert.ToString(row["RATE"]) == "" ? "00.00" : Convert.ToString(row["RATE"]) == "null" ? "00.00" : Convert.ToString(row["RATE"]);
                    bussiness.FormNumber = Convert.ToString(row["Proprieter_Panno"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["Expirydate"]);
                    if (bussiness.Date != "0")
                    {
                        DateTime date = DateTime.ParseExact(bussiness.Date, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        bussiness.Date = date.ToString("dd/MM/yyyy");
                    }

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
                ValidatePhoneNo = string.Format(@"select CompanyIncome_PhoneNo from tblCompanyIncomeMaster where CompanyIncome_PhoneNo={0} and Acadamic_Year={1}", CompanyExpense_PhoneNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                ValidatePhoneNo = string.Format(@"select CompanyIncome_PhoneNo from tblCompanyIncomeMaster where CompanyIncome_PhoneNo!={0} and Acadamic_Year={1} ", CompanyExpense_PhoneNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), radiobtnval);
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
(select CompanyIncome_EmailID from tblCompanyIncomeMaster where CompanyIncome_EmailID='{0}')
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
(select CompanyIncome_EmailID from tblCompanyIncomeMaster where CompanyIncome_EmailID='{0}' and CompanyIncome_Code !={1})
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
                ValidateMobileNo = string.Format(@"select Proprieter_MobileNo from tblCompanyIncomeMaster where Proprieter_MobileNo={0} and Acadamic_Year={1}", Proprieter_MobileNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                ValidatePAnNo = string.Format(@"select Proprieter_Panno from tblCompanyIncomeMaster where Proprieter_Panno={0} and Acadamic_Year={1}", Proprieter_PanNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                ValidateMobileNo = string.Format(@"select Proprieter_MobileNo from tblCompanyIncomeMaster where Proprieter_MobileNo={0} and Acadamic_Year={1} and CompanyIncome_Code !={2}", Proprieter_MobileNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), CompanyExpense_Code);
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
(select Proprieter_EmailID from tblCompanyIncomeMaster where Proprieter_EmailID='{0}')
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
(select Proprieter_EmailID from tblCompanyIncomeMaster where Proprieter_EmailID='{0}' and CompanyIncome_Code !={1})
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
            string.Format(@"if not exists(select * from tblsalesentry where company_expense_code={0}) 
                            begin 
                                delete from tblCompanyIncomeMaster where CompanyIncome_Code={0} and Acadamic_Year={1}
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
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select id, PettyCashType from tbl_PettyCashEntry");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }



}