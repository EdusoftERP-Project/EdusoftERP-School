using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Text;
using System.IO;
public partial class Document_GenerationInformation : System.Web.UI.Page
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
    public static List<BusinessEntities> studentlist(string Batch, string standard, string division, string student)
    {
        string condition = "";

        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (Batch != "" && Batch != "Select" && Batch != "YYY")
            {
                condition += "and a.batch_code='" + Batch.Trim() + "'";
            }

            if (standard != "" && standard != "Select")
            {
                condition += "and a.Class_name='" + standard.Trim() + "'";
            }

            if (division != "" && division != "Select")
            {
                condition += "and a.Division='" + division.Trim() + "'";
            }

            if (student != "" && student != "YYY")
            {
                condition += "and a.Applicant_type='" + student.Trim() + "'";
            }

            string display = string.Format(@"select a.ID 'Sr No', b.Gr_Number 'G.R. Number',convert(varchar,b.Birth_date,103)'Date Of Birth',convert(varchar,a.Admission_Date,103)'Date Of Admission' ,(b.Caste + '  ' + b.Sub_Caste)'Caste with sub-caste' ,b.AadharCard 'Aadhar Card No',b.Height,b.Weight,(a.Surname + ' ' + a.Name + ' ' + a.Father_Name)as 'Full Name Begining with Surname',upper(b.Mother_Name) 'Mother Name',upper(b.Res_Address) 'Home Address',
upper(b.Father_Occupation +'  ' + b.Father_Office_Address)'Occupation Of Father and Address'  ,upper(b.Mother_Occupation + '  '  +b.Mother_Office_Address)'Occupation Of Mother and Address',b.Self_Moblie_Number 'Telephone No'
from tbladmissionfeemaster a,tblstudentmaster b,tblcompanymaster c where convert(varchar,b.Student_Code)=a.Applicant_type and a.Acadmic_Year=c.companycode 
and a.Acadmic_Year={0}  {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dt = op.GetTable4Command(display);


            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.grades = Convert.ToString(dr["G.R. Number"]);
                    business.Friday = Convert.ToString(dr["Date Of Birth"]);
                    business.FirstUnitMax = Convert.ToString(dr["Date Of Admission"]);
                    if (Convert.ToString(dr["Caste with sub-caste"]) != "/")
                    {
                        business.FirstUnitMin = Convert.ToString(dr["Caste with sub-caste"]);
                    }
                    else
                    {
                        business.FirstUnitMin = "";
                    }
                    business.FormNumber = Convert.ToString(dr["Aadhar Card No"]);
                    business.FirstSemMarks = Convert.ToString(dr["Height"]);
                    business.FirstSemesterMin = Convert.ToString(dr["Weight"]);
                    business.FirstSemesterMax = Convert.ToString(dr["Full Name Begining with Surname"]);
                    business.NoteBookName = Convert.ToString(dr["Mother Name"]);
                    business.NoteBook_quantity = Convert.ToString(dr["Home Address"]);
                    if (Convert.ToString(dr["Occupation Of Father and Address"]) != "" && Convert.ToString(dr["Occupation Of Father and Address"]) != "/")
                    {
                        business.NotebookRate = Convert.ToString(dr["Occupation Of Father and Address"]);
                    }
                    else if (Convert.ToString(dr["Occupation Of Mother and Address"]) != "" && Convert.ToString(dr["Occupation Of Mother and Address"]) != "/")
                    {
                        business.NotebookRate = Convert.ToString(dr["Occupation Of Mother and Address"]);
                    }

                    else
                    {
                        business.NotebookRate = "_";
                    }
                    business.AC = Convert.ToString(dr["Telephone No"]);
                    ilist.Add(business);

                }
            }
            HttpContext.Current.Session["Generalinformation"] = dt;

        }
        catch (Exception)
        {
        }

        return ilist;
    }

    [WebMethod]
    public static string viewfile(string standard,string division)
    {
        try
        {
            DataTable dtt = (DataTable)HttpContext.Current.Session["Generalinformation"];

            viewdetails p = new viewdetails();
            p.displayreport(dtt, "GenerationInformation", "General Information", 0, standard,division);
        }
        catch (Exception)
        {
        }

        return "success";
    }

    class viewdetails
    {
        public void displayreport(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, string standard, string division)
        {
            try
            {
                StringBuilder st = new StringBuilder();

                Int32 columncount = dt.Columns.Count - MinusColumn;
                st.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                st.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");

                if (dt.Rows.Count <= 65536)
                {
                    int m = 17;
                    int ma = 1;
                    st.Append("<TD colspan='" + dt.Columns.Count + "'>");
                    OperationClass operation = new OperationClass();
                    st.Append("<style type='text/css'>");
                    st.Append(".page-break  { page-break-inside: avoid; page-break-before: auto;page-break-after: auto;}");
                    st.Append("</style>");
                    string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                    string address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                    string acadmicyear = operation.ExecuteScalar4Command("select acadmicyear from tblcompanymaster where Isselected=1");

                    st.Append("<div align='center' style='color:blue;font-weight:bold;font-family:algerian;'><font size='6px'>" + SchoolName + "</font></div>");
                    st.Append("<div align='center' style='color:red;font-family:algerian;'><font size='4px'>" + address + "</font></div>");
                    st.Append("<div align='center' style='font-family:algerian;'><font size='4px'><U>" + "General Information Of Students" + "</U></font></div>");

                    st.Append("<table border='0'>");
                    st.Append("<tr><td style='font-weight:bold;width:800px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Acadmic Year: " + acadmicyear + "</td>");
                    if (standard != "Select")
                    {
                        st.Append(" <td align='right' style='font-weight:bold;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Standard:" + standard + "/" + division + "</td>");

                    }
                    else
                    {
                        st.Append("<td><align='right' style='font-weight:bold;'>Standard:" + " ALL" + "</td>");
                    }
                    st.Append("</tr></table>");


                    st.Append("</td></TR><TR>");

                    for (Int32 z = 0; z < columncount; z++)
                    {
                        if (dt.Columns[z].ColumnName == "")
                        {
                        }
                        if (dt.Columns[z].ColumnName == "Sr No" || dt.Columns[z].ColumnName == "G.R. Number" || dt.Columns[z].ColumnName == "Date Of Birth" || dt.Columns[z].ColumnName == "Date Of Admission" || dt.Columns[z].ColumnName == "Caste with sub-caste" || dt.Columns[z].ColumnName == "Aadhar Card No" || dt.Columns[z].ColumnName == "Height" || dt.Columns[z].ColumnName == "Weight" || dt.Columns[z].ColumnName == "Mother Name" || dt.Columns[z].ColumnName == "Telephone No")
                        {
                            st.Append("<Td align='center' style='font-weight:bold;width:5%;'>");
                        }
                        else
                        {

                            st.Append("<Td align='center' style='font-weight:bold;width:30%;'>");
                        }
                        st.Append("<B>");

                        st.Append(dt.Columns[z].ColumnName);
                        st.Append("</B>");
                        st.Append("</Td>");
                    }


                    int count = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        //st.Append("<TR style='page-break-inside:avoid; page-break-after:auto'>");

                        st.Append("<TR class='page-break' align='center'>");
                        for (int i = 0; i <= columncount - 1; i++)
                        {
                            st.Append("<Td class='page-break' align='center'>");
                            if (i == 0)
                            {
                                st.Append(count++);
                            }
                            else
                            {
                                st.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            }
                            st.Append("</Td>");
                        }

                        st.Append("</TR>");

                    }
                }


                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
                if (ff.Exists)
                    ff.Delete();
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(st);
                sw.Close();

                sw1.WriteLine(st);
                sw1.Close();
                st = null;
            }

            catch (Exception)
            {

            }

   
 
}

        }
    }
  
