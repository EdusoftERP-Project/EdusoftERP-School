using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Account_TDSSummaryReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        HttpContext.Current.Session["UserID"] = myCookie["UI"];
        HttpContext.Current.Session["Year"] = myCookie["Year"];
    }

    [WebMethod]
    public static string GetAcademicYear()
    {
        OperationClass op = new OperationClass();
        DataTable dt = op.GetTable4Command(
            "SELECT CompanyCode, acadmicyear FROM tblcompanymaster ORDER BY CompanyCode"
        );
        return op.ConvertDataTableTojSonString(dt);
    }

    [WebMethod]
    public static List<TDSSummaryDTO> GetTDSSummary(
    string FromDate,
    string ToDate,
    string AcademicYear)
    {
        List<TDSSummaryDTO> list = new List<TDSSummaryDTO>();
        OperationClass op = new OperationClass();

        DateTime fromDt, toDt;

        // Date parsing (supports dd/MM/yyyy)
        fromDt = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        toDt = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        if (AcademicYear == "0" || string.IsNullOrEmpty(AcademicYear))
        {
            AcademicYear = HttpContext.Current.Session["Year"].ToString();
        }


        string[] paramName =
        {
            "@FromDate",
            "@ToDate",
            "@AcadamicYear"
        };

        object[] paramValue =
        {
            fromDt,
            toDt,
            Convert.ToInt32(AcademicYear)
        };

        DataTable dt = op.Arvind_Returndt(
            "Sp_SalesTDSSummaryReport",
            paramName,
            paramValue
        );

        foreach (DataRow row in dt.Rows)
        {
            TDSSummaryDTO dto = new TDSSummaryDTO
            {
                ClientName = Convert.ToString(row["ClientName"]),

                BillNo = Convert.ToInt32(row["BillNo"]),      // ✅
                PayNo = Convert.ToInt32(row["PayNo"]),       // ✅

                InvoiceNo = Convert.ToString(row["InvoiceNo"]),
                InvoiceDate = Convert.ToString(row["InvoiceDate"]),
                IncomeType = Convert.ToString(row["IncomeType"]),

                SaleAmount = Convert.ToDecimal(row["SaleAmount"]),
                PaidAmount = Convert.ToDecimal(row["Paid_Amount"]), // ✅

                TDSAmount = Convert.ToDecimal(row["TDSAmount"]),
                PaymentMode = Convert.ToString(row["PaymentMode"]),
                AcademicYear = Convert.ToString(row["AcademicYear"])
            };

            list.Add(dto);
        }

        return list;
    }

    [WebMethod]
    public static void CreateTDSExcel(string tableHtml, string fileName, string headerTitle)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();

            sb.Append("<html><head>");
            sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8' />");
            sb.Append("</head><body>");

            // ===== School Header =====
            string schoolName = operation.ExecuteScalar4Command(
                "select upper(CompanyName) from tblcompanymaster where Isselected=1");

            string address = operation.ExecuteScalar4Command(
                "select upper(Address) from tblcompanymaster where Isselected=1");

            sb.Append("<div style='text-align:center;font-size:22px;font-weight:bold;font-family:Book Antiqua;'>"
                      + schoolName + "</div>");

            sb.Append("<div style='text-align:center;font-size:14px;font-weight:bold;font-family:Book Antiqua;'>"
                      + address + "</div>");

            sb.Append("<div style='text-align:center;font-size:15px;font-weight:bold;color:red;"
                      + "font-family:Book Antiqua;margin-bottom:10px;'>"
                      + headerTitle + " : " + DateTime.Now.ToString("dd/MM/yyyy")
                      + "</div>");

            // ===== Table Styling =====
            sb.Append(@"
            <style>
                table {
                    border-collapse: collapse;
                    width: 100%;
                    font-family: Book Antiqua;
                    font-size: 12px;
                }
                th {
                    border: 1px solid #000;
                    background-color: #e6f0ff;
                    font-weight: bold;
                    text-align: center;
                    padding: 5px;
                }
                td {
                    border: 1px solid #000;
                    padding: 5px;
                }
                .summary-row td {
                    font-weight: bold;
                    color: red;
                    background-color: #f2f2f2;
                }
            </style>
        ");

            // ===== Inject table HTML =====
            sb.Append("<table>");
            sb.Append(tableHtml);
            sb.Append("</table>");

            sb.Append("</body></html>");

            // ===== Save Excel =====
            string folderPath = HttpContext.Current.Server.MapPath("~/reportfiles/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName + ".xls");
            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(
                HttpContext.Current.Server.MapPath("~/reportfiles/TDS_Excel_Error.txt"),
                ex.ToString());
            throw;
        }
    }


    public class TDSSummaryDTO
    {
        public string ClientName { get; set; }

        public int BillNo { get; set; }        // ✅ ADD
        public int PayNo { get; set; }         // ✅ ADD

        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string IncomeType { get; set; }

        public decimal SaleAmount { get; set; }

        public decimal PaidAmount { get; set; } // ✅ ADD

        public decimal TDSAmount { get; set; }
        public string PaymentMode { get; set; }
        public string AcademicYear { get; set; }
    }

}




