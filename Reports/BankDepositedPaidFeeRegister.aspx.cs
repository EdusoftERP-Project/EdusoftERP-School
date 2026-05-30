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
public partial class Reports_BankDepositedPaidFeeRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetAdmissionReceipt(string startdate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            if (startdate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            string particulars = string.Format(@"select isnull(particulars,'') particulars,sum(Receipt_amount) Receipt_amount  from tblfeemaster where fee_type in(7,8) and acadmic_year={0} and isnull(iscancelled,0)=0  and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0 group by particulars ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtparticulars = operation.GetTable4Command(particulars);

            string query = string.Format(@"select a.batch_code,sum(isnull(Addmission_Fee,0)) 'Adm',sum((isnull(Tuition_Fees,0)*no_month_fees)) 'Tuition',sum(isnull(Term_Fee_I,0)) 'Term I',
sum(isnull(Term_Fee_II,0)) 'Term II',sum(isnull(Computer_Fee,0)) 'Com',sum(isnull(Other_Fee,0)) 'Oth',convert(varchar(12),
a.created_on,103) 'Date',b.class_name from tbladmissionfeemaster a,tblclassmaster b where a.class_name=b.class_name and 
isnull(iscancelled,0)=0 {1}
group by convert(varchar(12),a.created_on,103),a.batch_code,b.class_name
union all
select a.batch_code,0 'Adm',sum((isnull(a.Tuition_Fee,0)*a.no_month_fees)) 'Tuition',0 'Term I',sum(isnull(a.Term_Fee_II,0)) 'Term II',
sum(isnull(a.Computer_Fee,0)) 'Com',0 'Oth',convert(varchar(12),a.created_on,103) 'Date',b.class_name from tblfeemaster a,
tblclassmaster b ,tbladmissionfeemaster c where a.class_id=b.class_name and a.division=c.division and convert(varchar,applicant_no)=applicant_type 
and fee_type in(3,4,5,6,7,9,10,11,13,14) and isnull(a.iscancelled,0)=0 {1} 
group by convert(varchar(12),a.created_on,103),b.class_name,a.batch_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause);
            DataTable dtadmission = operation.GetTable4Command(query);
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                decimal admission = 0, term1 = 0, term2 = 0, tuition = 0, computer = 0;
                decimal grandother = 0, fundamt = 0, otherfee = 0, other = 0;
                for (int i = 0; i < 3; i++)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    string batch = "";
                    decimal GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0, GrandComputer = 0, GrandOther = 0;
                    bussiness.NO = (i + 1);
                    if (i == 0)
                    {
                        DataView dvclass = new DataView(dtadmission, "class_name in (1,2)", "", DataViewRowState.CurrentRows);
                        DataTable dtpreprimary = dvclass.ToTable();
                        if (dvclass.Count > 0)
                        {
                            for (int z = 0; z < dvclass.Count; z++)
                            {
                                GrandAdmission += Convert.ToDecimal(dtpreprimary.Rows[z]["Adm"]);
                                admission += Convert.ToDecimal(dtpreprimary.Rows[z]["Adm"]);
                                GrandTuition += Convert.ToDecimal(dtpreprimary.Rows[z]["Tuition"]);
                                tuition += Convert.ToDecimal(dtpreprimary.Rows[z]["Tuition"]);
                                GrandTermI += Convert.ToDecimal(dtpreprimary.Rows[z]["Term I"]);
                                term1 += Convert.ToDecimal(dtpreprimary.Rows[z]["Term I"]);
                                GrandTermII += Convert.ToDecimal(dtpreprimary.Rows[z]["Term II"]);
                                term2 += Convert.ToDecimal(dtpreprimary.Rows[z]["Term II"]);
                                GrandComputer += Convert.ToDecimal(dtpreprimary.Rows[z]["Com"]);
                                computer += Convert.ToDecimal(dtpreprimary.Rows[z]["Com"]);
                                GrandOther += Convert.ToDecimal(dtpreprimary.Rows[z]["Oth"]);
                            }
                            bussiness.BatchCode = "Pre-Primary";
                            bussiness.AdmissionFee = GrandAdmission;
                            bussiness.TutionFee = GrandTuition;
                            bussiness.TermFee = GrandTermI;
                            bussiness.ExaminationFee = GrandTermII;
                            bussiness.ComputerFee = GrandComputer;
                            bussiness.GymkhanaFee = GrandOther;
                            batch = Convert.ToString(dtpreprimary.Rows[0]["batch_code"]);
                        }
                    }
                    else if (i == 1)
                    {
                        DataView dvclass = new DataView(dtadmission, "class_name in (3,4,5,6)", "", DataViewRowState.CurrentRows);
                        DataTable dtprimary = dvclass.ToTable();
                        if (dvclass.Count > 0)
                        {
                            for (int z = 0; z < dvclass.Count; z++)
                            {
                                GrandAdmission += Convert.ToDecimal(dtprimary.Rows[z]["Adm"]);
                                admission += Convert.ToDecimal(dtprimary.Rows[z]["Adm"]);
                                GrandTuition += Convert.ToDecimal(dtprimary.Rows[z]["Tuition"]);
                                tuition = Convert.ToDecimal(dtprimary.Rows[z]["Tuition"]);
                                GrandTermI += Convert.ToDecimal(dtprimary.Rows[z]["Term I"]);
                                term1 += Convert.ToDecimal(dtprimary.Rows[z]["Term I"]);
                                GrandTermII += Convert.ToDecimal(dtprimary.Rows[z]["Term II"]);
                                term2 += Convert.ToDecimal(dtprimary.Rows[z]["Term II"]);
                                GrandComputer += Convert.ToDecimal(dtprimary.Rows[z]["Com"]);
                                computer += Convert.ToDecimal(dtprimary.Rows[z]["Com"]);
                                GrandOther += Convert.ToDecimal(dtprimary.Rows[z]["Oth"]);
                            }
                            bussiness.BatchCode = "Primary";
                            bussiness.AdmissionFee = GrandAdmission;
                            bussiness.TutionFee = GrandTuition;
                            bussiness.TermFee = GrandTermI;
                            bussiness.ExaminationFee = GrandTermII;
                            bussiness.ComputerFee = GrandComputer;
                            bussiness.GymkhanaFee = GrandOther;
                            batch = Convert.ToString(dtprimary.Rows[0]["batch_code"]);
                        }
                    }
                    else if (i == 2)
                    {
                        DataView dvclass = new DataView(dtadmission, "class_name in (7,8,9,10,11,12)", "", DataViewRowState.CurrentRows);
                        DataTable dtsecond = dvclass.ToTable();
                        if (dvclass.Count > 0)
                        {
                            for (int z = 0; z < dvclass.Count; z++)
                            {
                                GrandAdmission += Convert.ToDecimal(dtsecond.Rows[z]["Adm"]);
                                admission += Convert.ToDecimal(dtsecond.Rows[z]["Adm"]);
                                GrandTuition += Convert.ToDecimal(dtsecond.Rows[z]["Tuition"]);
                                tuition += Convert.ToDecimal(dtsecond.Rows[z]["Tuition"]);
                                GrandTermI += Convert.ToDecimal(dtsecond.Rows[z]["Term I"]);
                                term1 += Convert.ToDecimal(dtsecond.Rows[z]["Term I"]);
                                GrandTermII += Convert.ToDecimal(dtsecond.Rows[z]["Term II"]);
                                term2 += Convert.ToDecimal(dtsecond.Rows[z]["Term II"]);
                                GrandComputer += Convert.ToDecimal(dtsecond.Rows[z]["Com"]);
                                computer += Convert.ToDecimal(dtsecond.Rows[z]["Com"]);
                                GrandOther += Convert.ToDecimal(dtsecond.Rows[z]["Oth"]);
                            }
                            bussiness.BatchCode = "Secondary";
                            bussiness.AdmissionFee = GrandAdmission;
                            bussiness.TutionFee = GrandTuition;
                            bussiness.TermFee = GrandTermI;
                            bussiness.ExaminationFee = GrandTermII;
                            bussiness.ComputerFee = GrandComputer;
                            bussiness.GymkhanaFee = GrandOther;
                            batch = Convert.ToString(dtsecond.Rows[0]["batch_code"]);
                        }
                    }
                    string statemt = string.Format(@"select (select other_fee from tblbatchmaster where batchcode='{1}' and acadmic_year={0}) 'Other Fee',
((select other_fee from tblbatchmaster where  batchcode='{1}' and acadmic_year={0})-
(select amount from tblotherfeemaster where fee_type='BUILDING FUND' and  batchcode='{1}' and acadmic_year={0})
-(select amount from tblotherfeemaster where fee_type='TWF'  and  batchcode='{1}' and acadmic_year={0})) 'Other',
(select amount from tblotherfeemaster where fee_type='BUILDING FUND' and  batchcode='{1}' and acadmic_year={0})+(select amount from tblotherfeemaster where fee_type='TWF'  and  batchcode='{1}' and acadmic_year={0}) 'Fund'
from tblbatchmaster where batchcode='{1}' and acadmic_year={0}
 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch);
                    DataTable dtother = operation.GetTable4Command(statemt);
                    if (dtother != null)
                        if (dtother.Rows.Count > 0)
                        {
                            foreach (DataRow r1 in dtother.Rows)
                            {
                                otherfee = Convert.ToDecimal(r1["Other Fee"]);
                                other = Convert.ToDecimal(r1["Other"]);
                                grandother = Math.Round((GrandOther / otherfee) * other);
                                fundamt = Math.Round(GrandOther - grandother);
                            }
                            bussiness.GrandOther = grandother;
                            bussiness.Fund = fundamt;

                        }
                    bussiness.Date = Convert.ToString(dtadmission.Rows[0]["date"]);
                    if (dtparticulars != null)
                        if (dtparticulars.Rows.Count > 0)
                        {
                            string[] arrayPar = new string[dtparticulars.Rows.Count];
                            string[] arrayAmount = new string[dtparticulars.Rows.Count];

                            for (int y = 0; y < dtparticulars.Rows.Count; y++)
                            {
                                arrayPar[y] = Convert.ToString(dtparticulars.Rows[y]["particulars"]);
                                arrayAmount[y] = Convert.ToString(dtparticulars.Rows[y]["Receipt_amount"]);

                            }
                            bussiness.Arrparticular = arrayPar;
                            bussiness.ArrAmount = arrayAmount;
                        }

                    bussiness.GrandAdmission = admission;
                    bussiness.GrandTuition = tuition;
                    bussiness.GrandTermI = term1;
                    bussiness.GrandTermII = term2;
                    bussiness.GrandComputer = computer;
                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["ilist"] = ilist;
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAccountDetailwithAmount()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            if (HttpContext.Current.Session["ilist"] != null)
            {
                List<BusinessEntities> Sessionilist = (List<BusinessEntities>)HttpContext.Current.Session["ilist"];
                if (Sessionilist.Count > 0)
                {
                    for (Int32 i = 0; i < Sessionilist.Count; i++)
                    {
                        string query1 = string.Format(@"select b.Account_number,Batch_code,a.Fee_type from tblAccountLinkingDetails a,tblAccountMaster b where a.account_id=b.account_id  and a.Fee_Type<>'0' and a.acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        DataTable dtAccount = operation.GetTable4Command(query1);
                        if (dtAccount != null)
                            if (dtAccount.Rows.Count > 0)
                            {
                                DataView dvaccount = new DataView(dtAccount);
                                foreach (DataRow rowAccount in dvaccount.ToTable(true, "Account_number").Rows)
                                {
                                    BusinessEntities bussiness = new BusinessEntities();
                                    bussiness.AccountNo = Convert.ToString(rowAccount[0]);
                                    DataView dvbatchwiseaccount = new DataView(dtAccount, "Account_number='" + rowAccount[0].ToString() + "'", "", DataViewRowState.CurrentRows);
                                    if (dvbatchwiseaccount.Count > 0)
                                    {
                                        for (Int32 y = 0; y < dvbatchwiseaccount.Count; y++)
                                        {
                                            switch (Convert.ToString(dvbatchwiseaccount[y]["Fee_type"]).ToLower())
                                            {
                                                case "admission fees":
                                                    switch (i)
                                                    {
                                                        case 0:
                                                            bussiness.GrandTotalFee += Sessionilist[i].AdmissionFee;
                                                            break;
                                                        case 1:
                                                            bussiness.GrandTotalFee += Sessionilist[i].AdmissionFee;
                                                            break;
                                                        case 2:
                                                            bussiness.GrandTotalFee += Sessionilist[i].AdmissionFee;
                                                            break;
                                                    }
                                                    break;
                                                case "tuition fees":
                                                    switch (i)
                                                    {
                                                        case 0:
                                                            bussiness.GrandTotalFee += Sessionilist[i].TutionFee;
                                                            break;
                                                        case 1:
                                                            bussiness.GrandTotalFee += Sessionilist[i].TutionFee;
                                                            break;
                                                        case 2:
                                                            bussiness.GrandTotalFee += Sessionilist[i].TutionFee;
                                                            break;
                                                    }
                                                    break;
                                                case "term fees":
                                                    switch (i)
                                                    {
                                                        case 0:
                                                            bussiness.GrandTotalFee += Sessionilist[i].TermFee + Sessionilist[i].ExaminationFee;
                                                            break;
                                                        case 1:
                                                            bussiness.GrandTotalFee += Sessionilist[i].TermFee + Sessionilist[i].ExaminationFee;
                                                            break;
                                                        case 2:
                                                            bussiness.GrandTotalFee += Sessionilist[i].TermFee + Sessionilist[i].ExaminationFee;
                                                            break;
                                                    }
                                                    break;
                                                case "computer fees":
                                                    switch (i)
                                                    {
                                                        case 0:
                                                            bussiness.GrandTotalFee += Sessionilist[i].ComputerFee;
                                                            break;
                                                        case 1:
                                                            bussiness.GrandTotalFee += Sessionilist[i].ComputerFee;
                                                            break;
                                                        case 2:
                                                            bussiness.GrandTotalFee += Sessionilist[i].ComputerFee;
                                                            break;
                                                    }
                                                    break;
                                                case "other fees":
                                                    switch (i)
                                                    {
                                                        case 0:
                                                            bussiness.GrandTotalFee += Sessionilist[i].GrandOther;
                                                            break;
                                                        case 1:
                                                            bussiness.GrandTotalFee += Sessionilist[i].GrandOther;
                                                            break;
                                                        case 2:
                                                            bussiness.GrandTotalFee += Sessionilist[i].GrandOther;
                                                            break;
                                                    }
                                                    break;
                                                case "fund fees":
                                                    switch (i)
                                                    {
                                                        case 0:
                                                            bussiness.GrandTotalFee += bussiness.Fund;
                                                            break;
                                                        case 1:
                                                            bussiness.GrandTotalFee += bussiness.Fund;
                                                            break;
                                                        case 2:
                                                            bussiness.GrandTotalFee += bussiness.Fund;
                                                            break;
                                                    }
                                                    break;
                                            }
                                        }
                                    }
                                    if (ilist.Count == 0)
                                    {
                                        ilist.Add(bussiness);
                                    }
                                    else
                                    {
                                        bool Isadded = false;
                                        for (int u = 0; u < ilist.Count; u++)
                                        {
                                            if (Convert.ToString(rowAccount[0]) == ilist[u].AccountNo)
                                            {
                                                Isadded = true;
                                                ilist[u].GrandTotalFee += bussiness.GrandTotalFee;
                                            }
                                        }
                                        if (Isadded == false)
                                            ilist.Add(bussiness);
                                    }
                                }
                            }
                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        HttpContext.Current.Session["accountInfo"] = ilist;
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            List<BusinessEntities> Sessionilist = (List<BusinessEntities>)HttpContext.Current.Session["ilist"];
            List<BusinessEntities> AccountInfo = (List<BusinessEntities>)HttpContext.Current.Session["accountInfo"];
            operation.createhtmlBankDeposit(Sessionilist, AccountInfo, "BankDepositRegister", "Bank Deposit Register");
        }
        catch (Exception)
        {
            throw;
        }

    }

}