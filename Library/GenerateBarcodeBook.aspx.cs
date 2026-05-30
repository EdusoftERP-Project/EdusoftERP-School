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
using System.Data.SqlClient;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ListItem = System.Web.UI.WebControls.ListItem;
using System.Web.Configuration;

public partial class Library_GenerateBarcodeBook : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<string> AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        
        string sql = string.Format(@"Select distinct a.BookCode,c.categoryname,a.Author,a.BookTitle,a.status,a.RackNumber from  tblbookmaster a, tblbooktypemaster c
where   BookCode Like '%{0}%'", AccessionNo);

        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString() + " | " + row["categoryname"].ToString() + " | " + row["Author"].ToString()
                + " | " + row["BookTitle"].ToString() + " | " + row["status"].ToString() + " | " + row["RackNumber"].ToString());
        }

        return ilist;
    }
  


    [WebMethod]
    public static string GetBooks(string Start, string End) 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable dt;
        dt = operation.GetTable4Command(string.Format(@"Select BookCode,BookTitle  from tblbookmaster where BookCode between '{0}' and '{1}'", Start, End));
        CreateHtml(dt);
        HttpContext.Current.Session["GenerateBarcodeBook"] = dt;
        return strResult;
    }

    public static void CreateHtml(DataTable dt)
    {
        StringBuilder sb=new StringBuilder();
        string FileName = "BooksBarcode";
        int rt = 5, rx = 0, rp = 0, vs = 10;
        for (int xy = 0; xy < dt.Rows.Count; xy++)
        {
            if (xy == rp)
            {
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>");
                sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 0px;'>");
                sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
                rp = rp + 10;
            }
            if (xy == rx)
            {
                sb.Append("<tr style='width:20%;'>");
                rx = rx + 2;
            }
            sb.Append("<td style='width:20%; padding:0.3em; padding-top:10px;'>");
            string Aru = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data={0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=false&dmsize=Default", Convert.ToString(dt.Rows[xy]["BookCode"]));
            sb.AppendFormat(@"<table  style='width:350px;height:150px; border: 1px dotted black;padding:1px;' border='0' >
<tr><td style='width:200px;font-family:IDAutomationHC39M;text-align:center;'><img src= {1} style='width:90%'/></td></table>",
Convert.ToString(dt.Rows[xy]["BookCode"]), Aru);

            if (xy == rt)
            {
                sb.Append("</tr><tr > <td style='height:5px;'></td></tr>");
                rt = rt + 4;
            }
            if ((rp - 1) == xy)
            {
                sb.Append("</Table>");
                sb.Append("</div>");

                if (Convert.ToInt32(dt.Rows.Count) > vs)
                {
                    sb.Append("<p style='page-break-after:always'></p>");
                    vs += 10;
                }
            }
        }


        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles//")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles//"));

        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles//") + "/" + FileName + ".html");
        if (ff1.Exists)
            ff1.Delete();
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles//") + FileName + ".html", false);
        sw.WriteLine(sb);
        sw.Close();
        sb = null;
    }

    [WebMethod]
    public static string CreateHtml1()
    {
        string FileName = "BooksBarcodeNormal";
        try
        {
            DataTable selectedData = HttpContext.Current.Session["GenerateBarcodeBook"] as DataTable;
            if (selectedData == null || selectedData.Rows.Count == 0)
                return "ERROR:No data";
            float labelWidth = 149f, labelHeight = 65.2f, barcodeHeight = 28f;
            Document doc = new Document(new Rectangle(labelWidth * 4, labelHeight * 12), 0, 0, 28.35f, 28.35f);
            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(doc, ms);
            doc.Open();
            Font fontCode = FontFactory.GetFont("Arial", 9);
            PdfPTable mainTable = new PdfPTable(4);
            mainTable.TotalWidth = labelWidth * 4;
            mainTable.LockedWidth = true;
            mainTable.DefaultCell.Padding = 0;
            mainTable.SetWidths(new float[] { labelWidth, labelWidth, labelWidth, labelWidth });

            int cellCount = 0;
            foreach (DataRow row in selectedData.Rows)
            {
                PdfPTable innerTable = new PdfPTable(1);
                innerTable.WidthPercentage = 100f;
                innerTable.DefaultCell.Padding = 0;
                innerTable.TotalWidth = labelWidth;
                innerTable.LockedWidth = true;
                innerTable.SpacingBefore = 0;
                innerTable.SpacingAfter = 0;

                Barcode128 barcode = new Barcode128()
                {
                    Code = row["BookCode"].ToString(),
                    X = 0.8f,
                    BarHeight = barcodeHeight,
                    Size = 11f
                };
                iTextSharp.text.Image barcodeImg = barcode.CreateImageWithBarcode(writer.DirectContent,
                    new BaseColor(System.Drawing.Color.Black), new BaseColor(System.Drawing.Color.White));

                barcodeImg.ScaleAbsoluteWidth(labelWidth * 0.78f);
                barcodeImg.ScaleAbsoluteHeight(35f);

                PdfPCell barcodeCell = new PdfPCell(barcodeImg)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    FixedHeight = 35f,
                    Padding = 0,
                    UseVariableBorders = true
                };
                barcodeCell.BorderWidthBottom = 0;
                innerTable.AddCell(barcodeCell);

                PdfPCell labelCell = new PdfPCell(new Phrase(row["BookCode"].ToString(), fontCode))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    MinimumHeight = 15f,
                    Padding = 0,
                    PaddingTop = -8
                };
                innerTable.AddCell(labelCell);

                PdfPCell mainCell = new PdfPCell(innerTable)
                {
                    FixedHeight = labelHeight,
                    Border = Rectangle.NO_BORDER,
                    Padding = 0,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_TOP
                };

                mainTable.AddCell(mainCell);
                cellCount++;
            }
            while (cellCount % 4 != 0)
            {
                PdfPCell emptyCell = new PdfPCell(new Phrase(""));
                emptyCell.Border = Rectangle.NO_BORDER;
                emptyCell.FixedHeight = labelHeight;
                emptyCell.Padding = 0;
                mainTable.AddCell(emptyCell);
                cellCount++;
            }

            doc.Add(mainTable);
            doc.Close(); 
            byte[] pdfBytes = ms.ToArray();
            string filePath = HttpContext.Current.Server.MapPath("../reportfiles/");
            if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);
            string fullFileName = FileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
            File.WriteAllBytes(Path.Combine(filePath, fullFileName), pdfBytes);
            return fullFileName;
        }
        catch (Exception ex)
        {
            return "ERROR:" + ex.Message;
        }
    }
}