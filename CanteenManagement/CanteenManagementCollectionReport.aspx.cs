using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CanteenManagement_CanteenManagementCollectionReport : System.Web.UI.Page
{           
    DataTable dataTable =new DataTable();
    OperationClass AruOC = new OperationClass();    
    protected void Page_Load(object sender, EventArgs e)
    {        
        Session["Date"] = DateTime.Now.ToString("dd/MM/yyyy");
        TextTillDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
    }

    protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        this.BindGetData();
    }
    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TID"));
            //CheckBox lnkbtnresult = (CheckBox)e.Row.FindControl("chkAru");
            //lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" + id + "')");
        }
    }
    void BindGetData()
    {
        DateTime date = new DateTime();
        if (TextStartDate.Text != "null" && TextStartDate.Text != "" && TextStartDate.Text != "dd/MM/yyyy" && TextStartDate.Text != null)
        {
            date = DateTime.ParseExact(TextStartDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            HiddenTextStartDate.Value = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextStartDate.Text = null;
        }
        if (TextTillDate.Text != "null" && TextTillDate.Text != "" && TextTillDate.Text != "dd/MM/yyyy" && TextTillDate.Text != null)
        {
            date = DateTime.ParseExact(TextTillDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            HiddenTextTillDate.Value = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextTillDate.Text = null;
        }
        string[] AruName = { "@Start_Date", "@Till_Date" };
        object[] AruVal = { HiddenTextStartDate.Value, HiddenTextTillDate.Value };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetCanteenManagementCollectionReportData", AruName, AruVal);
        GridView1.DataSource = dataTable;
        GridView1.DataBind();
    }
    protected void Btn_GetData(object sender, EventArgs e)
    {
        DateTime date = new DateTime();
        if (TextStartDate.Text != "null" && TextStartDate.Text != "" && TextStartDate.Text != "dd/MM/yyyy" && TextStartDate.Text != null)
        {
            date = DateTime.ParseExact(TextStartDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            HiddenTextStartDate.Value = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextStartDate.Text = null;
        }
        if (TextTillDate.Text != "null" && TextTillDate.Text != "" && TextTillDate.Text != "dd/MM/yyyy" && TextTillDate.Text != null)
        {
            date = DateTime.ParseExact(TextTillDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            HiddenTextTillDate.Value = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextTillDate.Text = null;
        }
        string[] AruName = { "@Start_Date", "@Till_Date" };
        object[] AruVal = { HiddenTextStartDate.Value, HiddenTextTillDate.Value };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetCanteenManagementCollectionReportData", AruName, AruVal);
        GridView1.DataSource = dataTable;
        GridView1.DataBind();        
    }    
}