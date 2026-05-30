using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class HR_AttendanceRegister : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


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
    public static string GetStaffList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select distinct Staff_Id,Name from tbl_HRStaffnew a,tbl_HRInterviewMasternew b where a.staff_id=b.Id ORDER BY Staff_Id;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string DisplayByPostInfo(string Post,string StartDate,string EndDate)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        DateTime FirstDate = new DateTime();
        FirstDate = DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        
        DateTime SecondDate = new DateTime();
        SecondDate = DateTime.ParseExact(EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
       

        if (Post == "YYY" || Post == "yyy")
        {
            PostCondition = string.Format("SELECT a.Id,a.Post,a.Name,convert(varchar,c.AttendanceDate,103)AttendanceDate,c.Present from tbl_HRInterviewMasternew a inner join tbl_HROfferLatter b on a.Id=b.Candidate_Id and b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)inner join tbl_HRAttendance c on b.Candidate_Id=c.StaffAttendanceId and c.AttendanceDate between '{0}' and '{1}' order by c.AttendanceDate", FirstDate, SecondDate);
        }
        else
        {
            PostCondition = string.Format("SELECT a.Id,a.Post,a.Name,convert(varchar,c.AttendanceDate,103)AttendanceDate,c.Present from tbl_HRInterviewMasternew a inner join tbl_HROfferLatter b on a.Id=b.Candidate_Id and b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)inner join tbl_HRAttendance c on b.Candidate_Id=c.StaffAttendanceId and c.AttendanceDate between '{1}' and '{2}' and Post like '{0}%'", Post, FirstDate, SecondDate);
        }

        dt = operation.GetTable4Command(PostCondition);
        HttpContext.Current.Session["dt"] = dt;
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string DisplayByStaffInfo(int Staff_Id, string StartDate, string EndDate)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        DateTime FirstDate = new DateTime();
        FirstDate = DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        DateTime SecondDate = new DateTime();
        SecondDate = DateTime.ParseExact(EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        //if (Convert.ToString(Staff_Id) == "YYY" || Convert.ToString(Staff_Id) == "yyy")
        //{
        //    PostCondition = string.Format("SELECT a.Id,a.Post,a.Name,convert(varchar,c.AttendanceDate,103)AttendanceDate,c.Present from tbl_HRInterviewMaster a inner join tbl_HROfferLatter b on a.Id=b.Candidate_Id and b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)inner join tbl_HRAttendance c on b.Candidate_Id=c.StaffAttendanceId and c.AttendanceDate between '{0}' and '{1}' order by c.AttendanceDate", FirstDate, SecondDate);
        //}
        //else
        {
            PostCondition = string.Format("SELECT a.Id,a.Post,a.Name,convert(varchar,c.AttendanceDate,103)AttendanceDate,c.Present from tbl_HRInterviewMasternew a inner join tbl_HROfferLatter b on a.Id=b.Candidate_Id and b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)inner join tbl_HRAttendance c on b.Candidate_Id=c.StaffAttendanceId and c.AttendanceDate between '{1}' and '{2}' and StaffAttendanceId like '{0}%'", Staff_Id, FirstDate, SecondDate);
        }

        dt = operation.GetTable4Command(PostCondition);
        HttpContext.Current.Session["dt"] = dt;
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    public static void CreateWordFile(DataTable dt)
    {
        OperationClass operation = new OperationClass();
        try
        {


            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            //strmomreport.Append(@"{\pict\wmetafile8\picw170\pich30\picscalex50\picscaley25\picwgoal1979\pichgoal2399 " + data + " }");
            strmomreport.Append(@"{\footer\pard\qr\brdrt\brdrs\brdrw10\brsp100");
            strmomreport.Append(@"\fs18 Attendance Report - Page ");
            strmomreport.Append(@"{\field{\*\fldinst PAGE}{\fldrslt 1}} ");
            strmomreport.Append(@"{\field{\*\fldinst}} \par}");
            strmomreport.Append(@"\fs20\ul \b KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR ARCHITECTURE AND ENVIRONMENTAL STUDIES \b0 \ul0\cf0");
            strmomreport.Append(@"\par\fs15\cf0\ql");
            strmomreport.Append("");
            string SendDate = String.Format(" {0:MMMM d, yyyy}", DateTime.Now);
            strmomreport.Append(@"\par" + SendDate + @" \cf0\ql");
            strmomreport.Append(@"\par\fs10\cf0\ql");
            strmomreport.Append("");
            strmomreport.Append(@"\par\fs20\ul \b ATTENDANCE REPORT \b0 \ul0\cf0\qc");
            // strmomreport.Append("");
            //strmomreport.Append(@"\par\par\fs20 Batch Code: " + Convert.ToString(dt.Rows[0]["BatchCode"]) + @"\b0 \cf0\ql\tab\tab Class:" + Convert.ToString(dt.Rows[0]["Class"]) + @"\tab\tab Division: " + Convert.ToString(dt.Rows[0]["Divison"]).ToUpper());
            strmomreport.Append("");
            //strmomreport.Append("");
            //strmomreport.Append(@"\par\fs26 Batch Code :\cf0");
            //strmomreport.Append("	");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par");
            // strmomreport.Append(@"\par\fs26\ If has been decided to hold the following meetings of the Management Committe of the Board as per the date, time and venue herein mentioned below: \cf0");
            //strmomreport.Append("	");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");


            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx7\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //string[] Array = ExamID.Split(',');
            //if (Array.Length > 0)
            //    for (int o = 0; o < Array.Length; o++)
            //    {
            //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //    }
            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs18  \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Sr\cell\qc");
            strmomreport.Append(@"\fs18  \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Post \cell\qc");
            strmomreport.Append(@"\fs18  \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Name \cell\qc");
            strmomreport.Append(@"\fs18  \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  AttendanceDate\cell\qc");
            strmomreport.Append(@"\fs18  \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Present(P/A)  \cell\qc");
            //strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  DOB  \b0\cell\qc");
            //strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Address \b0\cell\qc");

            //if (Array.Length > 0)

            //    for (int o = 0; o < Array.Length; o++)
            //    {
            //        string ExamName = operation.ExecuteScalar4Command(string.Format(@"select Exam from tblexammaster where exam_id={0}", Array[o]));
            //        strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + ExamName.Substring(0, 8).Trim() + @" \b0\cell\qc");
            //    }
            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1200\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx7\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //Array = ExamID.Split(',');
                //if (Array.Length > 0)
                //    for (int o = 0; o < Array.Length; o++)
                //    {
                //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //    }
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1200\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx7\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //if (Array.Length > 0)

                //    for (int o = 0; o < Array.Length; o++)
                //    {
                //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //    }
                strmomreport.Append(@"{");
                for (int i = 0; i <= 4; i++)
                    if (i == 0)
                        strmomreport.Append(@"\fs18 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + (k + 1) + @" \cell\qc");
                    else if (i == 1)
                        strmomreport.Append(@"\fs18 " + dt.Rows[k]["Post"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 2)
                        strmomreport.Append(@"\fs18  " + dt.Rows[k]["Name"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 3)
                        strmomreport.Append(@"\fs18  " + dt.Rows[k]["AttendanceDate"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 4)
                        strmomreport.Append(@"\fs18  " + dt.Rows[k]["Present"].ToString() + @"\cf0\ql \cell\qc");
                    //else if (i == 5)
                    //    strmomreport.Append(@"\fs18  " + dt.Rows[k]["DOB"].ToString() + @"\cf0\ql \cell\qc");
                    //else if (i == 6)
                    //    strmomreport.Append(@"\fs18  " + dt.Rows[k]["Address"].ToString() + @"\cf0\ql \cell\qc");
                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1200\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx7\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //if (Array.Length > 0)
            //     for (int o = 0; o < Array.Length; o++)
            //     {
            //         strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //     }
            strmomreport.Append(@"\row }");
            strmomreport.Append(@"}");


            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/attendancereport.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception ex)
        {

        }
    }
    [WebMethod]
    public static string CreateMarksheet()
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            CreateWordFile(dt);
            strmsg = "Success";
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

}