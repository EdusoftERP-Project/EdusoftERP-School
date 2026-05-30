using System;
using System.Web.UI;
using System.Web.Services;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Script.Serialization;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.Services.Description;
using System.Globalization;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public partial class ParentsLogin_SAssment : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["UserName"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    

        if (!IsPostBack)
        {
            FillMonth();
            // Set the default month to the current month numeric value
            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
            LoadDaysForSelectedMonth();
        }
    }

    private void FillMonth()
    {
        OperationClass op = new OperationClass();
        DataTable dtMonths = op.GetTable4Command("SELECT MonthName, month_no FROM GetMonth ORDER BY MonthID");
        ddlMonth.DataSource = dtMonths;
        ddlMonth.DataTextField = "MonthName";
        ddlMonth.DataValueField = "month_no";
        ddlMonth.DataBind();
    }

    // Event handler for dropdown month change
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadDaysForSelectedMonth();
    }

    // Function to load the days of the month based on selected month
    private void LoadDaysForSelectedMonth()
    {
        OperationClass op = new OperationClass();
        List<string> titleList = new List<string>();
        DataTable t1 = op.GetTable4Command("select Title from tblassessment");
        foreach (DataRow row in t1.Rows) { titleList.Add(row["Title"].ToString()); }
        string[] titles = titleList.ToArray();

        int selectedMonthValue;
        if (!int.TryParse(ddlMonth.SelectedValue, out selectedMonthValue)) return;

        string selectedMonthName = ddlMonth.SelectedItem != null ? ddlMonth.SelectedItem.Text : "";
        string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]) ?? "0";
        string currentYearId = Convert.ToString(HttpContext.Current.Session["Year"]) ?? "0";

        // Convert Name to Calendar Month (1-12)
        int calendarMonth = selectedMonthValue;
        DateTime mDate;
        if (DateTime.TryParseExact(selectedMonthName, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out mDate))
        {
            calendarMonth = mDate.Month;
        }

        // Fetch Order ID (MonthID) for past/future comparison in academic cycle
        string currentMonthName = DateTime.Now.ToString("MMMM");
        DataTable dtCur = op.GetTable4Command("SELECT MonthID FROM GetMonth WHERE MonthName='" + currentMonthName + "'");
        DataTable dtSel = op.GetTable4Command("SELECT MonthID FROM GetMonth WHERE month_no=" + selectedMonthValue);
        
        int currentMonthOrder = dtCur.Rows.Count > 0 ? Convert.ToInt32(dtCur.Rows[0]["MonthID"]) : 0;
        int selectedMonthOrder = dtSel.Rows.Count > 0 ? Convert.ToInt32(dtSel.Rows[0]["MonthID"]) : 1;

        // Determine actual year for display
        int finalSelectedYear = DateTime.Now.Year;
        if (DateTime.Now.Month <= 3 && calendarMonth >= 4) finalSelectedYear--;
        else if (DateTime.Now.Month >= 10 && calendarMonth <= 3) finalSelectedYear++;

        lblMonthYear.Text = selectedMonthName + " " + finalSelectedYear;
        int daysInMonth = DateTime.DaysInMonth(finalSelectedYear, calendarMonth);

        // Fetch assessments
        DataTable dtAllAssessments = op.GetTable4Command(string.Format(
            @"SELECT TitleId, Day, Assessment FROM Assessments 
              WHERE Month={0} AND StudentCode={1} AND Acadmic_year='{2}'", 
            selectedMonthValue, studentCode, currentYearId));

        tblTitlesAndDays.Rows.Clear();

        // Header
        HtmlTableRow headerRow = new HtmlTableRow();
        headerRow.Cells.Add(new HtmlTableCell() { InnerText = "Title" });
        for (int day = 1; day <= daysInMonth; day++)
        {
            headerRow.Cells.Add(new HtmlTableCell() { InnerHtml = "<span class='day-num'>" + day + "</span>" });
        }
        tblTitlesAndDays.Rows.Add(headerRow);

        DateTime today = DateTime.Today;

        // Rows
        for (int i = 1; i <= titles.Length; i++)
        {
            HtmlTableRow row = new HtmlTableRow();
            HtmlTableCell titleCell = new HtmlTableCell();
            titleCell.InnerHtml = "<div class='title-cell-content'><span class='title-index'>" + i + ".</span> <span class='title-text'>" + titles[i - 1] + "</span></div>";
            row.Cells.Add(titleCell);

            for (int d = 1; d <= daysInMonth; d++)
            {
                HtmlTableCell dayCell = new HtmlTableCell();
                string assessmentValue = "0";
                DataRow[] foundRows = dtAllAssessments.Select(string.Format("TitleId={0} AND Day={1}", i, d));
                if (foundRows.Length > 0) assessmentValue = foundRows[0]["Assessment"].ToString();

                string checkboxHtml = string.Format("<input id='checkbox_{0}_{1}' type='checkbox' onclick='saveAssessment({0}, {1})'", i, d);
                if (assessmentValue == "1") checkboxHtml += " checked='checked'";

                // Comparison logic using Dropdown Month Order
                bool isFutureMonth = selectedMonthOrder > currentMonthOrder;
                bool isCurrentMonth = selectedMonthOrder == currentMonthOrder;

                if (isFutureMonth) 
                {
                    checkboxHtml += " disabled='disabled'";
                }
                else if (isCurrentMonth && d > today.Day) 
                {
                    checkboxHtml += " disabled='disabled'";
                }

                checkboxHtml += " />";
                dayCell.InnerHtml = checkboxHtml;
                row.Cells.Add(dayCell);
            }
            tblTitlesAndDays.Rows.Add(row);
        }
    }
     


    [WebMethod]
    public static string SaveAssessment(int titleId, int day, int month, string assessment)
    {
        try
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "if not exists(select TitleId,Day,Month from Assessments where TitleId=@TitleId and Day=@Day and Month=@Month and StudentCode=@Sc and Acadmic_year=@Year) begin INSERT INTO Assessments (TitleId, Day, Month, Assessment,Created_On,Created_By,Acadmic_year,StudentCode) VALUES (@TitleId, @Day, @Month, @Assessment,Getdate(),@UserId,@Year,@Sc) end else begin update Assessments set Assessment=@Assessment,Modified_On=Getdate(), Modified_By=@UserId where TitleId=@TitleId and Day=@Day and Month=@Month and StudentCode=@Sc and Acadmic_year=@Year end";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TitleId", titleId);
                    cmd.Parameters.AddWithValue("@Day", day);
                    cmd.Parameters.AddWithValue("@Month", month);
                    cmd.Parameters.AddWithValue("@Assessment", assessment);
                    cmd.Parameters.AddWithValue("@UserId", Convert.ToString(HttpContext.Current.Session["UserID"]));
                    cmd.Parameters.AddWithValue("@Year", Convert.ToString(HttpContext.Current.Session["Year"]));
                    cmd.Parameters.AddWithValue("@Sc", HttpContext.Current.Session["StudentCode"]);

                    cmd.ExecuteNonQuery();
                }
            }
            return "Success";
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

}