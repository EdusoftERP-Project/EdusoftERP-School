using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Linq;

public partial class Master_photodol : System.Web.UI.Page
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
        using (SqlConnection conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            conn.Open();

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            SqlCommand cmdBatch = new SqlCommand(@"
                SELECT DISTINCT Batch_Code,b.seqence_no 
                FROM tbladmissionfeemaster as a left outer join tblbatchcodemaster as b on Batch_Code=BatchCode and a.Acadmic_Year=b.Acadmic_year
                WHERE a.Acadmic_Year = @Year and a.batch_code in ("+ BatchCodeList + @")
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
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        using (SqlConnection conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            // Base SQL query with WHERE clause
            string baseQuery = @"
            SELECT 
                Applicant_type, 
                Batch_Code, 
                CASE 
                    WHEN ISNULL(Class_Name, '') = '' THEN 'N/A' 
                    ELSE Class_Name 
                END AS Class_Name, 
                imagepath AS FilePath 
            FROM 
                tbladmissionfeemaster 
            WHERE 
                Acadmic_Year = @Year 
                and batch_code in ("+ BatchCodeList + @")
                AND imagepath != ''
                AND ISNULL(Applicant_type, '') NOT IN ('', 'NEW') and imagepath != '../Images/Student/NoPhoto.jpg' AND isnull(IsCancelled,0)!=1

        ";

            // ORDER BY clause kept separate to append later
            string orderByClause = @"
            ORDER BY
                CASE
                    WHEN Class_Name = 'NURSERY' THEN 1
                    WHEN Class_Name = 'JR.KG' THEN 2
                    WHEN Class_Name = 'SR.KG' THEN 3
                    WHEN Class_Name = 'I' THEN 4
                    WHEN Class_Name = 'II' THEN 5
                    WHEN Class_Name = 'III' THEN 6
                    WHEN Class_Name = 'IV' THEN 7
                    WHEN Class_Name = 'V' THEN 8
                    WHEN Class_Name = 'VI' THEN 9
                    WHEN Class_Name = 'VII' THEN 10
                    WHEN Class_Name = 'VIII' THEN 11
                    WHEN Class_Name = 'IX' THEN 12
                    WHEN Class_Name = 'X' THEN 13
                    ELSE 100
                END,
                Class_Name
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
            cmd.CommandText = baseQuery + " " + orderByClause;
            cmd.Connection = conn;

            // Fill GridView
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                string filePath = dt.Rows[i]["FilePath"].ToString();              
                if (string.IsNullOrWhiteSpace(filePath) ||
                    !File.Exists(Server.MapPath(filePath)))
                {
                    dt.Rows.RemoveAt(i);
                }
            }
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
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        using (SqlConnection conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(@"
            SELECT distinct Class_Name ,seqence_no FROM tbladmissionfeemaster as a
left outer join tblbatchmaster as b on a.Acadmic_Year=b.Acadmic_Year and a.Batch_Code=b.BatchCode and a.Class_Name=b.Batch_for
    WHERE a.Acadmic_Year = @Year and a.Batch_Code=@Batch and a.Batch_Code in ("+ BatchCodeList + @")
	order by  seqence_no", conn);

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

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    private string GetUniqueFileName(string folderPath, string baseFileName)
    {
        string fileName = baseFileName;
        string fullPath = Path.Combine(folderPath, fileName);

        int count = 1;
        string nameWithoutExt = Path.GetFileNameWithoutExtension(baseFileName);
        string ext = Path.GetExtension(baseFileName);

        while (File.Exists(fullPath))
        {
            fileName = string.Format("{0}({1}){2}", nameWithoutExt, count, ext);
            fullPath = Path.Combine(folderPath, fileName);
            count++;
        }

        return fileName;
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {

        List<string> selectedFiles = new List<string>();

        foreach (GridViewRow row in GridView1.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkSelect");

            if (chk != null && chk.Checked)
            {
                Image img = row.FindControl("imgPhoto") as Image;

                if (img != null)
                {
                    string imageUrl = img.ImageUrl;

                    // Ensure the path starts with ~ or /
                    if (!imageUrl.StartsWith("~"))
                    {
                        if (imageUrl.StartsWith("../"))
                        {
                            imageUrl = imageUrl.Replace("../", "~/");
                        }
                        else if (!imageUrl.StartsWith("/"))
                        {
                            imageUrl = "~/Images/Student/" + imageUrl;
                        }
                    }

                    string filePath = Server.MapPath(imageUrl);

                    if (File.Exists(filePath))
                    {
                        selectedFiles.Add(filePath);
                    }
                }
            }
        }

        if (selectedFiles.Count > 0)
        {
            string folderPath = Server.MapPath("~/TempDownloads/Photos/");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }            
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
                fileName += "_" + studentCode.ToUpper().Replace(" ", "_").Replace(",","_");
            }
            fileName += "_Photos";

            string baseFileName = fileName + ".zip";
            string zipFileName = GetUniqueFileName(folderPath, baseFileName);
            string zipPath = Path.Combine(folderPath, zipFileName);

            using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (string file in selectedFiles)
                {
                    zip.CreateEntryFromFile(file, Path.GetFileName(file));
                }
            }

            Response.Clear();
            Response.ContentType = "application/zip";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + zipFileName);
            Response.TransmitFile(zipPath);
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();          
            Task.Run(() =>
            {
                System.Threading.Thread.Sleep(5000);
                try
                {
                    if (File.Exists(zipPath))
                        File.Delete(zipPath);
                }
                catch { }
            });
            Response.End();          
            ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshPage", "setTimeout(function(){ window.location.reload(); }, 1000);", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "noSelection", "alert('Please select at least one image to download.');", true);
        }
    }
  
}
