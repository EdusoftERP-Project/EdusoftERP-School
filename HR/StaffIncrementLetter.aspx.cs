using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System.Data;
using System.Web.Services;
using System.Globalization;

public partial class HR_StaffIncrementLetter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }


    [WebMethod]
    public static string GetStaffDetails(string ID, string RadioVal)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string sql = string.Empty;
        DataTable dt;
        try
        {
            if (RadioVal == "1")
            {
                sql = string.Format(@" Select a.*,b.* from tbl_HRStaffSalary a,tbl_HRLeave b where a.StaffSalaryID=b.StaffID and StaffSalaryID='{0}' ", ID);
            }
            else
            {
                sql = string.Format(@"Select * from tbl_HRStaffIncrement where StaffID='{0}' and 
IncrementCount=(Select max(IncrementCount) from tbl_HRStaffIncrement where StaffID='{0}')", ID);
            }
            dt = operation.GetTable4Command(sql);
            strResult = operation.ConvertDataTableTojSonString(dt);
        }
        catch (Exception acc)
        {
        }
        return strResult;

    }


    [WebMethod]
    public static string InserUpdateConfirmation(List<string> ilist)
    {
        string strResult = "", insertStatement = "", updatestatement = "",IncrementNo="";
        OperationClass operation = new OperationClass();

        try
        {
            if (ilist[0] == "1")
            {
                IncrementNo = operation.ExecuteScalar4Command(string.Format(@"Select Max(isnull(IncrementCount,0)) from tbl_HRStaffIncrement where StaffId='{0}'", ilist[26]));

                if (IncrementNo == "")
                {
                    IncrementNo = "1";
                }
                else
                {
                    IncrementNo = Convert.ToString(Convert.ToInt32(IncrementNo)+1);
                }

                insertStatement = string.Format(@"if not exists (Select * from tbl_HRStaffIncrement where StaffId=0) begin insert into tbl_HRStaffIncrement
(StaffId,AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,EL,
CL,ML,SL,DL,OL,TotalLeave,IncrementDate,
Inc_AnumSalary,Inc_Basic,Inc_HRA,Inc_Conveyance,Inc_Special,Inc_Travel,Inc_Medical,Inc_Phone,Inc_AddOther,Inc_GrossSalary,
Inc_PF,Inc_ESI,Inc_ProTax,Inc_TDSIT,Inc_LIC,Inc_SubOther,Inc_TotalLess,Inc_NetSal,Inc_EL,Inc_CL,Inc_ML,Inc_SL,Inc_DL,Inc_OL,Inc_TotalLeave,CreatedOn,CreatedBy,IncrementCount)
Select StaffId,AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,EL,
CL,ML,SL,DL,OL,TotalLeave,'{28}',
{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},
{19},{20},{21},{22},{23},{24},{25},getDate(),{27},'{29}'
from tbl_HRStaffSalary a,tbl_HRLeave b
where a.staffsalaryID=b.StaffID and StaffID={26} select 10 end else begin select -10 end", ilist[25],
ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8],//9
ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15], ilist[16], ilist[18], ilist[19], //19
ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], HttpContext.Current.Session["UserID"], ilist[27],IncrementNo);//28


                strResult = operation.ExecuteScalar4Command(insertStatement);

                if (strResult == "10")
                {
                    //Updating tbl_HRStaffSalary
                    updatestatement = string.Format(@"if exists(Select * from tbl_HRStaffSalary where staffsalaryID={0})begin update tbl_HRStaffSalary
set AnumSalary={1},Basic={2},HRA={3},Conveyance={4},Special={5},Travel={6},Medical={7},Phone={8},AddOther={9},GrossSalary={10},PF={11},ESI={12},ProTax={13},TDSIT={14},
LIC={15},SubOther={16},TotalLess={17},NetSal={18},Modified_ON=getDate(),Modified_By={19} where staffsalaryID={0} select 10 end else begin select -10 end",
ilist[26], ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15], ilist[16], ilist[18], HttpContext.Current.Session["UserID"]);

                    strResult = operation.ExecuteScalar4Command(updatestatement);

                    if (strResult == "10")
                    {
                        //Updating tbl_HRLeave
                        updatestatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID={0})begin update tbl_HRLeave
set EL={1},CL={2},ML={3},SL={4},DL={5},OL={6},TotalLeave={7},Modified_ON=getDate(),Modified_By={8} where StaffID={0} select 10 end else begin select -10 end",
ilist[26], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], HttpContext.Current.Session["UserID"]);

                        strResult = operation.ExecuteScalar4Command(updatestatement);
                    }
                }


            }
            if (ilist[0] == "2")
            {
                //Updating tbl_HRStaffIncrement
                updatestatement = string.Format(@"if exists(Select * from tbl_HRStaffIncrement where StaffID={0})begin update tbl_HRStaffIncrement
set Inc_AnumSalary={1},Inc_Basic={2},Inc_HRA={3},Inc_Conveyance={4},Inc_Special={5},Inc_Travel={6},Inc_Medical={7},Inc_Phone={8},Inc_AddOther={9},Inc_GrossSalary={10},
Inc_PF={11},Inc_ESI={12},Inc_ProTax={13},Inc_TDSIT={14},Inc_LIC={15},Inc_SubOther={16},Inc_TotalLess={17},Inc_NetSal={18},Inc_EL={19},Inc_CL={20},Inc_ML={21},
Inc_SL={22},Inc_DL={23},Inc_OL={24},Inc_TotalLeave={25},ModifiedON=getDate(),ModifiedBy={26} where StaffID={0} and 
IncrementCount=(Select max(IncrementCount) from tbl_HRStaffIncrement where StaffID='{0}') select 100 end else begin select -100 end",
ilist[26], ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15], ilist[16], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], HttpContext.Current.Session["UserID"]);

                strResult = operation.ExecuteScalar4Command(updatestatement);

                if (strResult == "100")
                {
                    //Updating tbl_HRStaffSalary
                    updatestatement = string.Format(@"if exists(Select * from tbl_HRStaffSalary where staffsalaryID={0})begin update tbl_HRStaffSalary
set AnumSalary={1},Basic={2},HRA={3},Conveyance={4},Special={5},Travel={6},Medical={7},Phone={8},AddOther={9},GrossSalary={10},PF={11},ESI={12},ProTax={13},TDSIT={14},
LIC={15},SubOther={16},TotalLess={17},NetSal={18},Modified_ON=getDate(),Modified_By={19} where staffsalaryID={0} select 100 end else begin select -100 end",
ilist[26], ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15], ilist[16], ilist[18], HttpContext.Current.Session["UserID"]);

                    strResult = operation.ExecuteScalar4Command(updatestatement);

                    if (strResult == "100")
                    {
                        //Updating tbl_HRLeave
                        updatestatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID={0})begin update tbl_HRLeave
set EL={1},CL={2},ML={3},SL={4},DL={5},OL={6},TotalLeave={7},Modified_ON=getDate(),Modified_By={8} where StaffID={0} select 100 end else begin select -100 end",
ilist[26], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], HttpContext.Current.Session["UserID"]);

                        strResult = operation.ExecuteScalar4Command(updatestatement);
                    }
                }


            }

        }
        catch (Exception acc)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static void CreateConfirmationLetter(string ID, string Date)
    {
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster where CompanyCode={0}", HttpContext.Current.Session["year"]));

            DataTable dt = operation.GetTable4Command(string.Format(@"Select Convert(varchar(10),c.ConfirmationDate,104) offer,b.*,a.* 
from tbl_HRStaffIncrement a,tbl_HRInterviewMasternew b,tbl_HRStaffConfirmation c where a.StaffID={0} and a.StaffID=b.ID and a.StaffID=c.StaffID
and IncrementCount=(Select max(IncrementCount) from tbl_HRStaffIncrement where StaffID='{0}')", ID));

            DateTime date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //string FormatedDate = date1.ToString("MMMM dd,yyyy");
            string FormatedDate = date1.ToString("dd/MM/yyyy");

            DateTime date11 = DateTime.ParseExact(dt.Rows[0]["IncrementDate"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string IncrementDate = date11.ToString("MMMM yyyy"); 

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");
            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 15.0px; font-family:Calibri; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Book Antiqua;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OECLOGOTrans1.png")) + ");background-repeat: no-repeat;background-position:center;'>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'>" + orgdt.Rows[0]["trustname"] + "</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;'>" + orgdt.Rows[0]["Address"] + "</td>");
            //sb.Append("</tr>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;width:40%;'>" + orgdt.Rows[0]["Address"] + "</td>");
            //sb.Append("<td style='align:left;text-align:left;width:70%;'></td>");
            //sb.Append("</tr>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'>Email: " + orgdt.Rows[0]["emailAddress"].ToString().ToLower() + "<br/>Phone: " + orgdt.Rows[0]["phonenumber"] + "</td>");
            //sb.Append("</tr>");
            sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'>Date : " + FormatedDate + "<br/><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            string Names = operation.ExecuteScalar4Command(string.Format(@"select [dbo].[Arvind_InitCap]('{0}')", dt.Rows[0]["Name"]));
            sb.Append("<td style='align:left;text-align:left;' colspan='2'>" + Names + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            string Address = operation.ExecuteScalar4Command(string.Format(@"select [dbo].[Arvind_InitCap]('{0}')", dt.Rows[0]["Address"]));
            sb.Append("<td style='align:left;text-align:left;width:40%;''>" + Address + "</td>");
            sb.Append("<td style='align:left;text-align:left;width:70%;'></td>");
            sb.Append("</tr>");
            sb.Append("</br>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;font-weight:bold;' colspan='2'><u>INCREMENT LETTER</u></td>");
            sb.Append("</tr>");
            sb.Append("</br>");
            sb.Append("<tr>"); sb.Append("</br>");
            string[] StaffName = dt.Rows[0]["Name"].ToString().Split(' ');
            string Name = operation.ExecuteScalar4Command(string.Format(@"select [dbo].[Arvind_InitCap]('{0}')", StaffName[0]));
            sb.Append("<td style='align:left;text-align:left;text-transform:capitalize' colspan='2'>Dear " + Name + ",<br/><br/></td>");
            sb.Append("</tr>");
            sb.Append("</br>");            

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><p>Management is pleased to inform you that the recognition of your contribution, your anual CTC stands revised from Rs." + dt.Rows[0]["AnumSalary"] + "/- to Rs." + dt.Rows[0]["Inc_AnumSalary"] + "/- with effect from 1<sup>st</sup>" + IncrementDate + ".</p><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><p>We are happy to have you as an integral part of our Institution</p><br/></td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/>Your sincerely<br>" + orgdt.Rows[0]["CompanyName"] + "<br/></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;'><br/><br/><br/><br/>Authorised Signature </td>");
            //sb.Append("<td style='align:right;text-align:right;'>Authorised Signatory</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/><br/></td>");
            //sb.Append("</tr>");

            //sb.Append("<tr>");
            ////sb.Append("<td style='align:left;text-align:left;'>_______________________</td>");
            ////sb.Append("<td style='align:right;text-align:right;'>_______________________</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/></td>");
            //sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div>");
            sb.Append("</div>");

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/IncrementLetter.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/IncrementLetter.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch (Exception acc)
        {
        }
    }


    public static string MakeImageSrcData(string filename)
    {

        if (File.Exists(filename))
        {
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            byte[] filebytes = new byte[fs.Length];
            fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
            return "data:image/png;base64," +
              Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
        }
        else
        {
            return null;
        }
    }


}