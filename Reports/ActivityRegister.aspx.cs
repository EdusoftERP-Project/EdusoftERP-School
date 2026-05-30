using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;
public partial class Reports_ActivityRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetActivity(string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";

            if (batchcode != "" && batchcode != "0" && batchcode.ToUpper() != "YYY")
                condition += "and e.batch_code='" + batchcode+"'";
          
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
                condition += "and e.class_name='" + ClassID+"'";

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
                condition += " and lower(e.division)='" + Division + "'";
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sqlattendance = (string.Format(@"select distinct convert(varchar,Student_Code) as code,b.Roll_Number as RN,roman_keyword+'/'+e.division 'STD',e.roll_number 'Roll No',
e.name+' '+e.father_name+' '+e.surname as Names,e.division,c.batchcode,d.class_name,b.gr_Number,b.activityid, CONVERT(varchar,b.Self_Moblie_Number) ContactNo from tblstudentmaster b,tblbatchmaster c,
tblclassmaster d ,tbladmissionfeemaster e where Convert(varchar,e.applicant_type) = b.student_code and e.batch_code=c.batchcode 
and e.class_name=d.class_name and d.division=e.division and c.Batch_for = d.class_name and e.applicant_type!='NEW' and isnull(b.activityid,'')!='' and e.acadmic_year={0} and e.batch_code in ({2}) {1} and isnull(e.iscancelled,0)=0
order by code asc
",  Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,BatchCodeList));
            DataTable dtadmission = operation.GetTable4Command(sqlattendance);
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Names", "STD", "Roll No", "activityid", "ContactNo");
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.Name = Convert.ToString(row["Names"]).ToUpper();
                    bussiness.strClass = Convert.ToString(row["STD"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["batchcode"]).ToUpper();
                    bussiness.ClassFor = Convert.ToString(row["class_name"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["gr_Number"]);
                    bussiness.ActivityID = Convert.ToString(row["activityid"]);
                    bussiness.AC = Convert.ToString(row["ContactNo"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception f)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string ViewFile(string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        Reports_ActivityRegister rea = new Reports_ActivityRegister();
        try
        {
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            rea.createhtmlActivity(dtview, "StudentSkillsReport", " Student Skills Report");
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

    [WebMethod]
    public static string ViewFile1(string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        Reports_ActivityRegister rea = new Reports_ActivityRegister();
        try
        {
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
        //    rea.createhtmlActivity(dtview, "activityRegister", "Activity Register");
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }



    public void createhtmlActivity(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            DataTable dtmain = new DataTable();
            int i = 0;

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");

            if (dt.Rows.Count <= 65536)
            {
                if (dt.Rows != null && dt.Rows.Count > 0)
                {
                    dtmain.Columns.AddRange(new DataColumn[]
                        {
                            //new DataColumn("Sr No"),new DataColumn("Student Code"),
                            //new DataColumn("Student Name"),new DataColumn("Roll No"),
                            //new DataColumn("Standard"),new DataColumn("Activity"),new DataColumn("ContactNo"),

                              new DataColumn("Sr No"),//new DataColumn("Student Code"),
                            new DataColumn("Student Name"), new DataColumn("Standard"),new DataColumn("Roll No"),
                           new DataColumn("Activity"),new DataColumn("ContactNo"),
                        });
                    foreach (DataRow rr in dt.Rows)
                    {
                        DataRow row = dtmain.NewRow();
                        i++;
                        row[0] = Convert.ToString(i);
                        string activity = "";
                        if (Convert.ToString(rr["activityid"]) != "")
                        {
                            var act = rr["activityid"];
                            row[0] = Convert.ToString(i);
                           // row[1] = rr["Code"];
                            row[1] = rr["Names"];
                            row[2] = rr["STD"]; 
                            row[3] = rr["Roll No"];
                            
                            row[4] = "";
                            row[5] = rr["ContactNo"];
                            string strResult = "";
                            string acti = Convert.ToString(act);

                            // string[] word = activity.Split(',');
                            string[] id = acti.Split(',');

                            for (int j = 0; j < id.Length; j++)
                            {
                                if (id[j] == "1")
                                {
                                    strResult = "Singing";
                                }
                                else if (id[j] == "2")
                                {
                                    strResult = "Dance";
                                }
                                else if (id[j] == "3")
                                {
                                    strResult = "Media";
                                }
                                else if (id[j] == "4")
                                {
                                    strResult = "Debets";
                                }
                                else if (id[j] == "5")
                                {
                                    strResult = "Sports";
                                }
                                else if (id[j] == "6")
                                {
                                    strResult = "Drawing";
                                }
                                else if (id[j] == "7")
                                {
                                    strResult = "Poetry";
                                }
                                else if (id[j] == "8")
                                {
                                    strResult = "Others";
                                }
                                if (activity != "")
                                {
                                    activity = activity + "," + strResult;
                                    row[4] = activity;
                                }
                                else
                                {
                                    activity = strResult;
                                    row[4] = activity;
                                }
                            }
                            dtmain.Rows.Add(row);
                        }
                    }
                    sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

                    sb.Append("<TD colspan='" + dtmain.Columns.Count + "'>");
                    OperationClass operation = new OperationClass();
                    string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                    sb.Append("<div align='center' style='width:800px;'><font size='4px'>" + SchoolName + "</font></div>");
                    sb.Append("<div align='center' style='width:800px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                    sb.Append("</td></TR><TR>");
                    //for (Int32 z = 0; z < dtmain.Columns.Count; z++)
                    //{
                    //    sb.Append("<Td align='center'>");
                    //    sb.Append("<B>");
                    //    sb.Append(dtmain.Columns[z].ColumnName);
                    //    sb.Append("</B>");
                    //    sb.Append("</Td>");
                    //}
                    sb.Append("<Td align='center'><B>  Sr No </B></Td>");
                    sb.Append("<Td align='center'><B>  Student Name </B></Td>");
                    sb.Append("<Td align='center'><B>	Standard/Div   </B></Td>");
                    sb.Append("<Td align='center'><B>Roll No   </B></Td>");
                    sb.Append("<Td align='center'><B>  Activity </B></Td>");
                    sb.Append("<Td align='center'><B> Contact No  </B></Td>");

                    sb.Append("</TR>");
                    foreach (DataRow row in dtmain.Rows)
                    {
                        sb.Append("<TR>");
                        for (int iii = 0; iii < dtmain.Columns.Count; iii++)
                        {
                            //if (iii == 5)
                            //    sb.Append("<Td align='left'>");
                            //else
                                sb.Append("<Td align='left'>");

                            sb.Append(row[iii].ToString() == "" ? "-" : row[iii].ToString());
                            sb.Append("</Td>");
                        }
                        sb.Append("</TR>");
                    }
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
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".xls", false);
            sw.WriteLine(sb);
            sw.Close();
            //sb = null;

            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {
        }
    }


}
