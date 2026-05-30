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
public partial class Master_CompanyMaster : System.Web.UI.Page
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
    public static string InsertupdateCompanyDetails(List<string> ilist)
   {
        string strResult = "", sqlDuplicate_chk_div = "", transferResult = "";
        OperationClass operationclass = new OperationClass();
        DataTable count = new DataTable();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        try
        {
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                datestart = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[13] = datestart.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[13] = null;
            }


            if (ilist[14] != "null" && ilist[14] != "" && ilist[14] != "dd/MM/yyyy" && ilist[14] != null)
            {
                dateend = DateTime.ParseExact(ilist[14], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[14] = dateend .ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[14] = null;
            }

            //datestart = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //dateend = DateTime.ParseExact(ilist[14], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);



            string insertstatement = "", transferBatch = "", transferCourse = "", transferStudent = "";
            if (ilist[11] == "1")
            {
                if (ilist[2] != "")//Acadmic duplicate checks
                {
                    sqlDuplicate_chk_div = string.Format(@"if exists(select * from tblcompanymaster where acadmicyear='{0}' and rtrim(ltrim(LOWER(CompanyName)))='{1}') 
                                                            begin select -2 end else begin select 0 end", ilist[2], ilist[0].Replace("'","''"));
                    strResult = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_div);
                }

               

                if (strResult != "-2")
                {
                    insertstatement = string.Format(@"if not exists(select * from tblcompanymaster where rtrim(ltrim(LOWER(acadmicyear)))='{2}')
begin
insert into tblcompanymaster(CompanyName,Address,acadmicyear,phonenumber,faxnumber,emailaddress,servicetax,rate,studentlink,
receiptnumber,created_on,created_by,isselected,Financial_start,Financial_end,HRPassword)
values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',getdate(),{10},{11},'{12}','{13}','{14}')
select @@IDENTITY
end else begin select -2 end", ilist[0].Replace("'","''"), ilist[1], ilist[2], Convert.ToInt64(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
    Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "NULL" ? "0" : ilist[4]),
      Convert.ToString(ilist[5] == "" ? "" : ilist[5].ToLower() == "NULL" ? "" : ilist[5].ToLower() == "0" ? "" : ilist[5]),
      Convert.ToString(ilist[6] == "" ? "" : ilist[6].ToUpper() == "NULL" ? "" : ilist[6].ToUpper() == "0" ? "" : ilist[6]),
        Convert.ToString(ilist[7] == "" ? "" : ilist[7].ToLower() == "NULL" ? "" : ilist[7].ToLower() == "0" ? "" : ilist[7]),
          Convert.ToString(ilist[8] == "" ? "" : ilist[8].ToUpper() == "NULL" ? "" : ilist[8].ToUpper() == "0" ? "" : ilist[8]),
    Convert.ToString(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
    ilist[12] == null ? "0" : ilist[12], ilist[13], ilist[14], ilist[15]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (strResult != "" && strResult != "null" && strResult != null)
                    {
                        operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=0 "));
                        operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=1 where CompanyCode={0}", strResult));
                    }

                    string current = operationclass.ExecuteScalar4Command(string.Format(@"select top 1 companycode from tblcompanymaster order by companycode desc"));
                    string previous = operationclass.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)"));
                    #region BatchTransfer                    
                    if (Convert.ToInt32(strResult) != -2 && (Convert.ToString(previous) != "" || Convert.ToString(previous) != "null"))
                    {

                        transferBatch = string.Format(@"if not exists(select * from tblbatchcodemaster  where acadmic_year={0})
                        begin
                        	insert into tblbatchcodemaster
                        	select distinct BatchCode,{0},{1},getdate(),null,null,seqence_no,isactive,IsAssignedSection from tblbatchcodemaster where acadmic_year={2}  order by BatchCode asc

                        			if not exists(select * from tblbatchmaster  where acadmic_year={0} )
                        			begin
                        					insert into tblbatchmaster
                        						select distinct BatchCode,batch_for,last_roll_no,Max_student_Class,Admission_Fee,Tution_Fee,Term_FeeI,Term_FeeII,
                        					ITLabfee,Noofcomputermonth,other_fee,Current_Strength,Total_Fee,{0},getdate(),1,null,null,month_fee,CalenderFee,IDCard,
                        					ComputerMonth,TotalMonth,maxstudent,MaxStudentPerClass,FormFee,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,
                        					Bookfee,NoofTuitionmonth,SecurityDeposit,RenewAdmission_Fee,seqence_no,isactiveadmission,isactiveReadmission from tblbatchmaster where acadmic_year={2}  order by BatchCode asc


                        			select 200
                        			end
                        select 200
                        end", current, Convert.ToInt32(HttpContext.Current.Session["UserID"]), previous);

                        transferResult = operationclass.ExecuteScalar4Command(transferBatch);                       
                    }

                    #endregion

                    #region CourseTransfer
                    string r = Convert.ToString(transferResult) == "" ? "200" : Convert.ToString(transferResult);

                    if (Convert.ToInt32(r) == 200)
                    {
                        if (Convert.ToInt32(strResult) != -2 && (Convert.ToString(previous) != "" && Convert.ToString(previous) != "null"))
                        {
                            transferCourse = string.Format(@"if not exists(select * from tblcoursemaster  where acadmic_year={0})
begin
	insert into tblcoursemaster
	select distinct BatchCode,class_name,Semester,subjectCode,Title,Exam,MinMarks,MaxMarks,{0},getdate(),{1},null,null,isrule, isshowdate, isshow,null 
from tblcoursemaster where acadmic_year={1} order by BatchCode asc
select 100
end
else
begin update tblcoursemaster set created_on=getdate(),created_by={1} 
where acadmic_year={0} select 50
end", current, Convert.ToInt32(HttpContext.Current.Session["UserID"]), previous);

                            transferResult = operationclass.ExecuteScalar4Command(transferCourse);


                            ///---------------------------------------------------
                            //Book Type Fee Master
                            string strbooktypefeemaster = operationclass.ExecuteScalar4Command(string.Format(@"
                            if not exists(select * from tblbooktypefeeMaster where Acadmic_Year={0})begin
insert into tblbooktypefeemaster select BatchCode,{0} , class_name,BookTypeId, NewAmount,null,getDate(),{2},null,null from tblbooktypefeeMaster where Acadmic_Year={1}
 select 100 end else begin select 20 end
                            ", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            string strbooktypemaster = operationclass.ExecuteScalar4Command(string.Format(@"
                            if not exists(select * from tblbooktypemaster where Acadmic_Year={0})begin
insert into tblbooktypemaster select  BookType,{0},Created_On,Created_By,null,null,categoryname,bookdescription from tblbooktypemaster where Acadmic_Year={1}
 select 100 end else begin select 20 end
                            ", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            ///---------------------------------------------------

                            //Uniform  Fee Master
                            string strUniformFeeMaster = operationclass.ExecuteScalar4Command(string.Format(@"
                            if not exists(select * from tblUniformFeeMasterNew where Acadmic_Year={0})begin
insert into tblUniformFeeMasterNew select {0},uniform_type,Size, NewAmount,null,GETDATE(),{2},null,null from tblUniformFeeMasterNew where
Acadmic_Year={1} select 100 end else begin select 20 end
                            ", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            string strUniformtypeMaster = operationclass.ExecuteScalar4Command(string.Format(@"
                            if not exists(select * from tblUniformTypeMaster where Acadmic_Year={0})begin
insert into tblUniformTypeMaster select Type,{0},Created_On,Created_By,null,null from tblUniformTypeMaster where
Acadmic_Year={1} select 100 end else begin select 20 end
                            ", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));



                            ///---------------------------------------------------
                            // Other Type Fee Master
                            string strOtherFeemaster = operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblotherfeemaster where Acadmic_Year={0}) begin insert into tblotherfeemaster
 select Other_type_Id,{0},fee_type,fee_Amount,GetDate(),{2},null,null, Division, Batchcode, class_name from tblotherfeemaster where Acadmic_Year={1} select
 100 end else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            string strOtherTypemaster = operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblothertypemaster where Acadmic_Year={0}) 
begin insert into tblothertypemaster
 select Other_Type,Created_on,Created_by,null,null,{0},other_type_id from tblothertypemaster where Acadmic_Year={1} select
 100 end else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            ///---------------------------------------------------

                            // Additional Fee Master
                            string strAdditionalFeemaster = operationclass.ExecuteScalar4Command(string.Format(@"
if not exists (select * from tbladditionalfeemaster where Acadmic_Year={0}) begin insert into tbladditionalfeemaster
select additional_type_id,batchcode,class_name,fee_amount,{0},GetDate(),{2},null,null,division from tbladditionalfeemaster where Acadmic_Year={1} select 100 end 
else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            //                            string strAdditionalTypemaster = operationclass.ExecuteScalar4Command(string.Format(@"
                            //if not exists (select * from tbladditionaltypemaster where Acadmic_Year={0}) begin insert into tbladditionaltypemaster
                            //select Additional_Type,Created_on,Created_by,null,null from tbladditionaltypemaster where Acadmic_Year={1} select 100 end 
                            //else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            ///---------------------------------------------------

                            // Bus Master

                            string strBusMaster = operationclass.ExecuteScalar4Command(string.Format(@"if not exists (select * from tblbusmaster where Acadmic_year={0}) begin 
insert into tblbusmaster select Source, Destination,Amount,{0},{2},getdate(),null,null,bus_no,driver_name,contact_no,route_no,time,droptime from tblbusmaster where Acadmic_year={1} select 100 end else begin select 20 end",
                                                             current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            ///---------------------------------------------------

                            // Dance Master

                            string strDanceMaster = operationclass.ExecuteScalar4Command(string.Format(@"if not exists (select * from tbldancefeemaster where acadmic_year={0}) begin 
insert into tbldancefeemaster select dance_Type, MiniMumStudent,maximumstudent, dancefee, Duration,{0},null,getdate(),{2},null from tbldancefeemaster where acadmic_year={1} 
select 100 end else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            ///---------------------------------------------------

                            //Charitable Master

                            string strcharitablemaster = operationclass.ExecuteScalar4Command(string.Format(@"if not exists (select * from tblcharitablemaster where Acadmicyear={0})
begin insert into tblCharitablemaster select Batchcode, Classname,{0}, Schoolfunds,Sports, Material, Activity,Lab,Karate,Other,Book,GETDATE(),{2},null,null,Total,charges from 
tblCharitablemaster where Acadmicyear={1} select 100 end else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            ///---------------------------------------------------
                        }
                    }
                    #endregion


                    #region HRTransfer
                    string HRTransfer = "", HRTransferResult = "";
                    if (Convert.ToInt32(strResult) != -2 && (Convert.ToString(previous) != "" || Convert.ToString(previous) != "null"))
                    {

                        HRTransfer = string.Format(@"if not exists(select * from tbl_HRStaffNew  where acadmic_year={0})
                        begin
                        	insert into tbl_HRStaffNew
                        	select distinct Staff_ID,	DOB	,getdate(),	'{1}',	null,	null	,imagepath	,LandlineNo,	Age,
                        	StaffPassword,	IsActive,	StaffUser,	InTime,	OutTime,	AppointIn,	AppointOut,	Application_Date,	MarritalStatus,	Address,
                        		station,	Department,	Designation,	AppointmentMode,	ContactNo,	ContactNo1,	ContactNo2,	Gender,	Email,	Reference,
                        			Experience,	Staff_Type,	SSC	,SSCPER	,GRADUATION	,GRADPER,	POSRGRADUATION,	GRADPOSTGRAD,	SPECIALIZATION,	GRADSPEC,
                        				outof	,AppointmentIn,	AppointmentOut	,Name	,'{0}'	,AM	,PM	,isselected,	BLoodGroup,	BIO_ID,
                        					RegistrationDate,	Iris_MachineID,	Isissue,	Interview_Date,	Post,	Education,	Remark,	StaffType,	HSC,	hscdesc,
                        						MachineID,TotalDutyTime,	class,	postnew,rfid_no, 
                        selectedaca,	rfid_no,	iscancelled,	CancelledDate,	Cancelledremarks,qrpath,qrfgcolor,qrbgcolor
                        from tbl_HRStaffNew where acadmic_year={2} order by Staff_ID asc
                        select 100
                        end
                        else
                        begin update tbl_HRStaffNew set created_on=getdate(),created_by={1} 
                        where acadmic_year={0} select 50
                        end", current, Convert.ToInt32(HttpContext.Current.Session["UserID"]), previous);

                        HRTransferResult = operationclass.ExecuteScalar4Command(HRTransfer);

                        #region old
                        // HRTransferResult = operationclass.Arvind_SpReturnValue("Arvind_InsertAllHrStaffTransfer", ParameterName, ParameterValue);
                        #endregion
                    }

                    #endregion



                    #region

                    //                    if (Convert.ToInt32(strResult) != -2)
                    //                    {
                    //                        transfer = string.Format(@"if not exists(select * from tblbatchcodemaster  where acadmic_year={0})
                    //begin
                    //	insert into tblbatchcodemaster
                    //	select distinct BatchCode,{0},{1},getdate(),null,null from tblbatchcodemaster order by BatchCode asc
                    //select 100
                    //end
                    //else
                    //begin update tblbatchcodemaster set created_on=getdate(),created_by={1} 
                    //where acadmic_year={0} select 50
                    //end");
                    //                        strResult = operationclass.ExecuteScalar4Command(transfer);
                    //                    }
                    //                    if (Convert.ToInt32(strResult) == 100)
                    //                    {
                    //                        transfer = string.Format(@"if not exists(select * from tblbatchmaster  where acadmic_year={0} )
                    //begin
                    //	insert into tblbatchmaster
                    //	select distinct BatchCode,batch_for,last_roll_no,Max_student_Class,Admission_Fee,Tution_Fee,NoofTuitionmonth,Term_FeeI,
                    //Term_FeeII,MaterialCharge,SchoolActivities,Sportsfee,Bookfee,ITLabfee,Noofcomputermonth,other_fee,0,Total_Fee,{0},getdate(),{1},
                    //null,null,month_fee,null,IDCard,Max_student_Class from tblbatchmaster order by BatchCode asc
                    //select 90
                    //end
                    //else
                    //begin	update tblbatchmaster set created_on=getdate(),created_by={1} 
                    //where acadmic_year={0} select 50
                    //end");
                    //                        strResult = operationclass.ExecuteScalar4Command(transfer);
                    //                    }
                    //                    if (Convert.ToInt32(strResult) == 90)
                    //                    {
                    //                        transfer = string.Format(@"if not exists(select * from tblclassmaster  where acadmic_year={0})
                    //begin
                    //	insert into tblclassmaster
                    //	select distinct BatchCode,Class_Name,division,Roman_Keyword,{0},getdate(),{1},null,null,null, 0
                    //from tblclassmaster order by BatchCode asc
                    //select 100
                    //end
                    //else
                    //begin	update tblclassmaster set created_on=getdate(),created_by={1} 
                    //where acadmic_year={0} select 50
                    //end");
                    //                        strResult = operationclass.ExecuteScalar4Command(transfer);
                    //                    }
                    #endregion
                    #region New ADD By Aru(MISC Master)
                    string strAdditionalTypemaster = operationclass.ExecuteScalar4Command(string.Format(@"
if not exists (select * from tbladditionfee where Acadmic_Year={0}) begin insert into tbladditionaltypemaster
select Additional_Type,Created_on,{2},null,null,null,{0},null from tbladditionaltypemaster where Acadmic_Year={1} select 100 end 
else begin select 20 end", current, previous, Convert.ToInt32(HttpContext.Current.Session["UserId"])));
                    #endregion

                }
                else
                {
                    return "-2";
                }
            }
            else
            {
                string schoolname = ilist[0].Replace("'", "''").ToString();
                insertstatement = string.Format(@"if not exists(select * from tblcompanymaster where 
rtrim(ltrim(LOWER(CompanyName)))='{0}'  and rtrim(ltrim(LOWER(acadmicyear)))='{1}' and CompanyCode!={4})
begin
update tblcompanymaster
set CompanyName='{0}',
Address='{1}',
acadmicyear='{2}',
--phonenumber='{3}',
--faxnumber='{4}',
--emailaddress='{5}',
--servicetax='{6}',
--rate='{7}',
--studentlink='{8}',
--receiptnumber='{9}',
modified_on=GETDATE(),
modified_by={10},
Financial_start='{13}',
Financial_end='{14}'--,HRPassword='{15}'
where CompanyCode={11} select {11}
end else begin select -2 end", schoolname, ilist[1], ilist[2], Convert.ToInt64(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
 Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
  Convert.ToString(ilist[5] == "" ? "" : ilist[5].ToLower() == "NULL" ? "" : ilist[5].ToLower() == "0" ? "" : ilist[5]),
  Convert.ToString(ilist[6] == "" ? "" : ilist[6].ToUpper() == "NULL" ? "" : ilist[6].ToUpper() == "0" ? "" : ilist[6]),
  Convert.ToString(ilist[7] == "" ? "" : ilist[7].ToLower() == "NULL" ? "" : ilist[7].ToLower() == "0" ? "" : ilist[7]),
  Convert.ToString(ilist[8] == "" ? "" : ilist[8].ToUpper() == "NULL" ? "" : ilist[8].ToUpper() == "0" ? "" : ilist[8]),
 Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
 ilist[10], ilist[12] == null ? "0" : ilist[12], ilist[13], ilist[14], ilist[15]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);


                operationclass.ExecuteScalar4Command(string.Format(@"update ForEmailConfig set mai_id='{0}',password='{1}' ", ilist[5], ilist[15]));


            }
            
            if (strResult != "-2" && strResult != "null" && strResult != null)
            {
                Int32 IsSelected = Convert.ToInt32(ilist[12] == null ? "0" : ilist[12]);
                if (IsSelected == 1)
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblusermaster set  companycode={0} , acadmicyear='{1}', isselected=1, modified_on=GETDATE()  where UserId={2}", ilist[10], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                    strResult = "-4";
                }

            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingCompanyDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";

            if (code == "0")
                sql = string.Format("select * from tblcompanymaster order by companycode desc");
            else
                sql = string.Format("select convert(varchar,financial_start,103) financial_start,convert(varchar,financial_end,103) financial_end,* from tblcompanymaster where companycode={0} order by companycode desc", code);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    DataTable dtuser = opration.GetTable4Command(string.Format("select * from tblusermaster  where UserId={0} and CompanyCode={1}",
                        Convert.ToInt32(HttpContext.Current.Session["UserID"]), row["CompanyCode"]));

                    bool userselected;
                    if (dtuser.Rows.Count == 0)
                    {
                        userselected = Convert.ToBoolean(0);
                    }
                    else
                    {
                        userselected = Convert.ToBoolean(dtuser.Rows[0]["isselected"]);
                    }

                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyCode"]);
                    bussiness.School = Convert.ToString(row["Companyname"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Address"]).ToUpper();
                    bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]);
                    bussiness.Tele_No = Convert.ToString(Convert.ToString(row["phonenumber"]) == "" ? "0" : row["phonenumber"] == "null" ? "0" : row["phonenumber"]);
                    bussiness.Source = Convert.ToString(Convert.ToString(row["faxnumber"]) == "" ? "0" : row["faxnumber"] == "null" ? "0" : row["faxnumber"]);
                    //Convert.ToInt32(row["faxnumber"]);
                    bussiness.Email = Convert.ToString(row["emailaddress"]).ToLower() == "NULL" ? "" : Convert.ToString(row["emailaddress"]).ToLower();
                    bussiness.ServiceTax = Convert.ToString(row["ServiceTax"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ServiceTax"]).ToUpper();
                    bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                    bussiness.StudentLink = Convert.ToString(row["studentlink"]).ToLower() == "NULL" ? "" : Convert.ToString(row["studentlink"]).ToLower();
                    bussiness.Category = Convert.ToString(Convert.ToString(row["receiptnumber"]) == "" ? "0" : row["receiptnumber"] == "null" ? "0" : row["receiptnumber"]);
                    bussiness.Isselected = Convert.ToBoolean(row["isselected"]);
                    bussiness.AgencyName = "01/04" + Convert.ToString(row["financial_start"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["financial_start"]).ToUpper();
                    bussiness.BirthPlace = "31/03" + Convert.ToString(row["financial_end"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["financial_end"]).ToUpper();
                    bussiness.Password = Convert.ToString(row["HRPassword"]);
                    bussiness.Isrule = userselected;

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
    public static string DeleteAcadmicYear(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string val = "0";
        string sql = "";
        try
        {
            if (code == "0")
                val = "0";

            if (Convert.ToInt32(HttpContext.Current.Session["year"]) != Convert.ToInt32(code))
            {
                sql = string.Format(@"if not exists(select * from tbladmissionfeemaster where Acadmic_Year={0})  
begin 
delete from tblcompanymaster where companycode={0} select 100
end else begin select 150 end", code);
                val = opration.ExecuteScalar4Command(sql);
            }
            else
                return "155";
        }
        catch (Exception)
        {
        }
        return val;
    }

    [WebMethod]
    public static List<BusinessEntities> getcompanyname(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string sql = "";
        try
        {
            if(code=="0")
                //sql = string.Format(@"select orgname,address,telephoneno,faxno,emailid,servicetax,rate,schoolregistration,(select CompanyCode+1 from tblcompanymaster WHERE Isselected=1 )'orgid',link from tblorgmaster");
                sql = string.Format(@"select CompanyName as orgname,address,phonenumber as telephoneno,emailaddress as emailid,studentlink as link,receiptnumber as schoolregistration,(select CompanyCode+1 from tblcompanymaster WHERE Isselected=1 )'orgid' from tblcompanymaster");
            

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        //bussiness.ID = Convert.ToInt32(row["orgid"]);
                        bussiness.ID = Convert.ToInt32(Convert.ToString(row["orgid"]) == "" ? "0" : row["orgid"] == "null" ? "0" : row["orgid"]);
                       

                        bussiness.School = Convert.ToString(row["orgname"]).ToUpper();
                        bussiness.Address = Convert.ToString(row["address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Address"]).ToUpper();
                        bussiness.Tele_No = Convert.ToString(Convert.ToString(row["telephoneno"]) == "" ? "0" : row["telephoneno"] == "null" ? "0" : row["telephoneno"]);
                        //bussiness.Source = Convert.ToString(row["faxno"]== "" ? "0" : row["faxno"] == "null" ? "0" : row["faxno"]);
                        //Convert.ToInt32(row["faxnumber"]);
                        bussiness.Email = Convert.ToString(row["emailid"]).ToLower() == "NULL" ? "" : Convert.ToString(row["emailid"]).ToLower();
                        //bussiness.ServiceTax = Convert.ToString(row["servicetax"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["servicetax"]).ToUpper();
                        //bussiness.Rate = Convert.ToString(row["rate"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rate"]).ToUpper();
                        bussiness.StudentLink = Convert.ToString(row["link"]).ToLower() == "NULL" ? "" : Convert.ToString(row["link"]).ToLower();
                        bussiness.Category = Convert.ToString(Convert.ToString(row["schoolregistration"]) == "" ? "0" : row["schoolregistration"] == "null" ? "0" : row["schoolregistration"]);
                       
                        ilist.Add(bussiness);
                    }
                }
            
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

}
