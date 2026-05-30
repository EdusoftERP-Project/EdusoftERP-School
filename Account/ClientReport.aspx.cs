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
    public static string Getstudentstatus(string batchcode, string checkbox, string Id,string status)
    {
        OperationClass operation = new OperationClass();
        DataTable dtmain = new DataTable();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"])==0)
        operation.AcadmicYear();
        string strresult = "";

        try
        {
            string columnname = "";
            string Groupby = "";
            string orderby = "";
            if (checkbox != "")
            {
                string[] val = checkbox.Split(',');
                if (val.Length > 0)
                    foreach (string ss in val)
                        switch (ss)
                        {
                            case "1":
                                if (columnname == "") { 
                                    columnname += "isnull(a.CompanyIncome_Name, '-') as [Company Name]";
                                     Groupby += " a.CompanyIncome_Name";
                                }
                                else { 
                                    columnname += ",isnull(a.CompanyIncome_Name, '-') as [Company Name]";
                                    Groupby += " a.CompanyIncome_Name";
                                }
                                break;
                            case "2":
                                if (columnname == "") { 
                                    columnname += "isnull(CompanyIncome_Address,'-') as [Address]";
                                Groupby += "CompanyIncome_Address ";
                                }
                                else { 
                                    columnname += ",isnull(CompanyIncome_Address,'-') as [Address]";
                                    Groupby += ",CompanyIncome_Address ";
                                }
                                break;
                            case "3":
                                if (columnname == "") {
                                    columnname += "isnull(a.CompanyIncome_PhoneNo, '-') as [Mobile No.1]";
                                Groupby += " CompanyIncome_PhoneNo";
                                }
                                else
                                {
                                    columnname += ",isnull(a.CompanyIncome_PhoneNo, '-') as [Mobile No.1]";
                                    Groupby += " ,CompanyIncome_PhoneNo";
                                }
                                   
                                break;
                            case "4":
                                if (columnname == "") {
                                    columnname += "isnull(a.CompanyIncome_FaxNo, '-') as [Mobile No.2]";
                                    Groupby += " CompanyIncome_FaxNo";
                                }
                                else {
                                    columnname += ",isnull(a.CompanyIncome_FaxNo, '-') as [Mobile No.2]";
                                    Groupby += " ,CompanyIncome_FaxNo";
                                }
                                   
                                break;
                            case "5":
                                if (columnname == "") {
                                    columnname += "isnull(CompanyIncome_EmailID,'-')[Email ID]";
                                    Groupby += " CompanyIncome_EmailID";
                                }
                                else
                                {
                                    columnname += ",isnull(CompanyIncome_EmailID,'-')[Email ID]";
                                    Groupby += " ,CompanyIncome_EmailID";
                                }
                                  
                                break;
                            case "6":
                                if (columnname == "") {
                                    columnname += "isnull(c.Class_Name,'-')[Products]";
                                    Groupby += "c.Class_Name ";
                                }
                                else
                                    columnname += ",isnull(c.Class_Name,'-')[Products]";
                                    Groupby += ",c.Class_Name ";
                                break;
                            case "7":
                                if (columnname == "") {
                                    columnname += "isnull(Proprieter_Name,'-')[Proprietor Name]";
                                    Groupby += " Proprieter_Name";
                                }
                                else
                                    columnname += ",isnull(Proprieter_Name,'-')[Proprietor Name]";
                                    Groupby += " ,Proprieter_Name";
                                break;
                            case "8":
                                if (columnname == "") {
                                    columnname += "isnull(Proprieter_Address,'-')[Proprietor Address]";
                                    Groupby += "Proprieter_Address ";
                                }
                                else
                                    columnname += ",isnull(Proprieter_Address,'-')[Proprietor Address]";
                                    Groupby += ",Proprieter_Address ";
                                break;
                            case "9":
                                if (columnname == "") {
                                    columnname += "isnull(Proprieter_MobileNo,'-')[Proprietor MobileNo]";
                                    Groupby += " Proprieter_MobileNo";
                                }
                                else
                                    columnname += ",isnull(Proprieter_MobileNo,'-')[Proprietor MobileNo]";
                                    Groupby += " ,Proprieter_MobileNo";
                                break;
                            case "10":
                                if (columnname == "") {
                                    columnname += "isnull(Proprieter_EmailID,'-')[Proprietor Email ID]";
                                    Groupby += "Proprieter_EmailID ";
                                }
                                else
                                    columnname += ",isnull(Proprieter_EmailID,'-')[Proprietor Email ID]";
                                    Groupby += ",Proprieter_EmailID ";
                                break;
                            case "11":
                                if (columnname == "") {
                                    columnname += "isnull(proprieter_panno,'-')[Proprietor Pan Card]";
                                    Groupby += " proprieter_panno";
                                }
                                else
                                    columnname += ",isnull(proprieter_panno,'-')[Proprietor Pan Card]";
                                    Groupby += " ,proprieter_panno";
                                break;
//                           
                            case "12":
                                if (columnname == "")
                                {
                                    columnname += ",isnull(convert(varchar,b.Contract_Start_date,103),'-')[Contract Date]";
                                    Groupby += ",b.Contract_Start_date ";
                                    //orderby = "order by month(b.Contract_Start_date)";
                                }
                                else
                                {
                                    columnname += ",isnull(convert(varchar,b.Contract_Start_date,103),'-')[Contract Date]";
                                    Groupby += ",b.Contract_Start_date ";
                                    //orderby = "order by month(b.Contract_Start_date)";
                                }
                                break;
                            case "13":
                                if (columnname == "")
                                {
                                    columnname += "isnull(b.SchoolURL,'-')[School URL]";
                                    Groupby += " b.SchoolURL";
                                }
                                else {
                                    columnname += ",isnull(b.SchoolURL,'-')[School URL]";
                                    Groupby += " ,b.SchoolURL";
                                }
                                   
                                break;
                            case "14":
                                if (columnname == "")
                                {
                                    columnname += " isnull(b.Userid,'-')[User ID]";
                                    Groupby += "b.Userid ";
                                }
                                else
                                {
                                    columnname += " ,isnull(b.Userid,'-')[User ID]";
                                    Groupby += ",b.Userid ";
                                }
                                break;
                            case "15":
                                if (columnname == "")
                                {
                                    columnname += ",isnull( b.Password,'-')[Password]";
                                    Groupby += " , b.Password";
                                }
                                else {
                                    columnname += ",isnull( b.Password,'-')[Password]";
                                    Groupby += " , b.Password";
                                }
                                    
                                break;
  
                        }
            }

            if (orderby == "")
                orderby += " order by a.CompanyIncome_Name";



            //                 string qry =  string.Format(@"select {1} ,isnull(Is_Cancel_Company,0)Is_Cancel_Company,isnull(OwnProject,0)OwnProject 
            //from tblCompanyIncomeMaster a left join  tblClientDueDateEntry b 
            //ON a.CompanyIncome_Code = b.ClientId AND a.Acadamic_Year = b.Acadmic_year
            //LEFT jOIN  Enquiryclass c
            //ON b.ProductId =c.Id AND b.Acadmic_year=c.Acadmic_year
            //WHERE a.Acadamic_Year ={0} and a.CompanyIncome_Code=case when {4}=0 then a.CompanyIncome_Code else {4} end
            //and  Is_Cancel_Company=case when 2={5} then Is_Cancel_Company else {5} end
            //GROUP BY {2} ,isnull(Is_Cancel_Company,0),isnull(OwnProject,0) 
            // {3} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), columnname, Groupby, orderby, batchcode,status);

            //           string qry = string.Format(@"select {1} ,isnull(Is_Cancel_Company,0)Is_Cancel_Company,isnull(OwnProject,0)OwnProject 
            //from tblCompanyIncomeMaster a left join  tblClientDueDateEntry b 
            //ON a.CompanyIncome_Code = b.ClientId AND a.Acadamic_Year = b.Acadmic_year
            //LEFT jOIN  Enquiryclass c
            //ON b.ProductId =c.Id AND b.Acadmic_year=c.Acadmic_year
            //WHERE a.Acadamic_Year ={0} and a.CompanyIncome_Code=case when {4}=0 then a.CompanyIncome_Code else {4} end
            //and  ( (Is_Cancel_Company=case when 2={5} then Is_Cancel_Company else {5} end) OR (isnull(OwnProject,0) = 1 AND {5} = '3') )
            //GROUP BY {2} ,isnull(Is_Cancel_Company,0),isnull(OwnProject,0) 
            // {3} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), columnname, Groupby, orderby, batchcode, status);
           

            string qry = string.Format(@"select {1},isnull(a.Is_Cancel_Company, 0) as Is_Cancel_Company from tblCompanyIncomeMaster a             
	        WHERE a.Acadamic_Year ={0} and a.CompanyIncome_Code=case when {4}=0 then a.CompanyIncome_Code else {4} end	             
      GROUP BY {2},Is_Cancel_Company {3} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), columnname, Groupby, orderby, batchcode, status);
            // ^^^^^^  END OF REPLACEMENT  ^^^^^^
            DataTable dtadmission = operation.GetTable4Command(qry);           
            if (dtadmission.Rows.Count > 0)
            {
                strresult += "<TR style='background-color: #2bb9b9; text-transform: uppercase;'><TD>Sr No</TD>";
                for (int i = 0; i < dtadmission.Columns.Count-2; i++)
                {
                    strresult += "<TD>" + dtadmission.Columns[i].ColumnName + " </TD>";
                }
                strresult += "</TR>";
                int xx = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    xx++;
                    if ("1" == Convert.ToString(row["Is_Cancel_Company"]))
                    {
                        strresult += "<TR style='background-color: #f19ea0;'><TD>" + xx + "</TD>";
                    }
                    else 
                    { 
                    if (xx % 2 == 0) {
                        strresult += "<TR style='background-color: #e0f3f3;'><TD>" + xx + "</TD>";
                    }
                    else
                    {
                        strresult += "<TR><TD>" + xx + "</TD>";
                    }

                    }

                    for (int i = 0; i < dtadmission.Columns.Count - 2; i++)
                    {
                        strresult += "<TD >" + row[i] + " </TD>";
                    }
                    strresult += "</TR>";
                }

                HttpContext.Current.Session["dt"] = dtadmission;
            }

         
        }
        catch (Exception)
        {
            return null;
        }
        return strresult;
    }
    class compliment
    {
        public String ConvertDataTableTojSonString(DataTable dataTable)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer =
                   new System.Web.Script.Serialization.JavaScriptSerializer();

            List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

            Dictionary<String, Object> row;

            foreach (DataRow dr in dataTable.Rows)
            {
                row = new Dictionary<String, Object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    row.Add(col.ColumnName, Convert.ToString(dr[col]).ToUpper());
                }
                tableRows.Add(row);
            }
            return serializer.Serialize(tableRows);
        }
    }

    [WebMethod]
    public static string getpersons()
    {
        string strresult = string.Empty;

        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        compliment p = new compliment();

        string result = string.Format(@"select Id,Class_Name from Enquiryclass  ");

        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }

    [WebMethod]
    public static List<BusinessEntities> GetClientDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select CompanyIncome_Code,CompanyIncome_Name from tblCompanyIncomeMaster  where Acadamic_Year={0}  order  by  CompanyIncome_Code", Convert.ToInt32(HttpContext.Current.Session["year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["CompanyIncome_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["CompanyIncome_Code"]);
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
            string moti = "Client Detail Report";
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
            string moti = "CLIENTS SERVICE REPORT";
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
