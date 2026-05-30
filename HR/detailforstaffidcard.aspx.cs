using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;
using ZXing.QrCode;
using System.Drawing.Imaging; // For ImageFormat.Png
using ZXing.Rendering;


public partial class HR_detailforstaffidcard : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "DETAIL FOR STAFF ID CARD PRINT")
            NormalExcelFileStudentList("0");
        else if (Request.QueryString["Name"] == "STAFF DETAILS PDF")
            NormalPdfFileCollection1("0");
        else if (Request.QueryString["Name"] == "Student List")
            NormalExcelFileStudentList("0");
    }

   

    [WebMethod]
    public static List<BusinessEntities> fngetgropdetails(string group, string radio, string fgColor, string bgColor)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable data = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = "", StrResult = "";

            // --- 1. MODIFICATION: Added 'qrpath' to both SELECT statements ---
            if (group == "YYY")
            {
                selectstatment = string.Format(@"select distinct staff_id  as 'Staff ID' , department 'group' ,name 'Name' , designation,convert(varchar(50),dob,103)DOB,BLoodGroup ,ContactNo ,Address,Email,imagepath, qrpath , qrfgcolor , qrbgcolor from tbl_HRstaffnew where  isnull(iscancelled,0)!=1 and acadmic_year={0} order by staff_id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                selectstatment = string.Format(@"select distinct staff_id as 'Staff ID', department 'group',name 'Name' , designation,convert(varchar(50),dob,103)DOB,BLoodGroup ,ContactNo ,Address,Email,imagepath, qrpath, qrfgcolor , qrbgcolor from  tbl_HRstaffnew   where department='{0}' and  isnull(iscancelled,0)!=1 and acadmic_year={1} order by staff_id", group, (HttpContext.Current.Session["Year"].ToString()));
            }

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            // --- 2. MODIFICATION: Create the 'data' table first ---
            //data = dtdetails.DefaultView.ToTable(true, "Staff ID", "Name", "designation", "BLoodGroup", "DOB", "ContactNo", "Address", "Email", "imagepath", "qrpath","qrfgcolor","qrbgcolor");
            data = dtdetails.DefaultView.ToTable(true,
    "Staff ID", "Name", "designation", "BLoodGroup", "DOB",
    "ContactNo", "Address", "Email", "imagepath",
    "qrpath", "qrfgcolor", "qrbgcolor");


            // --- 3. MODIFICATION: Check row count from 'data' ---            
            for (int i = data.Rows.Count - 1; i >= 0; i--)
            {
                string imgPath = Convert.ToString(data.Rows[i]["imagepath"]);
                string qrPath = Convert.ToString(data.Rows[i]["qrpath"]);

                bool imgExists = !string.IsNullOrWhiteSpace(imgPath) &&
                               File.Exists(HttpContext.Current.Server.MapPath(imgPath.Replace("..", "~")));
                bool qrExists = !string.IsNullOrWhiteSpace(qrPath) &&
                              File.Exists(HttpContext.Current.Server.MapPath(qrPath.Replace("..", "~")));

                // Agar dono missing hai to remove
                if (!imgExists)
                {
                    data.Rows.RemoveAt(i);
                }
            }
            if (data.Rows.Count > 0)
            {
               
                // --- 4. MODIFICATION: Loop over 'data.Rows' (the table we will save) ---
                //               foreach (DataRow row in data.Rows)
                //               {
                //                   BusinessEntities business = new BusinessEntities();
                //                   business.ID = Convert.ToInt32(row["Staff ID"]);
                //                   business.Name = Convert.ToString(row["Name"]);
                //                   business.Destination = Convert.ToString(row["designation"]);
                //                   business.BirthDate = Convert.ToString(row["DOB"]);
                //                   business.ContactNo = Convert.ToString(row["ContactNo"]);
                //                   business.Address = Convert.ToString(row["Address"]);
                //                   business.Email = Convert.ToString(row["Email"]);
                //                   business.BankName = Convert.ToString(row["BLoodGroup"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["BLoodGroup"]).ToUpper();
                //                   business.Imagepath = Convert.ToString(row["imagepath"]);

                //                   // --- Full QR Logic ---
                //                   string staffId = Convert.ToString(row["Staff ID"]);
                //                   string staffName = ToCamelCase(Convert.ToString(row["Name"]));
                //                   string designation = ToCamelCase(Convert.ToString(row["designation"]));
                //                   string schoolName = ToCamelCase(Convert.ToString(HttpContext.Current.Session["Sname"]));
                //                   string staffAddress = ToCamelCase(Convert.ToString(row["Address"]));
                //                   string staffContactNumber = Convert.ToString(row["ContactNo"]);
                //                   // Read the path from the DataRow
                //                   string relativePath = Convert.ToString(row["qrpath"]);

                //                   if (string.IsNullOrEmpty(relativePath))
                //                   {
                //                       // Generate new path and QR
                //                       string qrData = string.Format(
                //    "Organization : {0}\nName : {1}\nEmployee ID : {2}\nDesignation : {3}\nContact No : +91 {4}\nAddress : {5}",
                //    schoolName, staffName, staffId, designation, staffContactNumber, staffAddress
                //);


                //                       relativePath = string.Format("../Images/Staff/QrCodes/{0}.png", staffId);
                //                       string physicalPath = HttpContext.Current.Server.MapPath(relativePath.Replace("..", "~"));

                //                       GenerateAndSaveQRCode(qrData, physicalPath);

                //                       // Update the Database
                //                       string updateSql = string.Format("UPDATE tbl_HRstaffnew SET qrpath = '{0}' WHERE Staff_ID = {1}",
                //                           relativePath, staffId);
                //                       operation.GetTable4Command(updateSql);

                //                       // --- 5. THIS IS THE FIX: Update the DataRow in memory ---
                //                       row["qrpath"] = relativePath;
                //                   }

                //                   // Use the path (either old or newly generated)
                //                   business.ImagepathF = relativePath;
                //                   ilist.Add(business);
                //               }

                foreach (DataRow row in data.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(row["Staff ID"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.Destination = Convert.ToString(row["designation"]);
                    business.BirthDate = Convert.ToString(row["DOB"]);
                    business.ContactNo = Convert.ToString(row["ContactNo"]);
                    business.Address = Convert.ToString(row["Address"]);
                    business.Email = Convert.ToString(row["Email"]);
                    business.BankName = Convert.ToString(row["BLoodGroup"]).ToUpper() == "NULL"
                        ? ""
                        : Convert.ToString(row["BLoodGroup"]).ToUpper();
                    business.Imagepath = Convert.ToString(row["imagepath"]);

                    // --- Prepare QR related values and defaults ---
                    if (String.IsNullOrEmpty(fgColor)) fgColor = "#000000";
                    if (String.IsNullOrEmpty(bgColor)) bgColor = "#ffffff";

                    string dbQrPath = Convert.ToString(row["qrpath"]);
                    string dbQrFg = row.Table.Columns.Contains("qrfgcolor") ? Convert.ToString(row["qrfgcolor"]) : "";
                    string dbQrBg = row.Table.Columns.Contains("qrbgcolor") ? Convert.ToString(row["qrbgcolor"]) : "";

                    string staffId = Convert.ToString(row["Staff ID"]);
                    string staffName = ToCamelCase(Convert.ToString(row["Name"]));
                    string designation = ToCamelCase(Convert.ToString(row["designation"]));
                    string schoolName = ToCamelCase(Convert.ToString(HttpContext.Current.Session["Sname"]));
                    string staffAddress = ToCamelCase(Convert.ToString(row["Address"]));
                    string staffContactNumber = Convert.ToString(row["ContactNo"]);

                    string relativePath = "../Images/Staff/QrCodes/" + staffId + ".png";
                    string physicalPath = HttpContext.Current.Server.MapPath(relativePath.Replace("..", "~"));

                    bool mustRegenerate = false;

                    if (String.IsNullOrEmpty(dbQrPath))
                    {
                        mustRegenerate = true;
                    }
                    else
                    {
                        if (!String.Equals(dbQrFg ?? "", fgColor ?? "", StringComparison.OrdinalIgnoreCase) ||
                            !String.Equals(dbQrBg ?? "", bgColor ?? "", StringComparison.OrdinalIgnoreCase))
                        {
                            mustRegenerate = true;
                        }
                        else
                        {
                            relativePath = dbQrPath;
                            physicalPath = HttpContext.Current.Server.MapPath(relativePath.Replace("..", "~"));
                            if (!File.Exists(physicalPath))
                            {
                                mustRegenerate = true;
                            }
                        }
                    }

                    if (mustRegenerate)
                    {
                        try
                        {
                            string dir = Path.GetDirectoryName(physicalPath);
                            if (!Directory.Exists(dir))
                            {
                                Directory.CreateDirectory(dir);
                            }
                        }
                        catch { }

                        try
                        {
                            if (File.Exists(physicalPath))
                            {
                                File.Delete(physicalPath);
                            }
                        }
                        catch { }

                        string qrData = String.Format(
                            "Organization : {0}\nName : {1}\nEmployee ID : {2}\nDesignation : {3}\nContact No : +91 {4}\nAddress : {5}",
                            schoolName, staffName, staffId, designation, staffContactNumber, staffAddress
                        );

                        try
                        {
                            GenerateAndSaveQRCode(qrData, physicalPath, fgColor, bgColor);
                        }
                        catch
                        {
                            relativePath = "";
                        }

                        try
                        {
                            string updateSql =
                                "UPDATE tbl_HRStaffNew SET qrpath = '" + relativePath.Replace("'", "''") +
                                "', qrfgcolor = '" + fgColor.Replace("'", "''") +
                                "', qrbgcolor = '" + bgColor.Replace("'", "''") +
                                "' WHERE Staff_ID = " + staffId;

                            operation.GetTable4Command(updateSql);
                        }
                        catch { }

                        try
                        {
                            row["qrpath"] = relativePath;
                            if (row.Table.Columns.Contains("qrfgcolor")) row["qrfgcolor"] = fgColor;
                            if (row.Table.Columns.Contains("qrbgcolor")) row["qrbgcolor"] = bgColor;
                        }
                        catch { }
                    }
                    else
                    {
                        relativePath = dbQrPath;
                    }

                    business.ImagepathF = relativePath;
                    ilist.Add(business);
                }


            }

            // --- 6. MODIFICATION: Save the updated 'data' table to session ---
            HttpContext.Current.Session["dtstaffidcard"] = data;
        }
        catch (Exception es)
        {
            // Handle error
        }
        return ilist;
    }


    [WebMethod]
    public static string fngetgrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strre = "";
        try
        {
            string selectstatment = string.Format(@"select distinct  Department,Departmentcode from tbl_departmentmaster");

            DataTable dt = opration.GetTable4Command(selectstatment);
            strre = opration.ConvertDataTableTojSonString(dt);

        }
        catch (Exception)
        {
        }
        return strre;
    }

    public void NormalPdfFileCollection1(string MinusColumn)
    {
        try
        {
            // Get DataTable from session
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            OperationClass operation = new OperationClass();

            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

            // Create PDF Document
            Document pdfDoc = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30); // landscape
            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);
            pdfDoc.Open();

            // Title
            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            Paragraph title = new Paragraph(SchoolName.ToUpper(), titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            pdfDoc.Add(title);

            // Address
            Paragraph addr = new Paragraph(Address.ToUpper(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9));
            addr.Alignment = Element.ALIGN_CENTER;
            pdfDoc.Add(addr);

            pdfDoc.Add(new Paragraph(" "));
            pdfDoc.Add(new Paragraph(" STAFF DETAILS Created AT :- " + DateTime.Now.ToString(),
                FontFactory.GetFont(FontFactory.HELVETICA, 9)));
            pdfDoc.Add(new Paragraph(" "));

            // Table with 11 columns (added Photo column)
            PdfPTable table = new PdfPTable(11);
            table.WidthPercentage = 100;
            float[] widths = new float[] { 5f, 12f, 15f, 15f, 10f, 12f, 12f, 20f, 15f, 12f, 12f };
            table.SetWidths(widths);

            // Header Row
            string[] headers = { "Sr.No", "Staff ID", "Name", "Designation", "Blood Group", "DOB", "Contact No", "Address", "Email", "QR Code", "Photo Uploaded" };
            foreach (string head in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(head, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8)));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.VerticalAlignment = Element.ALIGN_CENTER;
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                table.AddCell(cell);
            }

            // Data Rows
            int count = 0;
            DataTable pdfDt = (DataTable)HttpContext.Current.Session["dtstaffidcard"];

            foreach (DataRow dr in pdfDt.Rows)
            {
                count++;
                table.AddCell(new Phrase(count.ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Staff ID"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Name"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Designation"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["BLoodGroup"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["DOB"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["ContactNo"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Address"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Email"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));

                
                // QR Code
                try
                {
                    // --- START: MODIFIED QR BLOCK ---
                    // 1. Get the path from the DataRow (it was added in fngetgropdetails)
                    string dbQrPath = Convert.ToString(dr["qrpath"]);
                    string absQrPath = "";

                    if (!string.IsNullOrEmpty(dbQrPath))
                    {
                        // 2. Convert ../Images/.. to a physical path
                        absQrPath = HttpContext.Current.Server.MapPath(dbQrPath.Replace("..", "~"));
                    }

                    // 3. Check if the file exists and add it
                    if (File.Exists(absQrPath))
                    {
                        iTextSharp.text.Image qrImg = iTextSharp.text.Image.GetInstance(absQrPath);
                        qrImg.ScaleToFit(45f, 45f);

                        PdfPCell qrCell = new PdfPCell(qrImg, true);
                        qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        qrCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        qrCell.Padding = 4f;
                        table.AddCell(qrCell);
                    }
                    else
                    {
                        // File not found, add a "No QR" cell
                        PdfPCell noQrCell = new PdfPCell(new Phrase("No QR", FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                        noQrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        noQrCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        table.AddCell(noQrCell);
                    }
                    // --- END: MODIFIED QR BLOCK ---
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("PDF QR Error: " + ex.Message);
                    PdfPCell errQrCell = new PdfPCell(new Phrase("QR Error", FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                    errQrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    errQrCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    table.AddCell(errQrCell);
                }

                // Photo Uploaded
                try
                {
                    string imgPath = Convert.ToString(dr["imagepath"]);
                    if (string.IsNullOrEmpty(imgPath) || !File.Exists(HttpContext.Current.Server.MapPath(imgPath)))
                    {
                        imgPath = "/Images/Staff/NoPhoto.jpg"; // fallback
                    }
                    else
                    {
                        imgPath = imgPath.Replace("..", "");     // fix ../ → /
                    }
                    string absImgPath = HttpContext.Current.Server.MapPath(imgPath);
                    System.Diagnostics.Debug.WriteLine("PDF Image Path", absImgPath);
                    if (File.Exists(absImgPath))
                    {
                        iTextSharp.text.Image staffImg = iTextSharp.text.Image.GetInstance(absImgPath);
                        staffImg.ScaleToFit(45f, 45f);

                        PdfPCell imgCell = new PdfPCell(staffImg, true);
                        imgCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        imgCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        imgCell.Padding = 4f;
                        table.AddCell(imgCell);
                    }
                    else
                    {
                        PdfPCell noPhotoCell = new PdfPCell(new Phrase("No Photo", FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                        noPhotoCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        noPhotoCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        table.AddCell(noPhotoCell);
                    }
                }
                catch
                {
                    PdfPCell errPhotoCell = new PdfPCell(new Phrase("Photo Error", FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                    errPhotoCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    errPhotoCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    table.AddCell(errPhotoCell);
                }
            }

            pdfDoc.Add(table);
            pdfDoc.Close();

            // Send to browser
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ContentType = "application/pdf";
            context.Response.AddHeader("content-disposition", "attachment; filename=Staff_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");
            context.Response.BinaryWrite(ms.ToArray());
            context.Response.End();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    public void NormalExcelFileStudentList(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dtstaffidcard"];
            if (dt == null || dt.Rows.Count == 0) return;

            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

            // EPPlus license (set appropriately for your usage)
            using (ExcelPackage package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Staff List");
                int excelRow = 1;

                // Header rows
                ws.Cells[excelRow, 1].Value = SchoolName.ToUpper();
                ws.Cells[excelRow, 1, excelRow, 10].Merge = true;
                ws.Cells[excelRow, 1].Style.Font.Size = 20;
                ws.Cells[excelRow, 1].Style.Font.Bold = true;
                ws.Cells[excelRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                excelRow++;

                ws.Cells[excelRow, 1].Value = Address.ToUpper();
                ws.Cells[excelRow, 1, excelRow, 10].Merge = true;
                ws.Cells[excelRow, 1].Style.Font.Size = 13;
                ws.Cells[excelRow, 1].Style.Font.Bold = true;
                ws.Cells[excelRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                excelRow++;

                ws.Cells[excelRow, 1].Value = Convert.ToString(HttpContext.Current.Request.QueryString["Name"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy");
                ws.Cells[excelRow, 1, excelRow, 10].Merge = true;
                ws.Cells[excelRow, 1].Style.Font.Size = 14;
                ws.Cells[excelRow, 1].Style.Font.Bold = true;
                ws.Cells[excelRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                excelRow += 2;

                // Column widths
                ws.Column(1).Width = 8;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 25;
                ws.Column(4).Width = 20;
                ws.Column(5).Width = 12;
                ws.Column(6).Width = 12;
                ws.Column(7).Width = 15;
                ws.Column(8).Width = 30;
                ws.Column(9).Width = 25;
                ws.Column(10).Width = 13; // QR column

                // Table header
                ws.Cells[excelRow, 1].Value = "Sr.No";
                ws.Cells[excelRow, 2].Value = "Staff ID";
                ws.Cells[excelRow, 3].Value = "Name";
                ws.Cells[excelRow, 4].Value = "Designation";
                ws.Cells[excelRow, 5].Value = "Blood Group";
                ws.Cells[excelRow, 6].Value = "DOB";
                ws.Cells[excelRow, 7].Value = "Contact No";
                ws.Cells[excelRow, 8].Value = "Address";
                ws.Cells[excelRow, 9].Value = "Email";
                ws.Cells[excelRow, 10].Value = "QR Code";
                //ws.Cells[excelRow, 11].Value = "Photo Uploaded";

                using (var headerRange = ws.Cells[excelRow, 1, excelRow, 10])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }
                excelRow++;

                int count = 0;
                int qrPixelSize = 60;
                int qrTopMargin = 8;
                int qrLeftMargin = 8;

                foreach (DataRow dataRow in dt.Rows)
                {
                    count++;
                    ws.Cells[excelRow, 1].Value = count;
                    ws.Cells[excelRow, 2].Value = dataRow["Staff ID"].ToString();
                    ws.Cells[excelRow, 3].Value = dataRow["Name"].ToString();
                    ws.Cells[excelRow, 4].Value = dataRow["Designation"].ToString();
                    ws.Cells[excelRow, 5].Value = dataRow["BLoodGroup"].ToString();
                    ws.Cells[excelRow, 6].Value = dataRow["DOB"].ToString();
                    ws.Cells[excelRow, 7].Value = dataRow["ContactNo"].ToString();
                    ws.Cells[excelRow, 8].Value = dataRow["Address"].ToString();
                    ws.Cells[excelRow, 9].Value = dataRow["Email"].ToString();

                    // row height to fit QR
                    ws.Row(excelRow).Height = (qrPixelSize * 0.75) + 10;

                    // Build QR URL (same as your HTML logic)
                    //string barcodeUrl = GenerateBarcodeUrl(
                    //    Convert.ToString(HttpContext.Current.Session["Sname"]),
                    //    Convert.ToString(dataRow["Name"]),
                    //    Convert.ToString(dataRow["Staff ID"]),
                    //    Convert.ToString(dataRow["Designation"])
                    //);

                    // --- START: MODIFIED QR BLOCK ---
                    try
                    {
                        // 1. Get the path from the DataRow
                        string dbQrPath = Convert.ToString(dataRow["qrpath"]);
                        string absQrPath = "";

                        if (!string.IsNullOrEmpty(dbQrPath))
                        {
                            // 2. Convert ../Images/.. to a physical path
                            absQrPath = HttpContext.Current.Server.MapPath(dbQrPath.Replace("..", "~"));
                        }

                        // 3. Check if the file exists and add it
                        if (File.Exists(absQrPath))
                        {
                            System.Drawing.Image qrImage = System.Drawing.Image.FromFile(absQrPath);

                            var qrPic = ws.Drawings.AddPicture("QrImg" + excelRow, qrImage);

                            qrPic.From.Row = excelRow - 1;
                            qrPic.From.Column = 9; // Column 10 (index 9)
                            qrPic.From.RowOff = (int)(qrTopMargin * 9525);
                            qrPic.From.ColumnOff = (int)(qrLeftMargin * 9525);
                            qrPic.SetSize(qrPixelSize, qrPixelSize);
                            qrPic.EditAs = eEditAs.OneCell;
                            qrPic.Locked = true;
                        }
                        else
                        {
                            ws.Cells[excelRow, 10].Value = "No QR";
                        }

                        // 4. Style the cell (this now happens for all rows)
                        var qrCell = ws.Cells[excelRow, 10];
                        qrCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        qrCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        qrCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        qrCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        qrCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        qrCell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    }
                    catch (Exception ex)
                    {
                        // If QR fails, log it and continue
                        System.Diagnostics.Debug.WriteLine(ex);
                        ws.Cells[excelRow, 10].Value = "QR Error";
                    }
                    // --- END: MODIFIED QR BLOCK ---
                    // ✅ Add Staff Photo below QR (Column 11)
                    /* try
                     {
                         // staff photo
                         string imgPath = Convert.ToString(dataRow["imagepath"]);

                         if (string.IsNullOrEmpty(imgPath))
                             imgPath = "/Images/Staff/NoPhoto.jpg";  // fallback
                         else
                             imgPath = imgPath.Replace("..", "");    // normalize

                         string absImgPath = HttpContext.Current.Server.MapPath(imgPath);
                         System.Diagnostics.Debug.WriteLine("Excel Image Path", absImgPath);
                         // adjust row height to match photo
                         ws.Row(excelRow).Height = 70; // ~60px image fits nicely

                         // adjust column 11 width if needed
                         ws.Column(11).Width = 15;

                         // staff photo
                         if (File.Exists(absImgPath))
                         {
                             System.Drawing.Image staffImg = System.Drawing.Image.FromFile(absImgPath);
                             var staffPic = ws.Drawings.AddPicture("StaffImg" + excelRow, staffImg);

                             // Column width & row height in pixels
                             double colWidthInPixels = ws.Column(11).Width * 7;  // approx px per column unit
                             double rowHeightInPixels = ws.Row(excelRow).Height; // already set to 70

                             // Image size
                             int imgWidth = 60;
                             int imgHeight = 60;

                             // Calculate offset to center
                             int colOff = (int)((colWidthInPixels - imgWidth) / 2 * 9525); // EPPlus uses EMUs
                             int rowOff = (int)((rowHeightInPixels - imgHeight) / 2 * 9525);

                             staffPic.From.Row = excelRow - 1;
                             staffPic.From.Column = 10; // Column 11
                             staffPic.From.RowOff = rowOff;
                             staffPic.From.ColumnOff = colOff;
                             staffPic.SetSize(imgWidth, imgHeight);
                             staffPic.EditAs = eEditAs.OneCell;
                         }



                         // ✅ Add border + alignment for Photo cell
                         var photoCell = ws.Cells[excelRow, 11];
                         photoCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                         photoCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                         photoCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                         photoCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                         photoCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                         photoCell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                     }
                     catch (Exception ex)
                     {
                         // ignore if photo fails
                         System.Diagnostics.Debug.WriteLine(ex);
                     } */

                    excelRow++;
                }

                // Autofit columns 1..9 only (leave QR column fixed)
                ws.Cells[1, 1, excelRow, 9].AutoFitColumns();

                // Add borders to data area for better appearance
                using (var allRange = ws.Cells[5, 1, excelRow - 1, 10])
                {
                    allRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    allRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    allRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    allRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                // Protect sheet (optional)
                //ws.Protection.IsProtected = true;
                //ws.Protection.SetPassword("12345");
                //ws.Protection.AllowEditObject = false;

                // Send to browser
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                context.Response.AddHeader("content-disposition", "attachment; filename=Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xls");
                context.Response.BinaryWrite(package.GetAsByteArray());
                context.Response.End();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }
    


    [WebMethod]
    public static string GenerateZipForSelected(string ids)
    {
        try
        {
            OperationClass operationclass = new OperationClass();

            string downloadDir = HttpContext.Current.Server.MapPath("~/TempDownloads/Staff/");
            if (!Directory.Exists(downloadDir))
                Directory.CreateDirectory(downloadDir);

            string zipPath = Path.Combine(downloadDir, "StaffPhotos.zip");

            // --- 1. MODIFICATION: Added 'qrpath' to the SELECT query ---
            string query = string.Format(@"
                        SELECT Staff_ID, imagepath, qrpath
                        FROM tbl_HRStaffNew
                        WHERE ISNULL(iscancelled,0) = 0
                          AND imagepath IS NOT NULL
                          AND imagepath NOT LIKE '%NoPhoto.jpg'
                          AND qrpath IS NOT NULL
                          AND acadmic_year = '{0}'", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            if (!string.IsNullOrEmpty(ids))
            {
                string[] idArray = ids.Split(',');
                query += " AND Staff_ID IN ('" + string.Join("','", idArray) + "')";
            }

            System.Diagnostics.Debug.WriteLine("Final Query: " + query);

            DataTable dt = operationclass.GetTable4Command(query);

            if (dt == null || dt.Rows.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("No rows returned for query.");
                return null;
            }

            if (File.Exists(zipPath))
                File.Delete(zipPath);

            using (FileStream zipToOpen = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
            {
                foreach (DataRow row in dt.Rows)
                {
                    // 📸 Staff Photo
                    string dbPhotoPath = row["imagepath"].ToString();
                    if (!string.IsNullOrEmpty(dbPhotoPath))
                    {
                        // Correct path: ../Images/.. -> ~/Images/..
                        string fullPhotoPath = HttpContext.Current.Server.MapPath(dbPhotoPath.Replace("..", "~"));
                        if (File.Exists(fullPhotoPath))
                        {
                            string photoFileName = Path.GetFileName(fullPhotoPath);
                            archive.CreateEntryFromFile(fullPhotoPath, "StaffPhotos/" + photoFileName);
                        }
                    }

                    // --- 2. MODIFICATION: Add QR Code to ZIP ---
                    string dbQrPath = row["qrpath"].ToString();
                    if (!string.IsNullOrEmpty(dbQrPath))
                    {
                        // Correct path: ../Images/.. -> ~/Images/..
                        string fullQrPath = HttpContext.Current.Server.MapPath(dbQrPath.Replace("..", "~"));
                        if (File.Exists(fullQrPath))
                        {
                            string qrFileName = Path.GetFileName(fullQrPath);
                            archive.CreateEntryFromFile(fullQrPath, "StaffQRCodes/" + qrFileName);
                        }
                    }
                }
            }

            return VirtualPathUtility.ToAbsolute("~/HR/DownloadZip.ashx");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error in GenerateZipForSelected: " + ex);
            return null;
        }
    }

    private static void GenerateAndSaveQRCode(string textToEncode, string fullPhysicalPath, string fgColor, string bgColor)
    {
        // sanitize / default
        if (string.IsNullOrEmpty(fgColor)) fgColor = "#000000";
        if (string.IsNullOrEmpty(bgColor)) bgColor = "#ffffff";

        var writer = new BarcodeWriter
        {
            Format = BarcodeFormat.QR_CODE,
            Renderer = new BitmapRenderer
            {
                Foreground = ColorTranslator.FromHtml(fgColor),
                Background = ColorTranslator.FromHtml(bgColor)
            }
        };

        var options = new QrCodeEncodingOptions
        {
            Width = 250,
            Height = 250,
            Margin = 0
        };
        writer.Options = options;

        using (var bitmap = writer.Write(textToEncode))
        {
            string directory = Path.GetDirectoryName(fullPhysicalPath);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            // save PNG
            bitmap.Save(fullPhysicalPath, ImageFormat.Png);
        }
    }

    //private static void GenerateAndSaveQRCode(string textToEncode, string fullPhysicalPath)
    //{
    //    var writer = new BarcodeWriter
    //    {
    //        Format = BarcodeFormat.QR_CODE,
    //        Renderer = new BitmapRenderer
    //        {
    //            // Change QR colors here
    //            Foreground = Color.White,         // QR Code color
    //            Background = Color.Black          // Background color
    //        }
    //    };

    //    var options = new QrCodeEncodingOptions
    //    {
    //        Width = 250,
    //        Height = 250,
    //        Margin = 0
    //    };




    //    writer.Options = options;

    //    using (var bitmap = writer.Write(textToEncode))
    //    {
    //        string directory = Path.GetDirectoryName(fullPhysicalPath);

    //        if (!Directory.Exists(directory))
    //        {
    //            Directory.CreateDirectory(directory);
    //        }

    //        bitmap.Save(fullPhysicalPath, ImageFormat.Png);
    //    }
    //}

    private static string ToCamelCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
    }

    [WebMethod]
    public static object GetDefaultQrColors(string group)
    {
        OperationClass operation = new OperationClass();
        string sql = "";

        if (group == "YYY")
        {
            // Fetch ALL qr colors for entire staff
            sql = @"SELECT DISTINCT qrfgcolor, qrbgcolor 
                FROM tbl_HRStaffNew
                WHERE ISNULL(iscancelled,0) != 1
                  AND qrfgcolor IS NOT NULL
                  AND qrbgcolor IS NOT NULL
                  AND qrfgcolor <> ''
                  AND qrbgcolor <> ''";
        }
        else
        {
            // Fetch qr colors for selected department
            sql = @"SELECT DISTINCT qrfgcolor, qrbgcolor 
                FROM tbl_HRStaffNew
                WHERE department = '" + group + @"'
                  AND ISNULL(iscancelled,0) != 1
                  AND qrfgcolor IS NOT NULL
                  AND qrbgcolor IS NOT NULL
                  AND qrfgcolor <> ''
                  AND qrbgcolor <> ''";
        }

        DataTable dt = operation.GetTable4Command(sql);

        // Case 1: No colors stored → return defaults
        if (dt.Rows.Count == 0)
        {
            return new
            {
                fg = "#000000",
                bg = "#ffffff"
            };
        }

        // Case 2: Multiple different combinations → return defaults
        if (dt.Rows.Count > 1)
        {
            return new
            {
                fg = "#000000",
                bg = "#ffffff"
            };
        }

        // Case 3: Exactly 1 unique combination → return stored colors
        return new
        {
            fg = dt.Rows[0]["qrfgcolor"].ToString(),
            bg = dt.Rows[0]["qrbgcolor"].ToString()
        };
    }


}