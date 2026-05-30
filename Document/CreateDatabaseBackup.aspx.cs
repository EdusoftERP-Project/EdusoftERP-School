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
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Web.Services;
using System.Diagnostics;


public partial class Document_CreateDatabaseBackup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
        Label1.Text = "";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            Label1.Text = "";
            string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            SqlConnection SqlCon = new SqlConnection(strcon);
            if (SqlCon.State == ConnectionState.Closed)
                SqlCon.Open();
            SqlCommand cmd = new SqlCommand("Sp_DatabaseBackup_sms", SqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            string path = Convert.ToString(cmd.ExecuteScalar());
            //MessageBox.Show("Database Backup File Created");
            Label1.Text = "Database Backup File Created. Please Check Backup File in D:\\DATABASE_BACKUP' Location with current date and time";
            OpenFolder(path);
        }
        catch (Exception ex)
        {
        }
    }

    public void OpenFolder(string filePath)
    {
        System.Diagnostics.Process.Start("explorer.exe", string.Format("/select,\"{0}\"", filePath));
        //ProcessStartInfo startInfo = new ProcessStartInfo
        //{
        //    Arguments = filePath, 
        //    FileName = "explorer.exe",
        //};

        //Process.Start(startInfo);
    }

    protected void ImageButton1_Click2(object sender, ImageClickEventArgs e)
    {
        try
        {
            Label1.Text = "";
            string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            OperationClass operation = new OperationClass();
            SqlConnection SqlCon = new SqlConnection(strcon);
            if (SqlCon.State == ConnectionState.Closed)
                SqlCon.Open();
            SqlCommand cmd = new SqlCommand("Sp_DatabaseBackup_sms", SqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            string path = Convert.ToString(cmd.ExecuteScalar());
            string Date = operation.ExecuteScalar4Command(string.Format("select CONVERT(VARCHAR(20),GETDATE(),112)   date  "));
            string path2 = path + "" + Date + "";
           // string path = "D:\\DATABASE_BACKUP\\ERP5000_demo_.BAK";
            Label1.Text = "Database/Image Backup File Created. Please Check Database/Image Backup File in E:\\DATABASE_BACKUP / E:\\Images_Backup' and  Location with current date and time";
            OpenFolder(path);
            ImageBackup();
        }
        catch (Exception ex)
        {
        }
    }

    protected void ImageButton1_Click1(object sender, ImageClickEventArgs e)
    {
        try
        {
            Label1.Text = "";
            string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            SqlConnection SqlCon = new SqlConnection(strcon);
            OperationClass operation = new OperationClass();

            if (SqlCon.State == ConnectionState.Closed)
                SqlCon.Open();
            //   SqlCommand cmd = new SqlCommand("Sp_DatabaseBackup_sms", SqlCon);
            string dbname = operation.ExecuteScalar4Command(string.Format("SELECT name FROM master.dbo.sysdatabases WHERE name  IN ('ERP5000_demo')  "));
            //cmd.CommandType = CommandType.StoredProcedure;
            //string dbname = Convert.ToString(cmd.ExecuteScalar());
            string Date = operation.ExecuteScalar4Command(string.Format("select CONVERT(VARCHAR(20),GETDATE(),112) + REPLACE(CONVERT(VARCHAR(20),GETDATE(),108),':','')  date  "));
           // string Date = Convert.ToString(cmddate.ExecuteScalar());
            //  string path = Convert.ToString(cmd.ExecuteScalar());
          //  string path = "D:\\DATABASE_BACKUP\\ERP5000_demo" + Date + ".bak";
            string folderpath = "D:\\DATABASE_BACKUP\\";
            string filename = "";

            string createfolder = operation.ExecuteScalar4Command(string.Format(@"
DECLARE @name VARCHAR(50)
DECLARE db_cursor CURSOR FOR  
SELECT name 
FROM master.dbo.sysdatabases 
WHERE name  IN ('ERP5000_NMEHS')  
OPEN db_cursor   
FETCH NEXT FROM db_cursor INTO @name  
WHILE @@FETCH_STATUS = 0   
BEGIN   

BACKUP DATABASE ERP5000_demo TO DISK = 'D:\DATABASE_BACKUP\ERP5000_NMEHS_20210826163938.sql'
FETCH NEXT FROM db_cursor INTO @name 
END 
select 'D:\DATABASE_BACKUP\ERP5000_NMEHS_20210826163938.sql'
CLOSE db_cursor   
DEALLOCATE db_cursor", dbname, Date, folderpath, filename));
             string path = createfolder;
            
            Label1.Text = "Database/Image Backup File Created. Please Check Database/Image Backup File in D:\\DATABASE_BACKUP / D:\\Images_Backup' and  Location with current date and time";
            OpenFolder(path);
            ImageBackup();
        }
        catch (Exception ex)
        {
        }
    }
    protected void ImageButton1_Click4(object sender, ImageClickEventArgs e)
    {
        SqlConnection sqlconn = new SqlConnection(@"Data Source=103.150.187.212,1444;Initial Catalog=ERP5000_demo;Integrated Security=False;
         MultipleActiveResultSets=True; User Id=ERP5000_demo2; Password=demo@123@signum;");
            SqlCommand sqlcmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
 
            // Backup destibation
            //string backupDestination = @"C:\\SQLBackUpFolder";
            //string backupDestination = @"C: \\10.1.246.4\INTERNET_DRIVE";
            string backupDestination = @"D:\\DATABASE_BACKUP\\";
 
 
            // check if backup folder exist, otherwise create it.
            if (!System.IO.Directory.Exists(backupDestination))
            {
                System.IO.Directory.CreateDirectory(@"D:\\DATABASE_BACKUP\\");
            }
            try
            {
                sqlconn.Open();
                sqlcmd = new SqlCommand("backup database ERP5000_demo to disk='" + backupDestination + "\\" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".Bak'", sqlconn);
                sqlcmd.ExecuteNonQuery();
                //Close connection
                sqlconn.Close();
                Response.Write("Backup database successfully");
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        //SqlConnection sqlconn = new SqlConnection(@"Data Source=(localdb)\Projects;Initial Catalog=Cascading_ddl;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False");
        SqlConnection sqlconn = new SqlConnection(@"Data Source=103.150.187.212,1444;Initial Catalog=ERP5000_demo; User ID=ERP5000_demo2;
Password=demo@123@signum; Connection Timeout=15;Connection Lifetime=0;Min Pool Size=0;Max Pool Size=100;Pooling=true");
        SqlCommand sqlcmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();
        DataTable dt = new DataTable();
        // Backup destibation
        //string backupDestination = @"C:\\SQLBackUpFolder";
        //string backupDestination = @"C: \\10.1.246.4\INTERNET_DRIVE";
        string backupDestination = @"D:\\103.150.187.212,1444\DATABASE_BACKUP";
        // check if backup folder exist, otherwise create it.
        if (!System.IO.Directory.Exists(backupDestination))
        {
            System.IO.Directory.CreateDirectory(@"D:\\103.150.187.212,1444\\PMSSQL");
        }
        try
        {
            sqlconn.Open();
            sqlcmd = new SqlCommand("backup database ERP5000_demo to disk='" + backupDestination + "\\" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".Bak'", sqlconn);
            sqlcmd.ExecuteNonQuery();
            //Close connection
            sqlconn.Close();
            Response.Write("Backup database successfully");
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    
       

    public static void ImageBackup()
    {
        string result = "";
        string fileName = "Images";
        string sourcePath = @"http://demo.edusofterp.co.in/Images/Student/";
        string now = DateTime.Now.ToString("yyyy-MM-ddThh-mm-ssTZD");
        string targetPath = @"D:\Images_Backup\Images_" + now + "";
        try
        {

            //string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            string sourceFile = System.IO.Path.Combine(sourcePath, fileName);
            string destFile = System.IO.Path.Combine(targetPath, fileName);
            string folderName = @"D:\Images_Backup";
            string pathString = System.IO.Path.Combine(folderName, "Images_" + now + "");
            System.IO.Directory.CreateDirectory(pathString);
            if (!System.IO.Directory.Exists(targetPath))
            {
                System.IO.Directory.CreateDirectory(targetPath);
            }
            if (System.IO.Directory.Exists(sourcePath))
            {
                string[] files = System.IO.Directory.GetFiles(sourcePath);
                foreach (string s in files)
                {
                    fileName = System.IO.Path.GetFileName(s);
                    destFile = System.IO.Path.Combine(targetPath, fileName);
                    System.IO.File.Copy(s, destFile, true);
                }

            }
            else
            {
                result = "Error";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

}
