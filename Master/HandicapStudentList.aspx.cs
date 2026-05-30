using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Text;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class Document_HandicapStudentList : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string ClassID, string Division, int Gender, Int32 code)
    {
      
List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "", condition = "", condition1 = "";
        DataTable dt = new DataTable();
        try
        {
            #region old
            //            if (BatchCode != "Select" && BatchCode != "0")
            //            {  
            //                if (BatchCode.ToLower() != "yyy")
            //                {
            //                    condition = " and a.batch_code = '" + BatchCode + "'";
            //                }
            //            }
            //            if (ClassID != "" && ClassID != "0")
            //            {
            //                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            //            }
            //            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            //            {
            //                condition += " and lower(a.division)='" + Division + "'";
            //            }
            //            if (Gender == 1)
            //            {
            //                condition1 += " and lower(d.Gender)='female'";
            //            }
            //            else if (Gender == 2)
            //            {
            //                condition1 += " and lower(d.Gender)='male'";
            //            }
            //            else
            //            {
            //                //condition += "";
            //            }
            //            if (Convert.ToInt32(Gender) == 1 || Convert.ToInt32(Gender) == 2)
            //            {
            //                sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.HandicapId,e.HandicapType,
            //a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date,e.HandicapType, Roman_Keyword 'class', isnull
            //(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
            //'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
            //convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
            //then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
            //else convert(varchar,Self_Moblie_Number) end 'contact',d.gender
            //from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d ,tblHandicap e
            //where a.Batch_Code=c.BatchCode and a.class_name=c.class_name and a.acadmic_year={1} and isnull(iscancelled,0)=0 and e.HandicapId=d.HandicapId and
            //a.division=c.division {0}  and convert(varchar, d.student_code)=a.applicant_type and a.acadmic_year=c.acadmic_year {2}
            //           order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            //            }
            //            if (Convert.ToInt32(Gender) == 3)
            //            {                
            //                sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.HandicapId,e.HandicapType,
            //a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
            //(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
            //'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
            //convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
            //then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
            //else convert(varchar,Self_Moblie_Number) end 'contact', e.HandicapType,d.gender
            //from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d, tblHandicap e
            //where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0  and a.acadmic_year=c.acadmic_year  and e.HandicapId=d.HandicapId and
            //a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} and a.acadmic_year=c.acadmic_year  
            //order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
            //            }
            //            DataTable dt = opration.GetTable4Command(sql);
            #endregion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            SqlConnection dsfds = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            SqlCommand heart = new SqlCommand("Arvind_GetHandicapStudentlistData", dsfds);
            dsfds.Open();
            heart.CommandType = CommandType.StoredProcedure;
            //heart.Parameters.AddWithValue("@batch_code", BatchCode);
            heart.Parameters.AddWithValue("@batch_code", BatchCodeList);
            heart.Parameters.AddWithValue("@class_name", ClassID);
            heart.Parameters.AddWithValue("@division", Division);
            heart.Parameters.AddWithValue("@Genderid", Gender);
            heart.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter kanagal = new SqlDataAdapter(heart);
            kanagal.Fill(dt);
            dsfds.Close();
            DataSet ds = new DataSet();
            ds = new Student_list();
            int cnt = 1;

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    //bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Name = Convert.ToString(row["s_name"]);
                    bussiness.strClass = Convert.ToString(row["Class"]) + '/' + Convert.ToString(row["Division"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Applicant_type"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.Gender = Convert.ToString(row["gender"]);
                    //bussiness.BranchName = Convert.ToString(row["res_address"]);
                    bussiness.Name1 = Convert.ToString(row["Mother_name"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["DOB"]);
                    bussiness.Author = Convert.ToString(row["HandicapType"]);
                    string sph = "", fph = "", mph = "", call = "";

                    if (row["Self_Mobile"] != null || row["Self_Mobile"] != "0")
                        if (Convert.ToString(row["Self_Mobile"]).Length > 9)
                            sph = Convert.ToString(row["Self_Mobile"]);
                    if (row["Father_Mobile"] != null || row["Father_Mobile"] != "0")
                        if (Convert.ToString(row["Father_Mobile"]).Length > 9)
                            fph = Convert.ToString(row["Father_Mobile"]);
                    if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
                        if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
                            mph = Convert.ToString(row["Mother_Mobile"]);

                    if (sph != "")
                        call = (sph).Trim();
                    else if (sph == "" && fph != "")
                        call = fph.Trim();
                    else if (fph == "" && mph != "" && sph == "")
                        call = mph.Trim();

                    bussiness.FatherMobile = call;
                    ilist.Add(bussiness);

                    DataRow dr1 = ds.Tables["Student_list"].NewRow();
                    dr1["Sr_No"] = cnt;
                    //dr1["Batch_Code"] = Convert.ToString(row["Batch_Code"]);
                    //dr1["Name"] = Convert.ToString(row["name"]);
                    dr1["Name"] = Convert.ToString(row["s_name"]);
                    dr1["Class"] = Convert.ToString(row["Class"]);
                    dr1["Div"] = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    dr1["Roll_No"] = Convert.ToInt32(row["roll_number"]);
                    dr1["GR_No"] = Convert.ToString(row["gr_number"]);
                    dr1["Standard"] = Convert.ToString(row["Class"]).ToUpper() + "/" + Convert.ToString(row["Division"]).ToUpper();
                    dr1["StudentCode"] = Convert.ToString(row["Applicant_type"]).ToUpper();
                   // dr1["Res_Address"] = Convert.ToString(row["res_address"]).ToUpperInvariant();
                    //dr1["ContactNo"] = call;Gender
                    dr1["Gender"] = Convert.ToString(row["gender"]);
                    dr1["Mother_name"] = Convert.ToString(row["Mother_name"]);
                    dr1["Birth_date"] = Convert.ToString(row["DOB"]);
                    dr1["Handicap"] = Convert.ToString(row["HandicapType"]).ToUpper();
                    ds.Tables["Student_list"].Rows.Add(dr1);
                    //dr1["res_address"]=Convert.ToString(row["res_address"]);

                    DataTable dts = ds.Tables[0];

                    HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "Name", "Standard", "Roll_No", "StudentCode", "Gender", "Handicap");

                    cnt++;
                }
            }
            HttpContext.Current.Session["StudentList1"] = ds;
        }
        catch (Exception)
        {

        }
        return ilist;
    }


   [WebMethod]
   public static void ViewFile()
   {
       try
       {
           Document_HandicapStudentList ssl = new Document_HandicapStudentList();
           OperationClass operation = new OperationClass();
           DataTable dt = (DataTable)HttpContext.Current.Session["StudentList"];
           ssl.createhtml1handi(dt, "GRRegister", "Handicap StudentList", 0);
       }
       catch (Exception m)
       {
           throw;
       }
   }


   public void createhtml1handi(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
   {
       try
       {
           OperationClass operation = new OperationClass();
           StringBuilder sb = new StringBuilder();
           string date = (string)HttpContext.Current.Session["date"];
           sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
           sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
           sb.Append("<BR><BR><BR>");
           Int32 columncount = dt.Columns.Count - MinusColumn;
           sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
           if (dt.Rows.Count <= 65536)
           {
               sb.Append("<TD colspan='" + dt.Columns.Count + "'>");

               string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
               string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

               sb.Append("<div align='center' style=' color:blue;width:900px; font-size:21px; font-weight:bold; font-family:algerian; '>" + SchoolName + "</div>");
               sb.Append("<div align='center' style='color:red;width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
               sb.Append("<div align='center' style='color:red;width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + date + "</font></div>");

               sb.Append("</td></TR><TR>");
               for (Int32 z = 0; z < columncount; z++)
               {

                   sb.Append("<Td align='center' style='font-weight:bold;'>");
                   sb.Append("<B>");

                   sb.Append(dt.Columns[z].ColumnName);
                   sb.Append("</B>");
                   sb.Append("</Td>");
               }
               sb.Append("</TR>");
               // Get DataTable Column's Row 
               foreach (DataRow row in dt.Rows)
               {
                   //Write in new row 
                   sb.Append("<TR>");
                   for (int i = 0; i <= columncount - 1; i++)
                   {
                       //if (i == 4)
                       //{
                       //    sb.Append("<Td align='right'>");
                       //    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                       //    sb.Append("</Td>");
                       //}
                       //else
                       //{
                       sb.Append("<Td align='left'>");
                       sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                       sb.Append("</Td>");
                       //}
                   }
                   sb.Append("</TR>");
               }
           }
           sb.Append("</Table>");
           sb.Append("</font>");

           if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
               Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

           FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
           FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
           if (ff.Exists)
               ff.Delete();
           if (ff1.Exists)
               ff1.Delete();

           //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
           StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
           StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
           sw.WriteLine(sb);
           sw.Close();

           sw1.WriteLine(sb);
           sw1.Close();
           sb = null;
       }
       catch (Exception m)
       {

       }
   }


}
