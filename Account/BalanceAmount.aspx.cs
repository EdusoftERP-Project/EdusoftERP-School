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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_BalanceAmount : System.Web.UI.Page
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
    public static string GetTypeList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> NewPettyCashEntry(string PettyCash)
    {
        OperationClass operation = new OperationClass();
        DataTable dtadmission = new DataTable();
        DataTable dtadmission1 = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            #region Old Query 08/04/2021 Comment
            //            if (PettyCash == "0")
//                    {
//                                dtadmission1 = operation.GetTable4Command(string.Format(@" select isnull(SUM(Amount),0)-isnull(sum(ExpenseAmount),0) as BalanceAmount,b.PettyCashType as PettyCashType
//from tblpettycashtransaction a, tbl_PettyCashEntry b  where a.PettyCashType=b.PettyCashType group by b.PettyCashType, b.ID"));

//                                for (int p = 0; p < dtadmission1.Rows.Count; p++)
//                                {
//                                    string pp = operation.ExecuteScalar4Command(string.Format(@"select sum(ReceivedAmount) as ReceivedAmount
//from tblLoanaaccountentry where PettyCashType='{0}'", dtadmission1.Rows[p]["PettyCashType"]));
                                
//                                    string pp1 = operation.ExecuteScalar4Command(string.Format(@"select sum(ReceivedAmount) as ReceivedAmount
//from tblLoanAccountIncomeentry where PettyCashType='{0}'", dtadmission1.Rows[p]["PettyCashType"]));
//                                    if (pp == "") { pp = "0"; }
//                                    if (pp1 == "") { pp1 = "0"; }
//                                    decimal a = 0, b = 0;
//                                    a = Convert.ToDecimal(dtadmission1.Rows[p]["BalanceAmount"]);
//                                    b = (a - Convert.ToDecimal(pp)) + Convert.ToDecimal(pp1);
//                                    dtadmission1.Rows[p]["BalanceAmount"] = b;
//                                }
//                    }
//                    else
//                    {


//                        dtadmission1 = operation.GetTable4Command(string.Format(@"select ((isnull(SUM(Amount),0)-isnull(sum(ExpenseAmount),0))  
//  -(select isnull(sum(ReceivedAmount),0) as ReceivedAmount from tblLoanaaccountentry where PettyCashType='{0}')) 
//  +(select isnull(sum(ReceivedAmount),0) as ReceivedAmount from tblLoanAccountIncomeentry where PettyCashType='{0}') as BalanceAmount
//  ,b.PettyCashType as PettyCashType
//from tblpettycashtransaction a, tbl_PettyCashEntry b  where b.PettyCashType='{0}'and a.PettyCashType=b.PettyCashType group by b.PettyCashType , b.ID", PettyCash));
//                    }


            #endregion

         
                dtadmission1 = operation.GetTable4Command(string.Format(@"select PettyCashType,isnull(BalanceAmount,0)BalanceAmount from tbl_PettyCashEntry where ID=(Case when '{0}'='0' then ID else '{0}' end ) and Acadamic_Year={1}", PettyCash,Convert.ToInt32(HttpContext.Current.Session["year"])));       
          
                                        
                                HttpContext.Current.Session["dt"] = dtadmission1;
                                int cnt1 = 0;
                                decimal GrandPaidFee = 0;
                                foreach (DataRow row in dtadmission1.Rows)
                                {
                                    cnt1 += 1;
                                    BusinessEntities bussiness = new BusinessEntities();
                                    bussiness.SrNo = cnt1;
                                    bussiness.Name = Convert.ToString(row["PettyCashType"]);
                                    bussiness.FatherName = Convert.ToString(row["BalanceAmount"]);
                                    GrandPaidFee += Convert.ToDecimal(Convert.ToString(row["BalanceAmount"]) == "" ? "0.00" : row["BalanceAmount"]);
                                    bussiness.TotalFee = GrandPaidFee;

                                    ilist.Add(bussiness);
                                }  
       }

        catch (Exception ex)
        {
            return null;
        }
        return ilist;

    }
    }

  

