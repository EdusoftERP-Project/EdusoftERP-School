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
using System.Text;
using System.IO;

public partial class Document_Recommendedcertificate : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GetDeatils(string Batch, string ClassID, string Division, string applicant)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";

            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (applicant.ToLower() != "yyy" && applicant != "0" && applicant != "null")
            {
                condition += " and student_code='" + applicant + "'";
            }
            if (Batch!="" && Batch.ToLower()!="yyy" && Batch.ToLower()!="select")
            {
                condition += " and a.batch_code='" + Batch + "'";
            }
           
            string sql = string.Format(@"select b.student_code,upper(a.name)+' '+upper(a.father_name)+' '+upper(a.surname)as 'Name',a.roll_number,a.class_name,c.roman_keyword,a.division
from tbladmissionfeemaster a,tblstudentmaster b,tblclassmaster c
where a.acadmic_year=b.acadmic_year and a.acadmic_year=c.acadmic_year and a.applicant_type = convert(varchar,b.student_code) and
 a.class_name=c.class_name 	and a.division=c.division and a.acadmic_year={0}
{1} ",HttpContext.Current.Session["Year"],condition);

            dt = op.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.StudentCode = Convert.ToString(dr["Student_code"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.RollNumber = Convert.ToInt32(dr["roll_number"]);
                    bs.strClass = Convert.ToString(dr["Roman_keyword"]) + "/" + Convert.ToString(dr["division"]);
                    ilist.Add(bs);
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
    public static decimal GetUniformFees(string Uniformtype, string size)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();
            string sql = "";
        
                sql = string.Format(@"select isnull(newamount,'0.00') from tbluniformfeemasternew where lower(uniform_type)=lower('{0}') and
lower(size)=lower('{1}') and acadmic_year={2}", Uniformtype, size, Convert.ToInt32(HttpContext.Current.Session["year"]));

 
            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {

            return amount;
        }
        return amount;
    }
   
    [WebMethod]
    public static List<BusinessEntities> GetSize(string UniformTypeID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct size from tbluniformfeeMasternew where acadmic_year={0} 
and uniform_type={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), UniformTypeID);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.size = Convert.ToString(rows["size"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetUniformType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select type,id from tblUniformTypeMaster where id in
(select uniform_type from tblUniformFeeMasterNew where acadmic_year={0})
", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string Createcertificate(string applicant, string total)
    {
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        Document_Recommendedcertificate recomm = new Document_Recommendedcertificate();
        string sql = "";
        string sqlnew = "";
        decimal totalfees = 0;
        try
        {
            sql = string.Format(@"select distinct b.student_code,upper(a.name)+' '+upper(a.father_name)+' '+upper(a.surname)as 'Name',b.gender,a.roll_number,a.class_name,c.roman_keyword+'/'+a.division as 'Standard',
d.admission_fee+d.materialcharge+d.idcard+d.schoolactivities+d.sportsfee  as 'admission Fees',(d.month_fee*12) as 'Tutuion Fees',(d.term_feeI+d.term_feeII)as 'Term fees',(d.ITlabfee*12)as 'Computer Fees',
d.other_fee as 'Others Fees',e.newamount 'Book fees',(d.Bookfee*2) as 'exam fees',d.schoolfund
from tbladmissionfeemaster a,tblstudentmaster b,tblclassmaster c, tblbatchmaster d,tblbooktypefeeMaster e,tblUniformFeeMasterNew f
where a.acadmic_year=b.acadmic_year and a.acadmic_year=c.acadmic_year and a.applicant_type = convert(varchar,b.student_code) and
 a.class_name=c.class_name 	and a.division=c.division and
student_code={1} and a.class_name=d.batch_for and a.acadmic_year=d.acadmic_year", HttpContext.Current.Session["Year"], applicant);
            dt = op.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                sqlnew = string.Format(@"select Applicant_type,upper(Name+' '+Father_Name+' '+Surname) as Name,Roll_number,Batch_Code,Class_name,Division,Gr_Number,getdate() as created_on from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", Convert.ToString(HttpContext.Current.Session["Year"]), applicant);
                DataTable dtdetail = new DataTable();
                dtdetail = op.GetTable4Command(sqlnew);
                if (dtdetail.Rows.Count > 0)
                {
                    string insert = op.ExecuteScalar4Command(string.Format(@"Insert into tblRecomemmendedcertificate (StudentCode,Batch_Id,Class_name,Division,Name,Roll_Number,Gr_Number,created_on,Isissued,Acadmic_year) values({0},'{1}','{2}','{3}','{4}',{5},{6},getdate(),1,{7}) select @@identity", dtdetail.Rows[0]["Applicant_type"], dtdetail.Rows[0]["Batch_Code"], dtdetail.Rows[0]["Class_name"], dtdetail.Rows[0]["Division"], dtdetail.Rows[0]["Name"], dtdetail.Rows[0]["Roll_number"], dtdetail.Rows[0]["Gr_Number"],Convert.ToInt32(HttpContext.Current.Session["Year"])));
                }
            }
            DataTable dt1 = new DataTable();
            if (dt.Rows.Count > 0)
            {
                dt1.Columns.AddRange(new DataColumn[] { 
                
                new DataColumn("Studentcode"),
                new DataColumn("Name"),
                new DataColumn("Gender"),
                new DataColumn("Standatrd"),
                new DataColumn("Admission Fees"),
                new DataColumn("Tution Fees"),
                new DataColumn("Term Fees"),
                new DataColumn ("Computer Fees"),
                new DataColumn ("Examination Fees"),
                new DataColumn ("Others Fees"),
                new DataColumn("Book Fees"),
                new DataColumn("Uniform Fees"),
                new DataColumn("School Fund"),
                new DataColumn("Total Fees"),
                });
            
                DataRow row = dt1.NewRow();
                row[4] = 0; row[5] = 0; row[6] = 0; row[7] = 0; row[8] = 0; row[9] = 0; row[10] = 0; row[11] = 0; row[12] = 0; row[13] = 0; row[14] = 0;
                foreach(DataRow dr in dt.Rows)
                {
                    if (dt.Rows[0]["admission Fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal( dr["admission Fees"]);
                    }
                    if (dt.Rows[0]["Tutuion Fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["Tutuion Fees"]);
                    }
                    if (dt.Rows[0]["Term fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["Term fees"]);
                    }
                    if (dt.Rows[0]["Computer Fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["Computer Fees"]);
                    }
                    if (dt.Rows[0]["exam fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["exam fees"]);
                    }
                    if (dt.Rows[0]["Others Fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["Others Fees"]);
                    }
                    if (dt.Rows[0]["Book fees"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["Book fees"]);
                    }
                    
                    if (total != "")
                    {
                        totalfees += Convert.ToDecimal(total);
                    }
                    if (dt.Rows[0]["schoolfund"] != DBNull.Value)
                    {
                        totalfees += Convert.ToDecimal(dr["schoolfund"]);
                    }
                row[0] =dr["student_code"];
                row[1]=dr["Name"];
                row[2] = dr["gender"];
                row[3] =dr["Standard"];
                row[4]=dr["admission Fees"];
                row[5]=dr["Tutuion Fees"];
                row[6]=dr["Term fees"];
                row[7]=dr["Computer Fees"];
                row[8]=dr["exam fees"];
                row[9]=dr["Others Fees"];
                row[10]=dr["Book fees"];
                row[11] = total;
                row[12] = dr["schoolfund"];
                row[13] = totalfees;
             
                       dt1.Rows.Add(row);
                }
             
            }
            HttpContext.Current.Session["recommended"] = dt1;
            if (dt1.Rows.Count > 0)
            {
              CreateHtmlRecommendation(dt1, "RecommendedCertificate", "Recommendation Certificate", 0);
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return "success";

    }
    public static string  CreateHtmlRecommendation(DataTable dt, string FileName, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR><BR><BR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName =string.Format("select * from tblcompanymaster where Isselected=1");
                DataTable dt1 = new DataTable();
                dt1 = operation.GetTable4Command(CollegeName);
                //sb.Append("<div align='center' style='colour:#ffffff;'><font size='5px'><b>" + dt1.Rows[0]["CompanyName"] + "</b></font></div>");
                //sb.Append("<div align='center' style='colour:#ffffff;'>" + dt1.Rows[0]["Address"] + ""+" "+""+"Tel:"+""+dt1.Rows[0]["phonenumber"]+"</div>");
                //sb.Append("<div align='center' style='colour:#ffffff;'>" + dt1.Rows[0]["emailaddress"] + "</div>");
                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'></font><br/>
<font style='font-size:12.0pt; marin:0px;'><center>
  HOLY ANGEL EDUCATIONAL TRUST
<font style='font-size:12.0pt; font-family:cooper black; marin:0px;'><center>
  HOLY ANGEL HIGH SCHOOL
</center></font></Td>");
                sb.Append("<br><br>");
                sb.Append("<div style='margin-left:530px'>" + "Date:" + "" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                sb.Append("<br><br>");
                sb.Append("<div align='center' style='colour:#ffffff;'><font size='3px'><b>" + "TO WHOME SO EVER IT MAY CONCERN" + "</b></font></div>");
                sb.Append("<br><br><BR>");
                sb.Append("<div  style='colour:#ffffff;'>" + "Certified that Mast/Miss."+ ""+dt.Rows[0]["Name"]+"</div>");
                sb.Append("<div style='colour:#ffffff;'>" +"Studying in Std./Div:" + ""+dt.Rows[0]["Standatrd"]+""+" is a boanfied student of this school"+"</div>");
                sb.Append("<div style='colour:#ffffff;'>" + "during the year"+ ""+" "+""+dt1.Rows[0]["acadmicyear"]+"</div>");
                sb.Append("<br><br>");
                sb.Append("<div style='colour:#ffffff;'>" + "The fees for the year" + " " + dt1.Rows[0]["acadmicyear"] + " " +"is as follows."+ "</div>");
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:90%;'> <TR style='border:1px solid black;'>");





                sb.Append("</td></TR>");
                sb.Append("<br><br>");
                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount; z++)
                {


                    if (z == 4)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 5)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 6)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 7)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 8)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 9)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 10)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 11)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 12)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                    if (z == 13)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(dt.Columns[z].ColumnName);
                    }
                   
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i < columncount ; i++)
                    {
                        if (i == 4)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 5)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 6)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 7)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 8)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 9)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 10)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 11)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 12)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 13)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("<br><br><br><br>");
            sb.Append("<div style='colour:#ffffff;'>" + "Hence recommended for help" + "</div>");
            sb.Append("<br><br>");
            sb.Append("<br><br><br>");
            sb.Append("<div style='colour:#ffffff;margin-left:530px;'>" + "Authorized Signatory" + "</div>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;


            }

   
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }
}