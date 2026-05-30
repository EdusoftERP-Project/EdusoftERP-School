using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class CanteenManagement_CanteenBillEntry : System.Web.UI.Page
{
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable DTAru = new DataTable();
    DataSet ds = new DataSet();
    OperationClass AruOC = new OperationClass();

    protected void Page_Load(object sender, EventArgs e)
    {        
        if (!this.IsPostBack)
        {           
            fooddt();
            ModeofPaymentdt();                     
            if (Request.QueryString["AruID"] != null)
            {
                int trnid = int.Parse(Request.QueryString["AruID"].ToString());

                if (trnid > 0)
                {
                    actid.Value = trnid.ToString();
                    LoadData();
                    submit.Visible = false;
                }
            }
            else
            {
                edit.Visible = false;
                TextDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }
    }
    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_GetBillDetails", AruName, AruVal);

            if (DTAru.Rows.Count > 0)
            {
                // Bind data to controls
                TextDate.Text = DTAru.Rows[0]["Date"].ToString();
                TextBillNo.Text = DTAru.Rows[0]["Bill_No"].ToString();
                TextEnrollmentNo.Text = DTAru.Rows[0]["Studentcode"].ToString();
                TextEnrollmentNo.Enabled = false;
                TextStudentName.Text = DTAru.Rows[0]["StudentName"].ToString();
                TextQuantity.Text = DTAru.Rows[0]["QuantityNo"].ToString();
                TextTotal.Text = DTAru.Rows[0]["TotalAmount"].ToString();
                TextSubTotal.Text = DTAru.Rows[0]["SubTotalAmount"].ToString();
                ddlFood.SelectedValue = DTAru.Rows[0]["Food_ID"].ToString();
                ddlFood.Enabled = false;
                ddlMOP.SelectedValue = DTAru.Rows[0]["Payment_ID"].ToString();
                TextRate.Text = DTAru.Rows[0]["Rate"].ToString();

                // Disable the Add Row button
                ClientScript.RegisterStartupScript(this.GetType(), "DisableButton",
                    "document.getElementById('tablea').disabled = true;", true);

                // Load sub-entry details (table data)
                DataTable DTAruM = AruOC.GetTable("Arvind_GetSubEntryDetail", AruName, AruVal);
                if (DTAruM.Rows.Count > 0)
                {
                    // Convert DataTable to JSON and load table data
                    OperationClass aru = new OperationClass();
                    string jsonData = aru.ConvertDataTableTojSonString(DTAruM);
                    ClientScript.RegisterStartupScript(this.GetType(), "LoadData", "loadTableData(" + jsonData + ");", true);
                }
                else
                {
                    // Handle the case where no table data is found
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "alert('No table data found.');", true);
                }
            }
            else
            {
                // Handle case when the main data is not found
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('Something went wrong, please try again.');", true);
            }
        }
        else
        {
            // Handle case where 'actid' is null
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('Invalid action ID, please try again.');", true);
        }
    }

    [WebMethod]
    public static string GetFoodCategories()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        // Query to fetch food items
        string query = "SELECT ID, Name FROM tblCanteenManagementFoodMasterEntry WHERE STS = 0 ORDER BY ID";
        dt = operation.GetTable4Command(query);

        // Convert DataTable to JSON format
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }




    void fooddt()
    {
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetCanteenManagementFoodData", AruName, AruVal);
        ddlFood.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlFood.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlFood.DataSource = ds.Tables[0];
        ddlFood.DataBind();
        ddlFood.Items.Insert(0, (new ListItem("--Select Food--", "0")));

    }
    void ModeofPaymentdt()
    {
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("api_GetModeOfPayment", AruName, AruVal);
        ddlMOP.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlMOP.DataValueField = ds.Tables[0].Columns["ID"].ToString();
        ddlMOP.DataSource = ds.Tables[0];
        ddlMOP.DataBind();
        ddlMOP.Items.Insert(0, (new ListItem("--Select Payment type--", "0")));

    }



    [WebMethod]
    public static string SaveTableData(List<RowData> tableData, string date, string enrollmentNo, string studentName, string billNo, string rate, string quantity, string total, string foodSelected, string mop, string subtotal)
    {
        try
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            int userID = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
            DateTime createdOnDate = DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

          


                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Insert/Update the main Canteen Management Bill Entry first
                    using (SqlCommand cmd = new SqlCommand("Arvind_InsertUpdateCanteenManagementBillEntryPage1", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Map parameters for main bill entry
                        cmd.Parameters.AddWithValue("@Date", createdOnDate);
                        cmd.Parameters.AddWithValue("@Student_Code", enrollmentNo);
                        cmd.Parameters.AddWithValue("@Food_ID", foodSelected);
                        cmd.Parameters.AddWithValue("@Rate", rate);
                        cmd.Parameters.AddWithValue("@Quantity_No", quantity);
                        cmd.Parameters.AddWithValue("@TotalAmount", total);
                        cmd.Parameters.AddWithValue("@SubTotalAmount", subtotal);
                        cmd.Parameters.AddWithValue("@Payment_ID", mop);
                        cmd.Parameters.AddWithValue("@ID", 0);  // Passing 0 for a new entry
                        cmd.Parameters.AddWithValue("@userid", userID);

                    // Output parameter for Bill_No
                    SqlParameter outputBillNo = new SqlParameter("@OutBillNo", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    SqlParameter outputID = new SqlParameter("@OutID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputBillNo);
                    cmd.Parameters.Add(outputID);
                    // Execute the stored procedure
                    cmd.ExecuteNonQuery();

                        // Get the generated Bill_No from the output parameter
                        int generatedBillNo = (int)outputBillNo.Value;

                        int OUTID = (int)outputID.Value;
                   
                    // Insert related sub-bill entries
                    foreach (var row in tableData)
                        {
                            string detailsQuery = @"
                INSERT INTO tblCanteenManagementSubBillEntry (
                    Bill_No, BillEntry_ID, SubFood_ID, SubRate, SubQuantity_No, Sub_TotalAmount, Created_On, Created_By
                ) 
                VALUES (@BillNo, @BillEntryID, @Subfoodid, @Subrate, @Subquantity, @Subtotalamount,  @Createdon, @Createdby)";

                            using (SqlCommand detailsCmd = new SqlCommand(detailsQuery, conn))
                            {
                                detailsCmd.Parameters.AddWithValue("@BillNo", generatedBillNo); // Use the generated Bill_No
                                detailsCmd.Parameters.AddWithValue("@BillEntryID", OUTID); // Use the generated Bill_No
                                detailsCmd.Parameters.AddWithValue("@Subfoodid", row.Category); // Example: row.Category
                                detailsCmd.Parameters.AddWithValue("@Subrate", row.Rate); // Example: row.Rate
                                detailsCmd.Parameters.AddWithValue("@Subquantity", row.Quantity); // Example: row.Quantity
                                detailsCmd.Parameters.AddWithValue("@Subtotalamount", row.Total); // Example: row.Total
                              //  detailsCmd.Parameters.AddWithValue("@Sts", enrollmentNo); // Example: enrollmentNo
                                detailsCmd.Parameters.AddWithValue("@Createdon", createdOnDate); // Example: createdOnDate
                                detailsCmd.Parameters.AddWithValue("@Createdby", userID); // Example: userID
                                 
                                // Execute sub-bill insertion
                                detailsCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

           


            return "Success";


        }
        catch (Exception ex)
        {
            // Log exception (not shown for brevity)
            return "Error: " + ex.Message;
        }
    }


    [WebMethod]
    public static string UpdateTableData(List<RowData> tableData, string date, string enrollmentNo, string studentName, string billNo, string rate, string quantity, string total, string foodSelected, string mop, string subtotal)
    {

        try
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            int userID = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
            DateTime createdOnDate = DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture);




            using (SqlConnection conn = new SqlConnection(connectionString))
            {



                conn.Open();

                // Insert/Update the main Canteen Management Bill Entry first
                using (SqlCommand cmd = new SqlCommand("CanteenMainUpdate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Map parameters for main bill entry
                    cmd.Parameters.AddWithValue("@Date", createdOnDate);
                    cmd.Parameters.AddWithValue("@Student_Code", enrollmentNo);
                    cmd.Parameters.AddWithValue("@Food_ID", foodSelected);
                    cmd.Parameters.AddWithValue("@Rate", rate);
                    cmd.Parameters.AddWithValue("@Quantity_No", quantity);
                    cmd.Parameters.AddWithValue("@TotalAmount", total);
                    cmd.Parameters.AddWithValue("@SubTotalAmount", subtotal);
                    cmd.Parameters.AddWithValue("@Payment_ID", mop);
                    cmd.Parameters.AddWithValue("@BillNo", billNo);  // Passing 0 for a new entry
                    cmd.Parameters.AddWithValue("@userid", userID);



                    cmd.ExecuteNonQuery();


                    string delete = @"delete from tblCanteenManagementSubBillEntry where  Bill_No=" + billNo + "";
                    using (SqlCommand del = new SqlCommand(delete, conn))
                    {

                        del.ExecuteNonQuery();
                    }
                    // Insert related sub-bill entries
                    foreach (var row in tableData)
                    {
                        string detailsQuery = @"
                INSERT INTO tblCanteenManagementSubBillEntry (
                    Bill_No, BillEntry_ID, SubFood_ID, SubRate, SubQuantity_No, Sub_TotalAmount, Created_On, Created_By
                ) 
                VALUES (@BillNo, @BillEntryID, @Subfoodid, @Subrate, @Subquantity, @Subtotalamount,  @Createdon, @Createdby)";

                        using (SqlCommand detailsCmd = new SqlCommand(detailsQuery, conn))
                        {
                            detailsCmd.Parameters.AddWithValue("@BillNo", billNo); // Use the generated Bill_No
                            detailsCmd.Parameters.AddWithValue("@BillEntryID", billNo); // Use the generated Bill_No
                            detailsCmd.Parameters.AddWithValue("@Subfoodid", row.Category); // Example: row.Category
                            detailsCmd.Parameters.AddWithValue("@Subrate", row.Rate); // Example: row.Rate
                            detailsCmd.Parameters.AddWithValue("@Subquantity", row.Quantity); // Example: row.Quantity
                            detailsCmd.Parameters.AddWithValue("@Subtotalamount", row.Total); // Example: row.Total
                                                                                              //  detailsCmd.Parameters.AddWithValue("@Sts", enrollmentNo); // Example: enrollmentNo
                            detailsCmd.Parameters.AddWithValue("@Createdon", createdOnDate); // Example: createdOnDate
                            detailsCmd.Parameters.AddWithValue("@Createdby", userID); // Example: userID

                            // Execute sub-bill insertion
                            detailsCmd.ExecuteNonQuery();
                        }
                    }
                }
            }




            return "Success";


        }
        catch (Exception ex)
        {
            // Log exception (not shown for brevity)
            return "Error: " + ex.Message;
        }
    }

    // Define the RowData class to map the incoming JSON data
    public class RowData
    {
        public bool IsChecked { get; set; }
        public string Category { get; set; }
        public string Rate { get; set; }
        public string Quantity { get; set; }
        public string Total { get; set; }
    }

    protected void Food_TextChanged(object sender, EventArgs e)
    {
        string[] AruName = {"@ID" };
        object[] AruVal = { ddlFood.Items[ddlFood.SelectedIndex].Value };
        ds = AruOC.GetDataSet("Arvind_GetFoodRateData", AruName, AruVal);
        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            TextRate.Text = ds.Tables[0].Rows[0]["Rate"].ToString();
        }
        else
        {
            TextRate.Text = "0";
        }
        TextStudentName.Text = HiddenStudentName.Value;
        TextEnrollmentNo.Text = HiddenEnrollmentNo.Value;
    }
    [WebMethod]
    public static string GetCategory()
    {
        try
        {           
            if (HttpContext.Current.Session["Year"] == null)
            {
                return "[]"; // Return an empty array if session is not set
            }

            string qry = @"select ID as ID, [dbo].[Arvind_InitCap](Name) as name 
                       from tblCanteenManagementFoodMasterEntry 
                       where STS = 0 
                       order by ID";

            OperationClass operation = new OperationClass();
            System.Data.DataTable dt = operation.GetTable4Command(qry);

            if (dt.Rows.Count > 0)
            {
                // Convert DataTable to JSON
                return operation.ConvertDataTableTojSonString(dt);                
            }
            else
            {
                return "[]"; // Return empty JSON array if no data
            }
        }
        catch (Exception ex)
        {
            // Log the exception for debugging
            System.Diagnostics.Debug.WriteLine("Error in GetCategory: " + ex.Message);
            return "[]"; // Return empty JSON array on error
        }
    }

    protected void submit_Click(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(actid.Value))
        {
            Update();
        }
        else
        {
            addnew();
        }


    }

    void Update()
    {
        try
        {
            DateTime date = new DateTime();
            if (TextDate.Text != "null" && TextDate.Text != "" && TextDate.Text != "dd/MM/yyyy" && TextDate.Text != null)
            {
                date = DateTime.ParseExact(TextDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextDate.Text = null;
            }            
            string[] AruName = {"@Asset_Name", "@Staff_ID", "@Staff_Name", "@Asset_No", "@Quantity_No", "@Asset_TypeID", "@Asset_TypeName", "@Asset_SerialNo",
            "@Purchase_Date", "@Warranty_Date", "@Location_ID","@Location_Name","@Category_ID","@Category_Name","@Specification_Name","@ID", "@userid","@Amount" };
            object[] AruVal = { /*TextAssetName.Text,*/
                TextEnrollmentNo.Text,/*TextQuantity.Text,*/
          TextBillNo.Text,TextDate.Text,ddlFood.Items[ddlFood.SelectedIndex].Value, ddlFood.Items[ddlFood.SelectedIndex].Text,
              TextQuantity.Text, actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]),TextStudentName.Text};
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateAssetsManagementEntryPage", AruName, AruVal);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "AssetsManagement/AssetsEntryGrid.aspx';", true);
        }
        catch (Exception Aru)
        {
            Console.WriteLine(Aru.Message);
        }
    }

    void addnew()
    {
        DateTime date = new DateTime();
        try
        {
            var HiddenSubTotalInput1 = HiddenSubTotalInput.Value;
            
            if (TextDate.Text != "null" && TextDate.Text != "" && TextDate.Text != "dd/MM/yyyy" && TextDate.Text != null)
            {
                date = DateTime.ParseExact(TextDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextDate.Text = null;
            }

            decimal a = Convert.ToDecimal(TextRate.Text);
            decimal b = Convert.ToDecimal(TextQuantity.Text);

            decimal total = a * b;



            string[] AruName = {"@Date", "@Student_Code", "@Food_ID", "@Rate", "@Quantity_No", "@TotalAmount",
                "@SubTotalAmount", "@Payment_ID","@ID", "@userid"};
            object[] AruVal = { TextDate.Text,TextEnrollmentNo.Text,ddlFood.Items[ddlFood.SelectedIndex].Value,
                TextRate.Text,TextQuantity.Text,total,HiddenSubTotalInput1,ddlMOP.Items[ddlMOP.SelectedIndex].Value,
                "0", Convert.ToInt32(HttpContext.Current.Session["UserID"])};
            DataTable Snky = AruOC.Arvind_Returndt("Arvind_InsertUpdateCanteenManagementBillEntryPage", AruName, AruVal);
            TextBillNo.Text = Convert.ToString(Snky.Rows[0]["Bill_No"]);
            Int32 billentryid = Convert.ToInt32(Snky.Rows[0]["Msg"]);
            //add more value to Table Formate.
            //Statement code
            //end
            if (Convert.ToString(Snky.Rows[0]["Msg"]) != "-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "CanteenManagement/CanteenBillEntry.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('something went wrong please try again');", true);
            }

        }
        catch (Exception Aru)
        {
            Console.WriteLine(Aru.Message);
            if (TextDate.Text != "null" && TextDate.Text != "" && TextDate.Text != "MM/dd/yyyy" && TextDate.Text != null)
            {
                date = DateTime.ParseExact(TextDate.Text, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextDate.Text = date.ToString("dd/MM/yyyy");
            }
            else
            {
                TextDate.Text = null;
            }
        }
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }

    [WebMethod]
    public static List<BusinessEntities> Getstudentcode(string EnrollmentNo)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {           
            DataTable dt = opration.GetTable4Command(string.Format(@"select distinct Name,upper(finalregistrationnumber)EnrollNo from tblstudentmaster where student_code='{0}'",EnrollmentNo));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Code = Convert.ToString(row["EnrollNo"]);
                    bussiness.ID = Convert.ToInt32(EnrollmentNo);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();                   
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    
    }

    [WebMethod]
    public static List<BusinessEntities> GetFoodRate(string ddlFood)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = opration.GetTable4Command(string.Format(@"select distinct Rate,Name from tblCanteenManagementFoodMasterEntry where Id={0}", ddlFood));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();                                
                    bussiness.Rate = Convert.ToString(row["Rate"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}
