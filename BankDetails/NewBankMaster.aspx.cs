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
using System.Threading;

public partial class BankDetails_NewBankMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string SubmitBankDetails(List<string> ilists)
    {
        OperationClass operation = new OperationClass();
        string query = "", result = "";
        try
        {
            if (ilists[6] == "1")
            {
                if (ilists[5] == "1")
                {
                    query = string.Format(@"if not exists(select distinct bank from tblbankmaster where upper(LTRIM(RTRIM(bank)))='{0}') begin insert into 
                    tblbankmaster(bank,created_on,created_by,Acadmic_Year) values('{0}',GETDATE(),{1},{2}) select 100 end else begin select -100 end",
                        ilists[0].ToUpper(), HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else
                {
                    query = string.Format(@"update tblbankmaster set bank='{0}',modified_on={1},modified_by=getdate() where bank_id={2} select 150",
                                ilists[0].ToUpper(), HttpContext.Current.Session["UserId"], ilists[7]);
                }

            }
            else if (ilists[6] == "2")
            {
                query = string.Format(@"if not exists(select distinct branch from tblbranchmaster where upper(LTRIM(RTRIM(bankID)))='{0}' and branch='{1}')
begin insert into tblbankmaster(bankID,Branch,Address,EmailID,Phone_no,Created_on,Created_by,Acadmic_Year)
values('{0}','{1}','{2}','{3}','{4}',GETDATE(),{5},{6}) select 100 end else begin select -100 end",
                                ilists[8], ilists[1].ToUpper(), ilists[4].ToUpper(), ilists[3], ilists[2], HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]));

                query = string.Format(@"update tblbranchmaster set branch='{0}',Address='{1}',EmailID='{2}',Phone_no='{3}'
,modified_on={4},modified_by=getdate() where branch_id={5} select 150",
                                    ilists[1].ToUpper(), ilists[4].ToUpper(), ilists[3].ToUpper(),ilists[2], HttpContext.Current.Session["UserId"], ilists[7]);
            }
            result = operation.ExecuteScalar4Command(query);
        }
        catch (Exception fdg)
        {
        }
        return result;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingBranchDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct Bank_ID,bank from tblbankmaster");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Bank_ID"]);
                    bussiness.BankName = Convert.ToString(row["bank"]);

                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> getAllBankDetails()
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select bank_id,bank_name from tblbankmaster"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt16(rows["bank_id"]);
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    details.Add(list);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
        return details;
    }

    [WebMethod]
    public static List<BusinessEntities> getExistingDetails(int bankid)
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select bank_id,bank_name from tblbankmaster where bank_id='" + bankid + "' and Acadmic_year='" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "'"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt16(rows["bank_id"]);
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    details.Add(list);

                }
            }
        }
        catch (Exception)
        {
            return null;

        }
        return details;
    }
}