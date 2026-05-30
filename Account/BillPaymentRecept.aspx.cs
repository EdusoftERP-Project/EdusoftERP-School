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
////using CrystalDecisions.CrystalReports.Engine;

public partial class Account_BillPaymentRecept : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string data = Request.QueryString["cash_cheque"].ToString();
        DataSet ds = (DataSet)HttpContext.Current.Session["BillPaymentReceipt"];
        if (data == "3")
        {

            //ReportDocument crystalReport = new ReportDocument();
            //crystalReport.Load(Server.MapPath("~/C_Report/Bill_Payment_receipt.rpt"));
            //crystalReport.SetDataSource(ds);
            ////CrystalReportViewer1.ReportSource = crystalReport;
            ////CrystalReportViewer1.DataBind();
        }
        else if(data=="4")
        {
            //ReportDocument crystalReport = new ReportDocument();
            //crystalReport.Load(Server.MapPath("~/C_Report/Bill_Payment_receipt_Cash.rpt"));
            //crystalReport.SetDataSource(ds);
            ////CrystalReportViewer1.ReportSource = crystalReport;
            ////CrystalReportViewer1.DataBind();
        }
    }
}
