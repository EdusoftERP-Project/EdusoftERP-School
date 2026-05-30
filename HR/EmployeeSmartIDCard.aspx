<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EmployeeSmartIDCard.aspx.cs" Inherits="HR_EmployeeSmartIDCard" %>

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
         .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }

.table table-bordered
{
            font-family:Book Antiqua;
        }


   </style>

<%--================================================================================JavaScript=========================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {
        $('#txtdate')[0].value = fngetDate();
        $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        GetPostList();

        $('#txtName').bind('keyup', function (e) {
            fnStaffDetails($('#txtName'));
        });

    });

    function fnStaffDetails(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "Resignation.aspx/GetStaffName",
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

    function GetPostList() {
        $.ajax({
            type: "POST",
            data: "{}",
            url: "OfferLetter.aspx/GetPostList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlPost").append("<option value='0'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }

    function getData() {
        $.ajax({
            type: "POST",
            data: "{Post:'" + $("#ddlPost option:selected").text() + "',ID:'" + $('#StaffID')[0].value + "'}",
            url: "EmployeeSmartIDCard.aspx/GetIDDetails",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    $('#btnPrint').attr('disabled', false);
                    deleteRow('autoTable');
                    addTableRow('#autoTable', msg);
                }
                else {
                    jAlert('Record Not Found.', 'Error Message', function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert('Error occured.Please Try again.', 'Error Message', function (r) {
                });
            }
        });
    }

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
                            tds += msg.d[z].ID;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td align='center' >";

                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td align='center' >";
                            tds += msg.d[z].SelfMobile;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td align='center' >";
                            tds += msg.d[z].status1;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5px height:5px;' align='center'>";
                            if (msg.d[z].Alternateno == "1") {
                                tds += "<img style='width:100px height:100px;' src='../images/IDCard3.png' />";
                            }
                            else {
                                tds += "<img style='width:100px height:100px;' src='../images/IDCard4.png' />";
                            }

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
        $('#IdCard input:checkbox').each(function (index) {
            var textbox = $(this)[0];
            fnkeydown(textbox);
        });
    }

    function Clear() {
        $('#btnPrint').attr('disabled', false);
        deleteRow('autoTable');
        $("#txtName")[0].value = "";
        $("#ddlPost").val("0");
    }

    function displayFile() {
        window.open('../reports/ReportViewer.aspx?FileName=EmployeeIDCard.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
    }

    </script>

<%--======================================================================HTML================================================================================--%>
 <input type="hidden" id="StaffID" />
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Employee Smart ID Card </span>--%>
    <table style="width: 80%;margin-top:10px;" class="table table-bordered" id="table1" align="center"
        border="0">
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width:40%">Date: </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 250px;" id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:40%">Designation:</td>
        <td><select id='ddlPost' class="form-control" style="width: 250px;"></select></td>     
        </tr>
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:40%">Name:</td>
        <td><input type="text" class="form-control input-sm" style="width: 250px;" id="txtName" value="YYY"/></td>     
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="SUBMIT" onclick="getData();"/>
                <input type="button" class="btn btn-primary btn-sm" id="btnPrint" value="PRINT" disabled="disabled" onclick="displayFile();"/>
                <input type="button" class="btn btn-warning btn-sm" id="btnClear" value="CLEAR"  onclick="Clear();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
        </table>


    <table style="width: 80%; text-align:center;" class="table table-bordered" id="autoTable" align="center" border="0">
    
     <thead>
                <tr style="color:Blue;">
            <td style="width:10%;">
                Sr.No
            </td>
            <td style="width: 10%;">
                Employee ID
            </td>
            <td style="width: 20%;">
                Employee Name
            </td>
            <td style="width:  20%;">
                Designation
            </td>
            <td style="width:  12%;">
                Joining Date
            </td>
            <td style="width:  13%;">
                Blood Group
            </td>
            <td style="width:  10%;">
                Photo
            </td>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    <%--</table>--%>

</asp:Content>

