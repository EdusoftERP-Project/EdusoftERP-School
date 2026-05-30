<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="MakeSalary.aspx.cs" Inherits="HR_MakeSalary" %>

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
<%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
  
<%--===============================================================JavaScript=============================================================================--%>

<script type="text/javascript" language="javascript">

    $(document).ready(function () {
        GetStaffList();
        GetPostList();

        $('#txtdate')[0].value = fngetDate();
        $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
    });

    function GetStaffList() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StaffAttendanceRegister.aspx/GetStaffList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $("#ddlStaff").empty();
                //$("#ddlStaff").append("<option value='-1'>Select</option>");
                $("#ddlStaff").append("<option value='0'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlStaff").append("<option value='" + obj.Staff_Id + "'>" + obj.Staff_Id + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }

    //function GetPostList() {
    //    $.ajax({
    //        type: "POST",
    //        data: "{}",
    //        url: "OfferLetter.aspx/GetPostList",
    //        contentType: "application/json;charset=utf-8",
    //        dataType: "json",
    //        success: function (msg) {
    //            $("#ddlPost").empty();
    //            //$("#ddlPost").append("<option value='-1'>Select</option>");
    //            $("#ddlPost").append("<option value='0'>YYY</option>");
    //            $.each(JSON.parse(msg.d), function (index, obj) {
    //                $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
    //            });
    //        },
    //        error: function (msg) {
    //            jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
    //            });
    //        }
    //    });
    //}
    function GetPostList() {
        $.ajax({
            type: "POST",
            url: "CreateUser.aspx/GetGroups",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null && msg != "") {
                    if (msg.d != null && msg.d != "") {
                        if (msg.d.length > 0) {
                            $('#ddlPost').get(0).options.length = 0;
                            $('#ddlPost').get(0).options[0] = new Option("YYY", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlPost').get(0).options[$('#ddlPost').get(0).options.length] = new Option(item.GroupName, item.GroupId);

                            });
                        }
                    }
                }
            },
            error: function (msg) {
                jAlert('Group cannot be added. Try again.', 'Alert!', function (r) {
                });
            }
        });
    }

    function Clear() {
        $('#ddlmonth').get(0).selectedIndex = 0;
        $('#ddlPost').get(0).selectedIndex = 0;
        $('#ddlStaff').get(0).selectedIndex = 0;
    }


    function getAttendanceRecord() {
        var radioval = 0;
        debugger;
        if ($("#rbtAddition").is(":checked")) {
            radioval = 1;
        }
        else {
            radioval = 2;
        }

        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Radioval:'" + radioval + "',month:'" + $('#ddlmonth option:selected').val() + "',post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "'}",
            url: "MakeSalary.aspx/GetAttendanceRecord",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    if (radioval != 2) {
                        addTableRow('#tblApplied', msg);
                    }
                    else
                    {
                        addTableRow1('#tblApplied', msg);                        
                    }
                }
                else {
                    jAlert('Record Not Found', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {
            }
        });
    }
    function addTableRow(jQtable, msg) {
        //deleteRow('tblApplied');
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td  style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td  id='Td1' style='width:5%;'align='left' >";
                            tds += "<input type='text' id='txtnam' name='staffcode' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].Applicant + "' disabled/>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td id='Td2' style='width:20%;'align='left'>";
                            tds += "<input type='text' id='txtname' name='Rame' class='form-control input-sm' style='width: 10px; text-align: left; min-width: 226px;'  value='" + msg.d[z].Name + "' disabled/>";
                            tds += "</td>";
                            tds += "<td id='Td8' style='width:8%;'align='center' >";
                            tds += "<input type='text' id='txtstate_" + count + "' name='NetSal' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 65px;'  value='" + msg.d[z].state + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td type='text' style='width:7%;'align='center' >";
                            tds += "<input type='text' id='txtTotald_" + count + "' name='ContactNo' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].ContactNo + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td id='Td4'  style='width:7%;'align='center' >";
                            tds += "<input type='text' id='motipresentday_" + count + "' name='PresentDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].MotherOccupation + "' onkeyup='rahulvsnahipta(" + count + ")' />";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td id='Td4'  style='width:7%;'align='center' >";
                            tds += "<input type='text' id='txtMotherName_" + count + "' name='AbsentDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].MotherName + "' onkeyup='rahulvsnahipta(" + count + ")' />";
                            tds += "</td>";
                            //tds += "<td id='Td5' style='width:7%;'align='center' >";
                            //tds += "<input type='text' id='txtMotherName_" + msg.d[z].MotherName + "' name='AbsentDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].MotherName + "' onkeyup='rahulvsnahipta(" + count + ")'/>";
                            //tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += "<input id='txtlet_" + count + "' type='text' name='let' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='0' onkeyup='rahulvsnahipta(" + count + ")'/>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += "<input id='txtleavebalance ' type='text' name='leave' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].totalcardAmount + "' disabled/>";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td id='Td6' style='width:7%;'align='center' >";                            
                            tds += "<input type='text' id='txtStudentCode_" + count + "' name='StudentCode' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].StudentCode + "' onkeyup='rahulvsnahipta(" + count + ")'/>";                            
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td id='Td7' style='width:7%;'align='center' >";
                            tds += "<input type='text' id='txtSGPA3_" + count + "' name='TotalpayDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].SGPA3 + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td id='Td9' style='width:8%;'align='center'>";
                            tds += "<input type='text' id='txtGrandPaid_" + count + "' name='GrandPaid' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 65px;' value='" + msg.d[z].GrandPaid + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:8%;'align='center'>";
                            tds += "<input id='txtSector_Name' type='text' name='ProTax' class='form-control input-sm' style='width: 10px; text-align: center;  min-width: 55px;' value='" + msg.d[z].Sector_Name + "' disabled/>";
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td id='Td10' style='width:12%;'align='center'>";
                            tds += "<input id='txtSector_Name_" + count + "' type='text' name='GrandOther' class='form-control input-sm' style='width: 10px; text-align: center;  min-width: 65px;' value='" + msg.d[z].GrandOther + "' disabled/>";
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                } else {
                    $(this).append(tds);
                }
            });
        }
    }

    function rahulvsnahipta(rowIndex) {
        debugger;

        // Get the values from the relevant fields
        var motipresentday = parseFloat($('#motipresentday_' + rowIndex).val()) || 0;
        var TotalDay = parseFloat($('#txtTotald_' + rowIndex).val()) || 0;
        var AbsentDay = parseFloat($('#txtMotherName_' + rowIndex).val()) || 0;
        var HDlate = parseFloat($('#txtlet_' + rowIndex).val()) || 0;
        var LGranted = parseFloat($('#txtStudentCode_' + rowIndex).val()) || 0;
        var GrossSalary = parseFloat($('#txtstate_' + rowIndex).val()) || 0;
        if (TotalDay < motipresentday) {
            jAlert('Exceeding than Total Day', 'Alert!', function (r) {
                $('#motipresentday_' + rowIndex).focus();
                $('#motipresentday_' + rowIndex).val('0');
            });
            return false;
        }
        if (TotalDay < AbsentDay) {
            jAlert('Exceeding than Total Day', 'Alert!', function (r) {
                $('#txtMotherName_' + rowIndex).focus();
                $('#txtMotherName_' + rowIndex).val('0');
            });
            return false;
        }
        if (TotalDay < HDlate) {
            jAlert('Exceeding than Total Day', 'Alert!', function (r) {
                $('#txtlet_' + rowIndex).focus();
                $('#txtlet_' + rowIndex).val('0');
            });
            return false;
        }
        if (TotalDay < LGranted) {
            jAlert('Exceeding than Total Day', 'Alert!', function (r) {
                $('#txtStudentCode_' + rowIndex).focus();
                $('#txtStudentCode_' + rowIndex).val('0');
            });
            return false;
        }
        // Example calculation logic
        var calculatedValue = (TotalDay - AbsentDay - HDlate) + LGranted;

        // Set the calculated value to SGPA3 for the current row
        $('#txtSGPA3_' + rowIndex).val(calculatedValue);
        var perdaysalary = (GrossSalary / TotalDay) * (TotalDay - calculatedValue);        
        $('#txtGrandPaid_' + rowIndex).val(perdaysalary.toFixed(2));

        var NetPaidsalary = (GrossSalary / TotalDay) * (calculatedValue);
        $('#txtSector_Name_' + rowIndex).val(NetPaidsalary.toFixed(2));
    }

    
    function addTableRow1(jQtable, msg) {
        //deleteRow('tblApplied');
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td  style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            debugger;
                            tds += "<td  id='Td1' style='width:5%;'align='left' >";
                            tds += "<input type='text' id='txtnam' name='staffcode'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].Applicant + "' disabled/>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td id='Td2' style='width:20%;'align='left'>";
                            tds += "<input type='text' id='txtname' name='Rame'  class='form-control input-sm' style='width: 10px; text-align: left; min-width: 226px;'  value='" + msg.d[z].Name + "'disabled/>";
                            tds += "</td>";
                            tds += "<td id='Td8' style='width:8%;'align='center' >";
                            //tds += "<input type='text' id='txtstate' name='NetSal'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 65px;'  value='" + msg.d[z].state + "' onkeyup='rahulvsnahipta()' disabled/>";
                            tds += "<input type='text' id='txtstate_" + count + "' name='NetSal' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 65px;'  value='" + msg.d[z].state + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td  type='text' style='width:7%;'align='center' >";
                            //tds += "<input type='text' id='txtTotald' name='ContactNo'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].SGPA3 + "' onkeyup='rahulvsnahipta()' disabled/>";
                            tds += "<input type='text' id='txtTotald_" + count + "' name='ContactNo' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].SGPA3 + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td   id='Td4'  style='width:7%;'align='center' >";
                            //tds += "<input type='text' id='motipresentday_" + count + "'  name='PresentDays'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].MotherOccupation + "'onkeyup='rahulvsnahipta(" + count + ")'/>";
                            tds += "<input type='text' id='motipresentday_" + count + "' name='PresentDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].MotherOccupation + "' onkeyup='rahulvsnahipta(" + count + ")' />";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td   id='Td5' style='width:7%;'align='center' >";                            
                            tds += "<input type='text' id='txtMotherName_" + count + "' name='AbsentDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].MotherName + "' onkeyup='rahulvsnahipta(" + count + ")' />";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td  style='width:7%;'align='center' >";
                            //tds += "<input  id='txtlet' type='text' name='let' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].StudentCode + "'/>";
                            tds += "<input id='txtlet_" + count + "' type='text' name='let' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].StudentCode + "' onkeyup='rahulvsnahipta(" + count + ")'/>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td  style='width:7%;'align='center' >";
                            tds += "<input  id='txtleavebalance ' type='text' name='leave'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].FatherName + "' disabled/>";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td   id='Td6' style='width:7%;'align='center' >";
                            //tds += "<input type='text' id='txtStudentCode' name='StudentCode'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].AccountNo + "'  onkeyup='rahulvsnahipta()'/>";
                            tds += "<input type='text' id='txtStudentCode_" + count + "' name='StudentCode' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].AccountNo + "' onkeyup='rahulvsnahipta(" + count + ")'/>";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td id='Td7'  style='width:7%;'align='center' >";
                            /*tds += "<input type='text'  id='txtSGPA3_" + count + "' name='TotalpayDays'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;'  value='" + msg.d[z].Sector_Name + "'onkeyup='rahulvsnahipta()' disabled/>";*/
                            tds += "<input type='text' id='txtSGPA3_" + count + "' name='TotalpayDays' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 55px;' value='" + msg.d[z].Sector_Name + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td   id='Td9' style='width:8%;'align='center'>";
                            /*tds += "<input type='text' id='txtGrandPaid ' name='GrandPaid'  class='form-control input-sm' style='width: 10px; text-align: center; min-width: 65px;'  value='" + msg.d[z].Total_Workbook + "' onkeyup='rahulv()'disabled/>";*/
                            tds += "<input type='text' id='txtGrandPaid_" + count + "' name='GrandPaid' class='form-control input-sm' style='width: 10px; text-align: center; min-width: 65px;' value='" + msg.d[z].Total_Workbook + "' onkeyup='rahulvsnahipta(" + count + ")' disabled/>";
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td  style='width:8%;'align='center'>";
                            /*tds += "<input id='txtSector_Name'  type='text' name='ProTax' class='form-control input-sm' style='width: 10px; text-align: center;  min-width: 55px;'  value='" + msg.d[z].page + "' disabled/>";*/
                            tds += "<input id='txtSector_Name' type='text' name='ProTax' class='form-control input-sm' style='width: 10px; text-align: center;  min-width: 55px;' value='" + msg.d[z].page + "' disabled/>";
                            tds += "</td>";
                            break;


                        case 12:
                            tds += "<td  id='Td10'  style='width:12%;'align='center'>";
                            /*tds += "<input id='txtSector_Name'  type='text' name='GrandOther' class='form-control input-sm' style='width: 10px; text-align: center;  min-width: 65px;'  value='" + msg.d[z].Paper1 + "'disabled/>";*/
                            tds += "<input id='txtSector_Name_" + count + "' type='text' name='GrandOther' class='form-control input-sm' style='width: 10px; text-align: center;  min-width: 65px;' value='" + msg.d[z].Paper1 + "' disabled/>";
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


    //function rahulvsnahipta(count) {
    //    debugger;

    //    var moti = parseFloat($('#txtTotald')[0].value) - parseFloat($("#motipresentday_" + count + "")[0].value) - parseFloat($('#txtleavebalance ')[0].value) - parseFloat($('#txtlet')[0].value);
    //   // var moti = parseFloat($('#txtTotald')[0].value) -  count ;
        
    //    $("#txtSGPA3_" + count + "")[0].value = moti;       
    //}
    

    function rahulv() {
        debugger;
        var moti1 = parseFloat($('#txtTotald')[0].value) / parseFloat($('#txtstate')[0].value) * parseFloat($('#txtSGPA3')[0].value);

        $('#txtGrandPaid')[0].value = moti1;
     


    }
//    function makePayble() {
//        debugger;
//        var table = document.getElementById('tblApplied');
//         var count = table.rows.length

//           if (count == 1) {
//               jAlert('Please enter Categories', 'Information Message', function (r) {
//               });
//               return;
//           }
//           var result = "";
//           var rows = $('#tblApplied tr:gt(0)');
//           var ListDetails = [
//                  $('#Td1')[0].innerText,  //0  
//                  $('#Td2')[0].innerText,   //1 
//                  $('#txtlet')[0].value,    //2 
//                  $('#Td4')[0].innerText,    //3
//                  $('#Td5')[0].innerText,
//                  $('#Td6')[0].innerText,
//                  //$('#txtleavebalance')[0].innerText,
//                  $('#Td7')[0].innerText,
//                  $('#Td8')[0].innerText, //7
//                  $('#Td9')[0].innerText,
//                  $('#Td10')[0].innerText,
//                  $('#txtSector_Name')[0].innerText, //10
//                  //$('#txtleavebalance')[0].value,
//                    //$('#txtlet')[0].value,    //12
//                $('input[name=Chknewupdate]:checked').val() //11
//                  ];
//        var jsonText = JSON.stringify({ ilist: ListDetails });
//       // var nk = control.value;                
//                if ($("#rbtAddition").is(":checked")) {
//                    radioval = 1;
//                }
//                else {
//                    radioval = 2;
//                }
//                debugger;
//                   $.ajax({
//                    type: "POST",
//                    data: jsonText,
////                  data: "{RadioVal:'" + radioval + "',StaffID:'" + staffid + "',Totaldays:'" + totaldays + "',PresentDays:'" + presentdays + "',AbsentDays:'" + absentdays + "',GrantedDays:'" + grantedthismonth + "',Payble:'" + payble + "',Month:'" + $('#ddlmonth option:selected').val() + "'}",
//                    url: "MakeSalary.aspx/InsertupdateMarkDetails",
//                    contentType: "application/json;charset=utf-8",
//                    dataType: "json",
//                    success: function (msg) {
//                        if (msg.d == "100") {
//                            debugger;                           
//                        }
//                        else if (msg.d == "-100") {
//                            jAlert('Error Occured Contact Administrator', 'Error Message', function (r) {
//                                $(control).focus();
//                            });
//                        }
//                    },
//                    error: function (msg) {
//                    }
//                });

//            }


            //--------------------------------------------------------------------------------------------------------------------------------------------------------
    //=====================Insert Data====================================================================

    function makePayble() {
        debugger;
        var table = document.getElementById('tblApplied');
        var count = table.rows.length

        if (count == 1) {
            alert('Please add Fees details.');
            return;
        }
        var result;
        var rows = $("#tblApplied tr:gt(0)");
        var map = new Map();
        debugger;

        rows.each(function (index) {
            debugger;
            var rowcheckbox = $(this);
            var Feetypetd = "", Feetypefeestd = "",disn="", pickn = "", dropn = "", faren = "",child = "", HR = "",payment = "",PT = "" ,pay="" ,payleave="",paylet="" ;
            $(this).children("td").each(function () {
                debugger;
                if (this.childNodes.length > 0) {
                    debugger;
                    var feetype = this.childNodes[0].value;                   
                    if (this.childNodes[0].type == "text") {
                        if (this.childNodes[0].name == "staffcode") {
                            debugger;
                            Feetypetd = this.childNodes[0].value;
                            if (Feetypetd == "") {
                                jAlert('Please Enter staffcode', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }

                        }

                         if (this.childNodes[0].name == "Rame") {
                            debugger;
                            Feetypefeestd = this.childNodes[0].value;
                            if (Feetypefeestd == "") {
                                jAlert('Please Enter Staff Name', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "ContactNo") {
                            debugger;
                            disn = this.childNodes[0].value;
                            if (disn == "") {
                                jAlert('Please enter Total Day', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "PresentDays") {
                            debugger;
                            pickn = this.childNodes[0].value;
                            if (pickn == "") {
                                jAlert('Please enter Present', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "AbsentDays") {
                            debugger;
                            dropn = this.childNodes[0].value;
                            if (dropn == "") {
                                jAlert('Please enter Absent ', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                         if (this.childNodes[0].name == "StudentCode") {
                            debugger;
                            faren = this.childNodes[0].value;
                            if (faren == "") {
                                jAlert('Please enter HD/LATE', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "TotalpayDays") {
                            debugger;
                            child = this.childNodes[0].value;
                            if (child == "") {
                                jAlert('Please enter Leave Balance', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "NetSal") {
                            debugger;
                            HR = this.childNodes[0].value;
                            if (HR == "") {
                                jAlert('Please enter Granted', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "GrandPaid") {
                            debugger;
                            payment = this.childNodes[0].value;
                            if (payment == "") {
                                jAlert('Please enter Total Pay Day', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "ProTax") {
                            debugger;
                            PT = this.childNodes[0].value;
                            if (PT == "") {
                                jAlert('Please enter Salary', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         if (this.childNodes[0].name == "GrandOther") {
                            debugger;
                            pay = this.childNodes[0].value;
                            if (pay == "") {
                                jAlert('Please enter Debit', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                         
                           if (this.childNodes[0].name == "let") {
                            debugger;
                            paylet = this.childNodes[0].value;
                            if (paylet == "") {
                                jAlert('Please enter PT', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                          if (this.childNodes[0].name == "leave") {
                            debugger;
                            payleave = this.childNodes[0].value;
                            if (payleave == "") {
                                jAlert('Please enter Payble', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }


                        if (Feetypetd != "" && Feetypefeestd != "" && disn != "" && pickn != "" && dropn != "" && faren != "" && child != ""
                            && HR != "" && payment != "" && PT != "" && pay != "" && paylet != "" && payleave!="") {
                            debugger;                            
                            var ListDetails = [                                           
                                            Feetypetd,  //0
                                            Feetypefeestd, //1
                                            disn,
                                            pickn,
                                            dropn, 
                                            faren,//5
                                             child,
                                             HR,
                                             payment,
                                             PT,
                                             pay,//10
                                             paylet,
                                             payleave,
                                            $('input[name=Chknewupdate]:checked').val(),//13
                                            $('#ddlmonth option:selected').val()//14
                                        ];
                            var jsonText = JSON.stringify({ ilist: ListDetails });
                            debugger;

                            $.ajax
                                            ({
                                                type: "POST",
                                                data: jsonText,
                                                //json:obj,
                                                url: "MakeSalary.aspx/InsertupdateMarkDetails",
                                                contentType: "application/json; charset=utf-8",
                                                dataType: "json",
                                                async: false,
                                                success: function (msg) {
                                                    debugger;
                                                    if (msg.d != "") {
                                                        if (msg.d != "Error") {
                                                            switch (msg.d) {
                                                                case "43":
                                                                    jAlert('Staff Make Salary Already.', 'Alert!', function (r) {
                                                                        $('#btnsubmit').prop('disabled', null);
                                                                        $('#txtSerialNo').focus();
                                                                    });
                                                                    break;
                                                                
                                                             
                                                                case "100":
                                                                    jAlert('Staff Make Salary Inserted.', 'Alert', function (r) {
                                                                        $('#btnsubmit').prop('disabled', 'disabled');
                                                                        $('#btnDisplay').prop('disabled', null);                                                                        
                                                                        // fninsertinstallment();
                                                                    });
                                                                    break;
                                                              
                                                                case "98":
                                                                    jAlert('Something is Wrong', 'Alert!', function (r) {
                                                                    });
                                                                    break;
                                                                case "143":
                                                                    jAlert('Staff Make Salary Has Been Updated', 'Alert', function (r) {
                                                                        $('#btnDisplay').prop('disabled', null);
                                                                    });
                                                                    break;
                                                                default:
                                                                    break;
                                                            }
                                                        }
                                                        else {
                                                            jAlert('Error occured while inserting Fee Details', 'Information Message', function (r) {
                                                            });
                                                            return;
                                                        }
                                                    }
                                                    else {
                                                        jAlert('Operation not executed, contact to administrator..', 'Information Message', function (r) {
                                                        });
                                                        return;
                                                    }

                                                },
                                                error: function (msg) {
                                                    jAlert('Error Description:' + msg.d, 'Information Message', function (r) {
                                                    });
                                                    return;
                                                }
                                            });
                        }
                    }

                }
            });

            //}

        });

    }




    //===========================End Insert Data=============================================================


            //--------------------------------------------------------------------------------------------------------------------------------------------------------


//    function makePayble() {
//        debugger;
//        var ListDetails =
//            [$('#ddlmonth option:selected').val(),
//             
//                 $('#ddlmonth option:selected').val(),
//                $('input[name=radiobutton]:checked').val(),
//                $('#ddlStaff option:selected').text(),
//                 $('#ddlPost option:selected').text(),
//                $('input[name=menu]:checked').val()
//                ];


//        var jsonText = JSON.stringify({ ilist: ListDetails });

//        //call ajax methode tom update
//        $.ajax({
//            type: "POST",
//            data: jsonText,
//            url: "MakeSalary.aspx/InsertupdateMarkDetails",
//            contentType: "application/json; charset=utf-8",
//            dataType: "json",
//            success: function (msg) {
//                debugger;
//                if (msg.d != "") {
//                    if (msg.d != "Error") {
//                        if (msg.d != "null" && msg.d != null) {
//                            if (msg.d == "-2") {
//                                $('#' + control.id).focusNextInputField();
//                            }
//                            else {
//                                switch ($('input[name=radiobutton]:checked').val()) {
//                                    case "1":
//                                        $('#' + control.id).focusNextInputField();
//                                        break;
//                                    case "2":
//                                        $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();
//                                        jAlert('Attendence record updated.', 'Information Message', function (r) {
//                                        });
//                                        break;
//                                    default:
//                                        jAlert('Attendence  not updated.', 'Information Message', function (r) {
//                                        });
//                                        break;
//                                }
//                            }
//                        }
//                        else {
//                            jAlert('Please Click Save  Button', 'Information Message', function (r) {
//                            });
//                            return;
//                        }
//                    }
//                    else {
//                        jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
//                        });
//                        return;
//                    }
//                }
//                else {
//                    jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
//                    });
//                    return;
//                }
//            },
//            error: function (msg) {
//                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                    //ClearForm();
//                });
//                return;
//            }
//        });
//    }



    function displayFile() {
        debugger;
        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Month:'" + $('#ddlmonth option:selected').val() + "',post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "',Date:'" + $('#txtdate')[0].value + "'}",
            url: "MakeSalary.aspx/CreatePayble",
            contentType: "application/json;charset=utf-8",

            success: function (msg) {
                window.open('../reports/ReportViewer.aspx?FileName=StaffPaybleReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                $('#wait').hide();              
            },
            error: function (msg) {
            }
        });
    }
    function OnRadioClick(ratio) {
        debugger;        
        if (ratio.value == "1") {
            window.location.reload();
        }
        else if (ratio.value == "2") {           
        }
    }
</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" value="HR" class="pageHead" />
   <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Staff Make Salary</span>--%>
   
  <%-- <table style="width: 70%;" class="data-table" id="table2" align="center"
      border="0">
      <tr>
         <td colspan="4" align="center" >--%>
          <%--  <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
               name="Chknewupdate" />
            ADD &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />UPDATE--%>
              <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px;">
             <center>
        <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtUpdation" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
                </center>  </div>
        <%-- </td>
      </tr>
   </table>--%>
   

   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr id="monthrow">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
<td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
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
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Group
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Staff Id
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="getAttendanceRecord()" />
                  <input type="button" class="btn btn-primary" id="btnDisplay" style="display:none;" value="DisplayFile" onclick="displayFile()"/>
                <%--  <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                  <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />--%>
                 <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                   <input type="button" class="btn btn-primary" id="btnSave" value="Save" onclick="makePayble()"  style="background-color: #0aab59;"/>
            </td>
        </tr>
    </table>
   
  

    <table style="width: 100%;" class="data-table" id="tblApplied" align="center"
        border="0">
        <tr>
            <td>SR. No
            </td>
            <td>Staff ID
            </td>
            <td align="left">Staff Name
            </td>
             <td align="center">Gross Salary
            </td>
            <td>Total Day
            </td>
            <td>Present
            </td>
            <td>Absent
            </td>
            <td>HD/LATE
            </td>
            <td>Leave Balance
            </td>
            <td>Granted
            </td>
            <td>Total Pay Day
            </td>
           
            <td>Debit </td>
            <td>PT </td>
            <td>Payble</td>
        </tr>
    </table>

</asp:Content>


