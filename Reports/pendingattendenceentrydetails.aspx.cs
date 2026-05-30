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
using System.Globalization;



public partial class Reports_pendingattendenceentrydetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string predate = ""; string updatedDate = "";
        DataTable dtadmission2 = new DataTable();
        DataTable dtpredate1 = new DataTable();
        DataTable data1 = new DataTable();

        string condition = "", condition1 = "";
        string BatchCode = "PREPRIMARY";
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (batchcode == "2")
            {


                condition1 += "and  (ltrim(rtrim(a.Batch_Code)) like 'pre%' and a.Batch_Code in ("+ BatchCodeList + ")) ";

                condition += "and  (ltrim(rtrim(a.Batch_Code)) like 'pre%' and a.Batch_Code in (" + BatchCodeList + ")) ";

            }

            string selectstatement = string.Format(@"select class_id, division ,class_name,AssigneTeacher,teacher_code from 
dbo.tblclassmaster
where acadmic_year={0} and (batchcode like 'pre%' and  batchcode in ({1})) ORDER BY CASE class_name
         WHEN 'NURSERY' THEN 3
         WHEN 'JR KG' THEN 2
         WHEN 'SR KG' THEN 1
    ELSE 0
END DESC, class_id asc", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pre%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);


                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                    updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pre%' and class_name='{1}' and division='{2}'",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                  Convert.ToString(dr["division"]));
                    dtpredate1 = opration.GetTable4Command(updatedDate);
                }

                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                    predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");


                }


                string con = string.Format(@"select mobile_no  from tblteachermaster where teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);



                BusinessEntities bussiness = new BusinessEntities();
                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);

                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }

                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }
                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();
       
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string predate = ""; string updatedDate = "";
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();
        DataTable dtpredate1 = new DataTable();
        string condition = "", condition1 = "";
        string BatchCode = "PRIMARY";
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (batchcode == "2")
            {


                condition1 += "and  (ltrim(rtrim(a.Batch_Code)) like 'pri%' and a.batch_code in ("+BatchCodeList+")) ";

                condition += "and  (ltrim(rtrim(a.Batch_Code)) like 'pri%' and a.batch_code in ("+BatchCodeList+")) ";

            }

            string selectstatement = string.Format(@"select class_id, division ,class_name,AssigneTeacher,teacher_code,seqence_no from dbo.tblclassmaster
  a join tblbatchmaster xx on a.BatchCode=xx.BatchCode and a.Class_Name=xx.Batch_for and a.Roman_Keyword=xx.Batch_for and a.acadmic_year=xx.Acadmic_Year
where a.acadmic_year={0} and (a.batchcode like 'pri%' and  a.batchcode in ({1}))
ORDER BY  seqence_no,division
", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pri%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                    updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pri%' and class_name='{1}' and division='{2}'",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                  Convert.ToString(dr["division"]));

                    dtpredate1 = opration.GetTable4Command(updatedDate);
                }

                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                   predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");
                
                  
                }


                string con = string.Format(@"select mobile_no  from tblteachermaster where 
teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);
              


                BusinessEntities bussiness = new BusinessEntities();

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);

                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        //else if (Convert.ToString(dtpredate.Rows[0][0]) == startdate)
                        //{
                        //    bussiness.Datenew = "No Pending";
                        //}
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }




                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }

                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }

            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string predate = "";
        string updatedDate = "";
        DataTable dtadmission2 = new DataTable();
        DataTable dtpredate1 = new DataTable();
        DataTable data1 = new DataTable();

        string condition = "", condition1 = "";
        string BatchCode = "SECONDARY";
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (batchcode == "3")
            {


                condition1 += "and  (ltrim(rtrim(a.Batch_Code)) like 'seco%' and a.batch_code in ("+BatchCodeList+")) ";

                condition += "and  (ltrim(rtrim(a.Batch_Code)) like 'seco%' and a.batch_code in ("+BatchCodeList+")) ";

            }

            string selectstatement = string.Format(@"select class_id, division ,class_name,AssigneTeacher,teacher_code,seqence_no from dbo.tblclassmaster 
a join tblbatchmaster xx on a.BatchCode=xx.BatchCode and a.Class_Name=xx.Batch_for and a.Roman_Keyword=xx.Batch_for and a.acadmic_year=xx.Acadmic_Year
where a.acadmic_year={0} and (a.batchcode like 'seco%' and  a.batchcode in ({1}))
ORDER by seqence_no,division", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'sec%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                     updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'sec%' and class_name='{1}' and division='{2}'",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                   Convert.ToString(dr["division"]));
                     dtpredate1 = opration.GetTable4Command(updatedDate);
                }


                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                    predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");


                }

                string con = string.Format(@"select mobile_no  from tblteachermaster where teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);



                BusinessEntities bussiness = new BusinessEntities();
                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);
                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }
                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }
                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> getjrcollege(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtpredate1 = new DataTable();
        string predate = "";string updatedDate="";
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();

        string condition = "", condition1 = "";
        string BatchCode = "JR.COLLEGE";
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (batchcode == "4")
            {


                condition1 += "and  (ltrim(rtrim(a.Batch_Code)) like 'jr.%' and a.batch_code in ("+BatchCodeList+"))";

                condition += "and  (ltrim(rtrim(a.Batch_Code)) like 'jr.%' and a.batch_code in ("+BatchCodeList+"))";

            }

            string selectstatement = string.Format(@"select distinct division ,class_name,AssigneTeacher,teacher_code,seqence_no  from dbo.tblclassmaster
a join tblbatchmaster xx on a.BatchCode=xx.BatchCode and a.Class_Name=xx.Batch_for and a.Roman_Keyword=xx.Batch_for and a.acadmic_year=xx.Acadmic_Year
where a.acadmic_year={0} and (a.batchcode like 'jr.%' and  a.batchcode in ({1}) 
ORDER BY  seqence_no,division", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'jr%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                    updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'jr%' and class_name='{1}' and division='{2}'",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                  Convert.ToString(dr["division"]));
                    dtpredate1 = opration.GetTable4Command(updatedDate);
                }

                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                    predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");


                }

                string con = string.Format(@"select mobile_no  from tblteachermaster where Teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);



                BusinessEntities bussiness = new BusinessEntities();
                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);
                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }
                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }


                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }








    [WebMethod]
    public static List<BusinessEntities> GetPreviousDate(string batch_id, string Class, string division, string startdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussinesss = new BusinessEntities();
        try
        {
            string condition = "";
            string updatedDate = "";
           
            //            string updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
            //where acadmic_year={0} and batch_code='{1}' and class_name='{3}' and division='{4}' and semester={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, semester, Class.Trim(), division);


             updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code='{1}' and class_name='{2}' and division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, Class, division);


            DataTable dt = opration.GetTable4Command(updatedDate);

            if (Convert.ToString(dt.Rows[0][0]) != startdate)
            {
                updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code='{1}' and class_name='{2}' and division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, Class, division);

                DataTable dt1 = opration.GetTable4Command(updatedDate);
                HttpContext.Current.Session["previousDate"] = dt1;
                if (dt1.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt1.Rows)
                        bussinesss.Date = Convert.ToString(rows["AttendenceDate"]);
                    ilist.Add(bussinesss);
                }
                else
                {
                    bussinesss.Date = "0";
                }
            }
            else
            {



                HttpContext.Current.Session["previousDate"] = dt;
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt.Rows)
                        bussinesss.Date = Convert.ToString(rows["AttendenceDate"]);
                    ilist.Add(bussinesss);
                }
                else
                {
                    bussinesss.Date = "0";
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> Getteacher(string division, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select AssigneTeacher from tblclassmaster where acadmic_year={0} and
          class_name='{1}' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, division);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["AssigneTeacher"]).ToUpper();

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    //[WebMethod]
    //public static List<string> getdata(string startdate, string BatchCode, string ClassID, string Division, string predate, string Teacher)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    DataTable dtadmission = new DataTable();
    //    DataTable dt= new DataTable();

    //    try 
    //    {
    //        string cno = string.Format(@"select mobile_no from tblteachermaster where Teacher_name='{0}'", Teacher, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        DataTable dt1 = opration.GetTable4Command(cno);

    //        dt.Columns.AddRange(new DataColumn[]
    //                        {
    //                        new DataColumn("startdate"),      
    //                        new DataColumn("BatchCode"),
    //                        new DataColumn("ClassID"),                
    //                        new DataColumn("predate"),       
    //                        new DataColumn("Division"),
    //                        new DataColumn("Teacher"),
    //                         new DataColumn("mobile_no")

    //                        }
    //           );

    //        DataRow dr = dt.NewRow();
    //        dr[0] = startdate;
    //        dr[1] = BatchCode;
    //        dr[2] = ClassID;
    //        dr[3] = predate;
    //        dr[4] = Division;
    //        dr[5] = Teacher;
    //        dr[6] = Convert.ToString(dt1.Rows[0][0]);


    //        dt.Rows.Add(dr);//this will add the row at the end of the datatable
    //        if (dtadmission.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dtadmission.Rows)
    //            {
    //                BusinessEntities bussiness = new BusinessEntities();

    //                bussiness.StudentCode = Convert.ToString(row["code"]);
    //                bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
    //                bussiness.RollNumber = Convert.ToInt32(row["RN"]);
    //                bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
    //                bussiness.Gender = Convert.ToString(row["Gender"]).ToUpper();
    //                bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
    //                bussiness.GRNumber = Convert.ToString(row["GR"]);
    //                bussiness.Date = Convert.ToString(row["date"]);
    //                bussiness.strClass = Convert.ToString(row["STD"]).ToUpper();
    //                bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
    //                ilist.Add(bussiness);
    //            }
    //        }
    //    }
    //     catch (Exception ex)
    //    {

    //    }
    //    return ilist;
    //}

    [WebMethod]
    public static List<BusinessEntities> getdata(string startdate, string BatchCode, string ClassID, string Division, string predate, string Teacher)
    {
      //  List<string> ilist = new List<string>();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        int i;
        try
        {

    

            if (predate == "")
            {
                string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'",Convert.ToInt32(HttpContext.Current.Session["Year"]),ClassID,Division);
                DataTable dtpdate = opration.GetTable4Command(pdate);
           
              predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");
             
            }



            if (Teacher == "" || Teacher=="0")
            {
                Teacher = " ";
                string NUMBER = "NA";
               
                dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("startdate"),      
                    new DataColumn("BatchCode"),
                    new DataColumn("ClassID"),                
                    new DataColumn("predate"),       
                    new DataColumn("Division"),
                    new DataColumn("Teacher"),
                    new DataColumn("mobile_no")
                
                    }
                 );

                DataRow dr = dt.NewRow();
                dr[0] = startdate;
                dr[1] = BatchCode;
                dr[2] = ClassID;
                dr[3] = predate;
                dr[4] = Division;
                dr[5] = Teacher;
                dr[6] = NUMBER;
                dt.Rows.Add(dr);//this will add the row at the end of the datatable


                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Board = NUMBER;
                        bussiness.BookName = BatchCode;
                        bussiness.City = ClassID;
                        bussiness.Division = Division;
                        bussiness.Datenew = predate;
                        bussiness.StuAddress = Teacher;
                        bussiness.Date = startdate;


                        ilist.Add(bussiness);
                    }
                }

            }
            else
            {
                string cno = string.Format(@"select mobile_no from tblteachermaster where Teacher_name='{0}'", Teacher, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt1 = opration.GetTable4Command(cno);

                dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("startdate"),      
                    new DataColumn("BatchCode"),
                    new DataColumn("ClassID"),                
                    new DataColumn("predate"),       
                    new DataColumn("Division"),
                    new DataColumn("Teacher"),
                     new DataColumn("mobile_no")
                
                    }
                   );

                DataRow dr = dt.NewRow();
                dr[0] = startdate;
                dr[1] = BatchCode;
                dr[2] = ClassID;
                dr[3] = predate;
                dr[4] = Division;
                dr[5] = Teacher;
                dr[6] = Convert.ToString(dt1.Rows[0][0]);

                dt.Rows.Add(dr);//this will add the row at the end of the datatable


                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Board = Convert.ToString(dt1.Rows[0][0]);
                        bussiness.BookName = BatchCode;
                        bussiness.City = ClassID;
                        bussiness.Division = Division;
                        bussiness.Datenew = predate;
                        bussiness.StuAddress = Teacher;
                        bussiness.Date = startdate;


                        ilist.Add(bussiness);
                    }
                }

            }

            

            

          //  dt.Rows.Add(dr);//this will add the row at the end of the datatable

           

        }
        catch (Exception ex)
        {
            throw;

        }
        return ilist;
    }
  
    

}