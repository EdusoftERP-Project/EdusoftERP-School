<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HomeWorkStatus_Entry.aspx.cs" Inherits="Entry_HomeWorkStatus_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <style>
  .NewDiv{  position: absolute;
            top: 50% ;
            left: 25%
            }
</style>
        <script language="javascript" type="text/javascript">
            $(document).ready(function () {
                //moti
                $('#Table1').show();
                $("#autocompleteTable").show();
                $("#inputTbl").hide();
                existhlydetail();
                deleteRow('autocompleteTable');
                //end
                fngetbatchcodes1('2');
                $("#txtchequedate1").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                $('#ddlclass1').bind("change", function () {
                    if ($(this).val() != "0") {
                        // GetSubject();
                        fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                    }
                });
                $('#ddlbatch1').bind('change', function () {
                    if ($(this).val() != "0") {

                        fngetStandard1($('#ddlbatch1 option:selected').text());

                    }
                });
                $('#ddldivision1').bind("change", function () {
                    debugger;
                    if ($(this).val() != "0") {
                        // GetSubject();
                        GetTeacherList1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text, $('#ddldivision1 option:selected')[0].text);
                    }
                });

                $('#ddlclass1').bind("change", function () {
                    if ($(this).val() != "0") {
                        // GetSubject();
                        fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                    }
                });

                $('#ddlbatch1').bind('change', function () {
                    debugger;
                    if ($(this).val() != "0") {
                        if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY" || $(this).val() == "PRE-PRIMARY") {
                            // $("#Td1").show();
                            //  $("#Td2").show();
                        }
                        else {
                            $("#Td1").hide();
                            $("#Td2").hide();

                        }

                        fngetStandard($('#ddlbatch1 option:selected').text());
                        if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                            $("#ddlsem1").empty();
                            $("#ddlsem1").append("<option>YYY</option>");
                            $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                            $("#ddlsem1").append("<option value='1'>FIRST SEMESTER</option>");
                            $("#ddlsem1").append("<option value='4'>SECOND UNIT TEST</option>");
                            $("#ddlsem1").append("<option value='2'>SECOND SEMESTER</option>");

                        }
                        else {
                            $("#ddlsem1").empty();
                            $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                            $("#ddlsem1").append("<option value='1'>SECOND UNIT TEST</option>");
                        }

                    }
                });
                $("#txtteacher1").on("change", function () {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "'}",
                        url: "HomeWorkStatus_Entry.aspx/GetSubjectCodewithbatchidsemester",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#txtSub1").find("option").empty();
                            $("#txtSub1").find("option").append("<option value='0'>Select</option>");
                            //                    var branch = JSON.parse(msg.d);
                            //                    $.each(branch, function (index, obj) {
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#txtSub1").append("<option value='" + msg.d[i] + "'>" + msg.d[i] + "</option>");
                            }

                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                });
                $("#txtSub1").on("change", function () {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "'}",
                        url: "HomeWorkStatus_Entry.aspx/GetTopicName",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#txttopic1").find("option").empty();
                            $("#txttopic1").find("option").append("<option value='0'>Select</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#txttopic1").append("<option value='" + obj.ModuleName + "'>" + obj.ModuleName + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                });

                $("#txttopic1").on("change", function () {
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "',topic:'" + $("#txttopic1 ")[0].value + "'}",
                        url: "HomeWorkStatus_Entry.aspx/GetPageNo",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#txtchapter").find("option").empty();
                            $("#txtchapter").find("option").append("<option value='0'>YYY</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#txtchapter").append("<option value='" + obj.IndexName + "'>" + obj.IndexName + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                });


                $("#txttopic11").on("change", function () {
                    debugger;
                    if ($("#txttopic1").val() != "0") {
                        $.ajax({
                            type: "POST",
                            data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "',topic:'" + $("#txttopic1 ")[0].value + "' }",
                            url: "HomeWorkStatus_Entry.aspx/GetBranchList11",
                            contentType: "application/json;charset=utf-8",
                            dataType: "json",
                            success: function (msg) {

                                $("#txtchapter").find("option").empty();
                                $("#txtchapter").find("option").append("<option value='0'>--Select--</option>");
                                var branch = JSON.parse(msg.d);
                                $.each(branch, function (index, obj) {
                                    $("#txtchapter").append("<option value='" + obj.Chapter_Name + "'>" + obj.Chapter_Name + '|' + obj.Date + '|' + obj.SUBMISSIONDATE + "</option>");
                                });
                            },
                            error: function (msg) {
                                console.log(msg);
                            }
                        });
                    }
                });


            });

            function rdoclick(ratio) {
                debugger;
                if (ratio.value == "1") {
                    //window.location.reload();
                    $("#autocompleteTable").hide();
                    $("#inputTbl").show();
                    $("#Sorry").hide();
                    deleteRow('autocompleteTable');
                }
                else {
                    debugger;
                    $('#Table1').show();
                    $("#autocompleteTable").show();
                    $("#inputTbl").hide();
                    existhlydetail();
                    deleteRow('autocompleteTable');

                }
            }



            function existhlydetail() {
                debugger;

                if ($('input[name=rd]:checked').val() == 1) {
                    if ($("#txtchapter")[0].value == "Select" || $("#txtchapter")[0].value == "" || $('#ddlbatch1 option:selected').text() == "Select" || $('#ddlclass1 option:selected').text() == "Select" || $('#ddldivision1 option:selected').text()=="Select") {
                        jAlert('Please Select All Column', 'Information Message', function () {
                            //$("#txtteacher").focus();
                        });
                        return false;
                    }
                }

                $.ajax({
                    type: "POST",
                    url: "HomeWorkStatus_Entry.aspx/existholydetail",
                    data: "{section:'" + $('#ddlbatch1 option:selected').text() + "',class1:'" + $('#ddlclass1 option:selected').text() + "',radio:'" + $('input[name=rd]:checked').val() + "',div:'" + $('#ddldivision1 option:selected').text() + "', teacher: '" + $("#txtteacher1")[0].value + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', sub: '" + $('#txtSub1 option:selected').text() + "',topic: '" + $('#txttopic1 option:selected').text() + "',chapter: '" + $('#txtchapter option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    datatype: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            deleteRow("autocompleteTable");
                            //$('#Table1').show();
                            $('#autocompleteTable').show();
                            if ($('input[name=rd]:checked').val() != "2") {
                                addTableRowDetails('#autocompleteTable', msg);
                            }
                            else {
                                addTableRowDetails1('#autocompleteTable', msg);
                            }

                            // addTableRowDetails('#autocompleteTable', msg);
                            $('#Table1').show();
                        }
                    },
                    error: function () {
                        jAlert("Error Occured.Please try again", "Error Message", function () {
                            // window.location.reload();
                            return false;
                        });
                    }
                });
            }

            function addTableRowDetails(jQtable, msg) {
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                //            var Access = '<%= Session["Access"] %>';
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        var Access = msg.d[z].Name;
                        // var link =  msg.d[z].Level;
                        var filename = msg.d[z].FilledDate;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                //case 0:
                                //    tds += "<td style='width:5%;' align='center'>";
                                //    tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //    // tds += "<input id='txttodayday'  type='text' class='form-control input-sm' readonly />"
                                //    tds += "</td>";
                                //    break;
                                case 0:
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].BatchFor;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].ClassGroup;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    debugger;
//                                    var dateFrom = msg.d[z].Access;
//                                    var dateTo = msg.d[z].Name;

//                                    var d1 = dateFrom.split("/");
//                                    var d2 = dateTo.split("/");

//                                    var from = new Date(d1[2], parseInt(d1[1]) - 1, d1[0]);  // -1 because months are from 0 to 11
//                                    var to = new Date(d2[2], parseInt(d2[1]) - 1, d2[0]);
                                       tds += "<td style='width:8%;' align='left' >";
//                                    if (from > to) {
                                        tds += "<select  id='Select11' disabled  ><option value='Pending' style='color:blue' selected>PENDING</option><option value='Done' style='color:green' selected>DONE</option><option value='Not Done' style='color:red' selected>NOT DONE</option></select>"
//                                    }
//                                    else if (from <= to) {
//                                        tds += "<select  id='Select11' disabled ><option value='Done' style='color:green' selected>DONE</option><option value='Not Done' style='color:red' selected>NOT DONE</option><option value='Pending' style='color:blue' selected>PENDING</option></select>"
//                                    }
                                    tds += "</td>";
                                    break;
                                //  $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' }); 
                                case 5:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += "<input  type='date' id='txtchequedate' placeholder='dd/mm/yyyy' class='form-control input-sm' disabled/>";
                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:5%; display:none;' align='center' >";
                                    tds += msg.d[z].FatherMail;
                                    tds += "</td>";
                                    break;
                                case 7:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += "<a href='#'  onclick='ConfirmDelete(" + msg.d[z].BatchFor + ',' + msg.d[z].Name + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='btn btn-default'></span></a>"
                                    tds += "</td>";
                                    break;


                            }
                        }
                        tds += '</tr>';
                        if ($('tbody', this).length > 0)
                            $('tbody', this).append(tds);
                        else
                            $(this).append(tds);
                    });
                }
            }

            function ConfirmDelete(BatchFor, Name) {
                debugger;
                $('#ddlbatch1').prop('disabled', 'disabled');
                $('#ddlclass1').prop('disabled', 'disabled');
                $('#ddldivision1').prop('disabled', 'disabled');
                $('#txtteacher1').prop('disabled', 'disabled');
                $('#ddlsem1').prop('disabled', 'disabled');
                $('#txtSub1').prop('disabled', 'disabled');
                $('#txttopic1').prop('disabled', 'disabled');
                $('#txtchapter').prop('disabled', 'disabled');
                $('#Submit2').prop('disabled', 'disabled');
                $('#btnexit').prop('disabled', 'disabled');
                $('#Sorry').show();
                $("#Text3")[0].value = BatchFor;
               // $("#txtbatchno")[0].value = FatherMail;
                //$('#txttodayday1').focus();
                //for (var z = 0; z < msg.d.length; z++) {
                //                if ($("#Select11")[0].value == "Done") {
                //                    if ($("#txtchequedate")[0].value == "") {
                //                        jAlert("Please Enter Assignment Submission  Date", "Eror Message", function () {
                //                        });
                //                        return false;
                //                    }
                //                }


            }


//            function ConfirmDelete1(Class, BatchFor) {
//                debugger;
//                $('#txtteacher').prop('disabled', 'disabled');
//                $('#txtbatch').prop('disabled', 'disabled');
//                $('#ddlsem').prop('disabled', 'disabled');
//                $('#txtSub').prop('disabled', 'disabled');
//                $('#Select1').prop('disabled', 'disabled');
//                $('#txtchapter').prop('disabled', 'disabled');
//                $('#Submit1').prop('disabled', 'disabled');
//                $('#Submit2').prop('disabled', 'disabled');
//                $('#btnexit').prop('disabled', 'disabled');
//                $('#Sorry').show();
//                $("#Text3")[0].value = BatchFor;
//                //$("#txtbatchno")[0].value = Class;
//                //$("#txtbatchno")[0].value = FatherMail;
//                //$('#txttodayday1').focus();
//                //for (var z = 0; z < msg.d.length; z++) {
//                //                if ($("#Select11")[0].value == "Done") {
//                //                    if ($("#txtchequedate")[0].value == "") {
//                //                        jAlert("Please Enter Assignment Submission  Date", "Eror Message", function () {
//                //                        });
//                //                        return false;
//                //                    }
//                //                }


//            }


            function ConfirmDelete1(control) {
                jConfirm("Are you sure you want to delete?", "Warning", function (r) {
                    if (r) {
                        fnDelete(control);
                    }
                });
            }

            function fnDelete(control) {
                debugger;

                $.ajax({
                    type: "POST",
                    data: "{ID:" + control + "}",
                    url: "HomeWorkStatus_Entry.aspx/DeleteMssg",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "100") {
                            jAlert("Record deleted Successfully", "Message", function () {
                                window.location.reload();
                                deleteRow('autocompleteTable');
                                //getdetails();
                            });
                        }
                        else {
                            jAlert("Error Occured.Please try again", "Message", function () {

                                deleteRow('autocompleteTable');
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert("Error Occured", "Message", function () {
                        });
                    }
                });
            }


            function addTableRowDetails1(jQtable, msg) {
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                //            var Access = '<%= Session["Access"] %>';
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        // var Access = msg.d[z].Name;
                        var link = msg.d[z].Access;
                        var dateAr = link.split('/');
                        var newDate = dateAr[1] + '/' + dateAr[0] + '/' + dateAr[2];
                        var filename = msg.d[z].FilledDate;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                //case 0:
                                //    tds += "<td style='width:3%;' align='center'>";
                                //    tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //    tds += "</td>";
                                //    break;
                                case 0:
                                    tds += "<td style='width:3%;' align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:3%;' align='center' >";
                                    tds += msg.d[z].BatchFor;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:7%;' align='center' >";
                                    tds += msg.d[z].ClassGroup;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:7%;' align='center' >";                                                            
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                 
                                  //  tds += " <select  id='Select11' disabled  ><option value='"+msg.d[z].Name+"'>"+msg.d[z].Name+"</option></select>;
                                   // tds += "<select  id='Select11' disabled  ><option value='Not Done' style='color:red' selected>NOT DONE</option><option value='Pending' style='color:blue' selected>PENDING</option><option value='Done' style='color:green' selected>DONE</option></select>"
                                    
                                    break;
                                //  $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });    
                                case 5:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += newDate;
                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:5%; display:none;' align='center' >";
                                    tds += msg.d[z].Class;
                                    tds += "</td>";
                                    break;
                                case 7:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += "<a href='#'  onclick='ConfirmDelete1(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>Delete</b>&emsp;<span class='btn btn-default'></span></a>"
                                    tds += "</td>";
                                    break;


                            }
                        }
                        tds += '</tr>';
                        if ($('tbody', this).length > 0)
                            $('tbody', this).append(tds);
                        else
                            $(this).append(tds);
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

            function fngetbatchcodes1(cnt) {
                $.ajax({
                    type: "POST",
                    url: "HomeWorkStatus_Entry.aspx/GetBatchcodemastercourse",
                    data: "{ID: '" + cnt + "' }",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch1').children('option').remove();
                            $("#ddlbatch1").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch1").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                            fngetStandard1(msg.d[0].BatchCode);
                        }


                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });

            }

            function fngetStandard1(BatchCode) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "HomeWorkStatus_Entry.aspx/GetStandard",
                    data: "{BatchCode:'" + BatchCode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlclass1').children('option').remove();
                            $("#ddlclass1").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlclass1").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                            }
                            fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text)
                            //GetTeacherList1();
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });
            }


            function approval() {
                debugger;
          
                    if ($("#txtchequedate1")[0].value == "") {
                        jAlert("Please Enter HomeWork Submitted  Date", "Alert", function () {
                            $('#txtchequedate1').focus();
                        });
                        return false;
                    }



                    $.ajax({
                        type: "POST",
                        url: "HomeWorkStatus_Entry.aspx/InsertNotes",
                        data: "{section:'" + $('#ddlbatch1 option:selected').text() + "',class1:'" + $('#ddlclass1 option:selected').text() + "',radio:'" + $('input[name=rd]:checked').val() + "',div:'" + $('#ddldivision1 option:selected').text() + "', teacher: '" + $("#txtteacher1")[0].value + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', sub: '" + $('#txtSub1 option:selected').text() + "',topic: '" + $('#txttopic1 option:selected').text() + "',chapter: '" + $('#txtchapter option:selected').text() + "',rollno:'" + $('#Text3')[0].value + "',Status: '" + $("#done").val() + "',asd: '" + $("#txtchequedate1")[0].value + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "100") {
                                jAlert("Record Saved successfully ", "Information Message", function () {
                                    $('#Sorry').hide();
                                    existhlydetail();
                                    //window.location.reload();
                                    return false;
                                });
                            }
                            else if (msg.d == "-100") {
                                jAlert("Something Went Wrong", "Error Message", function () {
                                    // window.location.reload();
                                    return false;
                                });
                            }

                            else if (msg.d == "50") {
                                jAlert("Record Update successfully ", "Error Message", function () {
                                    //window.location.reload();
                                    return false;
                                });
                            }
                        },
                        error: function (msg) {
                            jAlert("Error Occured.Please try again", "Error Message", function () {
                                window.location.reload();
                                return false;
                            });
                        }
                    });
            }

            function GetTeacherList1(BatchCode, standard) {
                $.ajax({
                    type: "POST",
                    data: "{batch:'" + BatchCode + "',std:'" + standard + "'}",
                    url: "HomeWorkStatus_Entry.aspx/GetTeacherList",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#txtteacher1").empty();
                        $("#txtteacher1").append("<option value='0'>Select</option>");
                        var banks = JSON.parse(msg.d);
                        $.each(banks, function (index, obj) {
                            $("#txtteacher1").append("<option value='" + obj.Teacher_name + "'>" + obj.Teacher_name + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            }

            function close1() {
                debugger;
                $('#Sorry').hide();

            }

            function fngetDivison1(batch, standard) {
                debugger;

                $.ajax
            ({
                type: "POST",
                url: "HomeWorkStatus_Entry.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision1').get(0).options.length = 0
                        $('#ddldivision1').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision1').get(0).options[$('#ddldivision1').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                       

                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision1').focus();
                    });
                    return;
                }
            });
            }


        </script>
<input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
<input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
<input type="hidden" id="hiddenNotesPath" enableviewstate="true" />  
<input type="hidden" id="hiddenFileName" enableviewstate="true" /> 

<br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >>  HomeWork - Status-Entry  </span>
<div class="header" style="color:FloralWhite; font-family:Book Antiqua; padding-left: 40%;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <input id="Radio1" class="radioButton"  name="rd" value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">ADD</span>
       <input id="Radio2" class="radioButton" name="rd" value="2" type="radio" checked="checked" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">UPDATE</span>
</div>
<table style="width: 70%;color:Black;font-weight:bold;margin-top:25px; font-family:Book Antiqua" class="data-table" id="inputTbl" align="center"
border="0">
<tr>
               <td style="height: 5px; display:none; width:218px" align="right" colspan="1" >
                    <label id="Label2">
                        Date&nbsp;&nbsp;
                    </label>
                </td>
                  <td style="width: 215px;display:none; ">
                        <input id="Text1" style="width:200px;" onfocus="DoFocus(this);" onblur="GetDayName();" class="form-control input-sm"  disabled="disabled"/>
                    </td>
                 <td style="height: 5px; display:none;" align="right" colspan="1" >
                    <label id="Label3">
                        Day&nbsp;&nbsp;
                    </label>
                </td>
                   <td colspan="2" style="width: 200px;display:none;" >
                   <input  id="Text2" class="form-control input-sm" type="text" style="width:200px" disabled="disabled"/>
           
                    </td>
                    
                 
                </tr>
                <tr>
               <td style="height: 5px; width:218px" align="right" colspan="1">
                    Section &nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td style="width: 403px">
                    <select id="ddlbatch1" class="form-control input-sm" style="width: 200px;">
                        <option value="0">Select</option>
                   
                    </select>
                </td>
                
               <td style="height: 5px; width:171px" align="right" colspan="1">
                    Standard&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td colspan=2; class="Label" align="left">
                    <select id="ddlclass1" class="form-control input-sm" style="width: 200px;">
                        <option value="0">Select</option>
                    </select>
                </td>
              
            </tr>
            <tr>
             <td style="height: 5px;" align="right" colspan="1">
                    Division&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td class="Label" align="left" >
                    <select id="ddldivision1" class="form-control input-sm" style="width: 200px;">
                        <option>Select</option>
                    </select>
                </td>
                <td style="height: 5px; width:332px" align="right" colspan="1">
                    Class Teacher&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td colspan=2; class="Label" align="left" >
                    <select id="txtteacher1" class="form-control input-sm" style="width: 200px;">
                        <option>Select</option>
                    </select>
                </td>
                </tr>
                <tr>

                 <td id="Td1" align="right"  style="display:none" > For Semester </td>
<td id="Td2" style="display:none">
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="ddlsem1" style="width: 200px; " >
         <option value="0" selected>Select</option>
          <option value="1">First UNIT TEST</option>
            <option value="2">Second UNIT TEST</option>           
</select>

 </td>
                <td align="right" style="display:none" > Book Name <span style="color:red; display:none">*</span></td>
<td>
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txtSub1" style="width: 200px;display:none" >
                        <option value="0">Select</option>
                    </select>

 </td>
 <td align="right" style="display:none" >Topic Name <span style="color:red; display:none">*</span></td>
<td >
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txttopic1" style="width: 200px;display:none" >
                        <option value="0">Select</option>
                    </select>

 </td>

            </tr>
            <tr>
        
            
         <td align="right" style="display:none">Page No</td>
<td colspan="3"><select class="form-control input-sm" id="txtchapter" style="width: 200px;display:none" >
            <option value="SELECT SUBJECT" selected>SELECT CHAPTER</option>
</select></td>
            </tr>
           
           <tr>


 <td colspan="5" align="center">
     <input class="btn btn-primary" id="btnupdtion" type="button" value="Submit" onclick="existhlydetail();" />
    <%--<input class="btn btn-warning" id="Button2" value="Clear" type="button" onclick="window.location='TextStudentAssignmentUpload.aspx'" />--%>

  <%--  <input class="btn btn-github" id="Button3" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />--%>
      <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />                                         
      <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
 

 </td>
 </tr>

</table>
<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%; display:none; font-family:Book Antiqua" id="autocompleteTable">
<tr>
<%--<td style="width:5%;color:Blue; font-weight:bold;" align="center">
MSG BOX
</td>--%>
<td style="width:2%;color:Blue; font-weight:bold;" align="center">
SR.NO
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 STD-DIV
</td>
<td style="color:Blue; font-weight:bold;" align="center">
 ROLL NO
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 STUDENT'S NAME
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
  ASSIGNMENT STATUS
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
  ASSIGMENT SUBMITTED DATE
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
  BUTTON COLUMN
</td>

</tr>
</table>

<div align="center" id="Sorry" class="NewDiv" style="background: #20b2aa; width: 50%;  /*height: 200px;*/ display:none; margin-top:20%;">
 <table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%;font-family:Book Antiqua">
            <tr>
            <td >Roll No.</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="Text3" disabled="disabled" /></td>
            </tr>
            <tr>
             <td>Assignment Status</td>
            <td>
            <select  id='done' >
            <option value="Done" style="color:green"  selected>DONE</option>
            <option value="Not Done" style="color:red"  selected>NOT DONE</option>
            <option value="Pending" style="color:blue"  selected>PENDING</option>
            </select>
            </td>
            </tr>
            <tr>
            <td>HomeWork Submitted Date&nbsp;<span style="color:red">*</span></td>
            <td><input id="txtchequedate1" style="width: 145px;" class="form-control input-sm"  /></td>
            </tr>
            <tr>
             <td align="right"><input type="text" class="form-control input-sm" style="display:none"; id="txtbatchno"/>

                  <input class="btn btn-primary" id="Button4" type="button" value="Submit" onclick="approval();" />&nbsp; 
             </td>
               
                             
        <td align="left">
    
    <input class="btn btn-warning" id="Button6" value="Close" type="button" onclick="close1();" />
 

 </td>
</tr>
          </table>
</div>

</asp:Content>

