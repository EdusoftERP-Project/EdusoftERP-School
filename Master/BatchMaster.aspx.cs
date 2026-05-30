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
using System.IO;
using System.Text;

public partial class Master_BatchMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static string InsertupdateBatchDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            Int32 sqno = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"if exists (select  seqence_no from 
tblbatchmaster
where acadmic_year={0})
begin 
select max (isnull (seqence_no,0))+1 from 
tblbatchmaster
where acadmic_year={0}
end 
else 
begin 
select
1
end ", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

            if (ilist[11] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblbatchmaster where 
lower(rtrim(ltrim(Batch_for)))=lower(rtrim(ltrim('{1}'))) and Acadmic_Year={11}) begin insert into tblbatchmaster(BatchCode,Batch_for,
Last_Roll_No,Max_student_Class,Admission_Fee,Month_Fee,Term_FeeI,ITLabfee,MaterialCharge,IDCard,Total_Fee,
Acadmic_Year,Created_By,Created_On,Tution_Fee,Term_FeeII,other_fee,maxstudent,Current_Strength,SchoolActivities,Sportsfee,
Bookfee,noofcomputermonth,nooftuitionmonth,formfee,Schoolfund,SecurityDeposit,RenewAdmission_Fee,seqence_no)values('{0}','{1}',{2},{3},
{4},{5},{6},{7},{8},{9},{10},{11},'{12}',GETDATE(),{13},{14},{15},{3},{3},{16},{17},{18},'{19}','{20}',{21},{22},{23},{24},{25}) select 100 end else begin select 150 end ",
ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], ilist[13], ilist[14], ilist[15], ilist[19], ilist[18], ilist[17], ilist[20], ilist[21], ilist[23], ilist[24], ilist[26], ilist[27], sqno);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tbladmissionfeemaster where acadmic_year={0} and class_name='{1}' and Batch_Code='{2}')
begin select 456 end else begin select 250  end", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[25], ilist[0]));

                if (Convert.ToInt32(insertstatement) == 250)
                {
                    insertstatement = string.Format(@"if exists(select * from tblbatchmaster where batch_id={13}  and Acadmic_Year={11})  begin update tblbatchmaster set
BatchCode='{0}',Batch_for='{1}',Last_Roll_No={2},Max_student_Class={3},Admission_Fee={4},maxstudent={3},Current_Strength={3},
Month_Fee={5},Term_FeeI={6},ITLabfee={7},MaterialCharge={8},IDCard={9},Total_Fee={10},Tution_Fee={14},Term_FeeII={15},
other_fee={16},Acadmic_Year={11},Created_By='{12}',modified_on= GETDATE(),SchoolActivities={17},Sportsfee={18},Bookfee={19},noofcomputermonth='{20}',
nooftuitionmonth='{21}',formfee={22},Schoolfund={23},SecurityDeposit={24},RenewAdmission_Fee={25}
where batch_id={13} select 50 end else begin select 150 
end ", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
    ilist[7], ilist[8], ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]),
    HttpContext.Current.Session["UserID"], ilist[12], ilist[13], ilist[14], ilist[15], ilist[19], ilist[18], ilist[17], ilist[20], ilist[21], ilist[23], ilist[24], ilist[26], ilist[27]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (Convert.ToString(strResult) == "50")
                    {
                        operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblclassmaster where acadmic_year={2} and BatchCode='{3}' and Class_Name='{1}')
begin update tblclassmaster set Class_Name='{0}' where Class_Name='{1}' and Acadmic_Year={2} end", ilist[1], ilist[25], Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[0]));

                        operationclass.ExecuteScalar4Command(string.Format(@"UPDATE tblbatchmaster set maxstudent=isnull(maxstudent,0) - (select isnull(Sum(MaxStudentPerClas),0) from
tblclassmaster where Acadmic_year={0} and BatchCode='{1}' and Class_Name='{2}') from tblbatchmaster where BatchCode='{1}' and Batch_for='{2}' and Acadmic_Year={0}",
                                   Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1]));
                    }
                }
                else
                    return "456";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails(string ID, string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql;
        string moti="";       
        if (batchcode.ToUpper() != "" && batchcode.ToUpper() != "0" && batchcode.ToUpper() != "null" && batchcode.ToUpper() != "SELECT" && batchcode.ToUpper() != "YYY")    
            {
                moti += "and upper(batchcode)='" + batchcode.ToUpper() + "'";                
            }
        try
        {
            if (ID == "0")
            {
                #region
                //sql = string.Format(@"select * from tblbatchmaster where acadmic_year={1} {0}   order by seqence_no ", moti,
                //     Convert.ToInt32(HttpContext.Current.Session["Year"]));
                #endregion
                sql = string.Format(@"select * from tblbatchmaster where acadmic_year={1} {0}   order by seqence_no ", moti,
                    Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
              {           
                sql = string.Format(@"select * from tblbatchmaster where acadmic_year={1} and
lower(ltrim(rtrim(Batch_Id)))={0}   order by seqence_no ",
      ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = opration.GetTable4Command(sql);
            HttpContext.Current.Session["moti143"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.April = Convert.ToInt32(row["SecurityDeposit"] == DBNull.Value ? 0 : row["SecurityDeposit"]);
                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.LastRollNumber = Convert.ToInt32(row["Last_Roll_No"]);
                    bussiness.MaxstudentClass = Convert.ToInt32(row["Max_student_Class"]);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(row["formfee"] == DBNull.Value ? "0" : row["formfee"] == "null" ? "0" : row["formfee"]);
                    bussiness.balanceamount = Convert.ToDecimal(row["RenewAdmission_Fee"] == DBNull.Value ? "0" : row["RenewAdmission_Fee"] == "null" ? "0" : row["RenewAdmission_Fee"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission_Fee"] == "" ? "0" : row["Admission_Fee"] == "null" ? "0" : row["Admission_Fee"]);
                    bussiness.monthfee = Convert.ToDecimal(row["Month_Fee"] == "" ? "0" : row["Month_Fee"] == "null" ? "0" : row["Month_Fee"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["tution_Fee"] == "" ? "0" : row["tution_Fee"] == "null" ? "0" : row["tution_Fee"]);
                    bussiness.TermFee = Convert.ToDecimal(row["Term_Feei"] == "" ? "0" : row["Term_Feei"] == "null" ? "0" : row["Term_Feei"]);
                    bussiness.TermFee2 = Convert.ToDecimal(row["Term_Feeii"] == "" ? "0" : row["Term_Feeii"] == "null" ? "0" : row["Term_Feeii"]);

                    bussiness.audiovisualfee = Convert.ToDecimal(row["ITLabfee"] == "" ? "0" : row["ITLabfee"] == "null" ? "0" : row["ITLabfee"]);
                    bussiness.Source = Convert.ToString(row["noofcomputermonth"]);
                    bussiness.Destination = Convert.ToString(row["nooftuitionmonth"]);
                    bussiness.IDCardFee = Convert.ToDecimal(row["IDCard"] == "" ? "0" : row["IDCard"] == "null" ? "0" : row["IDCard"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["other_fee"] == "" ? "0" : row["other_fee"] == "null" ? "0" : row["other_fee"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["MaterialCharge"] == "" ? "0" : row["MaterialCharge"] == "null" ? "0" : row["MaterialCharge"] == DBNull.Value ? "0" : row["MaterialCharge"]);
                    bussiness.CurrentStrength = Convert.ToInt32(Convert.ToString(row["Current_Strength"]) == "" ? "0" : Convert.ToString(row["Current_Strength"]));
                    bussiness.TotalFee = Convert.ToDecimal(row["Total_Fee"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
                    bussiness.AccountId = Convert.ToInt32(row["maxstudent"]);
                    bussiness.Mother_Email_Address = Convert.ToString(row["isactiveadmission"]).ToUpper();
                    bussiness.Father_Email_Address = Convert.ToString(row["isactiveReadmission"]).ToUpper();
                    bussiness.ComputerMonth = Convert.ToDecimal(row["SchoolActivities"] == "" ? "0" : row["SchoolActivities"] == "null" ? "0" : row["SchoolActivities"] == DBNull.Value ? 0 : row["SchoolActivities"]);
                    bussiness.TotalNoofMonth = Convert.ToDecimal(row["Sportsfee"] == "" ? "0" : row["Sportsfee"] == "null" ? "0" : row["Sportsfee"] == DBNull.Value ? 0 : row["Sportsfee"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Bookfee"] == "" ? "0" : row["Bookfee"] == "null" ? "0" : row["Bookfee"] == DBNull.Value ? 0 : row["Bookfee"]);
                    bussiness.GrandBalance = Convert.ToDecimal(row["Schoolfund"] == DBNull.Value ? "0" : row["Schoolfund"] == "" ? "0" : row["Schoolfund"] == "null" ? "0" : row["Schoolfund"]);
                    Int32 RollNumber = 0;
                    #region
                    //                    DataTable dtRollNumber=opration.GetTable4Command(
                    //                    string.Format(@"WITH tempory(roll_number)
                    //                            as(
                    //                            SELECT  *
                    //                            FROM    (select Roll_Number as N from tbladmissionfeemaster where batch_id={0} and acadmic_year={1}) t
                    //                            where   N not in (
                    //                            SELECT  Roll_Number  from tbladmissionfeemaster where batch_id={0} and isnull(IsCancelled,0)=0 and acadmic_year={1}
                    //    	                            )
                    //
                    //                            union all
                    //
                    //                            select l.Roll_Number + 1 as start
                    //                            from tbladmissionfeemaster as l
                    //                              left outer join tbladmissionfeemaster as r on l.Roll_Number + 1 = r.Roll_Number
                    //                            where r.Roll_Number is null and r.batch_id={0} and r.Acadmic_Year={1}
                    //                            )
                    //
                    //                            select * from tempory order by roll_number asc", bussiness.ID, bussiness.Year));

                    //Call store procedure to get mission roll_number
                    //if (dtRollNumber != null)
                    //    if (dtRollNumber.Rows.Count > 0)
                    //        RollNumber = Convert.ToInt32(Convert.ToString(dtRollNumber.Rows[0][0]) == "" ? "0" : dtRollNumber.Rows[0][0]);
                    //if no missing roll number found then take max roll number
                    #endregion

                    string[] parmaName = { "@Batch_Id", "@Class", "@Division", "@Year" };
                    object[] parmValue = { bussiness.ID, 0, "", bussiness.Year };
                    RollNumber = opration.ExecuteScalar("ddc_RolledBackOrders", parmaName, parmValue);

                    if (RollNumber == 0)
                        RollNumber = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"if((select count(*) from tbladmissionfeemaster where batch_id={0}  and Acadmic_Year={1})=0) begin 	select isnull(Last_Roll_No,0)+1 from tblbatchmaster where batch_id={0} and Acadmic_Year={1} end else begin  select max(isnull(roll_number,0)+1) from tbladmissionfeemaster where batch_id={0} and Acadmic_Year={1} end", bussiness.ID, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    bussiness.RollNumber = RollNumber;//Convert.ToInt32(opration.ExecuteScalar4Command(string.Format("select isnull(count(Roll_Number),0)+1 from tbladmissionfeemaster where Batch_ID={0}", bussiness.ID)));
                    ilist.Add(bussiness);
                }

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string Deletebatch(string Batchcode)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tbladmissionfeemaster where batchcode={0} and class_name={2} and acadmic_year={1}) 
                            begin 
                                 delete from tblbatchmaster where Batch_Code={0} and class_name={2}
                                 select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", Batchcode));
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static string GetBatchCode(string BatchCode)
    {
        OperationClass operation = new OperationClass();
        string sqlstatement = "";
        try
        {
            if (BatchCode.Trim() != "")
            {
                sqlstatement = operation.ExecuteScalar4Command(string.Format(@"if exists(
                                    select * from tblbatchcodemaster where batchcode='{0}' and acadmic_year={1})
                                    begin select 0 end else begin select -2 end", BatchCode, Convert.ToInt32(HttpContext.Current.Session["year"])));
            }
        }
        catch (Exception ex)
        {

        }
        return sqlstatement;
    }

    [WebMethod]
    public static void ViewFile(int ID1)
    {
        string FileName = "FeeStructure";

        try
        {
            String sql1 = "";
            int a = 1;

            string ab = DateTime.Now.ToString("dd/MM/yyyy");            

            DataTable dt = (DataTable)HttpContext.Current.Session["dt1"];
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sql1 = String.Format(@"select * from tblbatchmaster where Batch_ID={0} and   acadmic_year={1}", ID1, HttpContext.Current.Session["Year"]);
            DataTable dt8 = operation.GetTable4Command(sql1);
            DataTable dt10 = operation.GetTable4Command(String.Format(@"Select * from tblcompanymaster where companycode={0}", HttpContext.Current.Session["Year"]));

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            sb.Append("<table border='0px;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3'> <img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/> </td>");
            sb.Append("<td style='font-family:Times New Roman; color:#03789c; font-weight: 700; font-size: 22px;padding-left: 22px;'>" + orgdt.Rows[0]["Orgname"] + "</td> </tr>");
            sb.Append("</tr>");
            sb.Append("<tr> <td colspan='2' style='font-family:Times New Roman; font-weight: 400; font-size: 14px; word-wrap:break-word; color:#03789c;padding-left: 22px;' align='left'>" + orgdt.Rows[0]["address"] + "</td> </tr>");
            sb.Append("</tr>");
            sb.Append("<tr> <td style='font-family:Times New Roman; font-weight: 400; font-size: 17px; color:#03789c;padding-left: 22px;' align='left'> Tel:" + " " + orgdt.Rows[0]["telephoneno"] + " " + orgdt.Rows[0]["alternateno"] + "</td> </tr>");
            sb.Append("</table> <br> <br>");
            sb.Append("<center><table border='0px;'style=' padding - right: 139px;'>");
            sb.Append("<tr> <td style='width:0px;'> </td> <td style='font-family:Times New Roman; font-weight: 700; color:red; font-size: 25px;' align='center'> Fee Structure </td> </tr>");
            sb.Append("<tr> <td style='width:0px;'> </td> <td style='font-family:Times New Roman; font-weight: 700; font-size: 17px;' align='center'>" + dt8.Rows[0]["BatchCode"] + "</td> </tr> </table></center> ");
            sb.Append("<b> ____________________________________________________________________________________  </b>  ");
            sb.Append("<table border='0px;' style='width:100%'; >");
            sb.Append("<tr> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'> Academic  Year </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'>:" + " " + dt10.Rows[0]["acadmicyear"] + "</td>");
            sb.Append(" <td style='width:10px;'> </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'> Date </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'>:" + " " + ab + "</td> </tr>");
            sb.Append("<tr> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'> Student Code  </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'>:" + " " + "XXXX </td>");
            sb.Append("<td style='width:10px;'> </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'> Receipt No </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'>:" + " " + " XXXX </td> </tr>");
            sb.Append("<tr> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'> Student's Name  </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;' colspan='2'>:" + " " + "XXXX XXXX XXXX </td> </tr>");
            sb.Append("<tr> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'> Class  </td> <td style='font-family:Times New Roman; font-weight: 500; font-size: 19px;'>:" + " " + dt8.Rows[0]["Batch_for"] + "</td> </tr>");

            sb.Append("</table>");
            //sb.Append("<b> ____________________________________________________________________________________ </b>  ");
            sb.Append("<table border='0px;' style='margin-top: -75px;'>");
            sb.Append("<tr> <td style='font-weight:700;' colspan='4'>____________________________________________________________________________________  </td> </tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>Sr&nbsp;No.</td>");
            sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Particular </td>");
            sb.Append("<td style='width:250px;'> </td>");
            sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>  Amount(Rs.) </td> </tr>");
            sb.Append("<tr> <td style='font-weight:700;' colspan='4'>____________________________________________________________________________________  </td> </tr>");
            
            if (Convert.ToString(dt8.Rows[0]["Admission_Fee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Admission_Fee"]) != "" && Convert.ToString(dt8.Rows[0]["Admission_Fee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; color: red; font-family: Times New Roman;'> Admission Fee </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center' >" + Convert.ToString(dt8.Rows[0]["Admission_Fee"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["RenewAdmission_Fee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["RenewAdmission_Fee"]) != "" && Convert.ToString(dt8.Rows[0]["RenewAdmission_Fee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; color: blue; font-family: Times New Roman;'> Re-Admission Fee </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center' >" + Convert.ToString(dt8.Rows[0]["RenewAdmission_Fee"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["month_fee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["month_fee"]) != "" && Convert.ToString(dt8.Rows[0]["month_fee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Tuition Fee </td>");
                sb.Append("<td style='width:40px;'> </td>");
                var totalmonth = Convert.ToInt32(dt8.Rows[0]["month_fee"]) * 12;
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(totalmonth) + ".00</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["Tution_Fee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Tution_Fee"]) != "" && Convert.ToString(dt8.Rows[0]["Tution_Fee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Tuition Fee </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["Tution_Fee"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["Term_FeeI"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Term_FeeI"]) != "" && Convert.ToString(dt8.Rows[0]["Term_FeeI"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Term FeeI </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["Term_FeeI"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["Term_FeeII"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Term_FeeII"]) != "" && Convert.ToString(dt8.Rows[0]["Term_FeeII"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Term FeeII </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["Term_FeeII"]) + "</td> </tr>");
            }

            if (Convert.ToString(dt8.Rows[0]["ITLabfee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt8.Rows[0]["ITLabfee"]) != "0")
            {

                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Computer </td>");
                sb.Append("<td style='width:40px;'> </td>");
                string  countno = Convert.ToString(dt8.Rows[0]["Noofcomputermonth"]);
                var totalmonthcomp = 0;//computer
                if (countno =="1")//MONTHLY
                {
                    totalmonthcomp = Convert.ToInt32(dt8.Rows[0]["ITLabfee"]) * 12;
                }
                else if (countno == "2")//QUARTERLY
                {
                    totalmonthcomp = Convert.ToInt32(dt8.Rows[0]["ITLabfee"]) * 4;
                }
                else if (countno == "3") //HALF YEARLY
                {
                    totalmonthcomp = Convert.ToInt32(dt8.Rows[0]["ITLabfee"]) * 2;
                }
                else if (countno == "4") // YEARLY
                {
                    totalmonthcomp = Convert.ToInt32(dt8.Rows[0]["ITLabfee"]) * 1;
                }
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(totalmonthcomp) + ".00</td> </tr>");
            }
           
            if (Convert.ToString(dt8.Rows[0]["FormFee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["FormFee"]) != "" && Convert.ToString(dt8.Rows[0]["FormFee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Lab Fee </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["FormFee"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["IDCard"]) != "0.00" && Convert.ToString(dt8.Rows[0]["IDCard"]) != "" && Convert.ToString(dt8.Rows[0]["IDCard"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> I.D.Card & Class Photo </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["IDCard"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["MaterialCharge"]) != "0.00" && Convert.ToString(dt8.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt8.Rows[0]["MaterialCharge"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' valign='top'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> School Activities </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["MaterialCharge"]) + "</td> </tr>");
            }

            if (Convert.ToString(dt8.Rows[0]["SchoolActivities"]) != "0.00" && Convert.ToString(dt8.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt8.Rows[0]["SchoolActivities"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' valign='top'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Smart Class Fees </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["SchoolActivities"]) + "</td> </tr>");
            }

            if (Convert.ToString(dt8.Rows[0]["other_fee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["other_fee"]) != "" && Convert.ToString(dt8.Rows[0]["other_fee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' valign='top'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> I.T Fee   </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["other_fee"]) + "</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["Bookfee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt8.Rows[0]["Bookfee"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' valign='top'>" + a++ + "</td>");
                var ExamFee = Convert.ToInt32(dt8.Rows[0]["Bookfee"])* 2;

                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'> Exam Fee Term (I & II)    </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + ExamFee + ".00</td> </tr>");
            }
            if (Convert.ToString(dt8.Rows[0]["Schoolfund"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt8.Rows[0]["Schoolfund"]) != "0")
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;'>" + a++ + "</td>");

                sb.Append("<td style='font-size: 19px; font-weight:500; color:red; font-family: Times New Roman;'> Student Welfare Fund/School Development Fund </td>");
                sb.Append("<td style='width:40px;'> </td>");
                sb.Append("<td style='font-size: 19px; font-weight:500; font-family: Times New Roman;' align='center'> " + Convert.ToString(dt8.Rows[0]["Schoolfund"]) + "</td> </tr>");
            }
            sb.Append("<tr> <td style='font-weight:700;' colspan='4'>____________________________________________________________________________________ </td> </tr>");
            if (Convert.ToString(dt8.Rows[0]["Total_Fee"]) != "0.00" && Convert.ToString(dt8.Rows[0]["Total_Fee"]) != "" && Convert.ToString(dt8.Rows[0]["Total_Fee"]) != "0")
            {
                sb.Append("<tr>");                
                var abc = 0;
                if (Convert.ToString(dt8.Rows[0]["Admission_Fee"]) == null || Convert.ToString(dt8.Rows[0]["Admission_Fee"]) == "" || Convert.ToString(dt8.Rows[0]["Admission_Fee"]) == "NULL")
                    abc = 0;
                else
                    abc = Convert.ToInt32(dt8.Rows[0]["Admission_Fee"]);
                var RenwAdmission =  (Convert.ToInt32(dt8.Rows[0]["Total_Fee"]) + Convert.ToInt32(dt8.Rows[0]["RenewAdmission_Fee"])) - (abc + Convert.ToInt32(Convert.ToString(dt8.Rows[0]["Schoolfund"]) =="0.00" ? 0 : dt8.Rows[0]["Schoolfund"]));
                sb.Append("<td  colspan='2' style='font-size: 17px; font-weight:600; font-family: Times New Roman;'><span style='color:red;'> Admission Total Amount </span> : " + Convert.ToString(dt8.Rows[0]["Total_Fee"]) + "</td>");              
                sb.Append("<td  colspan='2' style='font-size: 17px; font-weight:600; font-family: Times New Roman;' ><span style='color:blue;'> &nbsp;&nbsp;&nbsp;&nbsp;Re-Admission Total Amount </span> : " + RenwAdmission + ".00</td> </tr> <br>");

            }
            sb.Append("<br> <tr> <td style='font-size: 19px; font-weight:700; font-family: Times New Roman;'>  </td>");           
            sb.Append("</tr> <br>");                        
            sb.Append("<table border='0px;'");
            sb.Append("<tr><br><br><br><td style='font-weight:500; font-size:19px;'> Generated By:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</td> <td style='font-weight:500; font-size:19px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Generated Date: " + DateTime.Now.ToString() + " </td>");          
            sb.Append("<tr> ");          
            sb.Append("</tr> </table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception e)
        {



        }


    }
    [WebMethod]
    public static void UpdateVisibilityAdmission(string ID, string Status)
    {
        OperationClass operation = new OperationClass();
        operation.ExecuteScalar4Command(string.Format(@"update  tblbatchmaster set isactiveadmission='{0}'  where batch_id={1}  ", Status, ID));
    }

    [WebMethod]
    public static void UpdateVisibilityReadmission(string ID, string Status)
    {
        OperationClass operation = new OperationClass();
        operation.ExecuteScalar4Command(string.Format(@"update  tblbatchmaster set isactiveReadmission='{0}'  where batch_id={1}  ", Status, ID));
    }
}
