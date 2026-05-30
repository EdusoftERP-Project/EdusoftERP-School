using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class AppAnalysis_AppAnalysisReport : System.Web.UI.Page
{
    SqlConnection con;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    OperationClass AruOC = new OperationClass();
    DataSet ds = new DataSet();
    string query;
    int lbl1;
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString);
        if (!this.IsPostBack)
        {
            Location();
            ddlStandard.Items.Insert(0, (new ListItem("--ALL--", "0")));
            //Category();
            ddlDivision.Items.Insert(0, (new ListItem("--ALL--", "0")));                   
        }


        TotalStudents();

        AppInstalled();
        AppNotInstalled();


    }

    void Location()
    {
        string[] AruName = { "@acadmic_year" };
        object[] AruVal = { Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        ds = AruOC.GetDataSet("Arvind_GetAppAnalysisSectionData", AruName, AruVal);
        ddlSection.DataTextField = ds.Tables[0].Columns["BatchCode"].ToString();
        ddlSection.DataValueField = ds.Tables[0].Columns["batchId"].ToString();
        ddlSection.DataSource = ds.Tables[0];
        ddlSection.DataBind();
        ddlSection.Items.Insert(0, (new ListItem("--ALL--", "0")));
    }
    protected void Standard_TextChanged(object sender, EventArgs e)
    {
        string[] AruName = { "@acadmic_year", "@BatchCode" };
        object[] AruVal = { Convert.ToInt32(HttpContext.Current.Session["Year"]), ddlSection.Items[ddlSection.SelectedIndex].Text };
        ds = AruOC.GetDataSet("Arvind_GetStandardData", AruName, AruVal);
        ddlStandard.DataTextField = ds.Tables[0].Columns["Batch_for"].ToString();
        ddlStandard.DataValueField = ds.Tables[0].Columns["Batch_ID"].ToString();
        ddlStandard.DataSource = ds.Tables[0];
        ddlStandard.DataBind();
        ddlStandard.Items.Insert(0, (new ListItem("--ALL--", "0")));
    }
    protected void Division_TextChanged(object sender, EventArgs e)
    {
        string[] AruName = { "@acadmic_year", "@BatchCode", "@Class_Name" };
        object[] AruVal = { Convert.ToInt32(HttpContext.Current.Session["Year"]), ddlSection.Items[ddlSection.SelectedIndex].Text,
            ddlStandard.Items[ddlStandard.SelectedIndex].Text };
        ds = AruOC.GetDataSet("Arvind_GetDivisionData", AruName, AruVal);
        ddlDivision.DataTextField = ds.Tables[0].Columns["division"].ToString();
        ddlDivision.DataValueField = ds.Tables[0].Columns["class_id"].ToString();
        ddlDivision.DataSource = ds.Tables[0];
        ddlDivision.DataBind();
        ddlDivision.Items.Insert(0, (new ListItem("--ALL--", "0")));
    }
    private void bindrv()
    {
        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();
    }

   
    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.bindrv();
       


    }
    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "StudentCode"));          
        }
    }

    protected void Btn_GetData(object sender, EventArgs e)
    {        
        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();      
    }














        protected void Btn_GetData1(object sender, EventArgs e)
    {
        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();



        int total = 0;

        // If each row represents a student, simply count the rows
        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            total = dataTable.Rows.Count;
        }

        Label7.Text = total.ToString();

        // Alternatively, if there's a specific column representing student count, sum it
        // string studentCountColumn = "StudentCount"; // Change to your actual column name
        // foreach (DataRow row in dataTable.Rows)
        // {
        //     total += Convert.ToInt32(row[studentCountColumn]);
        // }






    }










    private void TotalStudents()
    {

        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData", AruName, AruVal);
        GridView2.DataSource = dataTable;

        int total = 0;

        // If each row represents a student, simply count the rows
        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            total = dataTable.Rows.Count;
        }

        Label7.Text = total.ToString();



    }


    private void AppInstalled()
    {
        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData2", AruName, AruVal);
        GridView2.DataSource = dataTable;
        int total = 0;

        // If each row represents a student, simply count the rows
        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            total = dataTable.Rows.Count;

           


        }
        Label9.Text = total.ToString();

    }


    private void AppNotInstalled()
    {

        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData1", AruName, AruVal);
        GridView2.DataSource = dataTable;


        int total = 0;

        // If each row represents a student, simply count the rows
        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            total = dataTable.Rows.Count;
        }




        Label8.Text = total.ToString();



    }

















    private void BindGridView1() {


        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData2", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();



        int total = 0;

        // If each row represents a student, simply count the rows
        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            total = dataTable.Rows.Count;
        }




        Label9.Text = total.ToString();




    }











    protected void Btn_GetData2(object sender, EventArgs e)
    {



        BindGridView1();

    }































   

    private void BindGridView()
    {

        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData1", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();



        int total = 0;

        // If each row represents a student, simply count the rows
        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            total = dataTable.Rows.Count;
        }




        Label8.Text = total.ToString();


    }





    protected void Btn_GetData3(object sender, EventArgs e)
    {

       

        BindGridView();

      

    }


    




















    protected void toggleStudentList(object sender, EventArgs e)
    {
        string[] AruName = { "@Batch_Code", "@Class_Name", "@Division", "@Year" };
        object[] AruVal = { ddlSection.Items[ddlSection.SelectedIndex].Text, ddlStandard.Items[ddlStandard.SelectedIndex].Text,
            ddlDivision.Items[ddlDivision.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["Year"]) };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAppAnalysisReportData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();
    }



    [WebMethod]
    public static List<BusinessEntities> getdestionation()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string strresult = string.Empty;
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = string.Format(@"select Distinct ID as id, Destination from tblbusmaster where Acadmic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = op.GetTable4Command(result);
     
        return ilist;
    }



}