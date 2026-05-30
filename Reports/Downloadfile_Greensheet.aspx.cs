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
using System.Text;
public partial class Key_Downloadfile : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        OperationClass ocBID=new OperationClass();
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        if (dt.Rows.Count > 0)
        {
            string sqlGetPBatchID = string.Format(@"select batch_ID from tblclassmaster
                    where class in(3,4,5,6) and acadmic_year={0}", Convert.ToString(HttpContext.Current.Session["Year"]));
            string pid = ocBID.ExecuteScalar4Command(sqlGetPBatchID);
            string sqlGetSBatchID = string.Format(@"select batch_ID from tblclassmaster
                    where class in(7,8,9,10,11,12) and acadmic_year={0}", Convert.ToString(HttpContext.Current.Session["Year"]));
            string sid = ocBID.ExecuteScalar4Command(sqlGetSBatchID);
                string bid = Convert.ToString(Request.QueryString["batchid"]);
            if (bid == pid)
            {
                createhtmlgreensheet_primary(dt, Convert.ToString(Request.QueryString["semester"]), Convert.ToString(Request.QueryString["batchid"]));
            }
            else if (bid == sid)
            {
                createhtmlgreensheet_secondary(dt, Convert.ToString(Request.QueryString["semester"]), Convert.ToString(Request.QueryString["batchid"]));
            }
            else
            {                
            }
        }
    }
    //green sheet
    public void createhtmlgreensheet(DataTable dt, string semester, string BatchId)
    {
        OperationClass operation = new OperationClass();
        string HearderName = "GREEN SHEET";
        string Address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where companycode={0}", Session["Year"].ToString()));
        HttpContext context = HttpContext.Current;
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";
        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.Write("<BR>");
        //Sets the table border, cell spacing, border color, font of the text, background, 
        //foreground, font height 

        // Check not to increase number of records more than 65k according to excel,03 
        if (dt.Rows.Count <= 65536)
        {
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:16.0pt; font-family:algerian;'>UNIVERSITY OF MUMBAI</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:15.0pt; font-family:algerian;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>(Affiliated to University of Mumbai)</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>________________________________________________________________________________________________</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:8.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'>" + HearderName + "</font></div>");
            string strsemster = "";
            switch (semester)
            {
                case "1":
                    strsemster = "FIRST";
                    break;
                case "2":
                    strsemster = "SECOND";
                    break;             
            }
            context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> " + strsemster + " SEMESTER " + Convert.ToString(dt.Rows[0]["Batch_for"]).ToUpper() + "       ACADMIC YEAR " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</font></div>");
            // context.Response.Write("</td></TR><TR>");
            // Get DataTable Column's Header 
            //foreach (DataColumn column in dt.Columns)
            //first column
            context.Response.Write("<font style='font-size:6.0pt; font-family:Calibri;'>");

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:8.0pt; font-family:Calibri; background:white;'> <TR>");

            context.Response.Write("<Td align='center' rowspan='2' >");
            context.Response.Write("<B>");
            context.Response.Write("NO");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");

            //second column
            context.Response.Write("<Td rowspan='2' align=center style='width:45%;'>");
            context.Response.Write("<B>");
            context.Response.Write("NAME OF CANDIDATE");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");

            DataTable dtsubject = operation.GetTable4Command(string.Format(@"select distinct subjectcode,title from tblcoursemaster where batch_id={0} and 
semester={1} and acadmic_year={2}", BatchId, semester, Convert.ToString(HttpContext.Current.Session["Year"])));
            if (dtsubject.Rows.Count > 0)
                foreach (DataRow rr in dtsubject.Rows)
                {
                    context.Response.Write("<Td colspan='13' style='word-break:break-all;' align='center' >");
                    //Get column headers  and make it as bold in excel columns 
                    context.Response.Write("<B>");
                    context.Response.Write(Convert.ToString(rr["subjectcode"]) + "<br> " + Convert.ToString(rr["title"]).ToUpper().Trim());
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }

            //credit earned column here
            for (int t = 0; t < 5; t++)
            {
                context.Response.Write("<Td align=center rowspan=2>");
                //Get column headers  and make it as bold in excel columns 
                context.Response.Write("<B>");
                switch (t)
                {
                    case 0:
                        context.Response.Write("&nbsp;G<br>R<br>A<br>D<br>E");
                        break;
                    case 1:
                        context.Response.Write("REMARK");
                        break;
                }
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                // context.Response.Write("</Td>");
            }
            if (semester == "2")
            {
                context.Response.Write("<Td colspan='3' align='center'>");
                context.Response.Write("IInd SEMESTER");
                context.Response.Write("</Td>");
            }
            context.Response.Write("</TR>");

            //second header
            context.Response.Write("<TR>");
            DataView dvV = null;
            //FILTER FOR MAXMARKS
            foreach (DataRow r in dtsubject.Rows)
            {
                dvV = new DataView(dt, "subjecttitle='" + Convert.ToString(dtsubject.Rows[0]["subjectCode"]) + "' and Exam8DayObservMax<>'' and Exam9OralWorkMax<>'' and Exam10PractExeperienceMax<>'' and Exam12ProjectMax<>'' and Exam13TxtOpenBkMax<>'' and Exam14HmClswrkMax<>'' and Exam15OthersMax<>'' and Exam16TheoryMax<>'' and Exam17OralPracMax<>''", "", DataViewRowState.CurrentRows);
                DataTable dtt = dvV.ToTable(true, "subjectcode", "Exam8DayObservMax", "Exam9OralWorkMax", "Exam10PractExeperienceMax",
                        "Exam12ProjectMax", "Exam13TxtOpenBkMax", "Exam14HmClswrkMax", "Exam15OthersMax", "Exam16TheoryMax", "Exam17OralPracMax");
                for (var z = 0; z < dtt.Rows.Count; z++)
                {
                    for (int i = 0; i < 13; i++)
                    {
                        //Write in new column 
                        context.Response.Write("<Td align='center'>");
                        //Get column headers  and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        #region switch
                        switch (i)
                        {
                            case 0:
                                context.Response.Write("Day to Day Observation<br><br>&nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"]) + " )&nbsp; ");
                                break;
                            case 1:
                                context.Response.Write("Oral Work<br><br> &nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"]) + " )&nbsp; ");
                                break;
                            case 2:
                                context.Response.Write("Pract Experience<br><br>&nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"]) + " )&nbsp; ");
                                break;
                            case 3:
                                context.Response.Write("Project<br><br> &nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"]) + " )&nbsp; ");
                                break;
                            case 4:
                                context.Response.Write("Test Open Book<br> <br>&nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"]) + " )&nbsp; ");
                                break;
                            case 5:
                                context.Response.Write("Home Class Work<br><br> &nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"]) + " )&nbsp; ");
                                break;
                            case 6:
                                context.Response.Write("Others<br> <br>&nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]) + " )&nbsp; ");
                                break;
                            case 7:
                                Int32 totA = 0;
                                totA = Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]));
                                context.Response.Write("Total(A)<br><br> &nbsp;" + totA + "&nbsp;");
                                break;
                            case 8:
                                context.Response.Write("Theory<br><br> &nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"]) + " )&nbsp; ");
                                break;
                            case 9:
                                context.Response.Write("Oral Practical<br><br> &nbsp;( " + Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]) + " )&nbsp; ");
                                break;
                            case 10:
                                Int32 totB = 0;
                                totB = Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"])) +
                                Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]));
                                context.Response.Write("TOTAL(B)<br><br>&nbsp;" + totB + "&nbsp;");
                                break;
                            case 11:
                                Int32 Tmarks = Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam15OthersMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"])) +
    Convert.ToInt32(Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]) == "" ? "0" : Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]) == "na" ? "0" : Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]));
                                context.Response.Write("TOTAL<br> <br>" + Tmarks + "&nbsp;&nbsp;");
                                break;
                            case 12:
                                context.Response.Write("&nbsp;G&nbsp;<br>R<br>A<br>D<br>E");
                                break;
                        }
                        #endregion

                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                }
            }

            context.Response.Write("</TR>");
            //select grade master
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrademaster");

            // Get DataTable Column's Row 
            DataTable dtfiler = dvV.ToTable(true, "student_code", "name");
            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                //start tr here
                context.Response.Write("<TR>");
                //second header
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y][0].ToString());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                //second column
                context.Response.Write("<Td>");
                context.Response.Write(dtfiler.Rows[y][1].ToString());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                try
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    Int32 aa = Convert.ToInt32(dtfiler.Rows[y][0]);
                    for (var z = 0; z < dvdetails.ToTable().Rows.Count; z++)
                    {
                        string grade = "";
                        decimal maxtotal = 0, maxoutofmarks = 0;
                        string Remarks = "PASS"; Int32 failCount = 0; grade = "";
                        decimal total = 0, totalA = 0, totalB = 0, outofmarks = 0, GP = 0;
                       // decimal SGPA = 0;
                        for (var p = 0; p < dtsubject.Rows.Count; p++)
                        {
                            DataView dv = new DataView(dvdetails.ToTable(), "subjectcode='" + Convert.ToString(dtsubject.Rows[p]["subjectcode"]) + "'", "", DataViewRowState.CurrentRows);
                            DataTable dtnew = dv.ToTable(true);
                            if (dtnew != null && dtnew.Rows.Count > 0)
                            {
                                for (int x = 0; x < dtnew.Rows.Count; x++)
                                {
                                    total = 0; outofmarks = 0; GP = 0;
                                    for (int i = 0; i < 13; i++)
                                    {
                                        if (x == 0)
                                        {
                                            context.Response.Write("<Td align='center'>");
                                            #region if
                                            if (i == 0)
                                            {
                                                context.Response.Write(dtnew.Rows[x]["Exam8DayObserv"].ToString().ToUpper());
                                                if (dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() != "a")
                                                {
                                                    if (Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObserv"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam8DayObserv"].ToString())
                                                    < Convert.ToDecimal(dtnew.Rows[x]["Exam12ProjectMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObservMin"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam8DayObservMin"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObservMin"].ToString().ToLower() == "na" ? "0" :
                                                    dtnew.Rows[x]["Exam8DayObservMin"].ToString()))
                                                        failCount += 1;
                                                }
                                                else
                                                    failCount += 1;
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObservMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObservMax"].ToString() == "null" ? "0" :
                                                              dtnew.Rows[x]["Exam8DayObservMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObservMax"].ToString().ToLower() == "na" ? "0" :
                                                                                                   dtnew.Rows[x]["Exam8DayObservMax"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObserv"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString() == "null" ? "0" :
                                                 dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" :
                                                 dtnew.Rows[x]["Exam8DayObserv"].ToString());
                                                totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObserv"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString() == "null" ? "0" :
                                               dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" :
                                               dtnew.Rows[x]["Exam8DayObserv"].ToString());
                                            }
                                            else if (i == 1)
                                            {
                                                context.Response.Write(dtnew.Rows[x]["Exam9OralWork"].ToString().ToUpper());
                                                if (dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() != "a")
                                                {
                                                    if (Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWork"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam9OralWork"].ToString())
                                                        < Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWorkMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWorkMin"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam9OralWorkMin"].ToString()))
                                                        failCount += 1;
                                                }
                                                else
                                                    failCount += 1;
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWorkMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWorkMax"].ToString() == "null" ? "0" :
                                                     dtnew.Rows[x]["Exam9OralWorkMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam9OralWorkMax"].ToString().ToLower() == "na" ? "0" :
                                                                                                dtnew.Rows[x]["Exam9OralWorkMax"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWork"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString() == "null" ? "0" :
                                                    dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" :
                                                    dtnew.Rows[x]["Exam9OralWork"].ToString());
                                                totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWork"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString() == "null" ? "0" :
                                            dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" :
                                            dtnew.Rows[x]["Exam9OralWork"].ToString());
                                                //}
                                            }
                                            else if (i == 2)
                                            {
                                                if (dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() != "na")
                                                {
                                                    context.Response.Write(dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToUpper());
                                                    if (dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() != "a")
                                                    {
                                                        if (Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "null" ? "0" :
                                                           dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" :
                                                           dtnew.Rows[x]["Exam10PractExeperience"].ToString())
                                                       < Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperienceMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperienceMin"].ToString() == "null" ? "0" :
                                                           dtnew.Rows[x]["Exam10PractExeperienceMin"].ToString()))
                                                            failCount += 1;
                                                    }
                                                    else
                                                        failCount += 1;
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString() == "null" ? "0" :
                                                                  dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString().ToLower() == "na" ? "0" :
                                                                                       dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "null" ? "0" :
                                                     dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" :
                                                     dtnew.Rows[x]["Exam10PractExeperience"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "null" ? "0" :
                                                 dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" :
                                                 dtnew.Rows[x]["Exam10PractExeperience"].ToString());
                                                }
                                            }
                                            if (i == 3)
                                            {
                                                context.Response.Write(dtnew.Rows[x]["Exam12Project"].ToString().ToUpper());
                                                if (dtnew.Rows[x]["Exam12Project"].ToString().ToLower() != "a")
                                                {
                                                    if (Convert.ToDecimal(dtnew.Rows[x]["Exam12Project"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString() == "null" ? "0" :
                                                       dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "na" ? "0" :
                                                       dtnew.Rows[x]["Exam12Project"].ToString())
                                                   < Convert.ToDecimal(dtnew.Rows[x]["Exam12ProjectMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12ProjectMin"].ToString() == "null" ? "0" :
                                                       dtnew.Rows[x]["Exam12ProjectMin"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12ProjectMin"].ToString().ToLower() == "na" ? "0" :
                                                   dtnew.Rows[x]["Exam12ProjectMin"].ToString()))
                                                        failCount += 1;
                                                }
                                                else
                                                    failCount += 1;
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam12ProjectMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12ProjectMax"].ToString() == "null" ? "0" :
                                                              dtnew.Rows[x]["Exam12ProjectMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12ProjectMax"].ToString().ToLower() == "na" ? "0" :

                                                                                    dtnew.Rows[x]["Exam12ProjectMax"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["Exam12Project"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString() == "null" ? "0" :
                                                 dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "na" ? "0" :
                                                 dtnew.Rows[x]["Exam12Project"].ToString());
                                                totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam12Project"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString() == "null" ? "0" :
                                                dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "na" ? "0" :
                                                dtnew.Rows[x]["Exam12Project"].ToString());
                                                //}
                                            }
                                            else if (i == 4)
                                            {
                                                context.Response.Write(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToUpper());
                                                if (dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() != "a")
                                                {
                                                    if (Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "null" ? "0" :
        dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString())
        < Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBkMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMin"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMin"].ToString()))
                                                        failCount += 1;
                                                }
                                                else
                                                    failCount += 1;
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString() == "null" ? "0" :
                                                           dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "null" ? "0" :
                                                    dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" :
                                                    dtnew.Rows[x]["Exam13TxtOpenBk"].ToString());
                                                totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "null" ? "0" :
                                                dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" :
                                                dtnew.Rows[x]["Exam13TxtOpenBk"].ToString());
                                                //}
                                            }
                                            else if (i == 5)
                                            {
                                                if (dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() != "na")
                                                {
                                                    context.Response.Write(dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToUpper());
                                                    if (dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() != "a")
                                                    {
                                                        if (Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "null" ? "0" :
                                                         dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" :
                                                         dtnew.Rows[x]["Exam14HmClswrk"].ToString())
                                                      < Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrkMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrkMin"].ToString() == "null" ? "0" :
                                                         dtnew.Rows[x]["Exam14HmClswrkMin"].ToString()))
                                                            failCount += 1;
                                                    }
                                                    else
                                                        failCount += 1;
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrkMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrkMax"].ToString() == "null" ? "0" :
                                                                 dtnew.Rows[x]["Exam14HmClswrkMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam14HmClswrkMax"].ToString().ToLower() == "na" ? "0" :
                                                                                              dtnew.Rows[x]["Exam14HmClswrkMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "null" ? "0" :
                                                     dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" :
                                                     dtnew.Rows[x]["Exam14HmClswrk"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "null" ? "0" :
                                                    dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" :
                                                    dtnew.Rows[x]["Exam14HmClswrk"].ToString());
                                                }
                                            }
                                            else if (i == 6)
                                            {
                                                context.Response.Write(dtnew.Rows[x]["Exam15Others"].ToString().ToUpper());
                                                if (dtnew.Rows[x]["Exam15Others"].ToString().ToLower() != "a")
                                                {
                                                    if (Convert.ToDecimal(dtnew.Rows[x]["Exam15Others"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString() == "null" ? "0" :
                                                      dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "na" ? "0" :
                                                      dtnew.Rows[x]["Exam15Others"].ToString())
                                                   < Convert.ToDecimal(dtnew.Rows[x]["Exam12ProjectMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15OthersMin"].ToString() == "null" ? "0" :
                                                      dtnew.Rows[x]["Exam15OthersMin"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15OthersMin"].ToString().ToLower() == "na" ? "0" :
                                                   dtnew.Rows[x]["Exam15OthersMin"].ToString()))
                                                        failCount += 1;
                                                }
                                                else
                                                    failCount += 1;
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam15OthersMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15OthersMax"].ToString() == "null" ? "0" :
                                                              dtnew.Rows[x]["Exam15OthersMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15OthersMax"].ToString().ToLower() == "na" ? "0" :
                                                     dtnew.Rows[x]["Exam15OthersMax"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["Exam15Others"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString() == "null" ? "0" :
                                             dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "na" ? "0" :
                                             dtnew.Rows[x]["Exam15Others"].ToString());
                                                totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam15Others"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString() == "null" ? "0" :
                                             dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "na" ? "0" :
                                             dtnew.Rows[x]["Exam15Others"].ToString());
                                            }
                                            else if (i == 7)
                                            {
                                                context.Response.Write(totalA);
                                            }
                                            else if (i == 8)
                                            {
                                                context.Response.Write(dtnew.Rows[x]["Exam16Theory"].ToString().ToUpper());
                                                if (dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() != "a")
                                                {
                                                    if (Convert.ToDecimal(dtnew.Rows[x]["Exam16Theory"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam16Theory"].ToString())
                                                        < Convert.ToDecimal(dtnew.Rows[x]["Exam16TheoryMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16TheoryMin"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam16TheoryMin"].ToString()))
                                                        failCount += 1;
                                                }
                                                else
                                                    failCount += 1;
                                                outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam16TheoryMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16TheoryMax"].ToString() == "null" ? "0" :
                                                              dtnew.Rows[x]["Exam16TheoryMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam16TheoryMax"].ToString().ToLower() == "na" ? "0" :
                                                              dtnew.Rows[x]["Exam16TheoryMax"].ToString());
                                                total += Convert.ToDecimal(dtnew.Rows[x]["Exam16Theory"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString() == "null" ? "0" :
                                                          dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "na" ? "0" :
                                                          dtnew.Rows[x]["Exam16Theory"].ToString());
                                                totalB += Convert.ToDecimal(dtnew.Rows[x]["Exam16Theory"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString() == "null" ? "0" :
                                                          dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "na" ? "0" :
                                                          dtnew.Rows[x]["Exam16Theory"].ToString());
                                                //}
                                            }
                                            else if (i == 9)
                                            {
                                                if (dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() != "na")
                                                {
                                                    context.Response.Write(dtnew.Rows[x]["Exam17OralPrac"].ToString().ToUpper());
                                                    if (dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() != "a")
                                                    {
                                                        if (Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPrac"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam17OralPrac"].ToString())
                                                       < Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPracMin"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPracMin"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam17OralPracMin"].ToString()))
                                                            failCount += 1;
                                                    }
                                                    else
                                                        failCount += 1;
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPracMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPracMax"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam17OralPracMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam17OralPracMax"].ToString().ToLower() == "na" ? "0" :
                                                                             dtnew.Rows[x]["Exam17OralPracMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPrac"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString() == "null" ? "0" :
                                                              dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" :
                                                               dtnew.Rows[x]["Exam17OralPrac"].ToString());
                                                    totalB += Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPrac"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString() == "null" ? "0" :
                                                              dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" :
                                                                                                dtnew.Rows[x]["Exam17OralPrac"].ToString());
                                                }
                                            }
                                            else if (i == 10)
                                            {
                                                context.Response.Write(totalB);
                                            }
                                            else if (i == 11)
                                            {
                                                context.Response.Write(total);
                                                maxtotal += total;
                                                maxoutofmarks += outofmarks;
                                            }
                                            else if (i == 12)
                                            {
                                                if (outofmarks != 0)
                                                {
                                                    decimal percent = Convert.ToDecimal(total / outofmarks) * 100;
                                                    grade = Getgradeandpoints(total, outofmarks, percent);
                                                    context.Response.Write(grade);
                                                }
                                                else
                                                    context.Response.Write("");
                                            }
                                            #endregion
                                            context.Response.Write("</Td>");
                                        }
                                    }
                                }
                            }
                            else
                            {
                                for (int s = 0; s < 13; s++)
                                {
                                    context.Response.Write("<Td align='center'>");
                                    context.Response.Write("-");
                                    context.Response.Write("</Td>");
                                }
                            }
                        }
                        //credit earned column here
                        for (int t = 0; t < 2; t++)
                        {
                            context.Response.Write("<Td align='center'>");
                            //Get column headers  and make it as bold in excel columns 
                            context.Response.Write("<B>");
                            switch (t)
                            {
                                case 0:
                                    //grade 
                                    if (outofmarks != 0)
                                    {
                                        decimal percent = Convert.ToDecimal(maxtotal / maxoutofmarks) * 100;
                                        grade = Getgradeandpoints(total, outofmarks, percent);
                                        context.Response.Write(grade);
                                    }
                                    else
                                        context.Response.Write("");
                                    break;
                                case 1:
                                    if (failCount > 0)
                                        Remarks = "FAIL";
                                    else
                                        Remarks = "PASS";
                                    context.Response.Write(Remarks);
                                    break;
                            }
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");//end tr here
                        break;
                    }
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        context.Response.End();

    }
    public void createhtmlgreensheet_primary(DataTable dt, string semester, string BatchId)
    {

        OperationClass operation = new OperationClass();
        string HearderName = "GREEN SHEET";
        string Address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where companycode={0}", Session["Year"].ToString()));
        HttpContext context = HttpContext.Current;
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";

        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.Write("<BR>");
        
        if (dt.Rows.Count <= 65536)
        {
            context.Response.Write("<div align='center' style='width:100%;'><table><tr><td>");
            //context.Response.Write("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/SVSH_LOGO.png")) + "\"/></td><td>");
          //  context.Response.Write("<font style='font-size:15.0pt; font-family:algerian;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></td></tr></table></div>");

            //context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>(Affiliated to University of Mumbai)</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></div>");

            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>________________________________________________________________________________________________</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:8.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'>" + HearderName + "</font></div>");

            context.Response.Write("<div align='center' style='width:100%;'><font size='4px'>     " + Convert.ToString(dt.Rows[0]["Batch_for"]).ToUpper() + " : " + Convert.ToString(dt.Rows[0]["ClassName"]).ToUpper() + "      ACADMIC YEAR " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</font></div>");
            // context.Response.Write("</td></TR><TR>");
            // Get DataTable Column's Header 
            //foreach(DataColumn column in dt.Columns)
            //first column
            context.Response.Write("<font style='font-size:6.0pt; font-family:Calibri;'>");

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:8.0pt; font-family:Calibri; background:white;'><TR>");

            context.Response.Write("<Td align='center' rowspan='2' >");
            context.Response.Write("<B>");
            context.Response.Write("Roll No");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");

            context.Response.Write("<Td align='center' rowspan='2' >");
            context.Response.Write("<B>");
            context.Response.Write("GR NO");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");

            //second column
            context.Response.Write("<Td rowspan='2' align=center style='width:45%;'>");
            context.Response.Write("<B>");
            context.Response.Write("STUDENT'S NAME");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");
            //  DataTable dtsubject = GetTable4Command(string.Format(@"select distinct subjectcode,title,isrule from tblcoursemaster where batch_id={0} and acadmic_year={1}", BatchId, Convert.ToString(HttpContext.Current.Session["Year"])));
            DataTable dtsubject = operation.GetTable4Command(string.Format(@"select distinct subjectCode from tblcoursemaster 
where batch_id={0} and acadmic_year={1} ", BatchId, Convert.ToString(HttpContext.Current.Session["Year"])));

            DataTable dtsub = null;
            if (dtsubject.Rows.Count > 0)
            {
                DataView dvsubject = new DataView(dtsubject);
                dtsub = dvsubject.ToTable(true, "subjectCode");
                foreach (DataRow rr in dtsub.Rows)
                {
                    context.Response.Write("<Td colspan='13' style='word-break:break-all;' align='center'>");
                    context.Response.Write("<B>");
                    //context.Response.Write(Convert.ToString(rr["subjectcode"]) + "<br> " + Convert.ToString(rr["title"]).ToUpper().Trim() + "<br>" + Convert.ToString(rr["subject_ID"]));
                    // context.Response.Write(Convert.ToString(rr["subjectCode"]) + "<br> " + Convert.ToString(rr["isrule"]));
                    context.Response.Write(Convert.ToString(rr["subjectCode"]));
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }
            }
            //credit earned column here
            for (int t = 0; t < 3; t++)
            {
                context.Response.Write("<Td align=center rowspan=2>");
                //Get column headers  and make it as bold in excel columns 
                context.Response.Write("<B>");
                switch (t)
                {
                    case 0:
                        context.Response.Write("TOTAL<br>MARKS");
                        context.Response.Write("");
                        break;
                    case 1:
                        context.Response.Write("OUT<BR>OF<BR>MARKS");
                        break;
                    case 2:
                        context.Response.Write("REMARK");
                        break;
                }
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
            }
            context.Response.Write("</TR>");
            //second header
            context.Response.Write("<TR>");
            //FILTER FOR MAXMARKS
            DataView dvV = null;
            foreach (DataRow r in dtsub.Rows)
            {
                //dvV = new DataView(dt, "Exam8DayObservMax<>'' and Exam9OralWorkMax<>'' and Exam10PractExeperienceMax<>'' and Exam12ProjectMax<>'' and Exam13TxtOpenBkMax<>'' and Exam14HmClswrkMax<>'' and Exam15OthersMax<>'' and Exam16TheoryMax<>'' and Exam17OralPracMax<>''", "", DataViewRowState.CurrentRows);
                dvV = new DataView(dt, "subjecttitle='" + Convert.ToString(dtsub.Rows[0]["subjectCode"]) + "' and Exam8DayObservMax<>'' and Exam9OralWorkMax<>'' and Exam10PractExeperienceMax<>'' and Exam12ProjectMax<>'' and Exam13TxtOpenBkMax<>'' and Exam14HmClswrkMax<>'' and Exam15OthersMax<>'' and Exam16TheoryMax<>''  and Exam17OralPracMax<>'' ", "", DataViewRowState.CurrentRows);
                DataTable dtt = dvV.ToTable(true, "subjectCode", "Exam8DayObservMax", "Exam9OralWorkMax", "Exam10PractExeperienceMax",
                    "Exam12ProjectMax", "Exam13TxtOpenBkMax", "Exam14HmClswrkMax", "Exam15OthersMax", "Exam16TheoryMax", "Exam17OralPracMax");
                for (var z = 0; z < dtt.Rows.Count; z++)
                {
                    for (int i = 0; i < 13; i++)
                    {
                        context.Response.Write("<Td align='center'>");
                        //Get column headers and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        //Write in new column 
                        switch (i)
                        {
                            case 0:
                                context.Response.Write("Day to Day Observation ( " + Convert.ToString(dtt.Rows[z]["Exam8DayObservMax"]) + " )");
                                break;
                            case 1:
                                context.Response.Write("Oral Work ( " + Convert.ToString(dtt.Rows[z]["Exam9OralWorkMax"]) + " )");
                                break;
                            case 2:
                                context.Response.Write("Practical Experience ( " + Convert.ToString(dtt.Rows[z]["Exam10PractExeperienceMax"]) + " )");
                                break;
                            case 3:
                                context.Response.Write("Project ( " + Convert.ToString(dtt.Rows[z]["Exam12ProjectMax"]) + " )");
                                break;
                            case 4:
                                context.Response.Write("Test Open Book ( " + Convert.ToString(dtt.Rows[z]["Exam13TxtOpenBkMax"]) + " )");
                                break;
                            case 5:
                                context.Response.Write("Home/Class Work ( " + Convert.ToString(dtt.Rows[z]["Exam14HmClswrkMax"]) + " )");
                                break;
                            case 6:
                                context.Response.Write("Others ( " + Convert.ToString(dtt.Rows[z]["Exam15OthersMax"]) + " )");
                                break;
                            case 7:
                                context.Response.Write("Total(A)");
                                break;
                            case 8:
                                context.Response.Write("Theory ( " + Convert.ToString(dtt.Rows[z]["Exam16TheoryMax"]) + " )");
                                break;
                            case 9:
                                context.Response.Write("Oral Practical ( " + Convert.ToString(dtt.Rows[z]["Exam17OralPracMax"]) + " )");
                                break;
                            case 10:
                                context.Response.Write("Total(B)");
                                break;
                            case 11:
                                context.Response.Write("Total(A and B)");
                                break;
                            case 12:
                                context.Response.Write("Grade");
                                break;
                        }
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                }
            }
            context.Response.Write("</TR>");
            dvV = new DataView(dt, "Exam8DayObservMax<>'' and Exam9OralWorkMax<>'' and Exam10PractExeperienceMax<>'' and Exam12ProjectMax<>'' and Exam13TxtOpenBkMax<>'' and Exam14HmClswrkMax<>'' and Exam15OthersMax<>'' and Exam16TheoryMax<>'' and Exam17OralPracMax<>''", "", DataViewRowState.CurrentRows);
            // dvV = new DataView(dt, " and Exam8DayObservMax<>'' and Exam9OralWorkMax<>'' and Exam10PractExeperienceMax<>'' and Exam12ProjectMax<>'' and Exam13TxtOpenBkMax<>'' and Exam14HmClswrkMax<>'' and Exam15OthersMax<>'' and Exam16TheoryMax<>'' and Exam17OralPracMax<>''", "", DataViewRowState.CurrentRows);
            DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "GRNumber");
            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                //start tr here
                context.Response.Write("<TR>");
                //second header
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y][0].ToString());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                //second header
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y]["GRNumber"].ToString().ToUpper());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                //second column
                context.Response.Write("<Td>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y][1].ToString());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                try
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    decimal maxtotal = 0, maxoutofmarks = 0;
                    for (var z = 0; z < dvdetails.ToTable().Rows.Count; z++)
                    {
                        string Remarks = "PASS"; //Int32 failCount = 0;
                        decimal total = 0, totalA = 0, totalB = 0, outofmarks = 0;
                        for (var p = 0; p < dtsub.Rows.Count; p++)
                        {

                            DataView dv = new DataView(dvdetails.ToTable(), "subjecttitle='" + Convert.ToString(dtsub.Rows[z]["subjectCode"]) + "'", "", DataViewRowState.CurrentRows);
                            //DataView dv = new DataView(dvdetails.ToTable(), "subjecttitle", "", DataViewRowState.CurrentRows);
                            DataTable dtnew = dv.ToTable();
                            if (dtnew != null && dtnew.Rows.Count > 0)
                            {
                                for (int x = 0; x < dtnew.Rows.Count; x++)
                                {
                                    total = 0; outofmarks = 0; totalA = 0; totalB = 0;
                                    for (int i = 0; i < 13; i++)
                                    {
                                        if (x == 0)
                                        {
                                            context.Response.Write("<Td align='center'>");
                                            #region switch
                                            switch (i)
                                            {
                                                case 0:
                                                    context.Response.Write(dtnew.Rows[x]["Exam8DayObserv"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObservMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam8DayObservMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObservMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam8DayObservMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObserv"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam8DayObserv"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam8DayObserv"].ToString());
                                                    break;
                                                case 1:
                                                    context.Response.Write(dtnew.Rows[x]["Exam9OralWork"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWorkMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam9OralWorkMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWorkMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam9OralWorkMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWork"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam9OralWork"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam9OralWork"].ToString());
                                                    break;
                                                case 2:
                                                    context.Response.Write(dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam10PractExeperienceMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam10PractExeperience"].ToString());
                                                    break;
                                                case 3:
                                                    context.Response.Write(dtnew.Rows[x]["Exam12Project"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam12ProjectMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam12ProjectMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12ProjectMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam12ProjectMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam12Project"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam12Project"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam12Project"].ToString());
                                                    break;
                                                case 4:
                                                    context.Response.Write(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam8DayObservMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBkMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam13TxtOpenBk"].ToString());
                                                    break;
                                                case 5:
                                                    context.Response.Write(dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrkMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam14HmClswrkMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrkMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam14HmClswrkMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" :
                                                    dtnew.Rows[x]["Exam14HmClswrk"].ToString());
                                                    break;
                                                case 6:
                                                    context.Response.Write(dtnew.Rows[x]["Exam15Others"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam15OthersMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam15OthersMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15OthersMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam15OthersMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam15Others"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString());
                                                    totalA += Convert.ToDecimal(dtnew.Rows[x]["Exam15Others"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam15Others"].ToString());
                                                    break;
                                                case 7:
                                                    context.Response.Write(totalA);
                                                    break;
                                                case 8:
                                                    context.Response.Write(dtnew.Rows[x]["Exam16Theory"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam16TheoryMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam16TheoryMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16TheoryMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam16TheoryMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam16Theory"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString());
                                                    totalB += Convert.ToDecimal(dtnew.Rows[x]["Exam16Theory"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam16Theory"].ToString());
                                                    break;
                                                case 9:
                                                    context.Response.Write(dtnew.Rows[x]["Exam17OralPrac"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPracMax"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam17OralPracMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPracMax"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam17OralPracMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam15Others"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString());
                                                    totalB += Convert.ToDecimal(dtnew.Rows[x]["Exam17OralPrac"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam17OralPrac"].ToString());
                                                    break;
                                                case 10:
                                                    context.Response.Write(totalB);
                                                    break;
                                                case 11:
                                                    maxtotal += total;
                                                    maxoutofmarks += outofmarks;
                                                    context.Response.Write(total);

                                                    break;
                                                case 12:
                                                    string grade = "";
                                                    decimal percent = Convert.ToDecimal(total / outofmarks) * 100;
                                                    grade = Getgradeandpoints(total, outofmarks, percent);
                                                    context.Response.Write(grade);
                                                    break;
                                            }
                                            #endregion
                                            context.Response.Write("</Td>");
                                        }
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < 13; i++)
                                {
                                    context.Response.Write("<Td align='center'>");
                                    context.Response.Write("-");
                                    context.Response.Write("</Td>");
                                }
                            }
                        }
                        //credit earned column here
                        for (int t = 0; t < 3; t++)
                        {
                            context.Response.Write("<Td align='center'>");
                            //Get column headers  and make it as bold in excel columns 
                            context.Response.Write("<B>");
                            switch (t)
                            {
                                case 0:
                                    context.Response.Write(maxtotal);
                                    break;
                                case 1:
                                    context.Response.Write(maxoutofmarks);
                                    break;
                                case 2:
                                    if (maxoutofmarks != 0)
                                    {
                                        decimal percents = Convert.ToDecimal(maxtotal / maxoutofmarks) * 100;
                                        if (Math.Round(percents, 2) > 35)
                                            Remarks = "FAIL";
                                        else
                                            Remarks = "PASS";
                                        context.Response.Write(Remarks);
                                    }
                                    else
                                    {
                                        context.Response.Write("-");
                                    }

                                    break;
                            }
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                        break;
                    }
                    context.Response.Write("</TR>");//end tr here
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        context.Response.End();
        
        //return FileName + ".html";
    }
    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "", grd = ""; decimal GP = 0;
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrademaster");
            //Grandtotal += total;
            //if (failCount == 0)
            //{
            if (percent == 0)
                percent = Convert.ToDecimal(total / outofmarks) * 100;

            //bool isgrade = false;
            foreach (DataRow rgrade in dtgrade.Rows)
            {
                bool isgrade = false;
                string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');

                if (splititem.Length > 1)
                {
                    foreach (string ss in splititem)
                        if (Convert.ToDecimal(ss) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            GP = Convert.ToDecimal(rgrade["gradepoint"]);
                            isgrade = true;
                            break;
                        }
                        else
                        {
                            GP = 1;
                            Grade = "F";
                        }
                }
                else
                {
                    if (Convert.ToDecimal(rgrade["marks"]) <= percent)
                    {
                        Grade = Convert.ToString(rgrade["Grades"]);
                        GP = Convert.ToDecimal(rgrade["gradepoint"]);
                        isgrade = true;
                        break;
                    }
                    else
                    {
                        GP = 1;
                        Grade = "F";
                    }
                }

                if (isgrade)
                    break;
            }
            grd = Grade;
        }
        catch (Exception)
        {
            return null;
        }
        return grd;
    }
    public void createhtmlgreensheet_secondary(DataTable dt, string semester, string BatchId)
    {       

        OperationClass operation = new OperationClass();
        string HearderName = "GREEN SHEET";
        string Address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where companycode={0}", Session["Year"].ToString()));
        HttpContext context = HttpContext.Current;
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";
        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.Write("<BR>");
        //Sets the table border, cell spacing, border color, font of the text, background, 
        //foreground, font height 
        // Check not to increase number of records more than 65k according to excel,03 
        if (dt.Rows.Count <= 65536)
        {
            //context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:16.0pt; font-family:algerian;'>UNIVERSITY OF MUMBAI</font></div>");
            //context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:15.0pt; font-family:algerian;'>SHRI G.P.M. DEGREE COLLEGE OF SCIENCE & COMMERCE</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><table><tr><td>");
           // context.Response.Write("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/SVSH_LOGO.png")) + "\"/></td><td>");
            context.Response.Write("<font style='font-size:15.0pt; font-family:algerian;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></td></tr></table></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>________________________________________________________________________________________________</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:8.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'>" + HearderName + "</font></div>");
            string val = semester == "1" ? "SEMESTER I" : "SEMESTER II";
            context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'> " + val + "</font></div>");
            context.Response.Write("<div align='center' style='width:100%;'><font size='4px'>     " + Convert.ToString(dt.Rows[0]["Batch_for"]).ToUpper() + " : " + Convert.ToString(dt.Rows[0]["ClassName"]).ToUpper() + "      ACADMIC YEAR " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</font></div>");
            context.Response.Write("<font style='font-size:6.0pt; font-family:Calibri;'>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:8.0pt; font-family:Calibri; background:white;'><TR>");
            context.Response.Write("<Td align='center' rowspan='2' >");
            context.Response.Write("<B>");
            context.Response.Write("Roll No");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");
            context.Response.Write("<Td align='center' rowspan='2' >");
            context.Response.Write("<B>");
            context.Response.Write("GR NO");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");
            //second column
            context.Response.Write("<Td rowspan='2' align=center style='width:45%;'>");
            context.Response.Write("<B>");
            context.Response.Write("STUDENT'S NAME");
            context.Response.Write("</B>");
            context.Response.Write("</Td>");
            string sql_getsub = (string.Format(@"select distinct subjectCode from tblcoursemaster 
where batch_id={0} and acadmic_year={1} ", BatchId, Convert.ToString(HttpContext.Current.Session["Year"])));
            //DataTable dtsubject = GetTable4Command(string.Format(@"select distinct subjectcode,title,isrule from tblcoursemaster where batch_id={0} and acadmic_year={1}", BatchId, Convert.ToString(HttpContext.Current.Session["Year"])));
            DataTable dtsubject = operation.GetTable4Command(sql_getsub);
            DataTable dtsub = null;
            if (dtsubject.Rows.Count > 0)
            {
                DataView dvsubject = new DataView(dtsubject);
                dtsub = dvsubject.ToTable(true, "subjectCode");
                foreach (DataRow rr in dtsubject.Rows)
                {
                    context.Response.Write("<Td colspan='9' style='word-break:break-all;' align='center'>");
                    context.Response.Write("<B>");
                    context.Response.Write(Convert.ToString(rr["subjectCode"]));
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }
            }
            //credit earned column here
            for (int t = 0; t < 3; t++)
            {
                context.Response.Write("<Td align=center rowspan=2>");
                //Get column headers and make it as bold in excel columns 
                context.Response.Write("<B>");
                switch (t)
                {
                    case 0:
                        context.Response.Write("TOTAL<br>MARKS");
                        context.Response.Write("");
                        break;
                    case 1:
                        context.Response.Write("OUT<BR>OF<BR>MARKS");
                        break;
                    case 2:
                        context.Response.Write("REMARK");
                        break;
                }
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
            }
            context.Response.Write("</TR>");
            //second header
            context.Response.Write("<TR>");
            //FILTER FOR MAXMARKS
            DataView dvV = null;
            foreach (DataRow r in dtsub.Rows)
            {

                dvV = new DataView(dt, "subjecttitle='" + Convert.ToString(dtsub.Rows[0]["subjectCode"]) + "' and Exam1DayObservMax<>'' and Exam2SelfStudyMax<>'' and Exam3UnitTestMax<>'' and Exam4ProjectsMax<>'' and Exam5PracticalMax<>'' and Exam6WrittenMax<>'' and Exam7OralMax<>''", "", DataViewRowState.CurrentRows);
                DataTable dtt = dvV.ToTable(true, "subjectCode", "Exam1DayObservMax", "Exam2SelfStudyMax", "Exam3UnitTestMax", "Exam4ProjectsMax", "Exam5PracticalMax", "Exam6WrittenMax", "Exam7OralMax");
                for (var z = 0; z < dtt.Rows.Count; z++)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        context.Response.Write("<Td align='center'>");
                        //Get column headers and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        //Write in new column 
                        switch (i)
                        {
                            case 0:
                                context.Response.Write("Day to Day Observation( " + Convert.ToString(dtt.Rows[z]["Exam1DayObservMax"]) + " )");
                                break;
                            case 1:
                                context.Response.Write("Self Study( " + Convert.ToString(dtt.Rows[z]["Exam2SelfStudyMax"]) + " )");
                                break;
                            case 2:
                                context.Response.Write("Unit test( " + Convert.ToString(dtt.Rows[z]["Exam3UnitTestMax"]) + " )");
                                break;
                            case 3:
                                context.Response.Write("Project( " + Convert.ToString(dtt.Rows[z]["Exam4ProjectsMax"]) + " )");
                                break;
                            case 4:
                                context.Response.Write("Practical( " + Convert.ToString(dtt.Rows[z]["Exam5PracticalMax"]) + " )");
                                break;
                            case 5:
                                context.Response.Write("Written( " + Convert.ToString(dtt.Rows[z]["Exam6WrittenMax"]) + " )");
                                break;
                            case 6:
                                context.Response.Write("Oral( " + Convert.ToString(dtt.Rows[z]["Exam7OralMax"]) + " )");
                                break;
                            case 7:
                                context.Response.Write("Total");
                                break;
                            case 8:
                                context.Response.Write("Grade");
                                break;
                        }
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                }
            }
            context.Response.Write("</TR>");
            dvV = new DataView(dt, "Exam1DayObservMax<>'' and Exam2SelfStudyMax<>'' and Exam3UnitTestMax<>'' and Exam4ProjectsMax<>'' and Exam5PracticalMax<>'' and Exam6WrittenMax<>'' and Exam7OralMax<>''", "", DataViewRowState.CurrentRows);
            // dvV = new DataView(dt, " and Exam8DayObservMax<>'' and Exam9OralWorkMax<>'' and Exam10PractExeperienceMax<>'' and Exam12ProjectMax<>'' and Exam13TxtOpenBkMax<>'' and Exam14HmClswrkMax<>'' and Exam15OthersMax<>'' and Exam16TheoryMax<>'' and Exam17OralPracMax<>''", "", DataViewRowState.CurrentRows);
            DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "GRNumber");
            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                //start tr here
                context.Response.Write("<TR>");
                //second header
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y][0].ToString());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                //second header
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y]["GRNumber"].ToString().ToUpper());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                //second column
                context.Response.Write("<Td>");
                context.Response.Write("<B>");
                context.Response.Write(dtfiler.Rows[y][1].ToString());
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                try
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    for (var z = 0; z < dvdetails.ToTable().Rows.Count; z++)
                    {
                        decimal maxTotal = 0, maxOutofMarks = 0;
                        string Remarks = "PASS";// Int32 failCount = 0;
                        decimal total = 0;
                        for (var p = 0; p < dtsubject.Rows.Count; p++)
                        {
                            //decimal totalA = 0, totalB = 0;
                            decimal outofmarks = 0;
                            DataView dv = new DataView(dvdetails.ToTable(), "subjecttitle='" + Convert.ToString(dtsub.Rows[p]["subjectCode"]) + "'", "", DataViewRowState.CurrentRows);
                            DataTable dtnew = dv.ToTable(true);
                            if (dtnew != null && dtnew.Rows.Count > 0)
                            {
                                for (int x = 0; x < dtnew.Rows.Count; x++)
                                {
                                    total = 0; outofmarks = 0; 
                                    //totalA = 0; totalB = 0;
                                    for (int i = 0; i < 9; i++)
                                    {
                                        if (x == 0)
                                        {
                                            context.Response.Write("<Td align='center'>");
                                            #region switch
                                            switch (i)
                                            {
                                                case 0:
                                                    context.Response.Write(dtnew.Rows[x]["Exam1DayObserv"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam1DayObservMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam1DayObservMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam1DayObservMax"].ToString() == "null" ? "0" :
                                                       dtnew.Rows[x]["Exam1DayObservMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam1DayObservMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam1DayObserv"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam1DayObserv"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam1DayObserv"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam1DayObserv"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam1DayObserv"].ToString());
                                                    break;
                                                case 1:
                                                    context.Response.Write(dtnew.Rows[x]["Exam2SelfStudy"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam2SelfStudyMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam2SelfStudyMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam2SelfStudyMax"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam2SelfStudyMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam2SelfStudyMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam2SelfStudy"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam2SelfStudy"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam2SelfStudy"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam2SelfStudy"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam2SelfStudy"].ToString());
                                                    break;
                                                case 2:
                                                    context.Response.Write(dtnew.Rows[x]["Exam3UnitTest"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam3UnitTestMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam3UnitTestMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam3UnitTestMax"].ToString() == "null" ? "0" :
                                                            dtnew.Rows[x]["Exam3UnitTestMax"].ToString() == "a" ? "0" : dtnew.Rows[x]["Exam3UnitTestMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam3UnitTest"].ToString() == "" ? "0" :
                                                        dtnew.Rows[x]["Exam3UnitTest"].ToString() == "null" ? "0" : dtnew.Rows[x]["Exam3UnitTest"].ToString().ToLower() == "a" ? "0" :
                                                        dtnew.Rows[x]["Exam3UnitTest"].ToString().ToLower() == "na" ? "0" : dtnew.Rows[x]["Exam3UnitTest"].ToString());
                                                    break;
                                                case 3:
                                                    context.Response.Write(dtnew.Rows[x]["Exam4Projects"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam4ProjectsMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam4ProjectsMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam4ProjectsMax"].ToString() == "null" ? "0" :
                                                            dtnew.Rows[x]["Exam4ProjectsMax"].ToString() == "a" ? "0" : dtnew.Rows[x]["Exam4ProjectsMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam4Projects"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam4Projects"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam4Projects"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam4Projects"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam4Projects"].ToString());
                                                    break;
                                                case 4:
                                                    context.Response.Write(dtnew.Rows[x]["Exam5Practical"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam5PracticalMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam5PracticalMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam5PracticalMax"].ToString() == "null" ? "0" :
                                                         dtnew.Rows[x]["Exam5PracticalMax"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam5PracticalMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam5Practical"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam5Practical"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam5Practical"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam5Practical"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam5Practical"].ToString());
                                                    break;
                                                case 5:
                                                    context.Response.Write(dtnew.Rows[x]["Exam6Written"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam6WrittenMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam6WrittenMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam6WrittenMax"].ToString() == "null" ? "0" :
                                                          dtnew.Rows[x]["Exam6WrittenMax"].ToString() == "a" ? "0" : dtnew.Rows[x]["Exam6WrittenMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam6Written"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam6Written"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam6Written"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam6Written"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam6Written"].ToString());
                                                    dtnew.Rows[x]["Exam6Written"].ToString();
                                                    break;
                                                case 6:
                                                    context.Response.Write(dtnew.Rows[x]["Exam7Oral"].ToString().ToUpper());
                                                    outofmarks += Convert.ToDecimal(dtnew.Rows[x]["Exam7OralMax"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam7OralMax"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam7OralMax"].ToString() == "null" ? "0" :
                                                       dtnew.Rows[x]["Exam7OralMax"].ToString() == "a" ? "0" : dtnew.Rows[x]["Exam7OralMax"].ToString());
                                                    total += Convert.ToDecimal(dtnew.Rows[x]["Exam7Oral"].ToString() == "" ? "0" : dtnew.Rows[x]["Exam7Oral"].ToString() == "null" ? "0" :
                                                        dtnew.Rows[x]["Exam7Oral"].ToString().ToLower() == "a" ? "0" : dtnew.Rows[x]["Exam7Oral"].ToString().ToLower() == "na" ? "0" :
                                                        dtnew.Rows[x]["Exam7Oral"].ToString());
                                                    break;
                                                case 7:
                                                    context.Response.Write(total);
                                                    maxTotal += total;
                                                    maxOutofMarks += outofmarks;
                                                    break;
                                                case 8:
                                                    string grade = "";
                                                    decimal percent = Convert.ToDecimal(total / outofmarks) * 100;
                                                    grade = Getgradeandpoints(total, outofmarks, percent);
                                                    context.Response.Write(grade);
                                                    break;
                                            }
                                            #endregion
                                            context.Response.Write("</Td>");
                                        }
                                    }

                                }
                            }
                            else
                            {
                                for (int i = 0; i < 9; i++)
                                {
                                    context.Response.Write("<Td align='center'>");
                                    context.Response.Write("-");
                                    context.Response.Write("</Td>");

                                }
                            }
                        }
                        //credit earned column here
                        for (int t = 0; t < 3; t++)
                        {
                            context.Response.Write("<Td align='center'>");
                            //Get column headers  and make it as bold in excel columns 
                            context.Response.Write("<B>");
                            switch (t)
                            {
                                case 0:
                                    context.Response.Write(maxTotal);
                                    break;
                                case 1:
                                    context.Response.Write(maxOutofMarks);
                                    break;
                                case 2:
                                    decimal percent = Convert.ToDecimal(maxTotal / maxOutofMarks) * 100;
                                    if (Math.Round(percent, 2) > 35)
                                        Remarks = "FAIL";
                                    else
                                        Remarks = "PASS";
                                    context.Response.Write(Remarks);
                                    break;
                            }
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                        break;
                    }
                    context.Response.Write("</TR>");
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        context.Response.End();
        //return FileName + ".html";
    }

}
