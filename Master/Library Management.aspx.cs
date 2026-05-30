using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;//datatable
using System.Globalization;//for date timeformat




public partial class Reports_Library_Management : System.Web.UI.Page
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
    public static List<BusinessEntities> Getbookdetails(string startdate, string enddate, string student, string batchcode, string isreturned)
    {
         DataTable datamission=new DataTable();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1="", orderClause = "";
            DateTime datestart = new DateTime(); DataTable dtmain = new DataTable();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,c.created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                //orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.student_code))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (isreturned == "1")
            {
                condition =  isreturned="0";
            }
           

            int ii = 0;
            string sqladmis = "";
           
//                sqladmis = string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) [Roll No],a.student_code as Code,roman_keyword+'/'+a.division 'STD',
//Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,isnull(a.Created_By,0)Created_By,username,
//convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
// from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d,tblclassmaster e,tblusermaster f  where  a.student_code=d.student_code and 
//a.acadmic_year = b.acadmic_year and  a.class_name=e.class_name and a.acadmic_year={0} and a.Created_By='{1}' and a.Created_By=f.userid and isreturned={2}{3} ",
//   Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), condition, condition1);

            sqladmis = string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) [Roll No],a.student_code as Code,roman_keyword+'/'+a.division 'STD',
            Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,isnull(a.Created_By,0)Created_By,username,
            convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
             from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d,tblclassmaster e,tblusermaster f  where  a.student_code=d.student_code and 
           a.class_name=e.class_name and a.Created_By='{1}' and a.Created_By=f.userid and isreturned={2}{3} ",
Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), condition, condition1);
            
            DataTable dtadmission = operation.GetTable4Command(sqladmis);
                if (dtadmission.Rows.Count > 0)
                {
                    //HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Name", "STD", "Roll No", "Booktitle", "Author", "Issue Date", "DueDate", "IsReturned");
                    dtmain.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr No"),    
                                new DataColumn("Name"),
                                new DataColumn("[Roll No]"), 
                                new DataColumn("Standard"),   //3    
                                new DataColumn("Book"),  
                                new DataColumn("Author"),        
                                new DataColumn("Issue Date"),               //6     
                                new DataColumn("Due Date"),   
                                new DataColumn("Issued By"),  //8           
                                });
                    DataView dvfilter = new DataView(dtadmission);
                    DataTable dttr = new DataTable();
                    DataTable dt = dvfilter.ToTable(true, "Roll No", "Name", "STD");
                    foreach (DataRow rows in dt.Rows)
                    {
                        ii++;
                        DataView dvstudentwise = new DataView();

                        dvstudentwise = new DataView(dtadmission, " [Roll No]='" + Convert.ToString(rows["Roll No"]) + "' and Name='" + Convert.ToString(rows["Name"]) + "' and STD='" + Convert.ToString(rows["STD"]) + "' ", "Booktitle", DataViewRowState.OriginalRows);

                        DataRow row = dtmain.NewRow();


                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row[0] = Convert.ToString(ii);
                            row[1] = rr["Name"];
                            row[2] = rr["Roll No"]; 
                            row[3] = rr["STD"];
                            row[4] = rr["Booktitle"]; 
                            row[5] = rr["Author"];
                            row[6] = rr["Issue Date"];
                            row[7] = rr["DueDate"];
                            if (Convert.ToString(rr["IsReturned"]) == "0")
                                row[8] = rr["username"];
                            //else
                            //    row[8] = "Book Returned";
                        }
                        dtmain.Rows.Add(row);
                    }
                }
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        //bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchFor = Convert.ToString(row["STD"]);
                        bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                        bussiness.Date = Convert.ToString(row["issue Date"]);
                        bussiness.IsCencelled = Convert.ToBoolean(row["IsReturned"]);
                        
                            bussiness.Remarks = Convert.ToString(row["username"]);
                       
                        bussiness.BookName = Convert.ToString(row["Bookcode"]);
                        bussiness.Title = Convert.ToString(row["Booktitle"]);
                        bussiness.Author = Convert.ToString(row["Author"]);
                        bussiness.DueDate = Convert.ToString(row["DueDate"]);
                        ilist.Add(bussiness);
                    }
                    HttpContext.Current.Session["dt"] = dtmain;
                }
            }
        
        catch (Exception a)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> Getbookdetail12(string startdate, string enddate, string student, string batchcode, string isreturned)
    {

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "",condition1="", orderClause = "";
            DateTime datestart = new DateTime(); DataTable dtmain = new DataTable();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.student_code))) ='" + student.ToLower().Trim() + "'";
                    condition1 = condition + " and  rtrim(ltrim(lower(a.student_code))) ='" + student.ToLower().Trim() + "'";

                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 = condition + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (isreturned == "2")
            {
                condition = isreturned = "1";
            }


            int ii = 0;
            string sqladmis = "";

            sqladmis = string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) [Roll No],a.student_code as Code,roman_keyword+'/'+a.division 'STD',
Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,isnull(a.Created_By,0)Created_By,username,
convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d,tblclassmaster e,tblusermaster f  where a.student_code = d.student_code and
a.acadmic_year = b.acadmic_year and a.class_name=e.class_name and a.bookcode=c.bookcode and a.acadmic_year={0} and a.Created_By='{1}' and a.Created_By=f.userid and isreturned={2}{3} ",
Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), condition, condition1);
            DataTable dtadmission = operation.GetTable4Command(sqladmis);
            if (dtadmission.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Name", "STD", "Roll No", "Booktitle", "Author", "Issue Date", "DueDate", "IsReturned");
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr No"),   
                                new DataColumn("Name"),
                                new DataColumn("[Roll No]"), 
                                new DataColumn("Standard"),   //3    
                                new DataColumn("Book"),  
                                new DataColumn("Author"),        
                                new DataColumn("Return Date"),               //6     
                                 
                                new DataColumn("Collected By"),  //8           
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Roll No", "Name", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    DataView dvstudentwise = new DataView();

                    dvstudentwise = new DataView(dtadmission, " [Roll No]='" + Convert.ToString(rows["Roll No"]) + "' and Name='" + Convert.ToString(rows["Name"]) + "' and STD='" + Convert.ToString(rows["STD"]) + "' ", "Booktitle", DataViewRowState.OriginalRows);

                    DataRow row = dtmain.NewRow();


                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = Convert.ToString(ii); row[1] = rr["Name"];
                        row[2] = rr["Roll No"]; row[3] = rr["STD"];
                        row[4] = rr["Booktitle"]; row[5] = rr["Author"];
                        row[6] = rr["Issue Date"]; row[7] = rr["DueDate"];
                        if (Convert.ToString(rr["IsReturned"]) == "1")
                            row[7] = rr["username"];
                        //else
                        //    row[8] = "Book Returned";
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.BatchFor = Convert.ToString(row["STD"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.Date = Convert.ToString(row["issue Date"]);
                    bussiness.IsCencelled = Convert.ToBoolean(row["IsReturned"]);
                   
                        bussiness.Remarks = Convert.ToString(row["username"]);

                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Booktitle"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.DueDate = Convert.ToString(row["DueDate"]);
                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dt"] = dtmain;
            }
        }

        catch (Exception a)
        {
            return null;
        }

        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> Getbookdetail23(string startdate, string enddate, string student, string batchcode, string isreturned)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "",condition1="", orderClause = "";
            DateTime datestart = new DateTime(); DataTable dtmain = new DataTable();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.student_code))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (isreturned == "3")
            {
                condition = isreturned = "1";
            }


            int ii = 0;
            string sqladmis = "";

            sqladmis = string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) [Roll No],a.student_code as Code,roman_keyword+'/'+a.division 'STD',
Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,isnull(a.Created_By,0)Created_By,username,
convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned,isnull(Fine_Amount,0) Fine_Amount
 from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d,tblclassmaster e,tblusermaster f  where a.student_code=d.student_code and
a.acadmic_year = b.acadmic_year  and a.class_name=e.class_name and a.bookcode=c.bookcode and a.acadmic_year={0} and a.Created_By='{1}' and a.Created_By=f.userid and isreturned={2}{3} and Fine_Amount!=0",
Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), condition, condition1);
            DataTable dtadmission = operation.GetTable4Command(sqladmis);
            if (dtadmission.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Name", "STD", "Roll No", "Booktitle", "Author", "Issue Date", "DueDate", "IsReturned");
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr No"),   
                                new DataColumn("Name"),
                                new DataColumn("[Roll No]"), 
                                new DataColumn("Standard"),   //3    
                                new DataColumn("Book"),  
                                new DataColumn("Author"),        
                                new DataColumn("Return Date"),               //6     
                                new DataColumn("Due Date"), 
                                new DataColumn("Fine for late"),  //8           
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Roll No", "Name", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    DataView dvstudentwise = new DataView();

                    dvstudentwise = new DataView(dtadmission, " [Roll No]='" + Convert.ToString(rows["Roll No"]) + "' and Name='" + Convert.ToString(rows["Name"]) + "' and STD='" + Convert.ToString(rows["STD"]) + "' ", "Booktitle", DataViewRowState.OriginalRows);

                    DataRow row = dtmain.NewRow();


                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = Convert.ToString(ii);
                        row[1] = rr["Name"];
                           
                        row[2] = rr["Roll No"];
                        row[3] = rr["STD"];
                        row[4] = rr["Booktitle"]; 
                        row[5] = rr["Author"];
                        row[6] = rr["Issue Date"];
                        row[7] = rr["DueDate"];
                        if (Convert.ToString(rr["IsReturned"]) == "1")
                            row[8] = rr["Fine_Amount"];
                        //else
                        //    row[8] = "Book Returned";
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.BatchFor = Convert.ToString(row["STD"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.Date = Convert.ToString(row["issue Date"]);
                    bussiness.IsCencelled = Convert.ToBoolean(row["IsReturned"]);

                    bussiness.Remarks = Convert.ToString(row["Fine_Amount"]);

                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Booktitle"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.DueDate = Convert.ToString(row["DueDate"]);
                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dt"] = dtmain;
            }
        }

        catch (Exception a)
        {
            return null;
        }

        return ilist;

    }



    [WebMethod]
    public static void viewfile()
    {
        OperationClass op = new OperationClass();
        DataTable datamission = (DataTable)HttpContext.Current.Session["dt"];
        op.createpurchasehtml(datamission, "Library Management", "LIBRARY REGISTER", 0);


    }

    [WebMethod]
    public static void viewfile1()
    {
        OperationClass op = new OperationClass();
        DataTable datamission = (DataTable)HttpContext.Current.Session["dt"];
        op.createpurchasehtml(datamission, "Library Management", "LIBRARY REGISTER", 0);

    }

    [WebMethod]
    public static void viewfile2()
    {
        OperationClass op = new OperationClass();
        DataTable datamission = (DataTable)HttpContext.Current.Session["dt"];
        op.createpurchasehtml(datamission, "Library Management", "LIBRARY REGISTER", 0);

    }

    [WebMethod]
    public static void viewfile4()
    {
        OperationClass op = new OperationClass();
        DataTable datamission = (DataTable)HttpContext.Current.Session["dt"];
        op.createpurchasehtml(datamission, "Library Management", "LIBRARY REGISTER", 0);
    }




[WebMethod]
    public static List<BusinessEntities> Getbookdetail24(string startdate, string enddate, string student, string batchcode, string isreturned)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", orderClause = "";
            DateTime datestart = new DateTime(); DataTable dtmain = new DataTable();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition1 = condition1 + "   DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,b.created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition1 = condition1 + "  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by aconvert(varchar,created_on,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.student_code))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + "  batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (isreturned == "3")
            {
                condition = isreturned = "1";
            }


            int i = 0;
            string sqladmis = "";

            sqladmis = string.Format(@"select distinct ID,isnull((b.BookCategory),0)BookCategory,Category_name,Title,QuantityDestroyed,StudentCode,class,RollNo,FineAmount,remark from tblBookDestroyed b,tblbookcategorymaster c where {0} and b.BookCategory=c.bookcategoryID", condition1);
            DataTable dtadmission = operation.GetTable4Command(sqladmis);
           
                //HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Name", "STD", "Roll No", "Booktitle", "Author", "Issue Date", "DueDate", "IsReturned");
              
              
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                    bussiness.BookName = Convert.ToString(row["Category_name"]).ToString();
                    bussiness.Title = Convert.ToString(row["Title"]).ToLower();
                    bussiness.ReceiptNo = Convert.ToInt32(row["QuantityDestroyed"]);
                    bussiness.Remark1 = Convert.ToString(row["remark"]);
                    ilist.Add(bussiness);
                  

               
                }
                HttpContext.Current.Session["dt"] = dtadmission;
             
            }
        }

        catch (Exception a)
        {
            return null;
        }

        return ilist;

    }



}