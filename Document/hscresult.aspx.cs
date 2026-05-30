using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;

public partial class Document_hscresult : System.Web.UI.Page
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
    public static List<BusinessEntities> getstandard(string section)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Class_Name from tblclassmaster where batchcode='{0}' and acadmic_year={1} and class_name like '12%'", section, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    //business.Class = Convert.ToInt32(rows["class_id"]);
                    //business.Division = Convert.ToString(rows["division"]).ToUpper();
                    //business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
    public static List<BusinessEntities> GetDivision(string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where Class_Name='{0}' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
    public static List<BusinessEntities> GetResult(string Standard)
    {
        OperationClass opra = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string Statement = "", P = "", F = "", A = "", T = "";
        DataTable dtadmin = new DataTable();
        DataTable dtResult = new DataTable();
        DataTable dtmain = new DataTable();
        string cnts = "";
        int Tpass = 0;

        try
        {
            Statement = string.Format(@"Select distinct Division from tblHSCStudentEntry where Acadmic_year={0} and class_name='{1}'", HttpContext.Current.Session["Year"], Standard);
            DataTable dt = opra.GetTable4Command(Statement);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string selectStatement = string.Format(@"Select Division,
(Select Count(*) from  tblHSCStudentEntry where Remark='P' and Division='{0}' and Acadmic_year='{1}')'Pass',
(Select Count(*) from  tblHSCStudentEntry where Remark='F' and Division='{0}' and Acadmic_year='{1}')'Fail',
(Select Count(*) from  tblHSCStudentEntry where Remark='A' and Division='{0}' and Acadmic_year='{1}')'Ab',
(select COUNT(*) from tblHSCStudentEntry where Division='{0}' and Acadmic_year='{1}') 'Total',
(select COUNT(*) FROM tblHSCStudentEntry where Acadmic_year='{1}' ) 'TOtalS'
from tblHSCStudentEntry where Division='{0}' and Acadmic_year='{1}' group by division",
dt.Rows[i]["Division"], HttpContext.Current.Session["Year"]);

                    dtResult = opra.GetTable4Command(selectStatement);
                    dtmain.Merge(dtResult);

                }
            }
            Int32 tot1 = 0;




            if (dtmain.Rows.Count > 0)
            {
                for (int i = 0; i < dtmain.Rows.Count; i++)
                {
                    tot1 += Convert.ToInt32(dtmain.Rows[i]["Pass"]);
                }
            }

            if (dtmain.Rows.Count > 0)
            {
                BusinessEntities buss = new BusinessEntities();
                foreach (DataRow row in dtmain.Rows)
                {

                    string per = ""; string sign = ""; string TOT = "";
                  
                    buss.Paper1 = Convert.ToString(row["Division"]);
                    buss.Paper1T = Convert.ToInt32(row["Total"]);

                    buss.Paper1P = Convert.ToInt32(row["Pass"]);
                    buss.Paper1F = Convert.ToInt32(row["Fail"]);
                    buss.Paper1A = Convert.ToInt32(row["Ab"]);

                    buss.Paper3A = Convert.ToInt32(row["Total"]);

                    //buss.Paper3 = tot1;
                    buss.Grade4 = per;
                    buss.TotalCheque = sign;
                    buss.Paper3P = tot1;
                  
                    ilist.Add(buss);
                }
                buss.YY = Standard;
            }
            HttpContext.Current.Session["dtddd"] = Standard;
            HttpContext.Current.Session["dt"] = dtmain;
        }
        catch (Exception acc)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string CreateCategorywiseinHtml(string Division)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["dt"];
            string dta11 = (string)HttpContext.Current.Session["dtddd"];
            
            // operation.createBoardResultinHtml(dta, "BoardResult");
            createBoardResultinHtml(dta, "HSCResult", dta11);



        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static void createBoardResultinHtml(DataTable dt, string FileName,string standard)
    {
        try
        {
            Int32 i = 0;

            Int32 MRP = 0, MRA = 0, MRF = 0, MRT = 0, HNP = 0, HNA = 0, HNF = 0, HNT = 0,
                ENP = 01, ENA = 01, ENF = 01, ENT = 01;

            OperationClass operation = new OperationClass();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            int column = dt.Columns.Count;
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


            

            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            string Acadmic = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where isselected=1"));
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfiler = dvV.ToTable(true, "Category", "Total_A");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");

            sb.Append(@" .app-pagefooter  {  margin: 20px 20px 0 20px; padding-left: 18cm; font-size: 90%; 
    font-weight: bold; font-size: 15px; text-align: right; bottom: 0; margin-bottom: 0px; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            //   sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append(@"<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
<span style='font-size:15.5pt;font-weight:bold;'>" + name + "<span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>" + address + "</span></span></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>H.S.C MARCH (" + Convert.ToString(Acadmic) + ") DIV WISE RESULT</font></center>");
            sb.Append("<div>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

               sb.Append("<tr>");
              sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>SrNo</td>");
             sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>Std<br>Div</td>");
             sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>Total<br>Student</td>");
             sb.Append("<td  colspan='4' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>Division(  )</td>");
             sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>Total <br>Pass</td>");
             sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>Per <br>%</td>");
             sb.Append("<td rowspan='2' align='center' style='font-weight: bold;width:10%;' class='righttopborder'>Sign</td>");
             sb.Append("</tr>");
    
   sb.Append("<tr>");
             sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>P</td>");
              sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>F</td>");
              sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>A</td>");
              sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>T</td>");
    sb.Append("</tr>") ;
    



            sb.Append("<tr>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>1</td>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + standard + "</td>");
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[0]["Total"]) + "</td>");
            var n = 2;
            var z = 1;
            Int32 sds = 0, dsds = 0;
            //for (var k = 0; k < n; k++)
            //{
               
                sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[0]["Pass"]) + "</td>");
                sds += Convert.ToInt32(Convert.ToString(dt.Rows[0]["Pass"]));
                sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[0]["Fail"]) + "</td>");
                sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[0]["Ab"]) + "</td>");
                sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + Convert.ToString(dt.Rows[0]["Total"]) + "</td>");
                dsds += Convert.ToInt32(Convert.ToString(dt.Rows[0]["Total"]));

                //if (z == 1)
                //{
                    sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + sds + "</td>");
                    Int32 finalper = 0;
                    finalper = sds / dsds;
                    Int32 percenterahe = 0;
                    int percentComplete = (int)Math.Round((double)(100 * sds) / dsds);
                    percenterahe = finalper * 100;


                    sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'>" + percentComplete + "</td>");

            //    }
            //}
            sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'></td>");
            sb.Append("</tr>");

            //for (var z = 0; z < msg.d.length; z++)
            //{



            //    sb.Append("<tr>");
            //    if (z == 0)
            //    {
            //        sb.Append("<td align='center' style=' width:2.5%;' class='righttopborder'></td>");


            //        //tds += "<td style='width:5%;'align='center'>1</td>";
            //        //tds += "<td style='width:5%;'align='center'>TENTH</td>";
            //        //tds += "<td style='width:5%;'align='center' >";
            //        //tds += msg.d[z].Paper1T;       // Totalstudent
            //        //tds += "</td>";
            //    }


            //    for (var i = 0; i < n; i++)
            //    {

            //        switch (i)
            //        {


            //            case 1:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper1P;

            //                totalsp += msg.d[z].Paper1P;
            //                // Pass
            //                tds += "</td>";
            //                break;
            //            case 2:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper1F; //p
            //                tds += "</td>";
            //                break;
            //            case 3:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper1A;      //
            //                tds += "</td>";
            //                break;
            //            case 4:
            //                tds += "<td style='width:5%;'align='center' >";
            //                tds += msg.d[z].Paper3A;
            //                totalsp11 += msg.d[z].Paper3A;    // Division total
            //                tds += "</td>";
            //                break;


            //        }
            //    }
            //    if (z == 1)
            //    {
            //        tds += "<td style='width:5%;'align='center' >";
            //        tds += totalsp;     //
            //        tds += "</td>";
            //        var firnalpercentage = 0;
            //        firnalpercentage = (totalsp / totalsp11) * 100;

            //        tds += "<td style='width:5%;'align='center' >";
            //        tds += firnalpercentage.toFixed(2);     //
            //        tds += "</td>";
            //        tds += "<td style='width:5%;'align='center' >";
            //        tds += "";     //
            //        tds += "</td>";
            //    }







            //for (int v = 0; v < dt.Rows.Count; v++)
            //{
            //    sb.Append("<tr>");

            //    sb.Append("</tr>");

            //}

            sb.Append("</table>");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append(@"<p><h1><span style='padding-left: 40px; font-weight: bold; font-size: 90%;font-size: 15px;'><b>SUPERVISER</b> <span class='app-pagefooter' style='display: inline-block'>
                PRINCIPAL </span></span></h1></p>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception es)
        {

        }
    }
}