<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffAttendanceStatus.aspx.cs" Inherits="HR_StaffAttendanceStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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

<%--=================================================================================JavaScript===============================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {
        $('#txtdate')[0].value = fngetDate();
        $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        GetDepartment();

        $('#chkselectall').bind('click', function (e) {
            debugger;

            var a;

            var cnt = $('input[class="checkbox1"]:checked').length;
            debugger;
            if ($("#chkselectall").is(':checked')) {
                debugger;
                $('input[class="checkbox1"]').attr("checked", "checked");

            }
            else {
                debugger;
                $('input[class="checkbox1"]').attr("checked", false);
            }

        });
    });

    

    function GetDepartment() {
        $.ajax({
            type: "POST",
//            data: "{}",
            data: "{}",
            url: "StaffAttendanceStatus.aspx/GetDepartment",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlDept").append("<option value='YYY'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
//                    $("#ddlDept").append("<option value='" + obj.Id + "'>" + obj.Designation + "</option>");
                    $("#ddlDept").append("<option>" + obj.Designation + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }


    function fnGetData() {
        $("#wait").show();
        debugger;
        deleteRow('tableUpdate');
//        $("#btnSubmit").attr("disabled", "disablede");
        $.ajax({
            type: "POST",
            url: "StaffAttendanceStatus.aspx/GetStatus",
            data: "{Department:'" + $('#ddlDept option:selected').text() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;

                if (msg.d != "[]") {
                    var data = JSON.parse(msg.d);
                    var td = "";
                    $.each(data, function (index, obj) {

                        td += "<tr><td align='center'><input type='checkbox' class='checkbox1' name=checkbox " + index + " id='chk_" + index + "' value='' /></td> <td align='center'>" + (index + 1) + "</td><td align='center'>" + obj.Staff_ID + "</td><td align='center'>" + obj.MachineID + "</td><td>" + obj.Name + "</td><td>" + obj.class + "</td><td>" + obj.AppointmentIn + "</td><td align='center'>" + obj.Designation + "</td><td align='center'>" + obj.TotalCountstaff + " / " + obj.TotalCount + "</td><td align='center'>" + obj.InTime + "</td><td align='center'>" + obj.OutTime + "</td><td align='center'>" + obj.Punch1_Time + "</td><td align='center'>" + obj.Punch2_Time + "</td>";
                        if (obj.Status == "ABSENT") {
                            td += "<td align='center' style='color:red;'>" + obj.Status + " </td>";
                        }
                        else if (obj.Status == "PRESENT") {
                            td += "<td align='center' style='color:green;'>" + obj.Status + " </td>";
                        }
                        else if (obj.Status == "LEFT") {
                            td += "<td align='center' style='color:blue;'>" + obj.Status + " </td>";
                        }

                        td += "<td id='hiddenphn_" + index + "' align='center'>" + obj.contact + "</td><td input type='checkbox' id='Chk_" + index + "' align='left'>" + obj.Email + "</td></tr>";
                    });

                    $("#wait").hide();
                    $("#tableUpdate").append(td);
                }
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Error Message", function (r) {
                });
            }
        });

    }

    function addmobile(tableID, isCheck) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var phn = "";
            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        var array = chkbox.id.split("_");
                        var phnid = "#hiddenphn_" + array[1];
                        var phoneno = $(phnid)[0].value;
                        if (phn == "")
                            phn = phoneno;
                        else {
                            if (phoneno != "0" || LTrim(RTrim(phoneno)) != "" || phoneno != null || phoneno != '' || phoneno.length > 9)
                                phn = phn + "," + phoneno;
                        }
                       
                    }
                }
                
            }
            if (phn == "" || phn == "0") {
                jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "StaffAttendanceStatus.aspx/addTOSessionMobile",
                    data: "{data:'" + phn + "'}", 
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d[0] == "100")
                            jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                            });
                        else
                            fnGetPage();

                        //window.open("../SMS/Send_SMS.aspx");
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) {
                        });
                    }
                });
                //replace text
                // CheckCellValue(tableID);
            }

        } catch (e) {
            alert(e);
        }
    }
    function addemail(tableID, isCheck) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var email = "";
            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        debugger;
                        var array = chkbox.id.split("_");
                        var eid = "#Chk_" + array[1];
                        //var eno = $(eid)[0].value;
                        var eno = array[1];
//                        if (eno.length > 5) {
                        if (eno.length > 0) {
                            if (email == "")
                                email = eno;
                            else {

                                email = email + "," + eno;
                            }
                        }
                    }
                }
            }
            email = LTrim(RTrim(email));
            if (email == "" || email == "0") {
                jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "StaffAttendanceStatus.aspx/addTOSession",
                    data: "{data:'" + email + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d[0] == "100") {
                            jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                            });
                        }
                        else
                            fnGetMailPage();
                        //window.open("../EMAIL/Send_MAIL.aspx");

                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) {
                        });
                    }
                });
            }

        } catch (e) {
            alert(e);
        }
    }

    function fnGetPage() {
        myfunction($("#myfancy"));
    }
    function fnGetMailPage() {
        myfunction($("#myfancymail"));
    }
    function myfunction(me) {
        $(me).fancybox({
            'autoScale': false,
            'width': '1000',
            'transitionIn': 'elastic',
            'transitionOut': 'elastic',
            'speedIn': 500,
            'speedOut': 300,
            'autoDimensions': true,
            'centerOnScroll': true // remove the trailing comma!!
        }).click();
    }

    function deleteRow(tableID) {
        debugger;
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

     <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/SMS_EMAIL/Single_SMS.aspx"></a>
        <a data-fancybox-type="iframe" id="myfancymail"
            class="fancybox" style="display: none;" href="../SMS/SMS_EMAIL/Single_MAIL.aspx">
        </a>

<%--=================================================================================HTML===================================================================================--%>
<br />
<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >>Today's Staff Attendance Register </span>--%>
    
     <table style="width: 90%;" class="table table-bordered" id="tableAdd" align="center" border="0">
          <tr id="hiddendemo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:40%;">
                Date
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtdate" disabled="disabled" />
            </td>
        </tr>

         <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                DESIGNATION
            </td>
            <td style="width: 200px;">
                <select id="ddlDept" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
        </tr>

        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="SUBMIT" onclick='fnGetData();' />
                <input type="button" class="btn btn-warning btn-sm" id="btnClear" value="CLEAR" onclick="window.location.reload();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>

    <table id="tableUpdate" class="table table-bordered" align="center" style="width:95%;">
        <thead>
            <tr style="text-align: center;">
                <td style="width: 5%;" align="center">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Sr. No
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    APPLICANT <br /> ID NO
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    BIOMETRIC <br /> MACHINE ID NO
                </td>
                <td style="width: 4%; color: Blue;" align="center">
                    Staff Name
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Class Teacher
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Date of Joining
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Designation
                </td>
                
                <td style="width: 1%; color: Blue;" align="center">
                    Total Present<br /> in this month
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Shift Start
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Shift End
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    In Time
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Out Time
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Status
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Contact No
                </td>
                <td style="width: 1%; color: Blue;" align="center">
                    Email Id
                </td>
            </tr>
        </thead>
    </table>

            <table style="width: 100%;">
                <tr>
                    <td  align="right" style="width: 40%;">
                        <input class="btn btn-github" id="btnaddmobile" value="SEND SMS" type="button"
                            onclick="addmobile('tableUpdate',1);" />
                        <%--onclick="addmobile('autocompleteTable',1);"--%>
                    </td>
                    <td style="padding-left:1%;">
                        <input class="btn btn-danger" id="btnaddemail" value="SEND E-MAIL"
                            type="button" onclick="addemail('tableUpdate',1);" />
                    </td>
                </tr>
            </table>

             <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 65%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>


    
</asp:Content>

