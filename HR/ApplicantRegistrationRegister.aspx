<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ApplicantRegistrationRegister.aspx.cs" Inherits="HR_ApplicantRegistrationRegister" %>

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
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

<%--=====================================================================================JavaScript===================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        GetPostList();
        GetDepartment();
        $('#wait').hide();

    });

    function GetPostList() {

        $.ajax({
            type: "POST",
            data: "{}",
            url: "ApplicantRegistrationRegister.aspx/GetPostList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlPost").append("<option value='YYY'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Department + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                });
            }
        });
    }

    function GetDepartment() {
        $.ajax({
            type: "POST",
            data: "{}",
            url: "ApplicantRegistrationRegister.aspx/GetDepartment",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlDept").append("<option value='YYY'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlDept").append("<option value='" + obj.Id + "'>" + obj.Designation + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                });
            }
        });
    }

    function getStaffData() {
        debugger;
        $('#wait').show();

        $.ajax({
            type: "POST",
            url: "ApplicantRegistrationRegister.aspx/getStaffData",
            data: "{ID:'" + $('#StaffID')[0].value + "',Post:'" + $('#ddlPost option:selected').text() + "',Department:'" + $('#ddlDept option:selected').text() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    debugger;
                    deleteRow("autoTable");
                    $('#wait').hide();

                    addTableRow($('#autoTable'), msg);
                    $('#btnSubmit').prop('disabled', true)
                }
                else {
                    jAlert('Record not found', 'Information Message', function (r) {
                        $('#wait').hide();

                    });
                }
            },
            error: function (msg) {
                jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                    $('#wait').hide();

                });
            }
        });
    }

    function deleteRow(tableID) {
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;

            for (var i = 2; i < rowCount; i++) {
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

    function addTableRow(jQtable, msg) {
        debugger;
        jQtable.each(function () {
            var $table = $(this);
            var n = $('tr:last td', this).length + 1;
            var srno = 1;
            for (var z = 0; z < msg.d.length; z++) {
                var tds;
                if (((z + 1) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i <= n; i++) {
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += srno;
                            tds += "</td>";
                            srno++;
                            break;
//                        case 1:
//                            tds += "<td style='width:5%;'align='center' >";
//                            tds += msg.d[z].GroupId;
//                            tds += "</td>";
//                            break; 
                        case 1:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].ContactNo + '<br>' + msg.d[z].Paper1 + '<br>' + msg.d[z].Paper2;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].GroupName;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].Gender;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].Station;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:10%; text-transform: uppercase;'align='center' >";
                            tds += msg.d[z]._StuDob;
                            tds += "</td>";
                            break;

                        case 8:
                            tds += "<td style='width:10%; text-transform: uppercase;'align='center' >";
                            tds += msg.d[z].CreatedDate;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:10%; text-transform: uppercase;'align='center' >";
                            tds += msg.d[z].SC2;
                            tds += "</td>";
                            break;
                        case 10:
                            
                            if (msg.d[z].EnyStuName == '1') {
                                tds += "<td style='width:10%; text-transform: uppercase;color: green;'align='center' >";
                                tds += "Appointed";
                            }
                            else {
                                tds += "<td style='width:10%; text-transform: uppercase;color: red;'align='center' >";
                                tds += "PENDING";
                                                       
                            }
                            tds += "</td>";
                            break;

                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            }
        });
    }


</script>
<%--=================================================================================HTML===============================================================--%>

<input type="hidden" id="StaffID" />
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Applicants Registration Report </span>--%>

         <table style="width: 100%; font-family: Book Antiqua; " class="table table-bordered" id="tableAdd" align="center"
        border="0">
       
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 35%;">
                DEPARTMENT
            </td>
            <td style="width: 15%;">
                <select id="ddlPost" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
       
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 15%;">
                DESIGNATION
            </td>
            <td style="width: 35%;">
                <select id="ddlDept" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
        </tr>
     
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" onclick="getStaffData();" />
                <input type="button" class="btn btn-danger " id="btnclear" value="CLEAR"  onclick="location.reload();"/>
                <input type="button" class="btn btn-primary" id="btnexit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>
     
    </table>
   

   <table style="width: 100%; font-family: Book Antiqua; " class="table table-bordered" id="autoTable" align="center"
        border="0">
   <tr>
        <td align="center" style="color:Blue; width:5%;">SR. NO</td>
        <%--<td align="center" style="color:Blue; width:3px;">STAFF ID</td>--%>
        <td align="left" style="color:Blue;width:6%;">DATE</td>
        <td align="left" style="color:Blue;width:12%;">CANDIDATE NAME</td>
        <td align="center" style="color:Blue;">CONTACT NO.</td> 
        <%--<td align="center" style="color:Blue;">DEPARTMENT</td>--%>      
        <td align="center" style="color:Blue;">DESIGNATION</td>
        <td align="center" style="color:Blue;">GENDER</td>
        <td align="center" style="color:Blue;">STATION</td>
        <td align="center" style="color:Blue;">DATE OF BIRTH</td>
        <td align="center" style="color:Blue;">NATURE OF APPOINTMENT</td>
        <td align="center" style="color:Blue;">STAFF TYPE</td>
        <td align="center" style="color:Blue;">STATUS</td>
        <%--<td colspan="3" align="center" style="color:Blue;">EDUCATIONAL QUALIFICATION</td>--%>
   </tr>
   
   <tr style="display:none;">
        <td align="center" style="color:Blue; width:3px;"></td>
        <td align="center" style="color:Blue;"></td>
       <%-- <td align="center" style="color:Blue;"></td>--%>
        <td align="center" style="color:Blue;"></td>
        <td align="center" style="color:Blue;"></td>
        <td align="center" style="color:Blue;"></td>
        <td align="center" style="color:Blue;"></td>
        <td align="center" style="color:Blue;"></td>
         <td align="center" style="color:Blue;"></td>
        <td align="center" style="color:Blue;">GRADUATION</td>
        <td align="center" style="color:Blue;">POST-GRADUATION</td>
        <td align="center" style="color:Blue;">SPECIALIZATION</td>
   </tr>
        
   </table>
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>

</asp:Content>

