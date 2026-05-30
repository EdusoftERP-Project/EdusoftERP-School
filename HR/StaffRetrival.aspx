<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffRetrival.aspx.cs" Inherits="HR_StaffRetrival" %>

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
  <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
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

<%--================================================================================JavaScript=========================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {

        $("#autoTable").hide();

        $('#txtName').bind('keyup', function (e) {
            fnStaffDetails($('#txtName'));
        });

    });

    function fnStaffDetails(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "STaffRetrival.aspx/GetStaffName",
            data: "{Name:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {

                $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#StaffID')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#StaffID').attr("disabled", true);
                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }
        });
    }

    function getData() {
        $.ajax({
            type: "POST",
            url: "STaffRetrival.aspx/GetStaffDeatils",
            data: "{ID:'" + $('#StaffID')[0].value + "',NAME:'"+$('#txtName')[0].value +"'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    //deleteRow('autoTable');
                    //addTableRow('#autoTable', msg);

                    if (msg.d == "[]") {
                        jAlert("Error Occureed,Please try again", "Error Message", function () {
                        });
                    }
                    else {
                        $("#autoTable").show();
                        $("#empName").html(JSON.parse(msg.d)[0].Name);
                        $("#empCode").html(JSON.parse(msg.d)[0].ID);
                        $("#designation").html(JSON.parse(msg.d)[0].Post);
                        $("#joiningDate").html(JSON.parse(msg.d)[0].Joining_Date);
                        $("#status").html(JSON.parse(msg.d)[0].Status);
                    }
                }
                else {
                    jAlert("Error Occureed,Please try again", "Error Message", function () {
                    });
                }
            },
            error: function (msg)
            { }
        });
    };

    function deleteRow(tableID) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowcount = table.rows.length;

            for (var i = 1; i < rowcount; i++) {
                var row = table.rows[i];

                table.deleteRow(i);
                rowcount--;
                i--;
            }
        }
        catch (e) {
            alert(e);
        }
    }


    function addTableRow(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td align='center'>";

                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td align='center' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td align='center' >";
                            tds += msg.d[z].Subject;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td align='center' >";
                            tds += msg.d[z].Status;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td align='center' onclick='redirect(" + msg.d[z].StudentCode + ");' >View";
                            //tds += msg.d[z].Status;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';
                
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }
    }

    
    function Clear() {
        deleteRow('autoTable');
        $("#txtName")[0].value = "";
        $("#StaffID")[0].value = "";
    }

    function redirect(control) {
        alert(control[0].value);
    }

    function getDetails() {
        debugger;
        window.location = '../HR/StaffRetrivalDetails.aspx?StaffRetrivalID=' + $("#StaffID")[0].value + '';
    }
</script>
<%--======================================================================HTML================================================================================--%>
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Staff Retrival </span>--%>
     <table style="width: 70%;" class="data-table" id="table1" align="center" border="0">
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Employee Name</td>
        <td> <input type="text" class="form-control input-sm" style="width: 250px;" id="txtName"  /> </td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Employeee ID</td>
        <td> <input type="text" class="form-control input-sm" style="width: 50px;" id="StaffID"  disabled="disabled"/> </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SEARCH" onclick="getData();"/>
                <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
               <%-- <input type="button" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR"  onclick="Clear();" />
                <input type="button" class="btn btn-primary btn-sm" id="btnExit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'" />--%>
            </td>
        </tr>
        </table>

        <table style="width: 100%;" class="data-table" id="autoTable" align="center" border="0">
                <tr style="color:blue;">
                <td style="width:10%;"><b>Sr.No</b></td>
                <td style="width:20%;"><b>Employee Name</b></td>
                <td style="width:10%;"><b>Employee ID</b></td>
                <td style="width:20%;"><b>Designation</b></td>
                <td style="width:10%;"><b>Joining Date</b></td>
                <td style="width:10%;"><b>Status</b></td>
                <td style="width:10%;"><b>View</b></td>
                </tr>
                <tr>
                <td style="width:10%;">1</td>
                <td style="width:20%;" id='empName'></td>
                <td style="width:10%;" id='empCode'></td>
                <td style="width:20%;" id='designation'></td>
                <td style="width:10%;" id='joiningDate'></td>
                <td style="width:10%;" id='status'></td>
                <%--<td style="width:10%;"><a href="StaffRetrivalDetails.aspx?StaffRetrivalID="+$("#StaffID")[0].value+" target="_blank">View</a></td>--%>
                <td style="width:10%;"><a href="#" onclick="getDetails();">View</a></td>
                </tr>
        <tbody>
        </tbody>
    </table>
    
</asp:Content>

