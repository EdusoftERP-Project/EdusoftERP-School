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

public partial class Reports_studentPrintLabel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        Session["UserName"] = myCookie["UName"];
        Session["acadmicyear"] = myCookie["AC"];
        Session["UserID"] = myCookie["UI"];
        Session["Name"] = myCookie["Name"];
        Session["GroupID"] = myCookie["GroupID"];
        Session["GroupName"] = myCookie["GroupName"];
        Session["Year"] = myCookie["Year"];
        Session["Sname"] = myCookie["Sname"];
        Session["trust"] = myCookie["trust"];

        if (!IsPostBack)
        {
            LoadDropdowns();
            ///BindGrid();
        }
    }

    private void LoadDropdowns()
    {
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            conn.Open();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            SqlCommand cmdBatch = new SqlCommand(@"
                 SELECT DISTINCT Batch_Code,b.seqence_no 
                FROM tbladmissionfeemaster as a left outer join tblbatchcodemaster as b on Batch_Code=BatchCode and a.Acadmic_Year=b.Acadmic_year
                WHERE a.Acadmic_Year = @Year and a.batch_code in (" + BatchCodeList + @")
                ORDER BY seqence_no", conn);
            cmdBatch.Parameters.AddWithValue("@Year", Convert.ToInt32(Session["Year"]));
            ddlBatch.DataSource = cmdBatch.ExecuteReader();
            ddlBatch.DataTextField = "Batch_Code";
            ddlBatch.DataValueField = "Batch_Code";
            ddlBatch.DataBind();
            ddlBatch.Items.Insert(0, new ListItem("YYY", ""));
            ddlBatch.ClearSelection();
            cmdBatch.Connection.Close();
        }
    }

    private void BindGrid()
    {
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            // Base SQL query with WHERE clause
            string baseQuery = @"
            SELECT 
                Applicant_type, 
                Batch_Code, 
                CASE 
                    WHEN ISNULL(Class_Name, '') = '' THEN 'N/A' 
                    ELSE Class_Name 
                END AS Class_Name
                
            FROM 
                tbladmissionfeemaster a join tblbatchmaster xx on a.Batch_Code=xx.BatchCode and a.Class_Name=xx.Batch_for and a.Acadmic_Year=xx.Acadmic_Year
            WHERE 
                a.Acadmic_Year = @Year                
                AND ISNULL(Applicant_type, '') NOT IN ('', 'NEW') AND isnull(IsCancelled,0)!=1
        ";           
            List<string> conditions = new List<string>();
            SqlCommand cmd = new SqlCommand();
            cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(Session["Year"]));

            // Student code filter
            if (!string.IsNullOrWhiteSpace(txtStudentCode.Text))
            {
                string[] codes = txtStudentCode.Text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                List<string> paramNames = new List<string>();
                for (int i = 0; i < codes.Length; i++)
                {
                    string paramName = "@code" + i;
                    paramNames.Add(paramName);
                    cmd.Parameters.AddWithValue(paramName, codes[i]);
                }
                conditions.Add("Applicant_type IN (" + string.Join(",", paramNames) + ")");
            }

            // Batch filter
            if (!string.IsNullOrWhiteSpace(ddlBatch.SelectedValue))
            {
                conditions.Add("Batch_Code = @Batch");
                cmd.Parameters.AddWithValue("@Batch", ddlBatch.SelectedValue);
            }

            // Class filter
            if (!string.IsNullOrWhiteSpace(ddlClass.SelectedValue))
            {
                conditions.Add("Class_Name = @Class");
                cmd.Parameters.AddWithValue("@Class", ddlClass.SelectedValue);
            }
            // Division filter
            if (!string.IsNullOrWhiteSpace(ddlDivision.SelectedValue))
            {
                conditions.Add("Division = @Division");
                cmd.Parameters.AddWithValue("@Division", ddlDivision.SelectedValue);
            }
            // Append additional conditions before ORDER BY
            if (conditions.Count > 0)
            {
                baseQuery += " AND " + string.Join(" AND ", conditions);
            }

            // Final query assignment
            cmd.CommandText = baseQuery;
            cmd.Connection = conn;

            // Fill GridView
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGrid();
    }


    protected void ddlBatch_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadClassesByBatch();
    }
    protected void ddlStand_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDivision.Items.Clear();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        using (SqlConnection conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(@"
            SELECT distinct Division ,seqence_no FROM tbladmissionfeemaster as a
left outer join tblbatchmaster as b on a.Acadmic_Year=b.Acadmic_Year and a.Batch_Code=b.BatchCode and a.Class_Name=b.Batch_for
    WHERE a.Acadmic_Year = @Year and a.Batch_Code=@Batch and a.Class_Name=@Class and a.Batch_Code in (" + BatchCodeList + @")
	order by  seqence_no", conn);

            cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(Session["Year"]));
            cmd.Parameters.AddWithValue("@Batch", ddlBatch.SelectedValue);
            cmd.Parameters.AddWithValue("@Class", ddlClass.SelectedValue);
            SqlDataReader dr = cmd.ExecuteReader();
            ddlDivision.DataSource = dr;
            ddlDivision.DataTextField = "Division";
            ddlDivision.DataValueField = "Division";
            ddlDivision.DataBind();
            ddlDivision.Items.Insert(0, new ListItem("YYY", ""));
        }
    }


    private void LoadClassesByBatch()
    {
        ddlClass.Items.Clear();

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(@"
            SELECT DISTINCT 
                CASE 
                    WHEN ISNULL(Class_Name, '') = '' THEN 'N/A' 
                    ELSE Class_Name 
                END AS Class_Name 
            FROM tbladmissionfeemaster 
            WHERE Acadmic_Year = @Year AND Batch_Code = @Batch 
            ORDER BY Class_Name", conn);

            cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(Session["Year"]));
            cmd.Parameters.AddWithValue("@Batch", ddlBatch.SelectedValue);

            SqlDataReader dr = cmd.ExecuteReader();
            ddlClass.DataSource = dr;
            ddlClass.DataTextField = "Class_Name";
            ddlClass.DataValueField = "Class_Name";
            ddlClass.DataBind();
            ddlClass.Items.Insert(0, new ListItem("YYY", ""));
        }
    }

    //protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    GridView1.PageIndex = e.NewPageIndex;
    //    BindGrid();
    //}


    protected void btnExportPDF_Clickold(object sender, EventArgs e)
    {
        DataTable selectedData = new DataTable();
        selectedData.Columns.Add("Applicant_type");
        selectedData.Columns.Add("Class_Name");
        selectedData.Columns.Add("Roll_Number");
        try
        {
            foreach (GridViewRow row in GridView1.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                if (chk != null && chk.Checked)
                {
                    string applicantType = row.Cells[1].Text.Trim();
                    string className = row.Cells[2].Text.Trim();
                    string rollNumber = row.Cells[3].Text.Trim();
                    selectedData.Rows.Add(applicantType, className, rollNumber);
                }
            }

            if (selectedData.Rows.Count > 0)
            {
                float labelWidth = 149f;  // 52.5mm
                float labelHeight = 65.2f; // 23mm

                Rectangle pageSize = new Rectangle(labelWidth * 4, labelHeight * 12);
                Document doc = new Document(pageSize, 0, 0, 0, 0);

                using (MemoryStream ms = new MemoryStream())
                {
                    PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                    doc.Open();

                    Font font = FontFactory.GetFont("Arial", 8, BaseColor.BLACK);
                    PdfPTable table = new PdfPTable(4)
                    {
                        TotalWidth = pageSize.Width,
                        LockedWidth = true
                    };
                    float[] widths = new float[] { labelWidth, labelWidth, labelWidth, labelWidth };
                    table.SetWidths(widths);

                    int count = 0;
                    foreach (DataRow row in selectedData.Rows)
                    {
                        PdfPTable innerTable = new PdfPTable(1);
                        innerTable.DefaultCell.Border = Rectangle.NO_BORDER;

                        PdfPCell textCell = new PdfPCell(new Phrase("Student Code: " + row["Applicant_type"], font))
                        {
                            Border = Rectangle.NO_BORDER,
                            PaddingBottom = 3,
                            HorizontalAlignment = Element.ALIGN_CENTER,   // ← Center align text
                            VerticalAlignment = Element.ALIGN_MIDDLE

                        };
                        innerTable.AddCell(textCell);

                        Barcode128 barcode = new Barcode128
                        {
                            Code = row["Applicant_type"].ToString(),
                            StartStopText = false,
                            CodeType = Barcode.CODE128,
                            //BarHeight = 25f,
                            //X = 1.5f
                        };

                        iTextSharp.text.Image barcodeImg = barcode.CreateImageWithBarcode(writer.DirectContent, null, null);
                        //barcodeImg.ScaleToFit(labelWidth - 10, 20);
                        barcodeImg.ScaleToFit(50f, 40f); // Set exact display size

                        PdfPCell barcodeCell = new PdfPCell(barcodeImg)
                        {
                            Border = Rectangle.NO_BORDER,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            PaddingTop = 2
                        };
                        innerTable.AddCell(barcodeCell);

                        PdfPCell outerCell = new PdfPCell(innerTable)
                        {
                            FixedHeight = labelHeight,
                            Padding = 2,
                            Border = Rectangle.BOX,
                            BorderColor = BaseColor.WHITE
                        };
                        table.AddCell(outerCell);
                        count++;

                        // Page break logic: after 48 cells (4*12)
                        if (count % 48 == 0)
                        {
                            doc.Add(table);
                            doc.NewPage();
                            table.DeleteBodyRows(); // clear for next page
                        }
                    }

                    if (count % 48 != 0)
                    {
                        doc.Add(table); // Add remaining cells
                    }

                    doc.Close();

                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=StudentBarcodes.pdf");
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.BinaryWrite(ms.ToArray());
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select at least one student.');", true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    protected void btnExportPDF_Click(object sender, EventArgs e)
    {
        if (GridView1.Rows.Count == 0) BindGrid();

        DataTable selectedData = new DataTable();
        selectedData.Columns.Add("Applicant_type");
        selectedData.Columns.Add("Class_Name");

        int selectedCount = 0;
        foreach (GridViewRow row in GridView1.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkSelect");
            if (chk != null && chk.Checked)
            {
                selectedData.Rows.Add(row.Cells[1].Text.Trim(), row.Cells[3].Text.Trim());
                selectedCount++;
            }
        }

        if (selectedData.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('Please select students first!');", true);
            return;
        }

        try
        {
            // ✅ DIMENSIONS
            float margin1cm = 28.35f;
            float labelWidth = 149f;
            float labelHeight = 65.2f;

            // ✅ ONLY WIDTH INCREASED (Height unchanged)
            float barcodeWidth = labelWidth * 1.3f;      // ✅ 193.7 points (30% wider)
            //float barcodeHeight = 0.8f * 28.35f;         // ✅ 22.68 points (SAME)
            float barcodeHeight = 0.5f * 28.35f;
            Rectangle pageSize = new Rectangle(labelWidth * 4, labelHeight * 12);
            Document doc = new Document(pageSize, 0, 0, margin1cm, margin1cm);

            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(doc, ms);
            doc.Open();

            Font fontCode = FontFactory.GetFont("Arial", 10);
            Font fontClass = FontFactory.GetFont("Arial", 4.8f);

            PdfPTable mainTable = new PdfPTable(4);
            mainTable.TotalWidth = pageSize.Width;
            mainTable.LockedWidth = true;
            mainTable.SetWidths(new float[] { labelWidth, labelWidth, labelWidth, labelWidth });

            int cellCount = 0;
            foreach (DataRow row in selectedData.Rows)
            {
                PdfPTable innerTable = new PdfPTable(1);
                innerTable.DefaultCell.Border = Rectangle.NO_BORDER;
                innerTable.TotalWidth = labelWidth;
                innerTable.LockedWidth = true;

                // Line 1: Student Code
                PdfPCell codeCell = new PdfPCell(new Phrase("Student Code " + row["Applicant_type"], fontCode))
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingBottom = 1,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    MinimumHeight = 12
                };
                innerTable.AddCell(codeCell);

                // Line 2: Class
                PdfPCell classCell = new PdfPCell(new Phrase("Standard " + row["Class_Name"], fontClass))
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingBottom = 2,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    MinimumHeight = 8
                };
                innerTable.AddCell(classCell);

                // Line 3: Barcode (WIDER - same height)
                Barcode128 barcode = new Barcode128
                {
                    Code = row["Applicant_type"].ToString(),
                    StartStopText = false,
                    CodeType = Barcode.CODE128,
                    Font = null 
                };

                // ✅ Yahan width control hoga
                // Chhota rakho to patla, bada rakho to mota / wide
                barcode.X = 1.3f;   // default ~0.8 hota hai; 1.5 ya 2.0 try karo

                // Height wahi rakho jo pehle thi
                barcode.BarHeight = barcodeHeight;   // 22.68f

                iTextSharp.text.Image barcodeImg = barcode.CreateImageWithBarcode(writer.DirectContent, null, null);

                // Ab ScaleToFit sirf safety ke liye, width/height pe minor clamp
                barcodeImg.ScaleToFit(labelWidth, barcodeHeight);
                PdfPCell barcodeCell = new PdfPCell(barcodeImg)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    PaddingTop = 1,
                    PaddingBottom = 0
                };
                innerTable.AddCell(barcodeCell);

                // Outer cell
                PdfPCell outerCell = new PdfPCell(innerTable)
                {
                    FixedHeight = labelHeight,
                    Padding = 0,
                    Border = Rectangle.NO_BORDER
                };

                mainTable.AddCell(outerCell);
                cellCount++;

                // Page break after 48 cells
                if (cellCount % 48 == 0)
                {
                    doc.Add(mainTable);
                    doc.NewPage();
                    mainTable = new PdfPTable(4);
                    mainTable.TotalWidth = pageSize.Width;
                    mainTable.LockedWidth = true;
                    mainTable.SetWidths(new float[] { labelWidth, labelWidth, labelWidth, labelWidth });
                }
            }

            // Add remaining cells
            if (cellCount % 4 != 0)
            {
                for (int i = 0; i < (4 - (cellCount % 4)); i++)
                {
                    mainTable.AddCell(new PdfPCell(new Phrase(""))
                    {
                        FixedHeight = labelHeight,
                        Border = Rectangle.NO_BORDER
                    });
                }
            }

            if (cellCount > 0)
            {
                doc.Add(mainTable);
            }

            doc.Close();
            byte[] pdfBytes = ms.ToArray();
            ms.Dispose();

            Response.ContentType = "application/pdf";


            string section = Convert.ToString(ddlBatch.SelectedValue ?? "").Trim();
            string standard = Convert.ToString(ddlClass.SelectedValue ?? "").Trim();
            string division = Convert.ToString(ddlDivision.SelectedValue ?? "").Trim();
            string studentCode = Convert.ToString(txtStudentCode.Text ?? "").Trim();
            string fileName = "";
            bool isStudentCodeWise = !string.IsNullOrEmpty(studentCode) &&
                                     !studentCode.Equals("YYY", StringComparison.OrdinalIgnoreCase);

            bool isAllSection = false;
            if (string.IsNullOrEmpty(section))
            {
                fileName = "ALL_SECTIONS";
                isAllSection = true;
            }
            else if (section.ToUpper() == "YYY")
            {
                fileName = "ALL_SECTIONS";
                isAllSection = true;
            }
            else
            {
                fileName = section.ToUpper().Replace(" ", "_");
            }

            bool standardNotSelected = string.IsNullOrEmpty(standard) || standard == "0" || standard.ToUpper() == "SELECT" || standard.ToUpper() == "YYY";
            if (!isAllSection)
            {
                if (standardNotSelected)
                {
                    fileName += "_ALL_STANDARDS";
                }
                else
                {
                    fileName += "_" + standard.ToUpper().Replace(" ", "_");
                }
            }
            if (!string.IsNullOrEmpty(division) && division.ToUpper() != "SELECT" && division.ToUpper() != "YYY")
            {
                fileName += "_" + division.ToUpper().Replace(" ", "_");
            }
            if (isStudentCodeWise)
            {
                fileName += "_" + studentCode.ToUpper().Replace(" ", "_");
            }
            fileName += "_Labels_";

            //Response.AddHeader("content-disposition", "attachment;filename=StudentLabels_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");
            Response.AddHeader("content-disposition", "attachment;filename="+ fileName + "" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");
            Response.BinaryWrite(pdfBytes);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('Error: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }







}




