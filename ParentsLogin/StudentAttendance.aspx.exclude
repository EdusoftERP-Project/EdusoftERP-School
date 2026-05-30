<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="StudentAttendance.aspx.cs" Inherits="TeachersLogin_StudentAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
     <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    

    
     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <%--============================================================For errror message=========================================================================--%>
      <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
   <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
  <%--   <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css">
    </link>
   <script type="text/javascript" src="../Javascript/json2.js"></script>
    <script src="../Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../Javascript/bootstrap.min.js" type="text/javascript"></script>
    <link href="../Javascript/bootstrap.min.css" rel="stylesheet" type="text/css" />
--%>
    <%--============================================================For errror message=========================================================================--%>

    <title></title>
         <style type="text/css">
        .form_label
        {
            text-transform: capitalize;
            text-align: right;
            color: #3773AF;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
        }
        .form_value
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
            color: black;
        }
        .table_value
        {
            text-transform: capitalize;
            text-align: center;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
            color: black;
        }
        .table_label
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
        }
        table
        {
            border-collapse: collapse;
        }
    </style>
<%--=================================================================JavaScript=================================================================================--%>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#txtbatch').bind('keyup', function (e) {
            debugger;
            if ($('#txtbatch')[0].value != "") {
                if ($('#txtbatch')[0].value.length >= 1) {
                    fngetBatchCode($('#txtbatch'));
                }
            }
        });

        $('#txtSub').bind('keyup', function (e) {
            debugger;
            if ($('#txtSub')[0].value != "") {
                if ($('#txtSub')[0].value.length >= 1) {
                    fngetSubCode($('#txtSub'));
                }
            }
        });

    });

    function fngetBatchCode(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
            data: "{BatchCode:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $(control).autocomplete({ source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        if (loc_array.length > 0) {
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtbatch')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[6]));
                            $('#txtSub').focus();
                        }
                        return false;
                    }
                });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }


    function fngetSubCode(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "../Entry/DegreeCollegeMarksEntry.aspx/GetSubjectCodewithbatchidsemester",
            data: "{batch:'" + $('#hiddenBatchId')[0].value + "',semester:'" + $('#ddlsem option:selected').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $(control).autocomplete({ source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $(control)[0].value = LTrim(RTrim(loc_array[1]));
                        $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }
                });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }

    function getAttendanceRecord() {
        debugger;

        if ($('#txtSub')[0].value == "") {
            jAlert('Can not be null', 'Error Message', function (r) {
               
            });
            return;
        }
        else if ($('#txtbatch')[0].value == "") {
            jAlert('Can not be null', 'Error Message', function (r) {
              
            });
            return;
        }
        else {
            debugger;
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: "{BatchID:'" + $('#hiddenBatchId')[0].value + "',Semester:'" + $('#ddlsem option:selected').val() + "',SubjectCode:'" + $('#hiddenSubjectCode')[0].value + "',Month:'" + $('#ddlmonth option:selected').val() + "'}",
                url: "../TeachersLogin/StudentAttendance.aspx/GetAttRecord",
                success: function (msg) {
                    debugger;
                    if (msg.d == null) {
                        jAlert('Record Not Found', 'Error Message', function (r) {
                        });
                        return;
                    }
                    else if (msg.d.length > 0) {
                        addTableRow('#autotable', msg);
                    }
                    else {
                        jAlert('Record Not Found', 'Error Message', function (r) {
                        });
                        return;
                    }
                    //addTableRow('#autotable', msg);
                },
                error: function (msg) {
                    jAlert('Error Description :' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
    }


    function addTableRow(jQtable, msg) {
        deleteRow('autotable');
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Subject;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].FatherMobile;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].MotherMobile;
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

</script> 

<%--=================================================================HTML=================================================================================--%>
       <input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
       <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
       <table style="width: 70%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="inputTbl" align="center"
      border="0">
      <tr>
      <td>Batch Code</td>
      <td><input type="text" class="form-control input-sm" style="width: 250px;" id="txtbatch" /></td>
      <td>Semester</td>
      <td> 
      <select class="form-control input-sm" id="ddlsem" style="width: 200px" >
                    <option value="1" selected>First Semester</option>
                    <option value="2">Second Semester</option>
                    <option value="3">Third Semester</option>
                    <option value="4">Fourth Semester</option>
                    <option value="5">Fifth Semester</option>
                    <option value="6">Sixth Semester</option>
                    <option value="7">Seventh Semester</option>
                    <option value="8">Eight Semester</option>
                    <option value="9">Nineth Semester</option>
                    <option value="10">Tenth Semester</option>
      </select>
      </td>
      </tr>
      <tr>
      <td>Subject Code</td>
      <td><input type="text" class="form-control input-sm" style="width: 250px;" id="txtSub" /></td>
      <td>Month</td>
      <td>
       <select class="form-control input-sm" id="ddlmonth" style="width: 200px" >
                    <option value="1" selected>January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>
                </select>
      </td>
      </tr>
      <tr>
      <td colspan='4' align="center">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="getAttendanceRecord()" />
                  <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
      </td>
      </tr>
      </table>

       <table style="width: 100%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="autotable" align="center"
      border="0">
            <tr  style="text-align: center; color: #000000; height: 20px;"
                class="table_label">
            <td style="width: 5%;" align="center">
                Sr.No.
            </td>
            <td style="width: 10%;" align="center">
                Student Name
            </td>
            <td style="width: 10%;" align="center">
                Student Code
            </td>
            <td style="width: 10%;" align="center"> 
                Subject Code
            </td>
            <td style="width: 10%;" align="center">
                Totaly Days
            </td>
            <td style="width: 10%;" align="center">
                Present Days
            </td>
            <td style="width: 10%;" align="center">
                Absent Days
            </td>
        </tr>
    </table>
    
</asp:Content>


