using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

public class Resultdesign : IResultdesign
{
    StringBuilder sb = new StringBuilder();
    OperationClass operation = new OperationClass();
    string absent = "";
    public string CSSResult(DataTable dt_is_logo_header)
    {
        sb = new StringBuilder();



        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<head>");
        sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
        sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
        sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
        sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
        sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
        sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
        sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
        sb.Append(" .noborder  {  text-align: center; }");
        sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
        sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
        sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
        sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
        sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
        sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
        sb.Append(" .header  {background-color: #d9d7d7;font-weight: bold;border-top: 1px solid black; border-left: 1px solid black;text-align: center;}");
        sb.Append(" .zerorightborder  { border:solid 1px; }");

        //if(Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"])|| Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISLOGO"])|| Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISHEADER"]))
        //    sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;}");
        //else
        sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;border-right:solid 1px;border-left: solid 1px;}");

        sb.Append(".container {position: relative;}");
        sb.Append(".container::before {content: '';position: absolute;top: 50%;left: 50%;transform: translate(-50%, -50%);width: 300px;height: 300px;" + (Convert.ToBoolean(dt_is_logo_header.Rows[0]["WATERMARK"]) == true ? " background: url(\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\")" : "") + " no-repeat center center;background-size: contain;opacity: 0.05; pointer-events: none;}");
        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["LAYOUT"]) == true)
        {
            DataTable br = operation.GetTable4Command(string.Format(@"select * from tblborder where isselect=1"));
            sb.Append(@".frame { margin-top: 8px;margin-bottom: 8px;border:"+ br.Rows[0]["border"] + "px solid transparent; border-image: url('" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/" + br.Rows[0]["ImageName"] + ".png")) + @"') " + br.Rows[0]["round"] + " round;}");
        }
        else
        {
            sb.Append(@".frame { margin-top: 8px; margin-bottom: 8px; border:32px solid transparent;}");
        }

        sb.Append("</style>");
        sb.Append("</head>");

        return sb.ToString();
    }
    public string HeadsResult(DataTable dt_is_logo_header, string semester, DataTable dt_student_data)
    {
        sb = new StringBuilder();

        string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
        string name = operation.ExecuteScalar4Command(schoolName);
        string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
        string address = operation.ExecuteScalar4Command(schoolAddress);


        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISHEADER"]))
            sb.Append("<div class='container' style='font-size:8.0pt; font-family:Calibri;solid 1px;'>");
        else
            sb.Append("<div class='container' style='font-size:8.0pt; font-family:Calibri;border:none;'>");

        sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 150px;' >");

        sb.Append("<tr>");
        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISLOGO"]) == true)
        {
            sb.Append("<td rowspan='5' style='text-align:center; width:15%; vertical-align:middle;'>");
            sb.Append("<img style='width: 128px; height: 128px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

            sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>  &nbsp;&nbsp;</b></td>");
        }
        else
        {
            sb.Append("<td rowspan='5' style='text-align:left; width:15%;' >");
            sb.Append("</td>");
            sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>  &nbsp;&nbsp;&nbsp;</b></td>");
        }
      
        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]) == true)
        {
            string barcode = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt_student_data.Rows[0]["code"], dt_student_data.Rows[0]["name"], dt_student_data.Rows[0]["GR_Number"]);
            sb.Append("<td rowspan='5' style='text-align:center; width:15%; vertical-align:middle;'>");
            sb.Append("<img style='width: 129px; height: 111px;' src=\"" + barcode + "\"/></td>");

        }
        else
        {
            sb.Append("<td rowspan='5' style='text-align:left; width:15%;'></td>");
        }

        sb.Append("</tr>");

        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISHEADER"]) == true)
        {
            sb.Append("<tr><td style='font-family:book antiqua; font-size:25pt;text-align:center;color:#89190e'><b>" + name + "</b></td>");
            sb.Append("<tr><td style='font-family:Times New Roman; font-size:13pt;text-align:center; '><b>SECTION-" + Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper() + "</b></td>");

        }
        else
        {
            sb.Append("<tr><td style='font-family:Cooper Black; font-size:34pt;text-align:center;'><b></b></td></tr>");

        }

        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISADRESS"]) == true)
        {
            sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt;text-align:center; color:#17365D;'><b>" + address + "</b></td></tr>");
        }
        else
        {
            sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt;text-align:center; color:#17365D;'><b></b></td></tr>");
        }

        sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt;text-align:center;color:#17365D'></b></td></tr>");
        sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt;text-align:center;color:#17365D''></b></td></tr>");

        sb.Append("</table>");

        sb.Append("<div style='margin-top:-1px;'>");
        string exam_header = "";
        exam_header = string.Format(@"IF EXISTS  (select *  from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1})
begin 
select isnull (EXAM_NAME,'UPDATE EXAM NAME ') from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1}
end 
else 
select 'UPDATE EXAM NAME ' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), semester);
        exam_header = operation.ExecuteScalar4Command(exam_header);

        sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>" + exam_header.Trim().ToUpper() + "</b></font></center>");


        sb.Append("</div>");

        return sb.ToString();
    }
    public string StudentdatialsResult(DataTable dt_student_data)
    {
        sb = new StringBuilder();

        sb.Append("<div>");
        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:15.0pt; font-family:Calibri; width:100%; height: 70px;'>");
        sb.Append("<tr>");
        sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>STD.</b></td>");
        sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>DIV.</b></td>");
        sb.Append("<td style=' width:7%;background:lightgrey;'  class='rightborder'><b>ROLL NO.</b></td>");
        sb.Append("<td style=' width:8%;background:lightgrey;' class='rightborder' ><b>G.R. NO.</b></td>");
        sb.Append("<td style=' width:8%;background:lightgrey;' class='rightborder' ><b>CODE</b></td>");
        sb.Append("<td style=' width:25%;background:lightgrey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
        sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
        sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>STUDENT'S ID</b></td>");
        sb.Append("<td style=' width:12%;background:lightgrey;' class='rightborder'><b>DATE OF BIRTH </b></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Roll_Number"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Gr_Number"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["code"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["name"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Uid"]).ToUpper() + "</td>");
        sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dt_student_data.Rows[0]["Birth_date"]) + "</td>");
        sb.Append("</tr>");
        sb.Append("</table>");
        sb.Append("</div>");

        return sb.ToString();
    }
    public string SignatureResult_I_VIII(string std, DataTable dt_student_data)
    {
        sb = new StringBuilder();

        sb.Append("<div>");




        sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'><tr>");

        sb.Append("<tr><td colspan='7' style='width:25%;' align='center' class='bottomtopborder'>INTERPRETATION OF GRADES</td>");



        string signature = string.Format(@"select * from  (
 select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
) as A
left join  

(
 SELECT *
  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0} 
 )
 as B
 on a.BatchId=b.BatchId
 ) as final where 
BatchCode='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper());

        DataTable dt_for_signature_head = operation.GetTable4Command(signature);
        #region singnature
        string insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and Acadmicyear={2}", std, Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td rowspan='6' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'>" + strResult1 + "<div style='border:none;'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["FIRST_HEADER_NAME"]).ToUpper() + "</b></div></td>");
        insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId=2 and Acadmicyear={2}", std, Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td rowspan='6' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'>" + strResult1 + "<div style='border:none;'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["SECOND_HEADER_NAME"]).ToUpper() + "</b></div></td>");

        insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId=3 and Acadmicyear={2}", std, Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td rowspan='6' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'>" + strResult1 + "<div style='border:none;'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["THIRD_HEADER_NAME"]).ToUpper() + "</b></div></td>");
        #endregion
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='width:2%;'align='center' >A1</td>");
        sb.Append("<td style='width:8%;' class='leftborder'>91% - 100%</td>");
        sb.Append("<td style='width:2%;' class='leftborder'>B2</td>");
        sb.Append("<td style='width:8%;' class='leftborder'>61% - 70%</td>");
        sb.Append("<td style='width:2%;' class='leftborder'>D</td>");
        sb.Append("<td style='width:8%;' class='leftborder'>33% - 40%</td>");


        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='width:2%;' class='topborder'>A2</td>");
        sb.Append("<td style='width:8%;' class='signborder'>81% - 90%</td>");
        sb.Append("<td style='width:2%;' class='signborder'>C1</td>");
        sb.Append("<td style='width:8%;' class='signborder'>51% - 60%</td>");
        sb.Append("<td style='width:2%;' class='signborder'>E1</td>");
        sb.Append("<td style='width:8%;' class='signborder'>21% - 32%</td>");

        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='width:2%;' class='topborder'>B1</td>");
        sb.Append("<td style='width:8%;' class='signborder'>71% - 80%</td>");
        sb.Append("<td style='width:2%;' class='signborder'>C2</td>");
        sb.Append("<td style='width:8%;' class='signborder'>41% - 50%</td>");
        sb.Append("<td style='width:2%;' class='signborder'>E2</td>");
        sb.Append("<td style='width:8%;' class='signborder'>0% - 20%</td>");

        sb.Append("</tr>");



        sb.Append("</table>");
        sb.Append("</div>");

        return sb.ToString();
    }
    public string SignatureResult_IX_X(string std, DataTable dt_student_data, string reopen, string curdate)
    {
        sb = new StringBuilder();

        sb.Append("<div>");
        sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'>");

        sb.Append("<tr><td colspan='2' style='' align='center' class='bottomtopborder'><b>GRADE KEY</b></td>");
        string teachername = string.Format(@"select AssigneTeacher from tblclassmaster where Acadmic_year={0} and Class_Name='{1}' and division='{2}'",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper(), Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper());

        string teacher_name = operation.ExecuteScalar4Command(teachername);

        sb.Append("<td rowspan='2' style='width: 22%; text-align:left' class='signborder'>CLASS TEACHER:" + teacher_name + "</td>");

        string signature = string.Format(@"select * from  (
 select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
) as A
left join  

(
 SELECT *
  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0} 
 )
 as B
 on a.BatchId=b.BatchId
 ) as final where 
BatchCode='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper());

        DataTable dt_for_signature_head = operation.GetTable4Command(signature);
        string insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and SignatureId=1 and Division='{1}' and Acadmicyear={2}", std, Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td rowspan='6' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'>" + strResult1 + "<div style='border:none;'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["FIRST_HEADER_NAME"]).ToUpper() + "</b></div></td>");

        insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId=2 and Acadmicyear={2}", std, Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td rowspan='6' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'>" + strResult1 + "<div style='border:none;'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["SECOND_HEADER_NAME"]).ToUpper() + "</b></div></td>");

        insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId=3 and Acadmicyear={2}", std, Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td rowspan='6' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'>" + strResult1 + "<div style='border:none;'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["THIRD_HEADER_NAME"]).ToUpper() + "</b></div></td>");
        sb.Append("<td colspan='2' style='width:31%;' align='center' class='lefttopborder'>FINAL REMARKS</td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='width:5%; text-align:left;'>A</td>");
        sb.Append("<td style='width:8%; text-align:left' class='leftborder'>60% & ABOVE</td>");
        sb.Append("<td rowspan='5' style=' text-align:left' class='signborder'></td>");

        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='text-align:left' class='topborder'>B</td>");
        sb.Append("<td style='text-align:left' class='signborder'>45% - 59%</td>");

        sb.Append("<td rowspan='2' style='width: 19%; text-align:left' class='signborder'>SCHOOL RE-OPENS ON:" + reopen + "</td>");

        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='text-align:left' class='topborder'>C</td>");
        sb.Append("<td style='text-align:left'  class='signborder'>35% - 44%</td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style=' text-align:left' class='topborder'>D</td>");
        sb.Append("<td style='text-align:left' class='signborder'>BELOW 35%</td>");
        sb.Append("<td style='text-align:left' class='signborder'>RESULT DECLARED ON:" + curdate + "</td>");
        sb.Append("</tr>");
        sb.Append("</tr>");

        sb.Append("</table>");


        sb.Append("</div>");

        return sb.ToString();
    }
    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public string GetCollageMarksHead()
    {
        sb = new StringBuilder();

        sb.Append(" <tr>");
        sb.Append(" <td class='header' >SUBJECTS</td>");
        sb.Append(" <td class='header' colspan='2'>UNIT I <br> (A)</td>");
        sb.Append(" <td class='header' colspan='2'>SEMESTER I <br> (B)</td>");
        sb.Append(" <td class='header' colspan='2'>UNIT II <br> (C)</td>");
        sb.Append(" <td class='header' colspan='2'>SEMESTER II <br> (D)</td>");
        sb.Append(" <td class='header' colspan='2'>GRAND TOTAL <br>E=A+B+C+D</td>");
        sb.Append(" <td class='header' colspan='2'>AVERAGE <br>(E/2)</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append(" <td class='header'>  &nbsp;</td>");
        sb.Append(" <td class='header'>  MAX</td>");
        sb.Append(" <td class='header'>  OBTAINED</td>");
        sb.Append(" <td class='header'>  MAX</td>");
        sb.Append(" <td class='header'>  OBTAINED</td>");
        sb.Append(" <td class='header'>  MAX</td>");
        sb.Append(" <td class='header'>  OBTAINED</td>");
        sb.Append(" <td class='header'>  MAX</td>");
        sb.Append(" <td class='header'>  OBTAINED</td>");
        sb.Append(" <td class='header'>  MAX</td>");
        sb.Append(" <td class='header'>  OBTAINED</td>");
        sb.Append(" <td class='header'>  &nbsp;</td>");
        sb.Append("</tr>");

        return sb.ToString();
    }

    public string GetCollageMarks(DataTable dt)
    {
  
        StringBuilder markshtml = new StringBuilder();
        StringBuilder Gradehtml = new StringBuilder();
        absent = operation.ExecuteScalar4Command(@"select * from tbl_absentmark");
        bool only_For_grade = true;
        List<int> groupid = new List<int>();
        foreach (DataRow row in dt.Rows)
        {

            if (row["group_id"].ToString() == "0")
            {
                if (row["only_For_grade"].ToString() == "0")
                {
                    only_For_grade = false;
                    markshtml.Append(GetCollageMarksTR(row));
                }
                else
                {
                    Gradehtml.Append(GetCollageMarksTR(row));
                }
            }
            else
            {
                if (!groupid.Contains((Int32)row["group_id"]))
                {
                    groupid.Add((Int32)row["group_id"]);
                    if (row["only_For_grade"].ToString() == "0")
                    {
                        markshtml.Append(GetCollageMargmarks(dt, row["group_id"].ToString(), row["group_Name"].ToString() == "-" ? true : false));
                    }
                    else
                    {
                        Gradehtml.Append(GetCollageMargGrade(dt, row["group_id"].ToString(), row["group_Name"].ToString() == "-" ? true : false));
                    }

                }
                   
               
            }


        }
        markshtml.Append(GetCollageTotalMarkshtml(dt));
        markshtml.Append(Gradehtml.ToString());

        return markshtml.ToString();
    }

    public string GetCollageMargmarks(DataTable dt ,string groupid ,bool type )
    {
        sb = new StringBuilder();
        int unit1MaxMarks = 0, unit1MArks = 0, sem1MaxMarks = 0, sem1Marks = 0, unit2MaxMarks = 0,
            unit2Marks = 0, sem2MaxMarks = 0, sem2Marks = 0, totalMaxMarks = 0, totalMarks = 0,
            unit1Entry = 0, unit1Absent = 0, sem1Entry = 0, sem1Absent = 0, unit2Entry = 0,
            unit2Absent = 0, sem2Entry = 0, sem2Absent = 0;
        decimal AverageMarks = 0;
        int rowcount = 0;string margsubjectName = "-";
        foreach (DataRow row in dt.Rows)
        {
            if (row["group_id"].ToString() == groupid)
            {
                margsubjectName = row["group_Name"].ToString();
                rowcount++;
                unit1MaxMarks += Convert.ToInt32(row["unit1MaxMarks"]);
                unit1MArks += Convert.ToInt32(row["unit1Grade"]);
                sem1MaxMarks += Convert.ToInt32(row["sem1MaxMarks"]);
                sem1Marks += Convert.ToInt32(row["sem1Grade"]);
                unit2MaxMarks += Convert.ToInt32(row["unit2MaxMarks"]);
                unit2Marks += Convert.ToInt32(row["unit2Grade"]);
                sem2MaxMarks += Convert.ToInt32(row["sem2MaxMarks"]);
                sem2Marks += Convert.ToInt32(row["sem2Grade"]);

                totalMaxMarks += Convert.ToInt32(row["TotalMaxMarks"]);
                totalMarks += Convert.ToInt32(row["TotalObtainMarks"]);
                AverageMarks += Convert.ToDecimal(row["AverageMarks"]);

                unit1Entry += Convert.ToInt32(row["unit1Entry"]);
                sem1Entry += Convert.ToInt32(row["sem1Entry"]);
                unit2Entry += Convert.ToInt32(row["unit2Entry"]);
                sem2Entry += Convert.ToInt32(row["sem2Entry"]);

                unit1Absent += Convert.ToInt32(row["unit1Absent"]);
                sem1Absent += Convert.ToInt32(row["sem1Absent"]);
                unit2Absent += Convert.ToInt32(row["unit2Absent"]);
                sem2Absent += Convert.ToInt32(row["sem2Absent"]);

            }
        }
        if (type)
        {
            bool ischeck = false;
            foreach (DataRow row in dt.Rows)
            {
                if (row["group_id"].ToString() == groupid)
                {
                    if (ischeck)
                    {
                     
                        sb.Append("<tr>");
                        sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row["Title"] + "</td>");
                        sb.Append(" <td class='signborder'>" + row["unit1MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder'>" + row["sem1MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder'>" + row["unit2MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder'>" + row["sem2MaxMarks"] + "</td>");
                        sb.Append("</tr>");
                    }
                    else
                    {
                        ischeck = true;
                        sb.Append("<tr>");
                        sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row["Title"] + "</td>");

                        sb.Append(" <td class='signborder'>" + row["unit1MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + ((unit1Entry == unit1Absent) ? (unit1Absent > 0 ? absent : "") : unit1MArks.ToString()) + "</td>");

                        sb.Append(" <td class='signborder'>" + row["sem1MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + ((sem1Entry == sem1Absent) ? (sem1Absent > 0 ? absent : "") : sem1Marks.ToString()) + "</td>");

                        sb.Append(" <td class='signborder'>" + row["unit2MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + ((unit2Entry == unit2Absent) ? (unit2Absent > 0 ? absent : "") : unit2Marks.ToString()) + "</td>");

                        sb.Append(" <td class='signborder'>" + row["sem2MaxMarks"] + "</td>");
                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + ((sem2Entry == sem2Absent) ? (sem2Absent > 0 ? absent : "") : sem2Marks.ToString()) + "</td>");

                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : totalMaxMarks.ToString()) + "</td>");

                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : totalMarks.ToString()) + "</td>");

                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : AverageMarks.ToString()) + "</td>");

                        sb.Append("</tr>");
                    }
                }
            }
        }
        else
        {
            sb.Append("<tr>");
            sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + margsubjectName + "</td>");

            sb.Append(" <td class='signborder'>" + unit1MaxMarks + "</td>");
            sb.Append(" <td class='signborder'>" + ((unit1Entry == unit1Absent) ? (unit1Absent > 0 ? absent : "") : unit1MArks.ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + sem1MaxMarks + "</td>");
            sb.Append(" <td class='signborder'>" + ((sem1Entry == sem1Absent) ? (sem1Absent > 0 ? absent : "") : sem1Marks.ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + unit2MaxMarks + "</td>");
            sb.Append(" <td class='signborder'>" + ((unit2Entry == unit2Absent) ? (unit2Absent > 0 ? absent : "") : unit2Marks.ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + sem2MaxMarks + "</td>");
            sb.Append(" <td class='signborder'>" + ((sem2Entry == sem2Absent) ? (sem2Absent > 0 ? absent : "") : sem2Marks.ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : totalMaxMarks.ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : totalMarks.ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : AverageMarks.ToString()) + "</td>");

            sb.Append("</tr>");
        }
        
        return sb.ToString();
    }


    public string GetCollageMargGrade(DataTable dt, string groupid, bool type)
    {
        sb = new StringBuilder();
        int unit1MaxMarks = 0, unit1MArks = 0, sem1MaxMarks = 0, sem1Marks = 0, unit2MaxMarks = 0,
            unit2Marks = 0, sem2MaxMarks = 0, sem2Marks = 0, totalMaxMarks = 0, totalMarks = 0,
            unit1Entry = 0, unit1Absent = 0, sem1Entry = 0, sem1Absent = 0, unit2Entry = 0,
            unit2Absent = 0, sem2Entry = 0, sem2Absent = 0;
        decimal AverageMarks = 0;
        int rowcount = 0; string margsubjectName = "-";
        foreach (DataRow row in dt.Rows)
        {
            if (row["group_id"].ToString() == groupid)
            {
                margsubjectName = row["group_Name"].ToString();
                rowcount++;
                unit1MaxMarks += Convert.ToInt32(row["unit1MaxMarks"]);
                unit1MArks += Convert.ToInt32(row["unit1Grade"]);
                sem1MaxMarks += Convert.ToInt32(row["sem1MaxMarks"]);
                sem1Marks += Convert.ToInt32(row["sem1Grade"]);
                unit2MaxMarks += Convert.ToInt32(row["unit2MaxMarks"]);
                unit2Marks += Convert.ToInt32(row["unit2Grade"]);
                sem2MaxMarks += Convert.ToInt32(row["sem2MaxMarks"]);
                sem2Marks += Convert.ToInt32(row["sem2Grade"]);

                totalMaxMarks += Convert.ToInt32(row["TotalMaxMarks"]);
                totalMarks += Convert.ToInt32(row["TotalObtainMarks"]);
                AverageMarks += Convert.ToDecimal(row["AverageMarks"]);

                unit1Entry += Convert.ToInt32(row["unit1Entry"]);
                sem1Entry += Convert.ToInt32(row["sem1Entry"]);
                unit2Entry += Convert.ToInt32(row["unit2Entry"]);
                sem2Entry += Convert.ToInt32(row["sem2Entry"]);

                unit1Absent += Convert.ToInt32(row["unit1Absent"]);
                sem1Absent += Convert.ToInt32(row["sem1Absent"]);
                unit2Absent += Convert.ToInt32(row["unit2Absent"]);
                sem2Absent += Convert.ToInt32(row["sem2Absent"]);

            }
        }
        if (type)
        {
            bool ischeck = false;
            foreach (DataRow row in dt.Rows)
            {
                if (row["group_id"].ToString() == groupid)
                {
                    if (ischeck)
                    {

                        sb.Append("<tr>");
                        sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row["Title"] + "</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                          sb.Append(" <td class='signborder'>-</td>");
                     
                        sb.Append("</tr>");
                    }
                    else
                    {
                        ischeck = true;
                        sb.Append("<tr>");
                        sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row["Title"] + "</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");
                        sb.Append(" <td class='signborder'>-</td>");

                        string grossgrade = "";
                        grossgrade = Getgradeandpoints(Convert.ToDecimal(totalMarks), Convert.ToDecimal(totalMaxMarks), 0);
                        sb.Append(" <td class='signborder' rowspan='" + rowcount + "'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : grossgrade) + "</td>");



                        sb.Append("</tr>");
                    }
                }
            }
        }
        else
        {
            sb.Append("<tr>");
            sb.Append(" <td style='text-align: left;' class='signborder'> &nbsp;&nbsp;" + margsubjectName + "</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            string grossgrade = "";
            grossgrade = Getgradeandpoints(Convert.ToDecimal(totalMarks), Convert.ToDecimal(totalMaxMarks), 0);
            sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : grossgrade) + "</td>");


            sb.Append("</tr>");
        }

        return sb.ToString();
    }

    public string GetCollageTotalMarkshtml(DataTable dt)
    {
        sb = new StringBuilder();
        int unit1MaxMarks = 0, unit1MArks = 0, sem1MaxMarks = 0, sem1Marks = 0, unit2MaxMarks = 0,
            unit2Marks = 0, sem2MaxMarks = 0, sem2Marks = 0, totalMaxMarks = 0, totalMarks = 0,
            unit1Entry = 0, unit1Absent = 0, sem1Entry = 0, sem1Absent = 0, unit2Entry = 0,
            unit2Absent = 0, sem2Entry = 0, sem2Absent = 0;
        decimal AverageMarks = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (row["only_For_grade"].ToString() == "0" && row["for_only_display"].ToString() == "0")
            {
                unit1MaxMarks += Convert.ToInt32(row["unit1MaxMarks"]);
                unit1MArks += Convert.ToInt32(row["unit1Grade"]);
                sem1MaxMarks += Convert.ToInt32(row["sem1MaxMarks"]);
                sem1Marks += Convert.ToInt32(row["sem1Grade"]);
                unit2MaxMarks += Convert.ToInt32(row["unit2MaxMarks"]);
                unit2Marks += Convert.ToInt32(row["unit2Grade"]);
                sem2MaxMarks += Convert.ToInt32(row["sem2MaxMarks"]);
                sem2Marks += Convert.ToInt32(row["sem2Grade"]);
               
                totalMaxMarks += Convert.ToInt32(row["TotalMaxMarks"]);
                totalMarks += Convert.ToInt32(row["TotalObtainMarks"]);
                AverageMarks += Convert.ToDecimal(row["AverageMarks"]);

                unit1Entry += Convert.ToInt32(row["unit1Entry"]);
                sem1Entry += Convert.ToInt32(row["sem1Entry"]);
                unit2Entry += Convert.ToInt32(row["unit2Entry"]);
                sem2Entry += Convert.ToInt32(row["sem2Entry"]);

                unit1Absent += Convert.ToInt32(row["unit1Absent"]);
                sem1Absent += Convert.ToInt32(row["sem1Absent"]);
                unit2Absent += Convert.ToInt32(row["unit2Absent"]);
                sem2Absent += Convert.ToInt32(row["sem2Absent"]);

            }
        }
        sb.Append("<tr>");
        for (int i = 0; i < 12; i++)
        {
            sb.Append(" <td class='signborder'>&nbsp;</td>");
        }
        sb.Append("<tr   style='font-weight: bold;'>");
        sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;GRAND TOTAL</td>");

        sb.Append(" <td class='signborder'>" + unit1MaxMarks + "</td>");
        sb.Append(" <td class='signborder'>" + ((unit1Entry == unit1Absent) ? (unit1Absent > 0 ? absent : "") : unit1MArks.ToString()) + "</td>");

        sb.Append(" <td class='signborder'>" + sem1MaxMarks + "</td>");
        sb.Append(" <td class='signborder'>" + ((sem1Entry == sem1Absent) ? (sem1Absent > 0 ? absent : "") : sem1Marks.ToString()) + "</td>");

        sb.Append(" <td class='signborder'>" + unit2MaxMarks + "</td>");
        sb.Append(" <td class='signborder'>" + ((unit2Entry == unit2Absent) ? (unit2Absent > 0 ? absent : "") : unit2Marks.ToString()) + "</td>");

        sb.Append(" <td class='signborder'>" + sem2MaxMarks + "</td>");
        sb.Append(" <td class='signborder'>" + ((sem2Entry == sem2Absent) ? (sem2Absent > 0 ? absent : "") : sem2Marks.ToString()) + "</td>");

        sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : totalMaxMarks.ToString()) + "</td>");

        sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : totalMarks.ToString()) + "</td>");

        sb.Append(" <td class='signborder'>" + (((unit1Entry + sem1Entry + unit2Entry + sem2Entry) == (unit1Absent + sem1Absent + unit2Absent + sem2Absent)) ? ((unit1Absent + sem1Absent + unit2Absent + sem2Absent) > 0 ? absent : "") : AverageMarks.ToString()) + "</td>");

        sb.Append("</tr>");

        return sb.ToString();
    }

    public string GetCollageMarksTR(DataRow row)
    {
        sb = new StringBuilder();
        if (row["only_For_grade"].ToString() == "0")
        {
            sb.Append("<tr>");
            sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row["Title"] + "</td>");

            sb.Append(" <td class='signborder'>" + row["unit1MaxMarks"] + "</td>");
            sb.Append(" <td class='signborder'>" + (((Int32)row["unit1Entry"] == (Int32)row["unit1Absent"]) ? ((Int32)row["unit1Absent"] > 0 ? absent : "") : row["unit1Grade"].ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + row["sem1MaxMarks"] + "</td>");
            sb.Append(" <td class='signborder'>" + (((Int32)row["sem1Entry"] == (Int32)row["sem1Absent"]) ? ((Int32)row["sem1Absent"] > 0 ? absent : "") : row["sem1Grade"].ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + row["unit2MaxMarks"] + "</td>");
            sb.Append(" <td class='signborder'>" + (((Int32)row["unit2Entry"] == (Int32)row["unit2Absent"]) ? ((Int32)row["unit2Absent"] > 0 ? absent : "") : row["unit2Grade"].ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + row["sem2MaxMarks"] + "</td>");
            sb.Append(" <td class='signborder'>" + (((Int32)row["sem2Entry"] == (Int32)row["sem2Absent"]) ? ((Int32)row["sem2Absent"] > 0 ? absent : "") : row["sem2Grade"].ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + row["TotalMaxMarks"] + "</td>");
            sb.Append(" <td class='signborder'>" + ((((Int32)row["unit1Entry"] + (Int32)row["sem1Entry"] + (Int32)row["unit2Entry"] + (Int32)row["sem2Entry"]) == ((Int32)row["unit1Absent"] + (Int32)row["sem1Absent"] + (Int32)row["unit2Absent"] + (Int32)row["sem2Absent"])) ? (((Int32)row["unit1Absent"] + (Int32)row["sem1Absent"] + (Int32)row["unit2Absent"] + (Int32)row["sem2Absent"]) > 0 ? absent : "") : row["TotalObtainMarks"].ToString()) + "</td>");

            sb.Append(" <td class='signborder'>" + ((((Int32)row["unit1Entry"] + (Int32)row["sem1Entry"] + (Int32)row["unit2Entry"] + (Int32)row["sem2Entry"]) == ((Int32)row["unit1Absent"] + (Int32)row["sem1Absent"] + (Int32)row["unit2Absent"] + (Int32)row["sem2Absent"])) ? (((Int32)row["unit1Absent"] + (Int32)row["sem1Absent"] + (Int32)row["unit2Absent"] + (Int32)row["sem2Absent"]) > 0 ? absent : "") : row["AverageMarks"].ToString()) + "</td>");

            sb.Append("</tr>");
        }
        else
        {
            sb.Append("<tr>");
            sb.Append(" <td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row["Title"] + "</td>");

            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            sb.Append(" <td class='signborder'>-</td>");
            string grossgrade = "";
            grossgrade = Getgradeandpoints(0, 10, Convert.ToDecimal(row["Percentage"]));
            sb.Append(" <td class='signborder'>" + ((((Int32)row["unit1Entry"] + (Int32)row["sem1Entry"] + (Int32)row["unit2Entry"] + (Int32)row["sem2Entry"]) == ((Int32)row["unit1Absent"] + (Int32)row["sem1Absent"] + (Int32)row["unit2Absent"] + (Int32)row["sem2Absent"])) ? (((Int32)row["unit1Absent"] + (Int32)row["sem1Absent"] + (Int32)row["unit2Absent"] + (Int32)row["sem2Absent"]) > 0 ? absent : "") : grossgrade) + " </td>");

            sb.Append("</tr>");
        }
       
        return sb.ToString();
    }


    public string StudentdatialsCollageResult(DataRow row)
    {
        sb = new StringBuilder();
       

        sb.Append("<div style='border-top: aliceblue;border-left: aliceblue;'>");
        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:15.0pt; font-family:Calibri; width:100%; height: 70px;'>");
        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;border-top: aliceblue;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[1].ColumnName + "</td>");
        sb.Append("<td style='text-align: left;border-top: aliceblue;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[2].ColumnName + "</td>");
        sb.Append("<td style='text-align: left;border-top: aliceblue;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[3].ColumnName + "</td>");
        sb.Append("<td style='text-align: left;border-top: aliceblue;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[4].ColumnName + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[1] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[2] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[3] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[4] + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[5].ColumnName + "</td>");
        sb.Append("<td style='text-align: left;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[6].ColumnName + "</td>");
        sb.Append("<td style='text-align: left;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[7].ColumnName + "</td>");
        sb.Append("<td style='text-align: left;' class='header'>&nbsp;&nbsp;" + row.Table.Columns[8].ColumnName + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[5] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[6] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[7] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + row[8] + "</td>");
        sb.Append("</tr>");

        sb.Append("</table>");
        sb.Append("</div>");

        return sb.ToString();
    }

    public string SignatureResultCollage(string std, DataRow row, DataTable dt_is_logo_header)
    {
        sb = new StringBuilder();

        sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'><tr>");

        sb.Append("<tr>");



        string signature = string.Format(@"select * from  (
 select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
) as A
left join  

(
 SELECT *
  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0} 
 )
 as B
 on a.BatchId=b.BatchId
 ) as final where 
BatchCode='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["Batch_Code"]).ToUpper());

        DataTable dt_for_signature_head = operation.GetTable4Command(signature);
        #region singnature
        string insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and Acadmicyear={2}", std, Convert.ToString(row["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td  style='vertical-align:bottom; width:15%;' align='center' class='noborder'>" + strResult1 + "<div style='border:none;'><b style='border-top: solid 1px;'>" + Convert.ToString(dt_for_signature_head.Rows[0]["FIRST_HEADER_NAME"]).ToUpper() + "</b></div></td>");
        insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId=2 and Acadmicyear={2}", std, Convert.ToString(row["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td  style='vertical-align:bottom; width:15%;padding-top: 100px;' align='center' class='noborder'>" + strResult1 + "<div style='border:none;'><b style='border-top: solid 1px;'>" + Convert.ToString(dt_for_signature_head.Rows[0]["SECOND_HEADER_NAME"]).ToUpper() + "</b></div></td>");

        insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId=3 and Acadmicyear={2}", std, Convert.ToString(row["Division"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult1 = operation.ExecuteScalar4Command(insertstatement);
        if (strResult1 != "")
        {
            var filePath1 = HttpContext.Current.Server.MapPath(strResult1);
            if (File.Exists(filePath1))
            {
                strResult1 = "<img src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(strResult1)) + "\"  style='width:158px;height:71px;'>";

            }
        }

        sb.Append("<td  style='vertical-align:bottom; width:15%;' align='center' class='noborder'>" + strResult1 + "<div style='border:none;'><b style='border-top: solid 1px;'>" + Convert.ToString(dt_for_signature_head.Rows[0]["THIRD_HEADER_NAME"]).ToUpper() + "</b></div></td>");
        #endregion

        if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]))
        {
            string barcode = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", row[0], row[1], row[8]);
            sb.Append("<td rowspan='5' style='text-align:center; width:15%; vertical-align:middle;'>");
            sb.Append("<img style='width: 129px; height: 111px;' src=\"" + barcode + "\"/></td>");

        }
        else
        {
            sb.Append("<td rowspan='5' style='text-align:left; width:15%;'></td>");
        }
        sb.Append("</tr>");



        sb.Append("</table>");

        return sb.ToString();
    }

    public string StudentdatialsforRemarkCollage( string reopen, string curdate,DataTable dt, DataTable dt_StudentRemark)
    {
        sb = new StringBuilder();

        int totalMaxMarks = 0, totalMarks = 0,absentCount=0,entryCount=0;
        foreach (DataRow row in dt.Rows)
        {
            if (row["only_For_grade"].ToString() == "0" && row["for_only_display"].ToString() == "0")
            {
                totalMaxMarks += Convert.ToInt32(row["TotalMaxMarks"]);
                totalMarks += Convert.ToInt32(row["TotalObtainMarks"]);
                absentCount += Convert.ToInt32(row["TotalAbsent"]);
                entryCount += Convert.ToInt32(row["TotalEntry"]);

            }
        }
        string result = "";
        decimal percentage = 0;
        try
        {
             percentage =
           Math.Round(
               Convert.ToDecimal(totalMarks) * 100 / Convert.ToDecimal(totalMaxMarks),
               2
           );
             result = percentage.ToString("0.00");
        }
        catch(Exception ex)
        {
            result = ex.Message.ToString();
        }
        
        sb.Append("<div style='border-top: aliceblue;border-left: aliceblue;'>");
        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:15.0pt; font-family:Calibri; width:100%; height: 70px;'>");
       

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>PERCENTAGE</b></td>");
        sb.Append("<td style='text-align: left;width: 30%;' class='signborder'>&nbsp;&nbsp;" + (entryCount > 0 && absentCount==0 ? result : "") + "</td>"); 
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>RESULT</b></td>");
        sb.Append("<td style='text-align: left;width: 30%;' class='signborder'>&nbsp;&nbsp;" + (entryCount > 0 ? (percentage >= 35 && absentCount == 0 ? "Passed and Promoted" : "Fail") : "") + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>CONDUCT</b></td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + dt_StudentRemark.Rows[0][1] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>COLLAGE REOPEN</b></td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;"+(reopen==""?"": reopen) +"</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>REMARK</b></td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;"+ dt_StudentRemark.Rows[0][2] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>RESULT ISSUED ON</b></td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + (curdate == "" ? "" : curdate) + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>P.E. GRADE</b></td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + dt_StudentRemark.Rows[0][3] + "</td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;<b>ATTNDANCE</b></td>");
        sb.Append("<td style='text-align: left;' class='signborder'>&nbsp;&nbsp;" + dt_StudentRemark.Rows[0][4] + "</td>");
        sb.Append("</tr>");

        sb.Append("</table>");
        sb.Append("</div>");

        return sb.ToString();
    }
    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrade");
            if (percent == 0)
            {
                if (outofmarks != 0)
                    percent = Convert.ToDecimal(total / outofmarks) * 100;
                else
                    percent = -1;
            }
            if (outofmarks != 0)
            {
                percent = decimal.Round(percent, 0, MidpointRounding.AwayFromZero);
                foreach (DataRow rgrade in dtgrade.Rows)
                {
                    bool isgrade = false;
                    string[] splititem = Convert.ToString(rgrade["Marks1"]).Split('-');
                    if (splititem.Length > 1)
                    {
                        foreach (string ss in splititem)
                            if (Convert.ToDecimal(ss) <= percent)
                            {
                                Grade = Convert.ToString(rgrade["grades1"]);
                                isgrade = true;
                                break;
                            }
                            else
                                Grade = "E";
                    }
                    else
                    {
                        if (Convert.ToDecimal(rgrade["Marks1"]) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["grades1"]);
                            isgrade = true;
                            break;
                        }
                        else
                            Grade = "F";
                    }
                    if (isgrade)
                        break;
                }
            }
            else
                Grade = "";
        }
        catch (Exception)
        {
            return null;
        }
        return Grade;
    }
}