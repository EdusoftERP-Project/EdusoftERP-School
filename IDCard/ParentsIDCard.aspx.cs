using System;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
//using CrystalDecisions;
//using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;

public partial class IDCard_ParentsIDCard : System.Web.UI.Page
{
    static DataTable IdTable;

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
    }

    [WebMethod]
    public static List<BusinessEntities> GetIDCardDate(string BatchId, string ClassID, string Student, string Division, Int32 Radio)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string condition = "";

        if (BatchId != "0" && BatchId.ToLower() != "select")
            condition += " and a.batch_code='" + BatchId + "'";
        if (ClassID != "0" && ClassID.ToLower() != "select")
            condition += " and a.class_name='" + ClassID + "'";
        if (Division != "0" && Division.ToLower() != "select")
            condition += " and a.division='" + Division + "'";
        if (Student != "0" && Student != "" && Student.ToLower() != "yyy")
            condition += " and a.Applicant_Type='" + Student + "'";

        try
        {
            string sql = string.Format(@"select distinct upper(a.Division) Division,a.Roll_Number,case when len(a.Roll_Number)=1 
then '0'+convert(varchar,a.Roll_Number) else convert(varchar,a.Roll_Number) end division,Student_Code as code,lower(ltrim(rtrim(c.Father_Name))+' '+ltrim(rtrim(c.Surname))) Father_Name,
upper(ltrim(rtrim(c.Mother_name))+' '+ltrim(rtrim(c.Surname))) Mother_name,case when gender='female' then '2' when gender='male' then '1'   end 'gender',
case when imagepathF='../Images/Student/NoPhoto.jpg' then '1' when imagepathF='' then '1' else '0' end 'images1',
case when imagepathM='../Images/Student/NoPhoto.jpg' then '2'when imagepathM='' then '2' else '0' end 'images2',
convert(varchar,a.Roll_Number) RollNumber,upper(a.Division) Division,e.class_name,Upper(e.roman_keyword) roman_keyword,imagepath,ltrim(rtrim(c.Mother_name)) Mother,ltrim(rtrim(c.Father_Name)) Father,
lower(c.Name) +' '+lower(c.Surname) as 'Name' ,upper(e.BatchCode) BatchCode,
upper(Batch_for) Batch_for,convert(varchar(12),Birth_date,103) birthdate,acadmicyear,imagepathF,imagepathM,isnull(upper(c.res_address),0) as 'Address',convert(varchar,c.self_moblie_number) as 'Phone_No',d.companyname,d.address
from tbladmissionfeemaster a, tblbatchmaster b,tblstudentmaster c,tblcompanymaster d,tblclassmaster e  where convert(varchar,a.batch_code) =convert(varchar,b.batchcode)  and 
a.Applicant_Type = c.Student_Code and lower(Applicant_Type) !='new' and a.division=e.division and a.class_name=e.class_name and a.Acadmic_Year ={1} and a.Acadmic_Year=d.CompanyCode 
and isnull(IsCancelled,0)=0 and batch_for=a.class_name and a.acadmic_year=e.acadmic_year {3}",
       BatchId, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, condition);

            DataTable dtidcardDate = opration.GetTable4Command(sql);

            HttpContext.Current.Session["dt"] = dtidcardDate.DefaultView.ToTable(true, "Code", "Division", "roman_keyword", "Name", "birthdate", "Roll_Number", "Batchcode", "imagepathF", "imagepathM", "imagepath", "gender");

            dtidcardDate.Columns.Add("ImageByteF", System.Type.GetType("System.Byte[]"));
            dtidcardDate.Columns.Add("ImageByteM", System.Type.GetType("System.Byte[]"));
            dtidcardDate.Columns.Add("ImageByteS", System.Type.GetType("System.Byte[]"));
            if (dtidcardDate.Rows.Count > 0)
            {
                HttpContext.Current.Session["IcardDetails"] = dtidcardDate;
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.DanceType = Convert.ToString(row["Division"]);
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                    bussiness.MotherName = Convert.ToString(row["Mother_name"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.ClassFor = Convert.ToString(row["roman_keyword"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Date = Convert.ToString(row["birthdate"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.BatchCode = Convert.ToString(row["Batchcode"]);
                    bussiness.ImagepathF = Convert.ToString(row["images1"]);
                    bussiness.ImagepathM = Convert.ToString(row["images2"]);
                    bussiness.Source = Convert.ToString(row["Father"] == DBNull.Value ? "0" : row["Father"]);
                    bussiness.Destination = Convert.ToString(row["Mother"] == DBNull.Value ? "0" : row["Mother"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> GetIDCardStudentWise(string studentID)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sql = string.Format(@"select distinct Student_Code as code,upper(a.Division) Division,a.Roll_Number,case when len(a.Roll_Number)=1 
then '0'+convert(varchar,a.Roll_Number) else convert(varchar,a.Roll_Number) end division,Student_Code as code,lower(ltrim(rtrim(c.Father_Name))+' '+ltrim(rtrim(c.Surname))) Father_Name,
upper(ltrim(rtrim(c.Mother_name))+' '+ltrim(rtrim(c.Surname))) Mother_name,case when gender='female' then '2' when gender='male' then '1'   end 'gender',
case when imagepathF='../Images/Student/NoPhoto.jpg' then '1' when isnull(imagepathF,'')='' then '1'  end 'images1',
case when imagepathM='../Images/Student/NoPhoto.jpg' then '2'when isnull(imagepathM,'')='' then '2'  end 'images2',
convert(varchar,a.Roll_Number) RollNumber,upper(a.Division) Division,e.class_name,Upper(e.roman_keyword) roman_keyword,imagepath,ltrim(rtrim(c.Mother_name)) Mother,ltrim(rtrim(c.Father_Name)) Father,
lower(c.Name) +' '+lower(c.Surname) as 'Name' ,upper(e.BatchCode) BatchCode,
upper(Batch_for) Batch_for,convert(varchar(12),Birth_date,103) birthdate,acadmicyear,imagepathF,imagepathM,isnull(upper(c.res_address),0) as 'Address',convert(varchar,c.self_moblie_number) as 'Phone_No',d.companyname,d.address
from tbladmissionfeemaster a, tblbatchmaster b,tblstudentmaster c,tblcompanymaster d,tblclassmaster e  where convert(varchar,a.batch_code) =convert(varchar,b.batchcode)  and 
a.Applicant_Type = c.Student_Code and lower(Applicant_Type) !='new' and a.division=e.division and a.class_name=e.class_name and a.Acadmic_Year ={1} and a.Acadmic_Year=d.CompanyCode 
and isnull(IsCancelled,0)=0 and batch_for=a.class_name and a.acadmic_year=e.acadmic_year and a.Acadmic_Year ={1} and Applicant_Type= '{0}' and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0 ",
 studentID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtidcardDate = opration.GetTable4Command(sql);

            dtidcardDate.Columns.Add("ImageByteF", System.Type.GetType("System.Byte[]"));
            dtidcardDate.Columns.Add("ImageByteM", System.Type.GetType("System.Byte[]"));
            dtidcardDate.Columns.Add("ImageByteS", System.Type.GetType("System.Byte[]"));

            if (dtidcardDate.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtidcardDate.DefaultView.ToTable(true, "Code", "Division", "roman_keyword", "Name", "birthdate", "Roll_Number", "Batchcode", "imagepathF", "imagepathM", "imagepath", "gender");
                IdTable = (DataTable)HttpContext.Current.Session["Icard"];
                if (IdTable == null || IdTable.Rows.Count == 0)
                {
                    IdTable = new DataTable();
                    IdTable.Columns.Add("Code", typeof(string));
                    IdTable.Columns.Add("Division", typeof(string));
                    IdTable.Columns.Add("roman_keyword", typeof(string));
                    IdTable.Columns.Add("Name", typeof(string));
                    IdTable.Columns.Add("birthdate", typeof(string));
                    IdTable.Columns.Add("Roll_Number", typeof(string));
                    IdTable.Columns.Add("Batchcode", typeof(string));
                    IdTable.Columns.Add("Father_Name", typeof(string));
                    IdTable.Columns.Add("Mother_name", typeof(string));
                    IdTable.Columns.Add("companyname",typeof(string));
                    IdTable.Columns.Add("address1",typeof(string));
                    IdTable.Columns.Add("acadmicyear",typeof(string));
                    IdTable.Columns.Add("imagepathF", typeof(string));
                    IdTable.Columns.Add("imagepathM", typeof(string));
                    IdTable.Columns.Add("imagepath", typeof(string));
                    IdTable.Columns.Add("gender", typeof(string));
                    IdTable.Columns.Add("ImageByteF", System.Type.GetType("System.Byte[]"));
                    IdTable.Columns.Add("ImageByteM", System.Type.GetType("System.Byte[]"));
                    IdTable.Columns.Add("ImageByteS", System.Type.GetType("System.Byte[]"));
                }
                IdTable.Rows.Add(Convert.ToString(dtidcardDate.Rows[0]["Code"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Division"]),
                        Convert.ToString(dtidcardDate.Rows[0]["roman_keyword"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Name"]),
                        Convert.ToString(dtidcardDate.Rows[0]["birthdate"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Roll_Number"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Batchcode"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Father_Name"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Mother_name"]),
                        Convert.ToString(dtidcardDate.Rows[0]["companyname"]),
                        Convert.ToString(dtidcardDate.Rows[0]["address1"]),
                        Convert.ToString(dtidcardDate.Rows[0]["acadmicyear"]),
                        Convert.ToString(dtidcardDate.Rows[0]["imagepathF"]),
                        Convert.ToString(dtidcardDate.Rows[0]["imagepathM"]),
                        Convert.ToString(dtidcardDate.Rows[0]["imagepath"]),
                Convert.ToString(dtidcardDate.Rows[0]["gender"]));

            }
            HttpContext.Current.Session["IcardDetails"] = IdTable;
            HttpContext.Current.Session["Icard"] = IdTable;
            if (dtidcardDate.Rows.Count > 0)
            {
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.DanceType = Convert.ToString(row["Division"]);
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                    bussiness.MotherName = Convert.ToString(row["Mother_name"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.ClassFor = Convert.ToString(row["roman_keyword"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Date = Convert.ToString(row["birthdate"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.BatchCode = Convert.ToString(row["Batchcode"]);
                    bussiness.ImagepathF = Convert.ToString(row["images1"]) == "null" ? "1" : Convert.ToString(row["images1"]);
                    bussiness.ImagepathM = Convert.ToString(row["images2"]) == "null" ? "1" : Convert.ToString(row["images2"]);
                    bussiness.Source = Convert.ToString(row["Father"] == DBNull.Value ? "0" : row["Father"]);
                    bussiness.Destination = Convert.ToString(row["Mother"] == DBNull.Value ? "0" : row["Mother"]);
                    
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception b)
        {
            return null;
        }
        return ilist;

    }

    [WebMethod]
    public static void ClearSession()
    {
        HttpContext.Current.Session["Icard"] = null;
    }

    private static byte[] ImageToByteArraybyMemoryStream(Image image)
    {
        MemoryStream ms = new MemoryStream();
        image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        return ms.ToArray();
    }

    //protected void Button1_Click(object sender, ImageClickEventArgs e)
    //{
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        DataTable dt = (DataTable)HttpContext.Current.Session["IcardDetails"];
    //        //if (dta.Rows.Count > 0)
    //        //{
    //        //    opration.createIDCardinHtml(dta, "IdentityCard");
    //        //}
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                if (Convert.ToString(row["imagepathF"]) != "")
    //                {
    //                    if (Convert.ToString(row["imagepathF"]) != null && Convert.ToString(row["imagepathF"]) != "")
    //                    {
    //                        System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathF"])));
    //                        byte[] imageByte = ImageToByteArraybyMemoryStream(image);
    //                        row["ImageByteF"] = imageByte;
    //                    }
    //                    else
    //                    {
    //                        row["ImageByteF"] = "../Images/boy_100x100.jpg";
    //                        System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathF"])));
    //                        byte[] imageByte = ImageToByteArraybyMemoryStream(image);
    //                        row["ImageByteF"] = imageByte;
    //                    }
    //                }
    //                if (Convert.ToString(row["imagepathM"]) != "")
    //                {
    //                    if (Convert.ToString(row["imagepathM"]) != null && Convert.ToString(row["imagepathM"]) != "")
    //                    {
    //                        System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathM"])));
    //                        byte[] imageByte = ImageToByteArraybyMemoryStream(image);
    //                        row["ImageByteM"] = imageByte;
    //                    }
    //                    else
    //                    {
    //                        row["ImageByteM"] = "../Images/boy_100x100.jpg";
    //                        System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathM"])));
    //                        byte[] imageByte = ImageToByteArraybyMemoryStream(image);
    //                        row["ImageByteM"] = imageByte;
    //                    }
    //                }
    //            }
    //            HttpContext.Current.Session["ParentCard"] = dt;
    //        }

    //        //ReportDocument CReport = new ReportDocument();
    //        //CReport.Load(Server.MapPath("~/IDCard/IDCard.rpt"));
    //        //CReport.SetDataSource(dt);
    //        //CReport.ExportToHttpResponse
    //        //(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, "STUDENT_ICARD_" + DateTime.Now.ToString("ddMMyyyyHHmmss"));
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //}

    [WebMethod]
    public static string CreateParentsIDCard(Int32 Radio)
    {
        string strmsg = "Error", insertdetails = "", condition = "";
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["IcardDetails"];

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToString(row["imagepathF"]) != "")
                    {
                        if (Convert.ToString(row["imagepathF"]) != null && Convert.ToString(row["imagepathF"]) != "")
                        {
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathF"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByteF"] = imageByte;
                        }
                        else
                        {
                            row["ImageByteF"] = "../Images/boy_100x100.jpg";
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathF"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByteF"] = imageByte;
                        }
                    }
                    if (Convert.ToString(row["imagepathM"]) != "")
                    {
                        if (Convert.ToString(row["imagepathM"]) != null && Convert.ToString(row["imagepathM"]) != "")
                        {
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathM"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByteM"] = imageByte;
                        }
                        else
                        {
                            row["ImageByteM"] = "../Images/boy_100x100.jpg";
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepathM"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByteM"] = imageByte;
                        }
                    }
                    if (Convert.ToString(row["imagepath"]) != "")
                    {
                        if (Convert.ToString(row["imagepath"]) != null && Convert.ToString(row["imagepath"]) != "")
                        {
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByteS"] = imageByte;
                        }
                        else
                        {
                            row["ImageByteS"] = "../Images/boy_100x100.jpg";
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByteS"] = imageByte;
                        }
                    }
                }
                //                    foreach (DataRow row in dt.Rows)
                //                    {
                //                        insertdetails = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblHallticket where Acadmic_year={6} and Applicant_no='{0}')
                //begin
                //INSERT INTO tblHallticket (Applicant_no,Roll_No,Batch,Class,Division,Isissued,Acadmic_year ,Created_on,Created_By,semester) values
                //({0},{1},'{2}','{3}','{4}',{5},{6},Getdate(),{7},{8})
                //select 100 end else begin select 50 end", row["student_code"], row["roll_number"], row["Batch_Code"], row["class_name"], row["Division"],
                //                    Isupdate == "1" ? 1 : 0, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), semester));

                //                    }
                operation.CreateParentIDinHtml(dt, "ParentsIDCard", Radio);
                strmsg = "Success";
            }
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
}