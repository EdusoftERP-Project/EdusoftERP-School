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
using System.IO;
using System.Text;
public partial class DiscountStudRegister : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Concession Student Report")
            NormalExcelFileConsession("0");
    }

    [WebMethod]
    public static List<BusinessEntities> GetDiscountedDetails(string Academic_year, string BatchCode, string ClassID, string Division, Int32 Discount_type, string Active)
     {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            Decimal balance=0;
            string condition = "", codition1="",strResult = "";
            string sql = "";

            if (BatchCode != "" && BatchCode != "0" && BatchCode.ToUpper() != "YYY")
            {
                condition += " and a.batch_code in (select distinct batchcode from tblbatchmaster where lower(batchCode)=lower('" + BatchCode + "'))";
                codition1 += " and a.batch_code in (select distinct batchcode from tblbatchmaster where lower(batchCode)=lower('" + BatchCode + "'))";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToUpper() != "YYY")
            {
                condition += " and a.class_name='" + ClassID + "'";
                codition1 += " and a.class_id='" + ClassID + "'";
            }

            if (Division.Trim() != "" && Division != "0" && Division.ToLower() != "null" && Division != null && (Division.ToLower()).Trim() != "select" && Division.ToUpper() != "YYY")
            {
                condition += " and lower(a.division)='" + Division.Trim().ToLower() + "'";
                codition1 += " and lower(a.division)='" + Division.Trim().ToLower() + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (Convert.ToInt32(Discount_type) == 1)
            {
                sql = string.Format(@"select distinct applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(Roll_Number,0) [Roll No],upper(Applicant_type) as ID,
name+' '+father_name+' '+surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword+'/'+a.Division 'STD',a.batch_code,isnull(Isdiscount,0)
Isdiscount
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and a.class_name=c.class_name and a.batch_code = b.batchcode and
a.acadmic_year={0} and a.batch_code in ({2}) and  a.Discount_type=1 order by receipt_no asc",
     Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, BatchCodeList);
            }
            else
            {
                //where a.acadmic_year=d.CompanyCode and a.class_id=c.class_name and a.batch_code = b.batchcode  and Discount !=0 and
                //a.acadmic_year={0} and isnull(iscancelled,0)=0 {2}  order by [Roll No] asc
                if (Active == "0")
                {
                    sql = string.Format(@"select distinct applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(Roll_Number,0) [Roll No],upper(Applicant_type) as ID,
name+' '+father_name+' '+surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount_fee,0) Amount,
isnull(a.concession_reason,'') 'Description','ADMISSION' 'Fee Type'  , isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and a.class_name=c.class_name and a.batch_code = b.batchcode  and Discount_fee !=0 and Applicant_type !='new' and
a.acadmic_year={0} and  isnull(iscancelled,0)=0 and a.batch_code in ({3}) {1}  
 union 
select distinct Applicant_No 'Code',a.Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(a.Roll_Number,0) [Roll No],upper(Applicant_No) as ID,
f.name+' '+f.father_name+' '+f.surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(a.GR_Number) GR,convert(varchar,a.Created_On,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount,0)  Amount,isnull(a.discount_note,'') 'Description', 
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type', isnull(f.iscancelled,0) iscancelled
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d , tblstudentmaster e, tbladmissionfeemaster f
where a.Acadmic_Year=d.CompanyCode and a.Applicant_No=e.Student_Code and a.Batch_Code=c.BatchCode and Discount !=0 and
a.acadmic_year={0} and a.batch_code in ({3}) and a.Class_ID=b.Batch_for and b.Batch_for=c.Class_Name and  isnull(f.iscancelled,0)=0 
and convert(varchar,a.Applicant_No)=applicant_type and a.Acadmic_Year=f.Acadmic_Year{2}  order by a.receipt_no asc"
     , Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, codition1,BatchCodeList);
                }
                else if (Active == "1")
                {
                    sql = string.Format(@"select distinct applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(Roll_Number,0) [Roll No],upper(Applicant_type) as ID,
name+' '+father_name+' '+surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount_fee,0) Amount,
isnull(a.concession_reason,'') 'Description','ADMISSION' 'Fee Type'  , isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and a.class_name=c.class_name and a.batch_code = b.batchcode  and Discount_fee !=0 and Applicant_type !='new' and
a.acadmic_year={0} and a.batch_code in ({3}) and  isnull(iscancelled,0)=1 {1}  
 union 
select distinct Applicant_No 'Code',a.Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(a.Roll_Number,0) [Roll No],upper(Applicant_No) as ID,
f.name+' '+f.father_name+' '+f.surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(a.GR_Number) GR,convert(varchar,a.Created_On,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount,0)  Amount,isnull(a.discount_note,'') 'Description', 
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type', isnull(f.iscancelled,0) iscancelled
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d , tblstudentmaster e, tbladmissionfeemaster f
where a.Acadmic_Year=d.CompanyCode and a.Applicant_No=e.Student_Code and a.Batch_Code=c.BatchCode and Discount !=0 and
a.acadmic_year={0} and a.batch_code in ({3}) and a.Class_ID=b.Batch_for and b.Batch_for=c.Class_Name and  isnull(f.iscancelled,0)=1 
and convert(varchar,a.Applicant_No)=applicant_type and a.Acadmic_Year=f.Acadmic_Year{2}  order by a.receipt_no asc"
     , Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, codition1,BatchCodeList);
                }
                else
                {
                    sql = string.Format(@"select distinct applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(Roll_Number,0) [Roll No],upper(Applicant_type) as ID,
name+' '+father_name+' '+surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount_fee,0) Amount,
isnull(a.concession_reason,'') 'Description','ADMISSION' 'Fee Type'  , isnull(iscancelled,0) iscancelled
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and a.class_name=c.class_name and a.batch_code = b.batchcode  and Discount_fee !=0 and Applicant_type !='new' and
a.acadmic_year={0} and a.batch_code in ({3}) {1}  
 union 
select distinct Applicant_No 'Code',a.Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(a.Roll_Number,0) [Roll No],upper(Applicant_No) as ID,
f.name+' '+f.father_name+' '+f.surname as 'Name',upper(a.Batch_Code) BatchCode,
upper(a.GR_Number) GR,convert(varchar,a.Created_On,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount,0)  Amount,isnull(a.discount_note,'') 'Description', 
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type', isnull(f.iscancelled,0) iscancelled
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d , tblstudentmaster e, tbladmissionfeemaster f
where a.Acadmic_Year=d.CompanyCode and a.Applicant_No=e.Student_Code and a.Batch_Code=c.BatchCode and Discount !=0 and
a.acadmic_year={0} and a.batch_code in ({3}) and a.Class_ID=b.Batch_for and b.Batch_for=c.Class_Name 
and convert(varchar,a.Applicant_No)=applicant_type and a.Acadmic_Year=f.Acadmic_Year{2}  order by a.receipt_no asc"
     , Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, codition1,BatchCodeList);
                }
            }
            DataTable dtadmission = operation.GetTable4Command(sql);
            
            if (dtadmission.Rows.Count > 0)
            {
                if (Convert.ToInt32(Discount_type) == 1)
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Code", "Date", "Receipt No", "Name", "STD", "Roll No");
                else
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Code", "Date", "Receipt No", "Name", "STD", "Roll No", "Fee Type", "Description", "Amount", "iscancelled");
                //ssave datatable for download
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    if(Discount_type==2)
                    bussiness.uniform = Convert.ToString(row["Fee Type"]);
                    bussiness.size = Convert.ToString(row["Description"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.strClass = Convert.ToString(row["STD"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);

                   // bussiness.DiscountFee = Convert.ToUInt32(row["DiscountFee"]);

                    //if (Convert.ToInt32(Discount_type) == 2)
                    //{
                     // bussiness.num = Convert.ToInt32(row["TrustDiscount"]);
                    //}
                    //bussiness.Division = Convert.ToString(row["Division"]);
                      //if (Discount_type == 1)
                      //{
                      //    bussiness.NO = Convert.ToInt32(row["Discount Amount"]);
                      //}

                    //if (Discount_type == 1)
                    //{
                    //    balance += Convert.ToInt32(row["Discount Amount"]);
                    //    bussiness.BalanceFee = balance;
                    //}
                    if (Discount_type == 2)
                    {
                        bussiness.DiscountFee = Convert.ToDecimal(row["Amount"]);
                    }

                    if (Discount_type == 2)
                    {
                        balance += Convert.ToDecimal(row["Amount"]);
                        bussiness.BalanceFee = balance;
                    }
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
            throw;
        }

        return ilist;
    }


    [WebMethod]
    public static void DownloadFile(string BatchCode, string ClassID, string Division, Int32 Discount_type)
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        CreateWordFile(dt, BatchCode, ClassID, Discount_type);
    }

    public static void CreateWordFile(DataTable dt, string BatchCode, string ClassID, Int32 Discount_type)
    {
        OperationClass operation = new OperationClass();
        try
        {
            decimal bookrate = 0, noterate = 0, rate;
            DataTable dtmarks = new DataTable();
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
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana ;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"\par\fs26 \b");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399\brdrs " + dataLogo + @" }\tab\tab");

            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            string class_name = operation.ExecuteScalar4Command("select upper(Roman_Keyword) from tblclassmaster where class_name='" + ClassID + "'");

            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0\cf0\qj");

            strmomreport.Append(@"\par\fs22  " + Address.ToUpper() + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            if (Discount_type == 1)
            {
                strmomreport.Append(@"\par\fs22\b List of RTI Discounted Student \b0\cf0\qc");
            }
            else
            {
                strmomreport.Append(@"\par\fs22\b List of Trust Discounted Student \b0\cf0\qc");
            }
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs20 Section: " + BatchCode + @"  \tab\tab\tab    STD: " + class_name + @" \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");

            Int32 i = 0;
            Int32 width = 0;

            strmomreport.Append(@"{");//stard header column
            if (Convert.ToInt32(Discount_type) == 1)
            {
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Name \b0\cell \qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Roll No \b0\cell \qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Std \b0\cell \qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Discount Month \b0\cell \qc");
                            break;
                    }
                }
            }
            if (Convert.ToInt32(Discount_type) == 2)
            {
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Name \b0\cell \qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Roll No \b0\cell \qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Std \b0\cell \qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Discount Amount \b0\cell \qc");
                            break;
                    }
                }
            }
            strmomreport.Append(@"}");

            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            for (i = 1; i < 6; i++)
            {
                switch (i)
                {
                    case 1:
                        width = 500;
                        break;
                    case 4:
                        width = 1500;
                        break;
                    case 5:
                        width = 3000;
                        break;
                    case 7:
                        width = 1700;
                        break;
                    default:
                        width = 1000;
                        break;

                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }
            strmomreport.Append(@"\row }");

            ///creating rows with value

            for (var z = 0; z < dt.Rows.Count; z++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 4:
                            width = 1500;
                            break;
                        case 5:
                            width = 3000;
                            break;
                        case 7:
                            width = 1700;
                            break;
                        default:
                            width = 1000;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                if (Convert.ToInt32(Discount_type) == 1)
                {
                    for (i = 1; i < 6; i++)
                    {
                        int count = z + 1;
                        switch (i)
                        {
                            case 1:
                                strmomreport.Append(@"\fs18   " + count + @"\cell\qc");
                                break;
                            case 2:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Name"]) + @"\cell\qc");
                                break;
                            case 3:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Roll No"]) + @"\cell\qc");
                                break;
                            case 4:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["STD"]) + @" \cell\qc");
                                break;
                            case 5:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Discount Month/Amount"]) + @"\cell\qc");
                                break;
                        }
                    }
                }
                if (Convert.ToInt32(Discount_type) == 2)
                {
                    for (i = 1; i < 6; i++)
                    {
                        int count = z + 1;
                        switch (i)
                        {
                            case 1:
                                strmomreport.Append(@"\fs18   " + count + @"\cell\qc");
                                break;
                            case 2:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Name"]) + @"\cell\qc");
                                break;
                            case 3:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Roll No"]) + @"\cell\qc");
                                break;
                            case 4:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["STD"]) + @" \cell\qc");
                                break;
                            case 5:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Discount Month/Amount"]) + @"\cell\qc");
                                break;

                        }
                    }
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 4:
                            width = 1500;
                            break;
                        case 5:
                            width = 3000;
                            break;
                        case 7:
                            width = 1700;
                            break;
                        default:
                            width = 1000;
                            break;

                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"\row }");
            }
            rate = noterate + bookrate;
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs18\b Signature \b0\cf0\qr");


            strmomreport.Append("}");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/DiscountStudentList.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception)
        {

        }
    }

    [WebMethod]
  public static void ViewFile(Int32 Discount_type)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DiscountStudRegister pr = new DiscountStudRegister();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            if(Discount_type==1)
                operation.createhtmlDiscount(dtadmission, "ConcessionStudentReport", "Concession Student  Report", Discount_type);
            else
            //    operation.createhtmlDiscounttrust(dtadmission, "ConcessionStudentRegister", "Concession Student Register", Discount_type);
                pr.createhtmlDiscounttrust(dtadmission, "ConcessionStudentReport", "Concession Student  Report", Discount_type);

        }
        catch (Exception ex)
        {

            throw;
        }
    }

    [WebMethod]
    public static string getdownloadfile(string Batch, string ClassID, string Division)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtmlDiscount(dtadmission, "DiscountStudentRegister", "Discounted Student Register",0);

        }
        catch (Exception)
        {

            return null;
        }
        return "success";
    }

    [WebMethod]
    public static string GetAcadmicyear()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode,acadmicyear from tblcompanymaster ORDER BY CompanyCode;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
order by  case
when BatchCode= 'PRE-PRIMARY' THEN 1
WHEN BatchCode= 'PRIMARY' THEN 2
WHEN BatchCode= 'SECONDARY' THEN 3
WHEN BatchCode= 'JR.COLLEGE' THEN 4
END ",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }




    public void createhtmlDiscounttrust(DataTable dt, string FileName, string HearderName, Int32 Discount_type)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            decimal a1 = 0, b1 = 0, c1 = 0, d1 = 0, e1 = 0, f1 = 0;
            decimal Totalfee = 0;

            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:12.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='6" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "</font></div>");

                sb.Append("</td></TR>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>SR NO</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Date</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>	Receipt No.</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Student Name</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Std/Div</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Roll No.</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Fee Type</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Description</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Concession Amount</b></td>");
                                
                sb.Append("</TR>");
                int sr = 1;

                for (int p = 0; p < dt.Rows.Count; p++)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='left'>" + sr + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[p]["Date"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[p]["Receipt No"] + "</Td>");

                    if (Convert.ToString(dt.Rows[p]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<Td align='left' style='color:red;'>" + dt.Rows[p]["Name"] + " (Cancelled)</Td>");
                    }
                    else
                    {
                        sb.Append("<Td align='left'>" + dt.Rows[p]["Name"] + "</Td>");
                    }
                    sb.Append("<Td align='left'>" + dt.Rows[p]["STD"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[p]["Roll No"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[p]["Fee Type"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[p]["Description"] + "</Td>");
                    sb.Append("<Td align='right'>" + dt.Rows[p]["Amount"] + "</Td>");

                    Totalfee += Convert.ToDecimal(dt.Rows[p]["Amount"]);
                    sb.Append("</TR>");
                    sr++;
                
                }
                sb.Append("<tr><td colspan='8' align='center'><b>Total</b></td><td align='right'><b>" + Totalfee + "</b></td></tr>");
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
        // return FileName + ".html";
    }

    private void NormalExcelFileConsession(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            int count=1;
            decimal totalfee=0;

            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=ConcessionStudentReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;font-size:16.0pt; font-family:algerian;color:blue;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;font-size:10.0pt;font-family:Arial;color:red;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri;width:100%; background:white;'> <TR>");

                context.Response.Write("<Td style='text-align:left;'><B>Sr. No</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Date</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Receipt No.</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Student Name</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Std/Div</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Roll No.</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Fee Type</B></Td>");
                context.Response.Write("<Td style='text-align:left;'><B>Description</B></Td>");
                context.Response.Write("<Td style='text-align:right;'><B>Concession Amount</B></Td>");
                context.Response.Write("</TR>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:left;'>"+count+"</Td>");
                    context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Date"] + "</Td>");
                    context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Receipt No"] + "</Td>");
                    if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Name"] + " (Cancelled)</Td>");
                    }
                    else
                    {
                        context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Name"] + "</Td>");
                    }
                    context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["STD"] + "</Td>");
                    context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Roll No"] + "</Td>");
                    context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Fee Type"] + "</Td>");
                    context.Response.Write("<Td style='text-align:left;'>" + dt.Rows[i]["Description"] + "</Td>");
                    context.Response.Write("<Td style='text-align:right;'>" + dt.Rows[i]["Amount"] + "</Td>");
                    totalfee += Convert.ToDecimal(dt.Rows[i]["Amount"]);

                    context.Response.Write("</TR>");
                    count++;
                }
                context.Response.Write("<tr><td colspan='8' align='center'><b>Total</b></td><td align='right'><b>" + totalfee + "</b></td></tr>");
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }


}