<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffFoodMaster.aspx.cs" Inherits="HR_StaffFoodMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
    </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<%--======================================================JavaScript Starts==================================================================================================--%>
 <script type="text/javascript">
     $(document).ready(function () {
         $('#startdate')[0].value = fngetDate();
         $('#startdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#enddate')[0].value = fngetDate();
         $('#enddate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

     });

   
     function radiocheckMain() {
         debugger;
         if ($("#rbtMaster").is(":checked")) {
         }
         else if ($("#rbtMaster").is(":checked")) {
         }
         else {
         }

     }


     function deleteRow(tableID) {
         try {
             var table = document.getElementById(tableID);
             var rowCount = table.rows.length;

             for (var i = 1; i < rowCount; i++) {
                 var row = table.rows[i];

                 table.deleteRow(i);
                 rowCount--;
                 i--;
             }
         }
         catch (e) {
             alert(e);
         }
     }


     function Clear() {
         $('#txtbreakfast')[0].value = '00';
         $('#txtlunch')[0].value = '00';
         $('#txtdinner')[0].value = '00';
         $('#txtName')[0].value = '';
     }

     function displayFile() {
         window.open('../reports/ReportViewer.aspx?FileName=StaffAttendanceRegister.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
     }

   </script>
<%--======================================================HTML Starts==================================================================================================--%>

<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >>Staff Food Master </span>--%>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtMaster" checked="checked" class="inputRadio" onclick="radiocheckMain()"
                    name="Chknewupdate" />Fooding Master &emsp;&emsp;&emsp;
                <input type="radio" value="2" id="rbtEntry" class="inputRadio" name="Chknewupdate" onclick="radiocheckMain()" />Fooding Entry &emsp;&emsp;&emsp;
                <input type="radio" value="3" id="rbtReport" class="inputRadio" name="Chknewupdate" onclick="radiocheckMain()" />Fooding Report
            </td>
        </tr>
    </table>

    <table style="width: 70%;" class="data-table" id="tblMaster" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center" colspan="2">
                <input type="radio" value="1" id="rbtAdditionMaster" checked="checked" class="inputRadio" onclick="radiocheckMaster()"
                    name="checkmaster" />Addition &emsp;&emsp;&emsp;
                <input type="radio" value="2" id="rbtUpdationMaster" class="inputRadio" name="checkmaster" onclick="radiocheckMaster()" />Updation &emsp;&emsp;&emsp;
            </td>
        </tr>

        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:40%;" >
               Breakfast Price    
            </td>
            <td>
            <input type="text" class="form-control input-sm" style="width: 350px;" id="txtbreakfast" value="00" /></td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Lunch Price    
            </td>
            <td><input type="text" class="form-control input-sm" style="width: 350px;" id="txtlunch" value="00"/></td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Dinner Price    
            </td>
            <td><input type="text" class="form-control input-sm" style="width: 350px;" id="txtdinner" value="00"/></td>
        </tr>
        <tr>
        <td colspan='3' style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmitMaster" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnUpdateMaster" value="UPDATE" />
                <input type="button" class="btn btn-warning btn-sm" id="btnClearMaster" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExitMaster" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
        </td>
        </tr>
    </table>



     <table style="width: 70%;" class="data-table" id="tblEntry" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center" colspan="2">
                <input type="radio" value="1" id="rbtAdditionEntry" checked="checked" class="inputRadio" onclick="radiocheckEntry()"
                    name="checkentry" />Addition &emsp;&emsp;&emsp;
                <input type="radio" value="2" id="rbtUpdationEntry" class="inputRadio" name="checkentry" onclick="radiocheckEntry()" />Updation &emsp;&emsp;&emsp;
            </td>
        </tr>

        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:40%;" >
               Staff Name   
            </td>
            <td>
            <input type="text" class="form-control input-sm" style="width: 350px;" id="txtName" /></td>
        </tr>

        <tr>
        <td colspan='3' style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmitEntry" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnUpdateEntry" value="UPDATE" />
                <input type="button" class="btn btn-success btn-sm" id="btnSaveEntry" value="Save" />
                <input type="button" class="btn btn-warning btn-sm" id="btnClearEntry" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExitEntry" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
        </td>
        </tr>
    </table>


    <table style="width: 70%;" class="data-table" id="tblReport" align="center"
        border="0">
        <tr id="daterow">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Start Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="startdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               End Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="enddate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
        </tr>
        <tr>
        <td colspan='4' style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmitReport" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnPrintReport" value="PRINT" />
                <input type="button" class="btn btn-warning btn-sm" id="btnClearReport" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExitReport" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
        </td>
        </tr>
    </table>

</asp:Content>

