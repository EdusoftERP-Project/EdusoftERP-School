using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;


public partial class DefaultMethods : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static string DisplayState()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct States from tblStates order by States"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayReligion()  
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct Religion from tblReligionMaster order by Religion"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayCaste()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct Caste from tblCasteMaster order by Caste"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayQualification()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select education from tbl_Education"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    [WebMethod]
    public static string DisplayOccupation() 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,9,10) "));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }


    [WebMethod]
    public static string DisplayOccupationfather()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,9,11) "));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }


    [WebMethod]
    public static string DisplayEducation()  
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Education from tbl_Education order by id"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    

    [WebMethod]
    public static string DisplayIncome()   
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Income from tbl_Income"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    

}