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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.Text.RegularExpressions;

public partial class Master_BusDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string InsertupdateBusDetails(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "";

        DateTime date2 = Convert.ToDateTime(ilist[2].ToString());
        String dat = ilist[2].ToString();
       
        var date3 = date2.Date;
        var D = date3.Day;
        var M = date3.Month;
        var y = date3.Year;
        string monthStr = M.ToString("00");
        string daystr = D.ToString("00");
        string date4 = daystr.ToString() + "/" + monthStr.ToString() + "/" + y.ToString();
       
        DateTime date5 = Convert.ToDateTime(ilist[4].ToString());
        var date = date5.Date;
        var D1 = date.Day;
        var M1 = date.Month;
        var y1 = date.Year;
        string monthStr1 = M1.ToString("00");
        string daystr1 = D1.ToString("00");
        string datee = daystr1.ToString() + "/" + monthStr1.ToString() + "/" + y1.ToString();
        
        try
        {
            string insertstatement = "";
            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblbusdetailsinfo 
            where rtrim(ltrim(Serialno))='{0}' and rtrim(ltrim(RTORegistrationNo))='{1}' and stopname='{12}' and Acadmic_year={9}) 
            begin insert into tblbusdetailsinfo(Serialno, RTORegistrationNo, PUC_Date, Certificate_Date, Total_Student, Driver_Name, Driver_No, Attendant_Name, Attendant_Mobile_No, Acadmic_year, Created_by, Created_on,Modified_by,Modified_on,stopname,distance,pick,droptime,fare) values
            ('{0}','{1}','{2}','{3}',{4},'{5}','{6}','{7}','{8}', {9},  {10},  getdate(),{10},getdate(),'{12}','{13}','{14}','{15}','{16}')
select 100 end else begin select 150 end",
            ilist[0], ilist[1], date4, datee, ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),ilist[10],ilist[11],ilist[12],ilist[13],ilist[14],ilist[15]);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                string stureg= operationclass.ExecuteScalar4Command(string.Format(@"select count(applicant_type) from tblStudentRegisterforBus where acadmic_year={0} and Serialno={1}",HttpContext.Current.Session["Year"],ilist[0]));
                if (stureg == "0")
                {
                    insertstatement = string.Format(@"if exists(select * from tblbusdetailsinfo where Serialno='{0}' and Acadmic_year={10} and id={11})
begin update tblbusdetailsinfo set RTORegistrationNo='{1}',PUC_Date='{2}',Certificate_Date='{3}',Total_Student={4},Driver_Name='{5}', Driver_No='{6}',Attendant_Name='{7}', Attendant_Mobile_No='{8}', Modified_by={9}, Modified_on= getdate(),stopname='{12}',distance='{13}',pick='{14}',droptime='{15}',fare='{16}'  where Serialno='{0}' and Acadmic_year={10} and id={11}
select 50 end else begin select 10 end",
                                        ilist[0], ilist[1], date4, datee, ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                }
                else {
                    strResult = "20";
                }
            }
            //strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;


    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBusDetails(string r)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string total = "";
        int totalstudent=0,vacant=0;
        try
        {

            DataTable dtmain = new DataTable();
            dtmain.Columns.AddRange(new DataColumn[]
                {new DataColumn("Serial_No"),
                    new DataColumn("Id"),
                 new DataColumn("RTORegistrationNo"),
                  new DataColumn("PUC_Date"),
                   new DataColumn("Certificate_Date"),
                   new DataColumn("Total_Student"),
                   new DataColumn("Driver_Name"),
                   new DataColumn("Driver_No"),
                   new DataColumn("Attendant_Name"),
                   new DataColumn("Attendant_Mobile_No"),
                   new DataColumn("stopname"),
                    new DataColumn("distance"),
                    new DataColumn("pick"),
                    new DataColumn("droptime"),
                    new DataColumn("fare"),
                      new DataColumn("totalstudentallocated")
                }
                );

            DataRow row1 = dtmain.NewRow();
            DataView dvv = new DataView();
            string no;
            if (r == "0")
            {
                no = string.Format(@"select distinct RTORegistrationNo,Serialno from tblbusdetailsinfo where Acadmic_year={0} order by Serialno",HttpContext.Current.Session["Year"]);
            }
            else {
                no = string.Format(@"select distinct RTORegistrationNo,Serialno from tblbusdetailsinfo where RTORegistrationNo='{0}' and Acadmic_year={1} ", r,HttpContext.Current.Session["Year"]);
            }
            string sql = "";
            if (r == "0")
                sql = string.Format(@"select distinct RTORegistrationNo,id,Serialno,PUC_Date,Certificate_Date,Total_Student,Driver_Name,Driver_No, Attendant_Name, Attendant_Mobile_No,stopname,distance,pick,droptime,fare from tblbusdetailsinfo where acadmic_year={0} order by distance", Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                sql = string.Format(@"select id,Serialno,RTORegistrationNo,PUC_Date,Certificate_Date,Total_Student,Driver_Name,Driver_No, Attendant_Name, Attendant_Mobile_No,stopname,distance,pick,droptime,fare  from tblbusdetailsinfo where acadmic_year={0} and RTORegistrationNo='{1}' ", Convert.ToInt32(HttpContext.Current.Session["year"]), r);
           
            DataTable dt = opration.GetTable4Command(sql);
            DataTable busno;
            
            busno = opration.GetTable4Command(no);
           
        
            
             foreach (DataRow ro in busno.Rows){
                 DataTable dusdetails = opration.GetTable4Command(string.Format(@"select * from tblbusdetailsinfo where RTORegistrationNo='" + ro["RTORegistrationNo"] + "' and Serialno=" + ro["Serialno"] + " and Acadmic_year={0} order by distance",HttpContext.Current.Session["Year"]));
                 total = opration.ExecuteScalar4Command(string.Format(@"select count(applicant_type)applicant_type  from tblStudentRegisterforBus where Acadmic_year={0} and Serialno={1} and (IsCanceled=0 or IsCanceled is null)", HttpContext.Current.Session["Year"], ro["Serialno"]));
                 totalstudent = Convert.ToInt16(total);
               
                 foreach (DataRow fr in dusdetails.Rows) {
                     
                     row1["Serial_No"] = fr["Serialno"];
                     row1["Id"]=fr["id"];
                     row1["RTORegistrationNo"] = fr["RTORegistrationNo"];
                     row1["PUC_Date"] = fr["PUC_Date"];
                     row1["Certificate_Date"] = fr["Certificate_Date"];
                     row1["Total_Student"] = fr["Total_Student"];
                     row1["Driver_Name"] = fr["Driver_Name"];
                     row1["Driver_No"] = fr["Driver_No"];
                     row1["Attendant_Name"] = fr["Attendant_Name"];
                     row1["Attendant_Mobile_No"] = fr["Attendant_Mobile_No"];
                     row1["stopname"] = fr["stopname"];
                     row1["distance"] = fr["distance"];
                     row1["pick"] = fr["pick"];
                     row1["droptime"] = fr["droptime"];
                     row1["fare"] = fr["fare"];
                     row1["totalstudentallocated"] = totalstudent;

                     dtmain.Rows.Add(row1);
                     

                     row1 = dtmain.NewRow();
                 }
             
             }
            

           // if (dt.Rows.Count > 0)
                if (dtmain.Rows.Count > 0)
            {
                //foreach (DataRow row in dt.Rows)
                    foreach(DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Id"]);
                    bussiness.MenuName = Convert.ToString(row["Serial_No"]);
                    bussiness.FormNumber = Convert.ToString(row["RTORegistrationNo"]).ToUpper();
                    bussiness.DueDate = Convert.ToString(row["PUC_Date"]);
                    bussiness.CreatedDate = Convert.ToString(row["Certificate_Date"]);
                    bussiness.MaxstudentClass = Convert.ToInt32(row["Total_Student"]);
                    bussiness.Name = Convert.ToString(row["Driver_name"]);
                    bussiness.ClassStrength = Convert.ToInt64(row["Driver_No"]);
                    bussiness.Other_G_Name = Convert.ToString(row["Attendant_Name"]);
                    bussiness.GroupId = Convert.ToInt64(row["Attendant_Mobile_No"]);
                    bussiness.admissionstd = Convert.ToString(row["stopname"]);
                    bussiness.Address = Convert.ToString(row["distance"]);
                    bussiness.BankName = Convert.ToString(row["pick"]);
                    bussiness.TOB = Convert.ToString(row["droptime"]);
                    bussiness.Thursday = Convert.ToString(row["fare"]);
                    bussiness.Total2 = Convert.ToInt16(row["totalstudentallocated"]); // Drop time


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

}

  