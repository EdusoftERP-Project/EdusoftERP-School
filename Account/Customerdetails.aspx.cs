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
using System.Text;
using System.IO;

public partial class Document_StudentGRRegister : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "GRRegister")
        {
            NormalExcelFileGr("0");
        }
    }
    [WebMethod]
    public static List<BusinessEntities> Getstudentstatus(string batchcode, string checkbox)
    {
        OperationClass operation = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain1 = new DataTable();
        try
        {
            string condition = "";
            if (batchcode != "")
            {

                if (batchcode.Trim().ToUpper() == "0")
                {
                    condition += "";
                }
                else
                {
                    condition += "and CompanyExpense_Code =" + batchcode + "";
                }
            }
           
           

            string columnname = "";
            if (checkbox != "")
            {
                string[] val = checkbox.Split(',');
                if (val.Length > 0)
                    foreach (string ss in val)
                        switch (ss)
                        {
                            case "1":
                                if (columnname == "")
                                  //  columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode,d.Roman_Keyword+'/'+d.division AS Standard, a.roll_number RN,a.applicant_type as code";
                                    columnname += " CompanyExpense_Name";
                                
                                else
                                    columnname += " CompanyExpense_Name";
                                break;
                            case "2":
                                if (columnname == "")
                                    columnname += ", CompanyExpense_Address";
                                else
                                    columnname += " , CompanyExpense_Address";
                                break;
                            case "3":
                                if (columnname == "")
                                    columnname += ", State";
                                else
                                    columnname += ", State";
                                break;
                            case "4":
                                if (columnname == "")
                                    columnname += ", CompanyExpense_PhoneNo";
                                else
                                    columnname += ", CompanyExpense_PhoneNo";
                                break;
                            case "5":
                                if (columnname == "")
                                    columnname += ", CompanyExpense_FaxNo";
                                else
                                    columnname += ", CompanyExpense_FaxNo";
                                break;
                            case "6":
                                if (columnname == "")
                                    columnname += ", CompanyExpense_EmailID";
                                else
                                    columnname += ", CompanyExpense_EmailID";
                                break;
                            case "7":
                                if (columnname == "")
                                    columnname += ", Job_Of_Company";
                                else
                                    columnname += ", Job_Of_Company";
                                break;
                            case "8":
                                if (columnname == "")
                                    columnname += ", Proprieter_Name";
                                else
                                    columnname += ", Proprieter_Name";
                                break;
                            case "9":
                                if (columnname == "")
                                    columnname += ", Proprieter_Address";
                                else
                                    columnname += ", Proprieter_Address";
                                break;
                            case "10":
                                if (columnname == "")
                                    columnname += ", Proprieter_MobileNo";
                                else
                                    columnname += ", Proprieter_MobileNo";
                                break;
                            case "11":
                                if (columnname == "")
                                    columnname += ", Proprieter_EmailID";
                                else
                                    columnname += ", Proprieter_EmailID";
                                break;
//                           
                            case "12":
                                if (columnname == "")
                                    columnname += ", proprieter_panno";
                                else
                                    columnname += ", proprieter_panno";
                                break;

                            case "13":
                                if (columnname == "")
                                    columnname += ", gst_no";
                                else
                                    columnname += ", gst_no";
                                break;




                        }
            }
            else
                columnname = @"select CompanyIncome_Code,CompanyIncome_Name,CompanyIncome_Address,Job_Of_Company,CompanyIncome_PhoneNo,CompanyIncome_FaxNo,CompanyIncome_EmailID,ServiceTax_RegNo,Proprieter_Name,Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Acadamic_Year,Created_On,Created_By,Modified_On,Modified_By,Is_Cancel_Company,Rate,PanNO,TDS,proprieter_panno,TDS_Avalibility,Expirydate,gst_no from tblCompanyIncomeMaster";
            
            //DataTable dtadmission = operation.GetTable4Command(
            //         string.Format(@"select distinct a.batch_code,{2} from tblstudentmaster b,tbladmissionfeemaster a,tblbatchmaster c,tblclassmaster d where ltrim(rtrim(a.class_name))=ltrim(rtrim(d.class_name)) and a.batch_code=c.batchcode and  a.batch_code=d.batchcode and  a.Applicant_type = convert(varchar,b.student_code) and lower(Applicant_type)!='new' and isnull(iscancelled,0)=0 and a.division=d.division and a.acadmic_year={0}  {1} order by a.roll_number", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, columnname));

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select {2} from tblCompanyExpenseMaster where  Acadamic_Year={0}  {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, columnname));


            DataTable dtdetail = operation.GetTable4Command(string.Format(@"select distinct isnull(CompanyExpense_Code,0)CompanyExpense_Code,
isnull(CompanyExpense_Name,0)CompanyExpense_Name,isnull(CompanyExpense_Address,0)CompanyExpense_Address,isnull(Job_Of_Company,0)Job_Of_Company,
isnull(CompanyExpense_PhoneNo,0)CompanyExpense_PhoneNo,isnull(CompanyExpense_FaxNo,0)CompanyExpense_FaxNo,lower(isnull(CompanyExpense_EmailID,0))CompanyExpense_EmailID,
isnull(ServiceTax_RegNo,0)ServiceTax_RegNo,isnull(Proprieter_Name,0)Proprieter_Name,isnull(Proprieter_Address,0)Proprieter_Address,isnull(Proprieter_MobileNo,0)Proprieter_MobileNo,
isnull(Proprieter_EmailID,0)Proprieter_EmailID,isnull(Acadamic_Year,0)Acadamic_Year,isnull(Created_On,0)Created_On,isnull(Created_By,0)Created_By,isnull(Modified_On,0)Modified_On,
isnull(Modified_By,0)Modified_By,isnull(Is_Cancel_Company,0)Is_Cancel_Company,isnull(Rate,0)Rate,isnull(PanNO,0)PanNO,isnull(TDS,0)TDS,isnull(proprieter_panno,0)proprieter_panno,
isnull(TDS_Avalibility,0)TDS_Avalibility,isnull(gst_no,0)gst_no, isnull(State,0)State from tblCompanyExpenseMaster where  Acadamic_Year={0} {1}",
                                                Convert.ToInt32(HttpContext.Current.Session["year"]),condition));
            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("CompanyExpense_Code"),
                    new DataColumn("CompanyExpense_Name"),       new DataColumn("CompanyExpense_Address"),    //3    
                    new DataColumn("Job_Of_Company"),      new DataColumn("CompanyExpense_PhoneNo"),//5
                    new DataColumn("CompanyExpense_FaxNo") ,new DataColumn("CompanyExpense_EmailID"),    //7
                    new DataColumn("ServiceTax_RegNo"),      new DataColumn("Proprieter_Name"),//9
                    new DataColumn("Proprieter_Address") ,new DataColumn("Proprieter_MobileNo"),
                    });
                DataView dvstudentwise = new DataView();
                DataView dvfilter = new DataView(dtdetail);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "CompanyExpense_Code", "CompanyExpense_Name", "CompanyExpense_Address");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() == "YYY")
                        dvstudentwise = new DataView(dtdetail);
                    else
                        dvstudentwise = new DataView(dtdetail);
                    DataRow row = dtmain.NewRow();
                    
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = counts++; row[1] = rr["CompanyExpense_Code"];
                        row[2] = rr["CompanyExpense_Name"]; row[3] = rr["CompanyExpense_Address"]; row[4] = rr["Job_Of_Company"];
                        row[5] = rr["CompanyExpense_PhoneNo"]; row[6] = rr["CompanyExpense_FaxNo"]; row[7] = rr["CompanyExpense_EmailID"];
                        row[8] = rr["ServiceTax_RegNo"]; row[9] = rr["Proprieter_Name"]; row[10] = rr["Proprieter_Address"]; row[11] = rr["Proprieter_MobileNo"];
                    }
                    dtmain.Rows.Add(row);
                }

                DataTable data = new DataTable();
                data = dtadmission.Clone();
                int cnt = 0;
                foreach (DataRow row in dtdetail.Rows)
                {

                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    //bussiness.strClass = Convert.ToString(ClassID).ToUpper();
                    if (checkbox != "")
                    {
                        string[] val = checkbox.Split(',');
                        if (val.Length > 0)
                            foreach (string ss in val)
                                switch (ss)
                                {
                                    case "1":
                                        if (Convert.ToString(row["CompanyExpense_Name"]) == "NULL" || Convert.ToString(row["CompanyExpense_Name"]) == "")
                                        {
                                        bussiness.GRNumber = "-";
                                        }
                                        else
                                        {
                                            bussiness.GRNumber = Convert.ToString(row["CompanyExpense_Name"]);
                                        }
                                        break;
                                       // bussiness.RollNumber = Convert.ToInt32(row["CompanyIncome_Code"]);
                                       // break;
                                    //case "2":
                                    //    if(Convert.ToString(row["CompanyIncome_Name"]) == "NULL" || Convert.ToString(row["CompanyIncome_Name"]) == "")
                                    //    {
                                    //    bussiness.GRNumber = "-";
                                    //    }
                                    //    else
                                    //    {
                                    //        bussiness.GRNumber = Convert.ToString(row["CompanyIncome_Name"]);
                                    //    }
                                    //    break;
                                    case "2":
                                        if (Convert.ToString(row["CompanyExpense_Address"]) == "NULL" || Convert.ToString(row["CompanyExpense_Address"]) == "")
                                        {
                                            bussiness.Name = "-";
                                        }
                                        else
                                        {
                                            bussiness.Name = Convert.ToString(row["CompanyExpense_Address"]);
                                        }
                                        break;
                                    case "3":
                                        if (Convert.ToString(row["State"]) == "NULL" || Convert.ToString(row["State"]) == "")
                                        {
                                            bussiness.School = "-";
                                        }
                                        else
                                        {
                                            bussiness.School = Convert.ToString(row["State"]);
                                        }
                                        break;   
                                    case "4":
                                        if (Convert.ToString(row["CompanyExpense_PhoneNo"]) == "NULL" || Convert.ToString(row["CompanyExpense_PhoneNo"]) == "")
                                        {
                                            bussiness.Caste = "-";
                                        }
                                        else
                                        {
                                            bussiness.Caste = Convert.ToString(row["CompanyExpense_PhoneNo"]);
                                        }
                                        break;
                                    case "5":
                                        if (Convert.ToString(row["CompanyExpense_FaxNo"]) == "NULL" || Convert.ToString(row["CompanyExpense_FaxNo"]) == "")
                                        {
                                            bussiness.BirthPlace = "-";
                                        }
                                        else
                                        {
                                            bussiness.BirthPlace = Convert.ToString(row["CompanyExpense_FaxNo"]);
                                        }                                        
                                        break;
                                    case "6":
                                        if (Convert.ToString(row["CompanyExpense_EmailID"]) == "NULL" || Convert.ToString(row["CompanyExpense_EmailID"]) == "")
                                        {
                                            bussiness.BirthDate = "-";
                                        }
                                        else
                                        {
                                            bussiness.BirthDate = Convert.ToString(row["CompanyExpense_EmailID"]);
                                        }                                        
                                        break;
                                    case "7":
                                        if (Convert.ToString(row["Job_Of_Company"]) == "NULL" || Convert.ToString(row["Job_Of_Company"]) == "")
                                        {
                                            bussiness.MotherName = "-";
                                        }
                                        else
                                        {
                                            bussiness.MotherName = Convert.ToString(row["Job_Of_Company"]);
                                        }
                                        break;
                                    //case "7":
                                    //    if (Convert.ToString(row["ServiceTax_RegNo"]) == "NULL" || Convert.ToString(row["ServiceTax_RegNo"]) == "")
                                    //    {
                                    //        bussiness.School = "-";
                                    //    }
                                    //    else
                                    //    {
                                    //        bussiness.School = Convert.ToString(row["ServiceTax_RegNo"]);
                                    //    }                                        
                                    //    break;                                         
                                    case "8":
                                        if (Convert.ToString(row["Proprieter_Name"]) == "NULL" || Convert.ToString(row["Proprieter_Name"]) == "")
                                        {
                                            bussiness.Board = "-";
                                        }
                                        else
                                        {
                                            bussiness.Board = Convert.ToString(row["Proprieter_Name"]);
                                        }                 
                                        break;
                                    case "9":
                                        if (Convert.ToString(row["Proprieter_Address"]) == "NULL" || Convert.ToString(row["Proprieter_Address"]) == "")
                                        {
                                            bussiness.Date = "-";
                                        }
                                        else
                                        {
                                            bussiness.Date = Convert.ToString(row["Proprieter_Address"]);
                                        }  
                                        break;
                                    case "10":
                                        if (Convert.ToString(row["Proprieter_MobileNo"]) == "NULL" || Convert.ToString(row["Proprieter_MobileNo"]) == "")
                                        {
                                            bussiness.strClass = "-";
                                        }
                                        else
                                        {
                                            bussiness.strClass = Convert.ToString(row["Proprieter_MobileNo"]);
                                        }  
                                        break;                                        
                                    case "11":
                                        if (Convert.ToString(row["Proprieter_EmailID"]) == "NULL" || Convert.ToString(row["Proprieter_EmailID"]) == "")
                                        {
                                            bussiness.StudentCode = "-";
                                        }
                                        else
                                        {
                                            bussiness.StudentCode = Convert.ToString(row["Proprieter_EmailID"]);
                                        }                                          
                                        break;
                                    case "12":
                                        if (Convert.ToString(row["proprieter_panno"]) == "NULL" || Convert.ToString(row["proprieter_panno"]) == "")
                                        {
                                            bussiness.Address = "-";
                                        }
                                        else
                                        {
                                            bussiness.Address = Convert.ToString(row["proprieter_panno"]);
                                        }
                                        break;
                                                                
                                    
                                        
                                    
                                }
                    }
                    else
                    {
                        bussiness.GRNumber = Convert.ToString(row["CompanyExpense_Name"]);
                        bussiness.StudentCode = Convert.ToString(row["Proprieter_EmailID"]);
                        bussiness.Name = Convert.ToString(row["CompanyExpense_Address"]);
                        bussiness.Address = Convert.ToString(row["proprieter_panno"]);
                        bussiness.SelfMobile = Convert.ToString(row["Expirydate"]);
                        //bussiness.School = Convert.ToString(row["School Name"] == "" ? "-" : row["School Name"] == "null" ? "-" : row["School Name"]);
                        bussiness.BirthDate = Convert.ToString(row["CompanyIncome_EmailID"]);
                        bussiness.RollNumber = Convert.ToInt32(row["CompanyIncome_Code"]);
                        //bussiness.strClass = Convert.ToString(row[""]);
                        bussiness.Date = Convert.ToString(row["Proprieter_Address"]);
                        bussiness.Board = Convert.ToString(row["Last Attended Board"]);
                        bussiness.Caste = Convert.ToString(row["CompanyIncome_PhoneNo"]);
                        bussiness.MotherName = Convert.ToString(row["Job_Of_Company"]);
                        bussiness.BirthPlace = Convert.ToString(row["CompanyIncome_FaxNo"]);
                        //  bussiness.strClass = Convert.ToString(row["std"]);
                    }
                    data.ImportRow(row);
                    ilist.Add(bussiness);
                   
                }
                DataTable dtview = data;

               // data = dtview.DefaultView.ToTable(true, "RN", "Name", "Mother Name", "Standard", "GR_Numbers", "Admission Date");

                DataTable dta = dtmain.DefaultView.ToTable(true, "CompanyExpense_Name", "CompanyExpense_Address", "CompanyExpense_EmailID", "CompanyExpense_PhoneNo", "CompanyExpense_FaxNo", "Proprieter_Address", "Job_Of_Company");

                    //dtmain1.DefaultView.ToTable(true, "RN", "Name", "Mother Name", "GR_Numbers", "Admission Date", "Contact No");
                //save datatable for download
               // HttpContext.Current.Session["dt"] = dta;
                HttpContext.Current.Session["dt"] = dtadmission;
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetClientDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select CompanyExpense_Code,CompanyExpense_Name from tblCompanyExpenseMaster order  by  CompanyExpense_Code");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["CompanyExpense_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["CompanyExpense_Code"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }





    public static string CreateWordFile(DataTable dt,string batchcode)
    {
        OperationClass operation = new OperationClass();
        try
        {

            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399\brdrs " + dataLogo + @" }\tab");
            if (dt.Columns.Count < 6)
                strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            else
                strmomreport.Append(@"\fs28\tab \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par \fs18 \b " + Address + @"\b0 \cf0\qc");
            if (dt.Columns.Count < 6)
                strmomreport.Append(@"\par \fs18 \b ________________________________________________________________\cf0\ql");
            else
                strmomreport.Append(@"\par \fs18 \b _________________________________________________________________\cf0\ql");

            strmomreport.Append(@"\par");

            strmomreport.Append(@"\par\fs18\ul \b STUDENT GR REGISTER \b0 \ul0\cf0\qc");
            strmomreport.Append("");

            if (Convert.ToString(batchcode).ToUpper() != "YYY")
            {
                strmomreport.Append(@"\par\par\fs18 STANDARD: " + dt.Rows[0]["Standard"].ToString() + @"\tab\tab");
            }
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");

            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            int width = 0;
            for (int o = 0; o < dt.Columns.Count; o++)
            {
                switch (dt.Columns[o].ColumnName.ToLower())
                {
                    case "GR_Numbers":
                        width = 600;
                        break;
                    //case "code":
                    case "rn":
                        width = 400;
                        break;
                    case "contact no":
                    case "birth date":
                    case "admission date":
                    case "Standard":
                        width = 1300;
                        break;
                    //case "res address":
                    case "Name":
                        width = 25000;
                        break;
                    //case "last attended school":
                    //    width = 2500;
                    //    break;
                    //case "last attended board":
                    //case "birth place":
                    //    width = 1450;
                    //    break;
                    case "mother name":
                    //case "caste":
                        width = 1200;
                        break;
                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\trautofit1\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }

            strmomreport.Append(@"}");
            strmomreport.Append(@"{");

            for (int o = 0; o < dt.Columns.Count; o++)
                strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + dt.Columns[o].ColumnName + @"\b0\cell\qc");

            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (int o = 0; o < dt.Columns.Count; o++)
                {
                    switch (dt.Columns[o].ColumnName.ToLower())
                    {
                        case "GR_Numbers":
                            width = 600;
                            break;
                        //case "code":
                        case "rn":
                            width = 400;
                            break;
                        case "contact no":
                        case "birth date":
                        case "admission date":
                        case "Standard":
                            width = 1300;
                            break;
                        //case "res address":
                        case "Name":
                            width = 25000;
                            break;
                        //case "last attended school":
                        //    width = 2500;
                        //    break;
                        //case "last attended board":
                        //case "birth place":
                        //    width = 1450;
                        //    break;
                        case "mother name":
                            //case "caste":
                            width = 1200;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }

                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                for (int o = 0; o < dt.Columns.Count; o++)
                {
                    switch (dt.Columns[o].ColumnName.ToLower())
                    {
                        case "GR_Numbers":
                            width = 600;
                            break;
                        //case "code":
                        case "rn":
                            width = 400;
                            break;
                        case "contact no":
                        case "birth date":
                        case "admission date":
                        case "Standard":
                            width = 1300;
                            break;
                        //case "res address":
                        case "Name":
                            width = 25000;
                            break;
                        //case "last attended school":
                        //    width = 2500;
                        //    break;
                        //case "last attended board":
                        //case "birth place":
                        //    width = 1450;
                        //    break;
                        case "mother name":
                            //case "caste":
                            width = 1200;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\trautofit1\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = dt.Rows[k][dt.Columns[i].ColumnName].ToString().Trim() == "0" ? "" : dt.Rows[k][dt.Columns[i].ColumnName].ToString().Trim();
                    strmomreport.Append(@"\fs18  " + value + @"\cf0\ql \cell\qc");
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            for (int o = 0; o < dt.Columns.Count; o++)
            {
                switch (dt.Columns[o].ColumnName.ToLower())
                {
                    case "GR_Numbers":
                        width = 600;
                        break;
                    //case "code":
                    case "rn":
                        width = 400;
                        break;
                    case "contact no":
                    case "birth date":
                    case "admission date":
                    case "Standard":
                        width = 1300;
                        break;
                    //case "res address":
                    case "Name":
                        width = 25000;
                        break;
                    //case "last attended school":
                    //    width = 2500;
                    //    break;
                    //case "last attended board":
                    //case "birth place":
                    //    width = 1450;
                    //    break;
                    case "mother name":
                        //case "caste":
                        width = 1200;
                        break;
                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }

            strmomreport.Append(@"\row }");
            strmomreport.Append(@"}");
            strmomreport.Append("}");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/studentgrreport.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }
        }
        catch (Exception)
        {
            return "Error";
        } 
        return "Success";
    }

    [WebMethod]
    public static string CreateReport(string batchcode)
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            strmsg = CreateWordFile(dt,batchcode);
            //strmsg = "Success";
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Document_StudentGRRegister pr = new Document_StudentGRRegister();

            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            pr.createhtml1(dtadmission, "StudentGRReport", " Student GR Report", 0);
        }
        catch (Exception m)
        {
            throw;
        }
    }

    public void createhtml1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            decimal amount = 0;
            decimal total = 0;
            string moti = "Customer Detail Report";
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:calibri;'><font size='3px'>" + moti + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td align='center' style='font-weight:bold;'>");
                    sb.Append("<B>");

                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td align='left'>");
                        sb.Append(row[i].ToString() == "" ? " " : row[i].ToString());
                        sb.Append("</Td>");
                        
                    }
                    count++;
                    sb.Append("</TR>");
                }
            }

           
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }

    private void NormalExcelFileGr(string MinusColumn)
    {
        try
        {
            string moti = "Customer Details Report";
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=" + moti + "" + DateTime.Today.ToString("MM/dd/yyyy") + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

                int count = 1;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    context.Response.Write("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td align='center'>" + count + "</Td>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td align='left'>");
                            if (dt.Columns[i].ColumnName == "Saral ID No")
                            {
                                if (row[i].ToString() == "-" || row[i].ToString() == "0")
                                {
                                    context.Response.Write(" ");
                                }
                                else
                                {
                                    context.Response.Write("'" + row[i].ToString() + "'");
                                }
                            }


                            else
                            {
                                context.Response.Write(row[i].ToString());
                            }
                            context.Response.Write("</Td>");
                        }
                        count++;
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }

}
