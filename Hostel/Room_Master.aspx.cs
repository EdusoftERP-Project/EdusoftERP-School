using System;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Globalization;

public partial class HOSTEL_Room_Master : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["myCookie"] == null)
            Response.Redirect("~/frmlogin.aspx");

        // For testing: ensure Year session exists
        if (Session["Year"] == null)
            Session["Year"] = "1"; // default value for testing
    }

    // INSERT ROOM DATA
    [WebMethod]
    public static string InsertRoomData(
     string RoomNo, string Date, string FeePerMonth, string HostelNo,
     string HostelName, string Incharger, string InchargerContact,
     string CaretakerName, string CaretakerContact,
     string OpenTime, string CloseTime, string MaximumStudent)
    {
        string strResult = "";
        try
        {
            // Session validation (Traditional Way to avoid CS1525 error)
            string year = "1";
            if (HttpContext.Current.Session["Year"] != null)
                year = HttpContext.Current.Session["Year"].ToString();

            string user = "0";
            if (HttpContext.Current.Session["UserID"] != null)
                user = HttpContext.Current.Session["UserID"].ToString();

            DateTime dt = DateTime.ParseExact(Date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

            // Connection String tumchya web.config madhun ghyava lagel
            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connStr))
            {
                string qry = @"
                IF NOT EXISTS (SELECT 1 FROM tblBoarding_RoomMaster WHERE RoomNo=@RoomNo AND Academic_year=@Year)
                BEGIN
                    INSERT INTO tblBoarding_RoomMaster
                    (RoomNo, [Date], BoysFees, HostelNo, HostelName, InchargerName, InchargerContact, 
                     CaretakerName, CaretakerContact, OpenTime, CloseTime, MaximumStudent, Academic_year, Created_by, Created_On)
                    VALUES
                    (@RoomNo, @Date, @Fees, @HostelNo, @HostelName, @Incharger, @InchargerContact, 
                     @Caretaker, @CaretakerContact, @Open, @Close, @MaxStudent, @Year, @User, GETDATE())
                    SELECT '200'
                END
                ELSE
                BEGIN
                    SELECT '-2'
                END";

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@RoomNo", RoomNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Date", dt);
                    cmd.Parameters.AddWithValue("@Fees", FeePerMonth ?? "0");
                    cmd.Parameters.AddWithValue("@HostelNo", HostelNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HostelName", HostelName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Incharger", Incharger ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@InchargerContact", InchargerContact ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Caretaker", CaretakerName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CaretakerContact", CaretakerContact ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Open", OpenTime ?? "07:00 AM");
                    cmd.Parameters.AddWithValue("@Close", CloseTime ?? "10:00 PM");
                    cmd.Parameters.AddWithValue("@MaxStudent", MaximumStudent ?? "0");
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@User", user);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    strResult = (result != null) ? result.ToString() : "500";
                }
            }
        }
        catch (Exception ex)
        {
            strResult = ex.Message;
        }
        return strResult;
    }

    [WebMethod]
    public static string DisplayRoomInformation()
    {
        OperationClass operation = new OperationClass();

        if (HttpContext.Current.Session["Year"] == null)
            return "[]";

        string year = HttpContext.Current.Session["Year"].ToString();

        string qry = string.Format(@"
        SELECT 
            ID,
            HostelName,
            RoomNo,
            BoysFees AS FeePerMonth,
            MaximumStudent,
            InchargerName,
            InchargerContact,
            CaretakerName,
            CaretakerContact,
            ISNULL(OpenTime,'07:00 AM') AS OpenTime,
            ISNULL(CloseTime,'10:00 PM') AS CloseTime
        FROM tblBoarding_RoomMaster
        WHERE Academic_year='{0}'
        ", year);

        DataTable dt = operation.GetTable4Command(qry);

        if (dt == null || dt.Rows.Count == 0)
            return "[]";

        return operation.ConvertDataTableTojSonString(dt);
    }

    [WebMethod]
    public static string EditRoomInfo3(string ID)
    {
        OperationClass operation = new OperationClass();
        if (string.IsNullOrEmpty(ID))
            return "[]";

        string qry = string.Format(@"
        SELECT
            ID,
            CONVERT(VARCHAR, [Date], 23) AS Date,
            RoomNo,
            ISNULL(BoysFees,0) AS FeePerMonth,
            HostelNo,
            HostelName,
            ISNULL(InchargerName,'') AS InchargerName,
            ISNULL(InchargerContact,'') AS InchargerContact,
            ISNULL(CaretakerName,'') AS CaretakerName,
            ISNULL(CaretakerContact,'') AS CaretakerContact,
            ISNULL(OpenTime,'07:00 AM') AS OpenTime,
            ISNULL(CloseTime,'10:00 PM') AS CloseTime,
            MaximumStudent
        FROM tblBoarding_RoomMaster
        WHERE ID='{0}'
    ", (ID ?? "").Replace("'", "''"));

        DataTable dt = operation.GetTable4Command(qry);

        if (dt == null || dt.Rows.Count == 0)
            return "[]";

        return operation.ConvertDataTableTojSonString(dt);
    }





    [WebMethod]
    public static string UpdateRoomData(
    string ID, string RoomNo, string Date, string FeePerMonth, string HostelNo,
    string HostelName, string Incharger, string InchargerContact,
    string CaretakerName, string CaretakerContact,
    string OpenTime, string CloseTime, string MaximumStudent)
    {
        string strResult = "";
        try
        {
            // Session validation (Traditional way for compatibility)
            string year = "1";
            if (HttpContext.Current.Session["Year"] != null)
                year = HttpContext.Current.Session["Year"].ToString();

            string user = "0";
            if (HttpContext.Current.Session["UserID"] != null)
                user = HttpContext.Current.Session["UserID"].ToString();

            // Date Parsing
            DateTime dt = DateTime.ParseExact(Date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

            // Connection String (Ensure this matches your web.config key)
            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connStr))
            {
                // Parameterized Query - No .Replace("'", "''") needed
                string qry = @"
                UPDATE tblBoarding_RoomMaster SET 
                    RoomNo=@RoomNo, 
                    [Date]=@Date, 
                    BoysFees=@Fees, 
                    HostelNo=@HostelNo, 
                    HostelName=@HostelName, 
                    InchargerName=@Incharger, 
                    InchargerContact=@InchargerContact, 
                    CaretakerName=@Caretaker, 
                    CaretakerContact=@CaretakerContact, 
                    OpenTime=@Open, 
                    CloseTime=@Close, 
                    MaximumStudent=@MaxStudent
                WHERE ID=@ID AND Academic_year=@Year;
                
                SELECT '200';";

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(qry, con))
                {
                    // Mapping parameters to values
                    cmd.Parameters.AddWithValue("@ID", ID ?? "0");
                    cmd.Parameters.AddWithValue("@RoomNo", RoomNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Date", dt);
                    cmd.Parameters.AddWithValue("@Fees", FeePerMonth ?? "0");
                    cmd.Parameters.AddWithValue("@HostelNo", HostelNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HostelName", HostelName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Incharger", Incharger ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@InchargerContact", InchargerContact ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Caretaker", CaretakerName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CaretakerContact", CaretakerContact ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Open", OpenTime ?? "07:00 AM");
                    cmd.Parameters.AddWithValue("@Close", CloseTime ?? "10:00 PM");
                    cmd.Parameters.AddWithValue("@MaxStudent", MaximumStudent ?? "0");
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@User", user);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        strResult = result.ToString();
                    else
                        strResult = "200"; // Default success if query executes
                }
            }
        }
        catch (Exception ex)
        {
            strResult = ex.Message;
        }
        return strResult;
    }
    [WebMethod]
    public static string DeleteRoomData(string ID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        try
        {
            if (string.IsNullOrEmpty(ID))
                return "-1";

            int roomId;
            if (!int.TryParse(ID, out roomId))
                return "-1";

            string year = HttpContext.Current.Session["Year"] != null ? HttpContext.Current.Session["Year"].ToString() : "1";

            string qry = string.Format(@"
                DELETE FROM tblBoarding_RoomMaster 
                WHERE ID={0} AND Academic_year='{1}'
                
                SELECT '200'
            ", roomId, year);

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception ex)
        {
            strResult = ex.Message;
        }
        return strResult;
    }

}


public class RoomData
{
    public string ID { get; set; }
    public string Date { get; set; }
    public string HostelNo { get; set; }
    public string HostelName { get; set; }
    public string MaximumStudent { get; set; }
    public string InchargerName { get; set; }
    public string InchargerContact { get; set; }
    public string CaretakerName { get; set; }
    public string CaretakerContact { get; set; }
    public string RoomNo { get; set; }
    public string FeePerMonth { get; set; }
    public string OpenTime { get; set; }
    public string CloseTime { get; set; }
}