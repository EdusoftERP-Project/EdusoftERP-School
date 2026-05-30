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
//using System.Web.UI.WebControls;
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


public partial class IDCard_IDCard : System.Web.UI.Page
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
    public static List<BusinessEntities> GetIDCardDate(string BatchId, string ClassID)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sql = string.Format(@"select distinct upper(a.Division) Division,a.Roll_Number,case when len(a.Roll_Number)=1 
then '0'+convert(varchar,a.Roll_Number) else convert(varchar,a.Roll_Number) end division,Student_Code as code,
convert(varchar,a.Roll_Number) RollNumber,upper(a.Division) Division,e.class_name,Upper(e.roman_keyword) roman_keyword,
upper(c.Name) +' '+upper(c.Father_Name) + ' '+upper(c.Surname) as 'Name' ,upper(e.BatchCode) BatchCode,
upper(Batch_for) Batch_for,convert(varchar(12),Birth_date,103) birthdate,acadmicyear,imagepath,isnull(upper(c.res_address),0) as 'Address',convert(varchar,c.self_moblie_number) as 'Phone_No'
from tbladmissionfeemaster a, tblbatchmaster b,tblstudentmaster c,tblcompanymaster d,tblclassmaster e  where convert(varchar,a.batch_code) =convert(varchar,b.batchcode)  and 
a.Applicant_Type = c.Student_Code and lower(Applicant_Type) !='new' and a.division=e.division and a.class_name=e.class_name and e.class_name='{2}' and
isnull(IsIssueCard,0)=0 and a.Acadmic_Year ={1} and a.batch_code='{0}' and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0 
and batch_for=a.class_name and a.acadmic_year=e.acadmic_year",
       BatchId, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID);

            DataTable dtidcardDate = opration.GetTable4Command(sql);

            HttpContext.Current.Session["dt"] = dtidcardDate.DefaultView.ToTable(true, "Code", "Division", "roman_keyword", "Name", "birthdate", "Roll_Number", "Batchcode", "imagepath", "Phone_No", "Address");

            dtidcardDate.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));
            HttpContext.Current.Session["IcardDetails"] = dtidcardDate;
            if (dtidcardDate.Rows.Count > 0)
            {
                
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.DanceType = Convert.ToString(row["Division"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.ClassFor = Convert.ToString(row["roman_keyword"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Date = Convert.ToString(row["birthdate"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.BatchCode = Convert.ToString(row["Batchcode"]);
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
            string sql = string.Format(@"select distinct Student_Code as code, upper(a.Division) division,convert(varchar,a.Roll_Number) RollNumber,a.Roll_Number RollNumbers,
upper(a.Division) Div,e.class_name,e.Roman_keyword,
upper(c.Name) +' '+upper(substring(c.Father_Name,1,1)) + ' '+upper(c.Surname) as 'Name' ,upper(b.BatchCode) BatchCode,
upper(a.Batch_Code) Batch_for,convert(varchar(12),Birth_date,103) birthdate,acadmicyear,imagepath,isnull(upper(c.res_address),0) as 'Address',convert(varchar,c.self_moblie_number) as 'Phone_No'
    from tbladmissionfeemaster a, tblbatchmaster b,tblstudentmaster c,tblcompanymaster d ,tblclassmaster e
where a.batch_code=b.batchcode and a.class_name=b.batch_for and a.division=e.division and a.Applicant_Type = c.Student_Code and lower(Applicant_Type) !='new' and isnull(IsIssueCard,0)=0 and 
a.Acadmic_Year ={1} and a.class_name=e.class_name and Applicant_Type= '{0}' and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0 ",
 studentID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtidcardDate = opration.GetTable4Command(sql);

            dtidcardDate.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            if (dtidcardDate.Rows.Count > 0)
            {
                IdTable = (DataTable)HttpContext.Current.Session["Icard"];
                if (IdTable == null || IdTable.Rows.Count == 0)
                {
                    IdTable = new DataTable();
                    IdTable.Columns.Add("division", typeof(string));
                    IdTable.Columns.Add("code", typeof(string));
                    IdTable.Columns.Add("Name", typeof(string));
                    IdTable.Columns.Add("BatchCode", typeof(string));
                    IdTable.Columns.Add("Batch_for", typeof(string));
                    IdTable.Columns.Add("class_name", typeof(string));
                    IdTable.Columns.Add("roman_keyword", typeof(string));
                    IdTable.Columns.Add("birthdate", typeof(string));
                    IdTable.Columns.Add("acadmicyear", typeof(string));
                    IdTable.Columns.Add("imagepath", typeof(string));
                    IdTable.Columns.Add("RollNumber", typeof(string));
                    IdTable.Columns.Add("Phone_No", typeof(string));
                    IdTable.Columns.Add("Address", typeof(string));
                    IdTable.Columns.Add("Roll_Number", typeof(string));
                    IdTable.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));
                }
                IdTable.Rows.Add(Convert.ToString(dtidcardDate.Rows[0]["division"]),
                        Convert.ToString(dtidcardDate.Rows[0]["code"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Name"]),
                        Convert.ToString(dtidcardDate.Rows[0]["BatchCode"]),
                        Convert.ToString(dtidcardDate.Rows[0]["Batch_for"]),
                        Convert.ToString(dtidcardDate.Rows[0]["class_name"]),
                        Convert.ToString(dtidcardDate.Rows[0]["roman_keyword"]),
                        Convert.ToString(dtidcardDate.Rows[0]["birthdate"]),
                        Convert.ToString(dtidcardDate.Rows[0]["acadmicyear"]),
                        Convert.ToString(dtidcardDate.Rows[0]["imagepath"]),
                Convert.ToString(dtidcardDate.Rows[0]["RollNumber"]),
                Convert.ToString(dtidcardDate.Rows[0]["Phone_No"]),
                Convert.ToString(dtidcardDate.Rows[0]["Address"]),
                Convert.ToInt32(dtidcardDate.Rows[0]["RollNumbers"]));

            }
            HttpContext.Current.Session["IcardDetails"] = IdTable;
            HttpContext.Current.Session["Icard"] = IdTable;
            if (dtidcardDate.Rows.Count > 0)
            {
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.DanceType = Convert.ToString(row["Div"]);
                    bussiness.ClassFor = Convert.ToString(row["class_name"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RollNumbers"]);
                    bussiness.Date = Convert.ToString(row["birthdate"]);
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_for"]);
                    bussiness.Address = Convert.ToString(row["Address"]);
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

    //        DataTable dta = (DataTable)HttpContext.Current.Session["dt"];

    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                if (Convert.ToString(row["imagepath"]) != null && Convert.ToString(row["imagepath"]) != "")
    //                {
    //                    System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
    //                    byte[] imageByte = ImageToByteArraybyMemoryStream(image);
    //                    row["ImageByte"] = imageByte;

    //                }
    //                else
    //                {
    //                    row["imagepath"] = "../Images/boy_100x100.jpg";
    //                    System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
    //                    byte[] imageByte = ImageToByteArraybyMemoryStream(image);
    //                    row["ImageByte"] = imageByte;
    //                }
    //            }
    //        }

    //        ReportDocument CReport = new ReportDocument();
    //        CReport.Load(Server.MapPath("~/IDCard/IDCard.rpt"));
    //        CReport.SetDataSource(dt);
    //        CReport.ExportToHttpResponse
    //        (CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, "STUDENT_ICARD_" + DateTime.Now.ToString("ddMMyyyyHHmmss"));
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //}

    [WebMethod]
    public static string CreateParentsIDCard()
    {
        string strmsg = "Error", insertdetails = "", condition = "";
        OperationClass operation = new OperationClass();
        IDCard_IDCard ID= new IDCard_IDCard();
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["IcardDetails"];

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToString(row["imagepath"]) != "")
                    {
                        if (Convert.ToString(row["imagepath"]) != null && Convert.ToString(row["imagepath"]) != "")
                        {
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByte"] = imageByte;
                        }
                        else
                        {
                            row["ImageByte"] = "../Images/boy_100x100.jpg";
                            System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                            byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                            row["ImageByte"] = imageByte;
                        }
                    }
                }
             ID.CreateStudentIDinHtml(dt, "StudentIDCard", 0);
                strmsg = "Success";
            }
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
    public string CreateStudentIDinHtml(DataTable dt, string FileName, Int32 Radio)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder sb = new StringBuilder();
            string dataLogo = "", Relation = "";
            string semesters = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "birthdate");
            string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            var str = address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
            int rt = 4, rx = 0, rp = 0, vs = 10;
            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
            {
                DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (xy == rp)
                {
                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                    sb.Append("<head>");
                    sb.Append("<style type='text/css'>");
                    sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                    sb.Append("</style>");
                    sb.Append("</head>");
                    sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
                    rp = rp + 10;
                }
                if (xy == rx)
                {
                    sb.Append("<tr>");
                    rx = rx + 5;
                }
                sb.Append("<td style='width:20%;'>");
                //sb.Append("<table style='width:221px;border: 1px dashed black;padding:1px auto;'>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='1'>");
                //sb.Append("<img style='width:73px;height:62px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/>");
                //sb.Append("</td>");
                //sb.Append("<td colspan='2' style='text-align:left;text-transform: capitalize;font-family:verdana;font-size:10px;font-weight:bold;'>");
                //sb.Append("<span>IMAGE MAKERS TULIP <br />&emsp;ENGLISH SCHOOL<span style='display: inline-block;font-size:6.5px;'>&nbsp;&nbsp; TILAK NAGAR, LINK ROAD, <br>SAKINAKA,ANDHERI(E),MUM-72.</span></span>");
                //sb.Append("</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='3' style='text-align:center;font-family:verdana;font-size:11px;font-weight:bold;'>2016-2017</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td align='center' colspan='3'>");
                //sb.Append("<img style='width:95px;height:90px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))) + "\"/>");
                //sb.Append("</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='3' class='tdclass' style='height: 35px; vertical-align: middle; text-align: center;'>" + Convert.ToString(dtnew.Rows[0]["Name"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='1' class='tdclass'>Code</td>");
                //sb.Append("<td colspan='2' class='tdclass'>: " + Convert.ToInt32(dtnew.Rows[0]["Code"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='1' class='tdclass'>Std </td>");
                //sb.Append("<td colspan='2' class='tdclass'>: " + Convert.ToString(dtnew.Rows[0]["roman_keyword"]) + " &emsp;&emsp;&emsp;&emsp;&emsp;Div&nbsp;: " + Convert.ToString(dtnew.Rows[0]["division"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='1' class='tdclass'>DOB</td>");
                //sb.Append("<td colspan='2' class='tdclass'>: " + Convert.ToString(dtnew.Rows[0]["birthdate"]) + "</td>");
                //sb.Append("</tr>");
                ////sb.Append("<tr><td colspan='1' class='tdclass'>Roll No</td>");
                ////sb.Append("<td colspan='2' class='tdclass'>: " + Convert.ToString(dtnew.Rows[0]["Roll_Number"]) + "</td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='3' class='tdclass'>Address :</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='3' style='text-align:left;font-family:verdana;font-size:9px;font-weight:normal;height:44px;'>" + Convert.ToString(dtnew.Rows[0]["Address"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td colspan='3' class='tdclass'>Ph No.: " + Convert.ToString(dtnew.Rows[0]["Phone_No"]) +
                //    "<img style='width:auto;height:55px;width:60px;top:8cm;margin-bottom:-2px;padding-left:20px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Stamp.png")) + "\" alt=\"Stamp\"/>");
                //sb.Append("</td></tr>");
                ////sb.Append("<td colspan='1' class='tdclass'>: " + Convert.ToString(dtnew.Rows[0]["Phone_No"]) + "</td></tr>");
                ////<img style='width:55px;height:50px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Signs.png")) + "\"/>
                //sb.Append("</Table>");
                string Addrss = Convert.ToString(dtnew.Rows[0]["Address"]);
                string sub = "", sub1 = "", sub2 = "";
                string a1 = "0";
                //int ac = 0, rt = 0;

                //for (int v = 1; v <= Convert.ToInt32(Addrss.Length / 22); v++)
                //{
                //    rt = Convert.ToInt32(Addrss.Length) - ac;
                //    if (rt >= 22 && v == 1)
                //        sub = Addrss.Substring(Convert.ToInt32(a1), 22);

                //    if (v == 1)
                //        a1 = "23";
                //    else
                //        a1 = "22";
                //    ac += a1;
                //}

                if (Addrss.Length >= 22)
                {
                    if (Addrss.Length < 23)
                    {
                        sub = Addrss.Substring(0, 22);
                    }
                    else if (Addrss.Length > 22 && Addrss.Length < 45)
                    {
                        sub = Addrss.Substring(0, 22);
                        sub1 = Addrss.Substring(23);
                    }
                    else if (Addrss.Length > 22 && Addrss.Length < 75)
                    {
                        sub = Addrss.Substring(0, 22);
                        sub1 = Addrss.Substring(23, 22);
                        sub2 = Addrss.Substring(45);
                    }
                }
                else
                {
                    sub = Addrss;
                }

                string[] Addr = Addrss.Split(new Char[] { ' ' });
                string Addr1 = "", Addr2 = "";
                for (int v = 22; v < Addrss.Length; v++)
                {
                    //Addr2=
                }

                string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
 sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;

                sb.AppendFormat(@"<table style='width:221px;border: 1px dashed black;padding:1px auto;' border='0'>
				<tr>
					<td colspan='1'>
						<img style='width:73px;height:62px;' src='{0}'/>
					</td>
					<td colspan='2' style='text-align:left;text-transform: capitalize;font-family:verdana;font-size:10px;font-weight:bold;'>
						<span style='font-size:10px;font-family:Arial Black;'IRIS INTERNATIONAL SCHOOL & JR.COLLEGE<br/><span style='display: inline-block;font-size:6.5px;'>DHANIV BAUG, NALLASOPARA EAST, PALGHAR
                        </span></span>
					</td>
				</tr>
				<tr>
					<td colspan='3' style='text-align:center;font-family:verdana;font-size:11px;font-weight:bold;'>2017-2018</td>
				</tr>
				<tr>
					<td align='center' colspan='3'>
						<img style='width:95px;height:90px;' src='{1}'/>
					</td>
				</tr>
				<tr>
					<td colspan='3' class='tdclass' style='height: 0px; vertical-align: middle; text-align: center;'>
						{2}
					</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>Code</td>
					<td colspan='2' class='tdclass'>: {3}&emsp;&nbsp;RN&nbsp;: {10}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>Std </td>
					<td colspan='2' class='tdclass'>: {4} &emsp;Div&nbsp;: {5}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>DOB</td>
					<td colspan='2' class='tdclass'>: {6}</td>
				</tr>
                <tr>
  
                <td colspan='1' class='tdclass'>Ph No</td>
                <td colspan='2' class='tdclass'>: {8}</td>
                </tr>
				<tr>
					<td colspan='3' class='tdclass'>Address :</td>
				</tr>
				<tr>
					<td  colspan='3' style='text-align:left;font-family:verdana;font-size:9px;font-weight:bold;height:44px;'>
						<table style='width: 100%;' border='0' cellspacing='0' cellpadding='0'>
							<tr>
								<td valign='top' style='text-align: left; font-family: verdana; font-size: 0.53em; font-weight: bold; height: 44px;'>
									{7}
								</td>
							</tr>
						</table>
					</td>
				</tr>
				
			</table>
", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")),
 operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
 Convert.ToString(dtnew.Rows[0]["Name"]),
 Convert.ToInt32(dtnew.Rows[0]["Code"]),
 Convert.ToString(dtnew.Rows[0]["roman_keyword"]),
 Convert.ToString(dtnew.Rows[0]["division"]),
 Convert.ToString(dtnew.Rows[0]["birthdate"]), address,
 Convert.ToString(dtnew.Rows[0]["Phone_No"]),
 operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Stamp.png")),
 Convert.ToString(dtnew.Rows[0]["RollNumber"]));
                sb.Append("</td>");
                //								<td>
                //									<img style='width:auto;height:55px;width:60px;top:8cm;margin-bottom:-2px;padding-left:20px;' src='{9}' alt='Stamp'/>
                //								</td>
                if (xy == rt)
                {
                    sb.Append("</tr>");
                    rt = rt + 5;
                }
                if ((rp - 1) == xy)
                {
                    sb.Append("</Table>");
                    sb.Append("</div>");
                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    {
                        sb.Append("<p style='page-break-after:always'></p>");
                        vs += 10;
                    }
                }
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception e)
        {

        }
        return FileName + ".html";
    }
}
