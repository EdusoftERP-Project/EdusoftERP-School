<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="NotesEntry.aspx.cs" Inherits="Entry_NotesEntry" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
        <script src="../Javascript/json2.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
        <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
        <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
        <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
        <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css">
        </link>

        <script language="javascript" type="text/javascript">
            $(document).ready(function () {
                debugger;
                updatenotes2();
                $("#table1").hide();
                // GetTeacherList(); // Redundant without params
                $('#wait').hide();
                $("#txtimg").hide();
                $("#txtpdf").hide();
                $('#Table2').hide();
                //fngetbatchcodes("2");
                fngetbatchcode("6");
                $('#txtdate')[0].value = fngetDate();
                $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                //            fngetbatchcode($('input[name=radiobutton]:checked').val());
                $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                //$("#table1").show();
                $("#autocompleteTable").hide();
                GetDayName();
                $('#ddlclass').bind("change", function () {
                    if ($(this).val() != "0") {
                        // GetSubject();
                        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);

                    }
                });
                $('#ddldivision').bind("change", function () {
                    debugger;
                    if ($(this).val() != "0") {
                        GetSubject();
                        GetTeacherList($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text, $('#ddldivision option:selected')[0].text);

                    }
                });
                $('#ddldivision1').bind("change", function () {
                    debugger;
                    if ($(this).val() != "0") {
                        // GetSubject($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text, $('#ddldivision1 option:selected')[0].text);
                        GetTeacherList($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text, $('#ddldivision1 option:selected')[0].text);
                    }
                });

                $('#ddlclass1').bind("change", function () {
                    if ($(this).val() != "0") {
                        //GetSubject($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                        fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                    }
                });
                $('#ddlbatch').bind('change', function () {
                    if ($(this).val() != "0") {

                        fngetStandard($('#ddlbatch option:selected').text());

                    }
                });
                $('#ddlbatch1').bind('change', function () {
                    if ($(this).val() != "0") {

                        fngetStandard1($('#ddlbatch1 option:selected').text());

                    }
                });
                $('#ddlclass').bind('change', function () {
                    if ($(this).val() != "0") {

                        GetSubject($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                        GetBookName($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    }
                });
                $('#txtSub').bind('change', function () {
                    if ($(this).val() != "0") {
                        debugger;
                        GetSubject($('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text(), $('#txtSub option:selected').val());
                        GetTopicName2($('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text(), $('#txtSub option:selected').val());
                    }
                });
                $('#txtteacher').bind('change', function () {
                    if ($(this).val() != "0") {
                        debugger;
                        GetSubject($('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text(), $('#txtSub option:selected').val());
                        //GetTopicName2($('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text(), $('#txtSub option:selected').val());
                    }
                });

                $("#txtSub1").on("change", function () {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "'}",
                        url: "NotesEntry.aspx/GetTopicName",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#txttopic1").find("option").empty();
                            $("#txttopic1").find("option").append("<option value='0'>YYY</option>");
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

                $("#txtteacher").on("change", function () {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch").val() + "', BatchCode:'" + $("#ddlclass")[0].value + "',semester:'" + $("#ddlsem")[0].value + "'}",
                        url: "NotesEntry.aspx/GetSubjectCodewithbatchidsemester",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#txtSub").find("option").empty();
                            $("#txtSub").find("option").append("<option value='0'>SELECT</option>");
                            //                    var branch = JSON.parse(msg.d);
                            //                    $.each(branch, function (index, obj) {
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#txtSub").append("<option value='" + msg.d[i] + "'>" + msg.d[i] + "</option>");
                            }

                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                });

                $("#txtteacher1").on("change", function () {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#txtteacher1")[0].value + "'}",
                        url: "NotesEntry.aspx/GetSubjectCodewithbatchidsemester1",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#txtSub1").find("option").empty();
                            $("#txtSub1").find("option").append("<option value='0'>YYY</option>");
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

                $('#ddlbatch').bind('change', function () {
                    debugger;
                    if ($(this).val() != "0") {
                        if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY" || $(this).val() == "PRE-PRIMARY") {
                            //  $("#sanketsemestervalue").show();
                            //  $("#sanketsemester").show();
                        }
                        else {
                            $("#sanketsemestervalue").hide();
                            $("#sanketsemester").hide();

                        }

                        fngetStandard($('#ddlbatch option:selected').text());
                        if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                            $("#ddlsem").empty();
                            $("#ddlsem").append("<option>SELECT SEMESTER</option>");
                            $("#ddlsem").append("<option value='3'>FIRST UNIT TEST</option>");
                            $("#ddlsem").append("<option value='1'>FIRST SEMESTER</option>");
                            $("#ddlsem").append("<option value='4'>SECOND UNIT TEST</option>");
                            $("#ddlsem").append("<option value='2'>SECOND SEMESTER</option>");

                        }
                        else {
                            $("#ddlsem").empty();
                            $("#ddlsem").append("<option value='3'>FIRST UNIT TEST</option>");
                            $("#ddlsem").append("<option value='1'>SECOND UNIT TEST</option>");
                        }

                    }
                });

                $('#ddlbatch1').bind('change', function () {
                    debugger;
                    if ($(this).val() != "0") {
                        if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY" || $(this).val() == "PRE-PRIMARY") {
                            //$("#Td1").show();
                            //Td2").show();
                        }
                        else {
                            $("#Td1").hide();
                            $("#Td2").hide();

                        }

                        fngetStandard($('#ddlbatch option:selected').text());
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


                $("#txtdate").click(function () {
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                });
                $("#txtdate").blur(function () {
                    if ($("#txtdate")[0].value != "")
                        return validateDate($("#txtdate")[0].value, "#txtdate");
                    else
                        $("#txtdate").focus();
                });
            });

            function existhlydetail() {
                debugger;
                $('#wait').show();
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/existholydetail",
                    data: "{section:'" + $('#ddlbatch1 option:selected').text() + "',class1:'" + $('#ddlclass1 option:selected').text() + "',div:'" + $('#ddldivision1 option:selected').text() + "', teacher: '" + $("#txtteacher1")[0].value + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', sub: '" + $('#txtSub1 option:selected').text() + "',topic: '" + $('#txttopic1 option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    datatype: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            deleteRow("autocompleteTable");
                            $('#Table2').show();
                            $('#autocompleteTable').show();
                            addTableRowDetails('#autocompleteTable', msg);
                            $('#wait').hide();

                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                    },
                    error: function () {
                        jAlert("Error Occured.Please try again", "Error Message", function () {
                            // window.location.reload();
                            $('#wait').hide();
                            return false;
                        });
                    }
                });
            }


            function getdetails111() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/getstudent",
                    data: "{batch: '" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable');
                            addTableRowDetails('#autocompleteTable', msg);
                        }

                    },
                    error: function () {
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
                        var n = $('tr:last td', this).length + 8;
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
                                case 0:
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%; display:none;' align='center'>";
                                    tds += msg.d[z].Class;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:8%;' align='center' >";
                                    tds += msg.d[z].BatchFor + "</br>" + msg.d[z].Access + '-' + msg.d[z].ClassGroup + "</br>" + msg.d[z].Name + "</br>" + msg.d[z].FatherMail;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:12%; display:none' align='left' >";
                                    tds += msg.d[z].MotherMail;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;' align='left' >";
                                    tds += msg.d[z].FilledDate;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;' align='left' >";

                                    tds += msg.d[z].admissionstd;

                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:12%;' align='left' >";
                                    tds += msg.d[z].FilledDate + "</br><span style='color:red'>Video Link:-</span>" + msg.d[z].LeaveReason;

                                    tds += "</td>";
                                    break;
                                case 7:
                                    tds += "<td style='width:5%;' align='left' >";
                                    tds += msg.d[z].First_Sibling_Name;
                                    tds += "</td>";
                                    break;
                                case 8:
                                    tds += "<td style='width:5%;' align='left' >";
                                    tds += msg.d[z].Imagepath;
                                    tds += "</td>";
                                    break;
                                case 9:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].Subject;
                                    tds += "</td>";
                                    break;
                                case 10:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += "<a href='#'  onclick='existhlydetail1(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b></b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                    tds += "</td>";
                                    break;
                                case 11:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    // var Access = '<%= Session["Access"] %>';
                                    // if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

                                    tds += "<a href='#'  onclick='ConfirmDelete(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b></b>&emsp;<span class='glyphicon glyphicon-delete'></span></a>"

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
                $('#autocompleteTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                });
            }




            function existhlydetail1(Class) {
                debugger;
                $.ajax({
                    type: "POST",
                    ///data: "{batch:'" + $('#hiddenBatchId')[0].value + "',semester:'" + $('#ddlsem1 option:selected').val() + "',Sub:'" + $('#txtSub1 option:selected').text() + "',Date:'" + $("#txtdate1")[0].value + "', radio:'" + $('input[name=rd]:checked').val() + "', batchcodetext: '" + $("#txtbatch1")[0].value + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', topic: '" + $('#Select2 option:selected').text() + "',teacher: '" + $('#txtteacher1 option:selected').text() + "'}",
                    data: "{ID:'" + Class + "'}",
                    url: "NotesEntry.aspx/existholydetail1",
                    contentType: "application/json; charset=utf-8",
                    datatype: "json",
                    success: function (msg) {

                        if (msg.d.length > 0) {
                            deleteRow("autocompleteTable");
                            $('#autocompleteTable').hide();
                            $('#Table2').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    },
                    // 
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
                    }
                });
            }



            function getdetails() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/getstudent1",
                    data: "{batch: '" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#wait').hide();
                        $("#autocompleteTable").show();
                        $("#autocompleteTable").find("tbody").empty();
                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {

                            $("#autocompleteTable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='width: 10px;' align='center'>" + obj.date + "</td><td style='width: 10px;' align='center'>" + obj.Day + "</td><td style='width: 10px;' align='center'>" + obj.Batch_Code + "</td><td style='width: 10px;' align='center'>" + obj.Class_ID + "</td><td style='width: 10px;' align='center'>" + obj.Division + "</td><td style='width: 10px;' align='center'>" + obj.subject + "</td><td align='left'>" + obj.homeworkdesciption + "</td> <td style='width: 10px;' align='center'><a href='javascript:void(0);' style='text-decoration: none; background-color:yellow;' onclick=EditBranch('" + obj.id + "')>Edit</a></td> <td style='width: 10px;' align='center'> <a href='javascript:void(0);' style='text-decoration: none; background-color:red;'onclick=ConfirmDelete('" + obj.id + "')>Delete</a>&nbsp; </td> </tr>");
                        });
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;

                    }
                });
            }


            function EditBranch(id) {
                jConfirm('Edit Home Works?', 'Confirm Action', function (r) {
                    if (r) {
                        EditBranch2(id);
                        $("#hiddenid")[0].value == id;
                    }
                });
            }
            function deleteBranch(id) {
                jConfirm('Delete Home Works?', 'Confirm Action', function (r) {
                    if (r) {
                        deleteBranch1(id);
                        $("#hiddenid")[0].value == id;
                    }
                });
            }



            function ConfirmDelete(control) {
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
                    url: "NotesEntry.aspx/DeleteMssg",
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

            function GetTeacherList(BatchCode, standard, division) {
                $.ajax({
                    type: "POST",
                    data: JSON.stringify({ batch: BatchCode, std: standard, div: division }),
                    url: "NotesEntry.aspx/GetTeacherList",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#txtteacher").find("option").empty();
                        $("#txtteacher").find("option").append("<option value='0'>--SELECT--</option>");
                        var banks = JSON.parse(msg.d);
                        $.each(banks, function (index, obj) {
                            $("#txtteacher").append("<option value='" + obj.Teacher_name + "'>" + obj.Teacher_name + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            }

            function GetTeacherList1(BatchCode, standard) {
                $.ajax({
                    type: "POST",
                    data: "{batch:'" + BatchCode + "',std:'" + standard + "'}",
                    url: "NotesEntry.aspx/GetTeacherList1",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#txtteacher1").find("option").empty();
                        $("#txtteacher1").find("option").append("<option value='0'>YYY</option>");
                        var banks = JSON.parse(msg.d);
                        $.each(banks, function (index, obj) {
                            $("#txtteacher1").append("<option value='" + obj.teachar_name + "'>" + obj.teachar_name + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            }

            function deleteBranch1(id) {
                debugger;
                $("#rbtUpdation").attr("checked", true);
                $("#btnsubmit").val('Update');
                $("#btnInsertBank").attr("disabled", true);
                deleteBranch1(id);
            }

            function deleteBranch1(id) {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{Id: '" + id + "'}",
                    url: "NotesEntry.aspx/deleteBranch1",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg != null) {
                            debugger;
                            jAlert('Record Has Deleted', 'Information message', function (r) {
                            });

                        }
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            }


            function EditBranch2(id) {
                $("#rbtUpdation").attr("checked", true);
                $("#btnsubmit").val('Update');
                EditBranch3(id);
            }

            //        hiddenCode
            function EditBranch3(id) {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{Id: '" + id + "'}",
                    url: "NotesEntry.aspx/EditBranch2",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;

                        if (msg.d.length > 0) {
                            deleteRow("autocompleteTable");
                            $("#table1").show();
                            $("#autocompleteTable").hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                        //                        $("#txtdate").val(JSON.parse(msg.d)[0].date);
                        //                        $("#txtday").val(JSON.parse(msg.d)[0].Day);
                        //                        $("#ddlbatch").val(JSON.parse(msg.d)[0].Batch_Code);

                        //                        

                        //                      $("#ddlclass").val(JSON.parse(msg.d)[0].Class_ID);
                        //                       $("#ddldivision").val(JSON.parse(msg.d)[0].Division);
                        //                        $("#txthomework").val(JSON.parse(msg.d)[0].homeworkdesciption);
                        //                        //  $("#chkactive").val(JSON.parse(msg.d)[0].active);
                        //                        if (msg.d[0].active == true) {

                        //                            $('#chkactive')[0].checked == true;
                        //                        }
                        //                        else {

                        //                            $('#chkactive')[0].checked == false;
                        //                        }

                        $("#hiddenid").val(JSON.parse(msg.d)[0].id);
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            }


            function AssignvalueTextBoxes(item) {
                debugger;
                $('#table1').show();
                $("#hiddenid")[0].value = item.Class;
                $('#txtdate')[0].value = item.BatchFor;
                $('#txtday')[0].value = item.Datenew;
                //    $('#txtchapter')[0].value = item.admissionstd;
                $('#txtchequedate')[0].value = item.Subject;


                $('#ddlbatch').children('option').remove();
                $("#ddlbatch").append("<option>" + (item.BankName) + "</option>");

                $('#ddlclass').children('option').remove();
                $("#ddlclass").append("<option>" + (item.Access) + "</option>");

                $('#ddldivision').children('option').remove();
                $("#ddldivision").append("<option>" + (item.ClassGroup) + "</option>");

                $('#txtteacher').empty()
                $("#txtteacher").append("<option selected='selected' value='" + item.Name + "'>" + item.Name + "</option>");

                $('#ddlsem').children('option').remove();
                $("#ddlsem").append("<option>" + (item.MotherMail) + "</option>");

                //$('#ddlsubjectCode').children('option').remove();
                $("#ddlsubjectCode").val(item.FatherMail);

                $('#txttopic').children('option').remove();
                $("#txttopic").append("<option>" + (item.SelfMail) + "</option>");

                $('#txtchapter').children('option').remove();
                $("#txtchapter").append("<option>" + (item.admissionstd) + "</option>");

                var a = item.FilledDate;
                var b = item.First_Sibling_Name;
                var c = item.Imagepath;
                if (a != "") {
                    $("#txthomework")[0].value = item.FilledDate;
                    $("#txtnoticearea")[0].value = item.LeaveReason;
                    $("#Radio3").prop("checked", true);
                    $("#txtassignment").show();
                    $("#txtvideo").show();
                }

                else {
                    if (b != "") {
                        $("#txtnoticearea")[0].value = item.LeaveReason;
                        $("#Radio4").prop("checked", true);
                        $("#txtpdf").show();
                        $("#txtimg").hide();
                        $("#txtvideo").show();
                    }
                    else {
                        $("#txtnoticearea")[0].value = item.LeaveReason;
                        $("#Radio5").prop("checked", true);
                        $("#txtpdf").hide();
                        $("#txtimg").show();
                        $("#txtvideo").show();
                    }
                }
                if ($("#ddlsem")[0].value = item.MotherMail == "") {
                    $("#sanketsemestervalue").hide();
                    $("#sanketsemester").hide();
                }



                $("#Radio3").attr("disabled", true);
                $("#Radio4").attr("disabled", true);
                $("#Radio5").attr("disabled", true);
                $("#txtteacher").attr("disabled", true);
                $("#ddlbatch").attr("disabled", true);
                $("#ddlsem").attr("disabled", true);
                $("#txtSub").attr("disabled", true);
                $("#txttopic").attr("disabled", true);
                $("#ddlclass").attr("disabled", true);
                $("#ddldivision").attr("disabled", true);
            }

            function fnUploadFile(file) {
                debugger;

                var fileUpload = document.getElementById(file.id);
                if (!fileUpload || fileUpload.files.length === 0) {
                    jAlert("Please select file", "Warning Message");
                    return false;
                }
                var selectedFile = fileUpload.files[0];
                var fileName = selectedFile.name;
                var extension = fileName.split('.').pop().toLowerCase();
                var allowedExt = ["pdf", "txt", "html", "png", "jpeg", "jpg"];
                if ($.inArray(extension, allowedExt) === -1) {
                    jAlert("Only pdf, txt, html, png, jpg files are allowed", "Warning Message", function () {
                    });
                    return false;
                } $('#wait').show();
                var formData = new FormData();
                formData.append("FileType", "2");   // Notes(TeachingUpdate)
                formData.append("FileTypeN", "1");  // No
                formData.append("file", selectedFile);
                $.ajax({
                    url: "https://api.edusofterp.co.in/api/Teacher/UploadAruDriveFile",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (res) {
                        debugger;

                        if (res.msg === "Success") {
                            var driveId = res.DriveLink.split("/d/")[1].split("/")[0];
                            var imageUrl = "https://drive.google.com/thumbnail?id=" + driveId + "&sz=w1000";
                            $("#a10").append("<img src=" + imageUrl + "  style='width:30%;'>").show();
                            $("#hiddenNotesPath").val(imageUrl);
                            $("#hiddenFileName").val(res.FileName);
                            alert(res.msg || "Upload Successfully"); $('#wait').hide();
                        }
                        else {
                            alert(res.Desc || "Upload failed"); $('#wait').hide();
                        }
                    },
                    error: function (xhr, status, error) {
                        console.log("STATUS:", status);
                        console.log("ERROR:", error);
                        console.log("RESPONSE:", xhr.responseText);
                        alert("Upload failed"); $('#wait').hide();
                    }
                });
            }
            function fnUploadFileold(file) {
                debugger;
                if ($("#ddlclass")[0].value == "") {
                    jAlert("Please Enter Batch Name", "Eror Message", function () {
                    });
                    return false;
                }
                if ($("#txtSub")[0].value == "") {
                    jAlert("Please Enter Subject Name", "Eror Message", function () {
                    });
                    return false;
                }

                var fileUpload = $("#" + file.id).get(0);
                var imgpath = fileUpload;

                var files = fileUpload.files;
                var imags = files[0].name;
                var fileextension = imags.split('.');
                debugger;
                if (fileextension[1].toString() != "pdf" && fileextension[1].toString() != "txt" && fileextension[1].toString() != "html" && fileextension[1].toString() != "png" && fileextension[1].toString() != "jpeg" && fileextension[1].toString() != "jpg") {
                    jAlert("Only pdf Files are allowed", "Warning Message", function () {
                        window.location.reload();
                    });
                    return false;
                }

                var data = new FormData();
                for (var i = 0; i < files.length; i++) {
                    data.append(files[i].name, files[i]);
                }
                $.ajax({
                    url: "FileHandlerNotes.ashx",
                    type: "POST",
                    data: data,
                    contentType: false,
                    processData: false,
                    success: function (file, response) {
                        debugger;
                        if (response != "Error") {
                            $('#hiddenNotesPath')[0].value = "../TeacherAssigment/Notes/" + imags;
                            // $("#hiddenFileName")[0].value = imags;
                            //fnInsertNotes();
                        }
                    },
                    error: function (err) {
                        alert(err.statusText)
                    }
                });
            }



            function fnUploadFile1(file) {
                debugger;

                var fileUpload = document.getElementById(file.id);
                if (!fileUpload || fileUpload.files.length === 0) {
                    jAlert("Please select file", "Warning Message");
                    return false;
                }
                var selectedFile = fileUpload.files[0];
                var fileName = selectedFile.name;
                var extension = fileName.split('.').pop().toLowerCase();
                var allowedExt = ["pdf", "txt", "html", "png", "jpeg", "jpg"];
                if ($.inArray(extension, allowedExt) === -1) {
                    jAlert("Only pdf, txt, html, png, jpg files are allowed", "Warning Message", function () {
                    });
                    return false;
                } $('#wait').show();
                var formData = new FormData();
                formData.append("FileType", "2");   // Notes(TeachingUpdate)
                formData.append("FileTypeN", "1");  // No
                formData.append("file", selectedFile);
                $.ajax({
                    url: "https://api.edusofterp.co.in/api/Teacher/UploadAruDriveFile",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (res) {
                        debugger;

                        if (res.msg === "Success") {
                            var driveId = res.DriveLink.split("/d/")[1].split("/")[0];
                            var imageUrl = "https://drive.google.com/thumbnail?id=" + driveId + "&sz=w1000";
                            $("#a11").append("<img src=" + imageUrl + "  style='width:30%;'>").show();
                            $("#hiddenFileName").val(imageUrl);
                            $("#hiddenFileNameimg").val(res.FileName);
                            alert(res.msg || "Upload Successfully"); $('#wait').hide();
                        }
                        else {
                            alert(res.Desc || "Upload failed"); $('#wait').hide();
                        }
                    },
                    error: function (xhr, status, error) {
                        console.log("STATUS:", status);
                        console.log("ERROR:", error);
                        console.log("RESPONSE:", xhr.responseText);
                        alert("Upload failed"); $('#wait').hide();
                    }
                });
            }
            function fnUploadFile1old(file) {
                debugger;
                if ($("#ddlclass")[0].value == "") {
                    jAlert("Please Enter Batch Name", "Eror Message", function () {
                    });
                    return false;
                }
                if ($("#txtSub")[0].value == "") {
                    jAlert("Please Enter Subject Name", "Eror Message", function () {
                    });
                    return false;
                }

                var fileUpload = $("#" + file.id).get(0);
                var imgpath = fileUpload;

                var files = fileUpload.files;
                var imags = files[0].name;
                var fileextension = imags.split('.');
                debugger;
                if (fileextension[1].toString() != "pdf" && fileextension[1].toString() != "txt" && fileextension[1].toString() != "html" && fileextension[1].toString() != "png" && fileextension[1].toString() != "jpeg" && fileextension[1].toString() != "jpg") {
                    jAlert("Only pdf Files are allowed", "Warning Message", function () {
                        window.location.reload();
                    });
                    return false;
                }

                var data = new FormData();
                for (var i = 0; i < files.length; i++) {
                    data.append(files[i].name, files[i]);
                }
                $.ajax({
                    url: "FileHandlerNotes.ashx",
                    type: "POST",
                    data: data,
                    contentType: false,
                    processData: false,
                    success: function (file, response) {
                        debugger;
                        if (response != "Error") {
                            $('#hiddenFileName')[0].value = "../TeacherAssigment/Notes/" + imags;
                            $("#hiddenFileNameimg")[0].value = imags;
                            //fnInsertNotes();
                        }
                    },
                    error: function (err) {
                        alert(err.statusText)
                    }
                });
            }


            function fngetStandard(BatchCode) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/GetStandard",
                    data: "{BatchCode:'" + BatchCode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlclass').children('option').remove();
                            $("#ddlclass").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                            }
                            fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text)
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
                    url: "NotesEntry.aspx/GetStandard1",
                    data: "{BatchCode:'" + BatchCode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlclass1').children('option').remove();
                            $("#ddlclass1").append('<option value="0">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlclass1").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                            }
                            fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text)
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });
            }

            function fngetStandardclass(BatchCode, ratio) {
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/GetStandard",
                    data: "{BatchCode:'" + BatchCode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (ratio == "3" || ratio == "4") {
                            if (msg.d.length > 0 || msg.d[0] != "") {
                                $('#ddlclass_notebook').children('option').remove();
                                $("#ddlclass_notebook").append('<option value="0">----Select----</option>');
                                for (var i = 0; i < msg.d.length; i++) {
                                    $("#ddlclass_notebook").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                                }
                            }
                        }
                        else if (ratio == "7" || ratio == "8") {
                            if (msg.d.length > 0 || msg.d[0] != "") {
                                $('#ddlclass_other').children('option').remove();
                                $("#ddlclass_other").append('<option value="0">----Select----</option>');
                                for (var i = 0; i < msg.d.length; i++) {
                                    $("#ddlclass_other").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                                }
                            }
                        }
                        else {
                            if (msg.d.length > 0 || msg.d[0] != "") {
                                $('#ddlclass_order').children('option').remove();
                                $("#ddlclass_order").append('<option value="0">Select</option>');
                                for (var i = 0; i < msg.d.length; i++) {
                                    $("#ddlclass_order").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                                }
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });
            }

            function fngetDivison(batch, standard) {
                debugger;

                $.ajax
                    ({
                        type: "POST",
                        url: "NotesEntry.aspx/GetDivision",
                        data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d.length > 0) {
                                $('#ddldivision').get(0).options.length = 0
                                $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                                $.each(msg.d, function (index, item) {
                                    $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                                });
                                getbookname($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text)
                            }
                        },
                        error: function (msg) {
                            jAlert('Loading Error', 'Error Message', function (r) {
                                $('#ddldivision').focus();
                            });
                            return;
                        }
                    });
            }

            function getbookname(batch, standard) {
                debugger;

                $.ajax
                    ({
                        type: "POST",
                        url: "NotesEntry.aspx/getbookname2",
                        data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d.length > 0) {
                                $('#txtSub').get(0).options.length = 0
                                $('#txtSub').get(0).options[0] = new Option("Select", "0");
                                $.each(msg.d, function (index, item) {
                                    $('#txtSub').get(0).options[$('#txtSub').get(0).options.length] = new Option(item.UID, item.N);
                                });

                            }
                        },
                        //error: function (msg) {
                        //    jAlert('Loading Error', 'Error Message', function (r) {
                        //        $('#ddldivision').focus();
                        //    });
                        //    return;
                        //}
                    });
            }

            function GetTopicName2(batch2, classname, id2) {
                debugger;
                $.ajax
                    ({
                        type: "POST",
                        url: "NotesEntry.aspx/GetTopicName3",
                        data: "{batch:'" + batch2 + "',standard:'" + classname + "', id:" + id2 + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d != "" && msg.d != null && msg.d != "null") {
                                if (msg.d.length > 0) {
                                    debugger;

                                    $('#txttopic').get(0).options.length = 0
                                    $('#txttopic').get(0).options[0] = new Option("Select", "0");
                                    var banks = JSON.parse(msg.d);
                                    $.each(banks, function (index, obj) {
                                        $('#txttopic').get(0).options[$('#txttopic').get(0).options.length] = new Option(obj.ModuleName, obj.ModuleId);
                                    });
                                }

                            }
                        },
                        error: function (msg) {
                            jAlert('Loading Error', 'Error Message', function (r) {
                                $('#txttopic').focus();
                            });
                            return;
                        }
                    });


            }

            function fngetbatchcodes1(cnt) {
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/GetBatchcodemastercourse1",
                    data: "{ID: '" + cnt + "' }",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch1').children('option').remove();
                            $("#ddlbatch1").append('<option value="0">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch1").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                            // fngetStandard1(msg.d[0].BatchCode);
                        }


                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });

            }
            function fngetDivison1(batch, standard) {
                debugger;

                $.ajax
                    ({
                        type: "POST",
                        url: "NotesEntry.aspx/GetDivision",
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
            function fnImagesave() {
                debugger;
                var button = $('#img1'), interval;;
                $.ajax_upload(button,
                    {
                        action: 'FileHandlerNotes.ashx',
                        name: 'myfile',
                        onSubmit: function (file, ext) {
                        },
                        onComplete: function (file, response) {
                            button.removeClass('hover');
                            window.clearInterval(interval);
                            $('#img1').show();
                            $('#img1')[0].src = "TeacherAssigment/Notes/" + file;
                            //$('#HiddenPhoto')[0].value = "../Images/Student/" + file;
                        }
                    });
            }
            function fnImagesave2() {
                debugger;
                var button = $('#pdf2'), interval;
                $.ajax_upload(button,
                    {
                        action: 'FileHandlerNotes.ashx',
                        name: 'myfile',
                        onSubmit: function (file, ext) {
                        },
                        onComplete: function (file, response) {
                            button.removeClass('hover');
                            window.clearInterval(interval);
                            $('#pdf2').show();
                            $('#pdf2')[0].src = "TeacherAssigment/Notes/" + file;
                            // var a11 = "TeacherAssigment/Notes/" + file;
                            $('#pdf2')[0].append("<a href=TeacherAssigment/Notes/" + file + " target=_blank type=applicant/pdf rel=alternate media=Prints>View Pdf</a>");// = "TeacherAssigment/Notes/" + file;

                            //$('#HiddenPhoto')[0].value = "../Images/Student/" + file;
                        }
                    });
            }



            function fngetdata() {
                debugger;

                var checked;

                // 

                //                debugger;
                //                if ($('#chkactive')[0].checked == false) {

                //                    checked = 1;
                //                }
                //                else {

                //                    checked = 1;
                //                }
                debugger;
                if ($('#txtdate')[0].value == "") {
                    jAlert('Please select Date', 'Information Message', function (r) {
                        $('#txtdate').focus();
                        $('#wait').hide();
                    });
                    return;

                }
                if ($('#ddlbatch option:selected').text().toUpperCase() == "SELECT") {
                    jAlert('Please select Batch', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                        $('#wait').hide();
                    });
                    return;

                }
                if ($('#ddlclass option:selected').text().toUpperCase() == "SELECT") {
                    jAlert('Please select Standard', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                        $('#wait').hide();
                    });
                    return;




                }
                var a9 = $('#ddlclass').text().toUpperCase();
                a9;
                if ($('#ddldivision option:selected').text().toUpperCase() == "SELECT") {
                    jAlert('Please select Division', 'Information Message', function (r) {
                        $('#ddldivision').focus();
                        $('#wait').hide();
                    });
                    return;


                }  //<select class="form-control input-sm ddlbox" id="txtSub" style="width: 200px;">
                if ($('#ddlsubjectCode').val() == "" || $('#ddlsubjectCode').val() == "YYY") {
                    jAlert('Please enter Subject Name', 'Information Message', function (r) {
                        $('#ddlsubjectCode').focus();
                    });
                    return;
                }

                if ($('input[name=rd]:checked').val() == "11") {  //
                    if ($('#txthomework')[0].value == "") {
                        jAlert('Please select Notes', 'Information Message', function (r) {
                            $('#txthomework').focus();
                            $('#wait').hide();
                        });
                        return;




                    }


                }
                else if ($('input[name=rd]:checked').val() == "12") {  // PDF
                    var x = document.getElementById("notes");
                    if (x.value == "" && $('#hiddenNotesPath').val() == "") {
                        jAlert('Please choose PDF', 'Information Message', function (r) {
                            $('#notes').focus();
                            $('#wait').hide();
                        });
                        return;
                    }
                }
                else if ($('input[name=rd]:checked').val() == "13") {  // IMAGE
                    var x = document.getElementById("file");
                    if (x.value == "" && $('#hiddenFileName').val() == "") {
                        jAlert('Please choose Image', 'Information Message', function (r) {
                            $('#file').focus();
                            $('#wait').hide();
                        });
                        return;
                    }
                }

                if ($("#txtteacher").val() == "0" || $("#txtteacher option:selected").text().toUpperCase() == "--SELECT--") {
                    jAlert("Please Select Class Teacher", "Information Message", function (r) {
                        $("#txtteacher").focus();
                        $("#wait").hide();
                    });
                    return;
                }

                // Video Link is optional
                $('#wait').show();
                $('#btnsubmit').prop('disabled', 'disabled');

                var ListDetails = [
                    $('#txtdate')[0].value,                     //0  - Date
                    $('#ddlbatch option:selected').text(),      //1  - Section
                    $('#ddlclass option:selected').text(),      //2  - Standard
                    $('#ddldivision option:selected').text(),   //3  - Division
                    $('input[name=Chknewupdate]:checked').val(),//4  - Mode
                    $('#ddlsubjectCode').val() || "",           //5  - Subject
                    "",                                         //6  - Topic (Hidden/Removed)
                    $('#txthomework').val(),                    //7  - Notes
                    $("#txtnoticearea").val(),                  //8  - Video
                    $('#hiddenNotesPath').val() || "",          //9  - PDF
                    $("#hiddenFileName").val() || "",           //10 - Image
                    $('#txtteacher option:selected').text(),    //11 - Teacher
                    $("#hiddenid").val() || "0"                 //12 - ID
                ];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "NotesEntry.aspx/InsertupdateMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        //  if (msg.d != -100) {
                        //  if (msg.d == 3) {
                        $('#wait').hide();
                        if (msg.d > 0) {
                            $('#btnsubmit').prop('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert(' Record Save Successfully', 'Information Message', function (r) {
                                window.location.reload();
                            });
                        }
                        else if (msg.d == 0) {
                            $('#wait').hide();
                            jAlert(' Record Already Exists', 'Information Message', function (r) {
                                $('#btnsubmit').removeAttr('disabled');
                                //   window.location.reload();
                            });
                        }
                        else if (msg.d == "-100" || msg.d == -100) {
                            $('#wait').hide();
                            jAlert(' Record Updated Successfully', 'Information Message', function (r) {
                                window.location.reload();
                            });
                        }

                    },
                    error: function () {
                        $('#wait').hide();
                    }
                });
            }

            function updatenotes2() {
                debugger;
                $("#table1").hide();
                $("#notes").hide();
                $("#file").hide();
                $("#a10").show();
                $("#a11").show();
                deleteRow('autocompleteTable');
                $('#print-content').hide();
                $('#wait').show();
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/updatenotes",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#print-content').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            document.body.style.cursor = "default";
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#print-content').hide();
                                document.body.style.cursor = "default";
                            });
                        }
                        $('#wait').show();
                    }
                });
                $('#btnsearch').prop('disabled', 'disabled');
            }
            //Create table for existing index data
            var a100;
            debugger;
            function addTableRow(jQtable, msg) {
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        // Number of td's in the last table row         
                        var n = $('tr:last td', this).length;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td align='center'>" + count + "</td>";
                                    break;
                                case 1:
                                    tds += "<td align='left' >" + msg.d[z].AadharNo + "</td>";
                                    break;
                                case 2:
                                    tds += "<td align='left' >" + msg.d[z].AC + "</td>";
                                    break;
                                case 3:
                                    tds += "<td align='left' >" + msg.d[z].AC1 + "</td>";
                                    break;
                                case 4:
                                    tds += "<td align='left' >" + msg.d[z].Acadmicyear + "</td>";
                                    break;
                                case 5:
                                    tds += "<td align='left' >" + msg.d[z].Access + "</td>";
                                    break;
                                case 6:
                                    tds += "<td align='left' >";
                                    tds += "<div>" + msg.d[z].EnqDate + "</div>";
                                    if (msg.d[z].Imagepath && msg.d[z].Imagepath != "" && msg.d[z].Imagepath != "-") {
                                        tds += "<span style='color:red'>Image : </span>" + msg.d[z].Imagepath + "<br/>";
                                    }
                                    if (msg.d[z].First_Sibling_Name && msg.d[z].First_Sibling_Name != "" && msg.d[z].First_Sibling_Name != "-") {
                                        tds += "<span style='color:red'>PDF : </span>" + msg.d[z].First_Sibling_Name + "<br/>";
                                    }
                                    tds += "</td>";
                                    break;
                                case 7: // Image File (Hidden)
                                    tds += "<td style='display:none;' align='center' >";
                                    if (msg.d[z].Stdand && msg.d[z].Stdand != "" && msg.d[z].Stdand != "NULL") {
                                        tds += "<img src='" + msg.d[z].Stdand + "' onclick='window.open(this.src)' style='max-width:50px;'>";
                                    }
                                    tds += "</td>";
                                    break;
                                case 8: // PDF File (Hidden)
                                    tds += "<td style='display:none;' align='center' >";
                                    if (msg.d[z].ParentName && msg.d[z].ParentName != "" && msg.d[z].ParentName != "NULL") {
                                        tds += "<a href='" + msg.d[z].ParentName + "' target='_blank'>View PDF</a>";
                                    }
                                    tds += "</td>";
                                    break;
                                case 9: // Video Link
                                    tds += "<td align='center'>";
                                    if (msg.d[z].EnyStuName && msg.d[z].EnyStuName !== "") {
                                        var embedUrl = getYoutubeEmbedUrl(msg.d[z].EnyStuName);
                                        if (embedUrl !== "") {
                                            tds += "<iframe width='150' height='100' src='" + embedUrl + "' frameborder='0' allowfullscreen></iframe>";
                                        } else {
                                            tds += "-";
                                        }
                                    }
                                    tds += "</td>";
                                    break;
                                case 10: // Edit
                                    tds += "<td align='center'>";
                                    tds += "<a href='#' onclick='myfunctiona(" + msg.d[z].StuAge + ")' class='btn btn-info btn-xs'><span class='glyphicon glyphicon-edit'>Edit</span></a>";
                                    tds += "</td>";
                                    break;
                                case 11: // Delete
                                    tds += "<td align='center'>";
                                    tds += "<a href='#' onclick='myfunctionb(" + msg.d[z].StuAge + ")' class='btn btn-danger btn-xs'><span class='glyphicon glyphicon-trash'>Delete</span></a>";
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
            function getYoutubeEmbedUrl(url) {
                if (!url) return "";
                let videoId = "";
                if (url.includes("/shorts/")) {
                    videoId = url.split("/shorts/")[1].split("?")[0];
                }
                else if (url.includes("watch?v=")) {
                    videoId = url.split("watch?v=")[1].split("&")[0];
                }
                else if (url.includes("youtu.be/")) {
                    videoId = url.split("youtu.be/")[1].split("?")[0];
                }
                else if (url.includes("/embed/")) {
                    return url;
                }

                if (videoId)
                    return "https://www.youtube.com/embed/" + videoId;

                return "";
            }

            function onmethod1() {
                debugger;
                $("#a51").hide();
                $("#a50").hide();
                $("#a10").append("<a href= " + a100 + " target='_blank' type='applicant/pdf' rel='alternate' media='Prints'>View Pdf</a>");

            }
            function onmethod2() {
                debugger;
                $("#a51").hide();
                $("#a50").hide();
                $("#notes").show();



                // $("#a10").append("<a href= " + a100 + " target='_blank' type='applicant/pdf' rel='alternate' media='Prints'>View Pdf</a>");

            }
            function onmethod3() {
                debugger;
                $("#a60").hide();
                $("#a61").hide();
                $("#a11").append("<img src=" + msg.d[z].Stdand + "  style='width:30%;'>");

            }
            function onmethod4() {
                debugger;
                $("#a60").hide();
                $("#a61").hide();
                $("#file").show();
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
            function OnRadioClick(ratio) {
                debugger;
                if (ratio.value == "1" || ratio.value == "11" || ratio.value == "12" || ratio.value == "13") {
                    $("#table1").show();
                    $("#autocompleteTable").show();
                    $("#txtassignment").show(); // Teacher Updates - keep visible for editing
                    $("#txtvideo").show();

                    if (ratio.value == "12") {
                        $("#txtpdf").show();
                        $("#txtimg").hide();
                    } else if (ratio.value == "13") {
                        $("#txtpdf").hide();
                        $("#txtimg").show();
                    } else if (ratio.value == "11") {
                        $("#txtpdf").hide();
                        $("#txtimg").hide();
                    }

                    // Handle Teacher disable state during edit
                    //if ($('input[name=Chknewupdate]:checked').val() == "2") {
                    //    $("#txtteacher").prop("disabled", true);
                    //} else {
                    //    $("#txtteacher").prop("disabled", false);
                    //}
                    deleteRow('autocompleteTable');
                }
                else {
                    updatenotes2();
                }
            }

            function myfunctiona(id1) {
                $("#Tablea").hide();
                $("#table1").show(); // Changed from .hide() to .show()
                $("#autocompleteTable").hide();


                $.ajax({
                    type: "POST",
                    data: JSON.stringify({ id2: id1 }),
                    url: "NotesEntry.aspx/updatenotes5",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        for (var i = 0; i < msg.d.length; i++) {
                            var item = msg.d[i];
                            $("#hiddenid").val(id1);
                            $("#rbtexisting").prop("checked", true);

                            // Ensure table is visible
                            $("#table1").show();

                            // Populate common fields
                            $("#txtdate").val(item.AM);
                            GetDayName();

                            // Populate and set dropdowns (adding single option for edit mode)
                            $('#ddlbatch').html("<option selected='selected'>" + (item.N || "") + "</option>");
                            $('#ddlclass').html("<option selected='selected'>" + (item.P || "") + "</option>");
                            $('#ddldivision').html("<option selected='selected'>" + (item.Q || "") + "</option>");

                            $("#ddlsubjectCode").val(item.R || "");
                            $("#txthomework").val(item.K || "");
                            $("#txtnoticearea").val(item.Sector_Name || "");

                            // Teacher field
                            $('#txtteacher').html("<option selected='selected'>" + (item.Name || "") + "</option>");
                            $("#txtteacher").prop("disabled", true);

                            // Enable fields for editing
                            $("#ddlsubjectCode").prop("disabled", false);
                            $("#txthomework").prop("disabled", false);
                            $("#txtnoticearea").prop("disabled", false);

                            // Handle Category visibility
                            var isPdf = (item.ProjectName && item.ProjectName != "" && item.ProjectName != "-");
                            var isImg = (item.M && item.M != "" && item.M != "-");

                            if (isPdf) {
                                $("#Radio4").prop("checked", true);
                                OnRadioClick($("#Radio4")[0]);
                                $("#hiddenNotesPath").val(item.ProjectName);
                                $("#a10").show().html("<a href='" + item.ProjectName + "' target='_blank' class='btn btn-success btn-xs'>View PDF</a>");
                            } else if (isImg) {
                                $("#Radio5").prop("checked", true);
                                OnRadioClick($("#Radio5")[0]);
                                $("#hiddenFileName").val(item.M);
                                $("#a11").show().html("<img src='" + item.M + "' style='max-width:150px; border:1px solid #ccc;' /><br/><a href='" + item.M + "' target='_blank' class='btn btn-success btn-xs'>View Image</a>");
                            } else {
                                $("#Radio3").prop("checked", true);
                                OnRadioClick($("#Radio3")[0]);
                            }

                            // Change button text to indicate update
                            $("#btnsubmit").val("Update Record");

                            // Scroll to top of the form
                            $('html, body').animate({
                                scrollTop: $("#table1").offset().top - 100
                            }, 500);
                        }


                        /* $('#txtteacher').children('option').remove();
                         $("#txtteacher").append("<option>" + (item.Name) + "</option>");
 
                         $('#ddlsem').children('option').remove();
                         $("#ddlsem").append("<option>" + (item.MotherMail) + "</option>");
 
                         $('#txtSub').children('option').remove();
                         $("#txtSub").append("<option>" + (item.FatherMail) + "</option>");
 
                         $('#txttopic').children('option').remove();
                         $("#txttopic").append("<option>" + (item.SelfMail) + "</option>");
 
                         $('#txtchapter').children('option').remove();
                         $("#txtchapter").append("<option>" + (item.admissionstd) + "</option>");*/



                    },
                    error: function (msg) {
                        jAlert('Error Occurred', 'Information Message', function (r) {
                        })
                    }
                });
            }

            function myfunctionb(id1) {

                $.ajax({
                    type: "POST",
                    data: "{id2:" + id1 + "}",
                    url: "NotesEntry.aspx/deletenotes",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "100") {
                            jAlert('Record has been Deleted', 'Information Message', function (r) {
                                window.location.reload();
                            })
                        }

                    },
                    error: function (msg) {
                        jAlert('Error Occurred', 'Information Message', function (r) {

                        })

                    }


                });

            }

            //function myfunctionb(id1) {

            //}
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

            function printDiv(divName) {
                debugger;
                var printContents = document.getElementById(divName).rows;
                w = window.open();
                w.document.write(printContents);
                w.print();
                w.close();
            }

            function GetDayName() {
                debugger;
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: "{Date:'" + $("#txtdate")[0].value + "'}",
                    url: "NotesEntry.aspx/GetDayName",
                    success: function (msg) {
                        debugger;
                        $("#txtday")[0].value = msg.d;
                        //   $("#txtday").append("<option>" + (msg.d) + "</option>");
                    },
                    error: function (msg) {
                    }
                })
            }

            function GetSubject() {
                debugger;
                $.ajax
                    ({
                        type: "POST",
                        url: "NotesEntry.aspx/GetSubjectType",
                        data: "{strclass:'" + $('#ddlclass option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d.length > 0) {
                                $('#ddlsubjectCode').get(0).options.length = 0
                                $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
                                $.each(msg.d, function (index, item) {
                                    $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
                                });
                            }
                            else {

                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
                                $('#ddlsubjectCode').focus();
                            });
                            return;
                        }
                    });
            }
            function GetBookName(batch, class1) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "NotesEntry.aspx/getbookname2",
                    data: "{batch:'" + $('#ddlbatch option:selected').text() + "',class2:'" + $('#ddlclass option:selected').text() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "" && msg.d != null && msg.d != "null") {
                            if (msg.d.length > 0) {
                                debugger;
                                $("#txtSub").find("option").empty();
                                $("#txtSub").find("option").append("<option value='0'>YYY</option>");


                                for (var i = 0; i < msg.d.length; i++) {
                                    $("#txtSub").append("<option value='" + msg.d[i].UID + "'>" + msg.d[i].N + "</option>");
                                }
                            }

                        }


                    },
                    error: function () {
                    }
                });

            }

        </script>
        <input type="hidden" id="hiddenid" enableviewstate="true" />
        <input type="hidden" id="hiddenuniformsize" enableviewstate="true" />
        <input type="hidden" id="hiddenuniformid" enableviewstate="true" />
        <input type="hidden" id="hiddenuniformset" enableviewstate="true" />
        <input type="hidden" id="hiddenuniform" enableviewstate="true" />
        <input type="hidden" id="hiddenDate" enableviewstate="true" />
        <input type="hidden" id="hiddenIDcard1" enableviewstate="true" />
        <input type="hidden" id="hiddenAmount" enableviewstate="true" />
        <input type="hidden" id="hiddebterm1" enableviewstate="true" />
        <input type="hidden" id="hiddebterm2" enableviewstate="true" />
        <input type="hidden" id="hiddenIDcard" enableviewstate="true" />
        <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
        <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
        <input type="hidden" id="Hiddennoofset" enableviewstate="true" />
        <input type="hidden" id="Hiddentotal" enableviewstate="true" />
        <input type="hidden" id="Hiddenbatchtotal" enableviewstate="true" />
        <input type="hidden" id="hiddenmonthfee" enableviewstate="true" />
        <input type="hidden" id="hiddenitlabfee" enableviewstate="true" />
        <input type="hidden" id="hiddenNotesPath" enableviewstate="true" />
        <input type="hidden" id="hiddenNotesPathimg" enableviewstate="true" />
        <input type="hidden" id="hiddenFileName" enableviewstate="true" />
        <input type="hidden" id="hiddenFileNameimg" enableviewstate="true" />
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Mobile App >> Give Notes To Students </span>
        <div class="header" style="color: FloralWhite;">
            <input type="radio" value="1" id="rbtnew" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" checked="checked" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;UPDATE
        </div>

        <div class="form">
            <table width="100%" id="table1" class="data-table" style=" font-family:Book Antiqua">
                <tr>
                    <td style="height: 5px;" align="right" colspan="1">
                        <label id="date">
                            Date&nbsp;&nbsp;
                        </label>
                    </td>
                    <td style="width: 215px">
                        <input id="txtdate" style="width:200px;" onfocus="DoFocus(this);" onblur="GetDayName();"
                            class="form-control input-sm" disabled="disabled" />
                    </td>
                    <td style="height: 5px;" align="right" colspan="1">
                        <label id="Label1">
                            Day&nbsp;&nbsp;
                        </label>
                    </td>
                    <td colspan='2' ; style="width: 200px">
                        <input id="txtday" class="form-control input-sm" type="text" style="width:200px"
                            disabled="disabled" />
                    </td>


                </tr>
                <tr>

                    <td style="height: 5px;" align="right" colspan="1">
                        Section &nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 403px">
                        <select id="ddlbatch" class="form-control input-sm" style="width: 200px;">
                            <option value="0">Select</option>

                        </select>
                    </td>

                    <td style="height: 5px; width:171px" align="right" colspan="1">
                        Standard&nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                    </td>
                    <td colspan="2" class="Label" align="left">
                        <select id="ddlclass" class="form-control input-sm" style="width: 200px;">
                            <option value="0">-----Select-----</option>
                        </select>
                    </td>



                </tr>
                <tr>

                    <td style="height: 5px;" align="right" colspan="1">
                        Division&nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                    </td>
                    <td class="Label" align="left">
                        <select id="ddldivision" class="form-control input-sm" style="width: 200px;">
                            <option>Select</option>
                        </select>
                    </td>

                    <td style="height: 5px;" align="right" colspan="1">
                        Class Teacher&nbsp;&nbsp;
                    </td>
                    <td colspan="2" ; class="Label" align="left">
                        <select id="txtteacher" class="form-control input-sm" style="width: 200px;">
                            <option>Select</option>
                        </select>
                    </td>
                </tr>
                <tr>


                </tr>


                <tr>
                    <td colspan="5" align="center">

                        <input id="Radio3" class="radioButton" checked="checked" name="rd" value="11" type="radio"
                            onclick="OnRadioClick(this);" /><span
                            style=" font-family:Book Antiqua;">TEXT</span>&emsp;&emsp;&emsp;
                        <input id="Radio4" class="radioButton" name="rd" value="12" type="radio"
                            onclick="OnRadioClick(this);" /><span
                            style=" font-family:Book Antiqua;">PDF</span>&emsp;&emsp;&emsp;
                        <input id="Radio5" class="radioButton" name="rd" value="13" type="radio"
                            onclick="OnRadioClick(this);" /><span
                            style=" font-family:Book Antiqua;">IMAGE</span>&emsp;&emsp;&emsp;
                        <%-- <input type="checkbox" checked id="Checkbox2" value="1" name="radiobutton1" /><span
                            style=" font-family:Book Antiqua;">TEXT</span>&emsp;&emsp;&emsp;
                        <input type="checkbox" id="Checkbox1" value="1" name="radiobutton1" /><span
                            style=" font-family:Book Antiqua;">PDF</span>&emsp;&emsp;&emsp;--%>
                        <input type="checkbox" id="Checkbox3" value="1" name="radiobutton1"
                            style="display:none;" /><span style=" font-family:Book Antiqua;"><%--VIDEO--%></span>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label">Subject </td>
                    <td colspan="4"> <input id="ddlsubjectCode" class="form-control input-sm" style="width: 882px;" />
                        <%-- <select id="ddlsubjectCode" class="form-control input-sm" style="width: 229%;">
                            <option>Select</option>
                            </select>--%>
                    </td>
                </tr>

                <tr id="txtassignment">
                    <td align="right">
                        <label>Teacher Updates&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<span
                                style="color:red;">*</span></label>
                    </td>
                    <td style="width: 377px" colspan="4">
                        <textarea id="txthomework" style=" height: 200px; width: 882px;" cols="50" rows="4"></textarea>
                    </td>
                </tr>
                <tr id="txtimg">
                    <td align="right">
                        <label class="form-label">SELECT FILE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font color="red"
                                style="font-size:larger">*</font></label>
                    </td>
                    <td style="width: 377px" colspan="2">
                        <%--<img style="width: 120px; height: 120px; border: 1px dotted #1593c7;" alt="" id="img1"
                            src="../Images/NoPhoto.jpg" onclick="fnImagesave()" />--%>

                        <input type="file" class="form-control" id="file" name="myFile2" onchange="fnUploadFile1(this)"
                            ;>
                        <div id="a11" style="display:none;"> <button type="button" id="a60" class="btn btn-info btn-xs"
                                onclick="onmethod3()"> View </button> <button type="button" id="a61"
                                class="btn btn-info btn-xs" onclick="onmethod4()"> Update </button> </div>
                    </td>
                    <td style="color:Red">NOTE:- FILENAME SHOULD NOT CONTAIN SPACE</td>
                </tr>
                <tr id="txtpdf">
                    <td align="right">
                        <label class="form-label">SELECT FILE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font color="red"
                                style="font-size:larger">*</font></label>
                    </td>
                    <td style="width: 377px" colspan="2">
                        <%--<img style="width: 120px; height: 120px; border: 1px dotted #1593c7;" alt="" id="img1"
                            src="../Images/boy_100x100.jpg" />--%>
                        <div id="a10" style="display:none;"> <button type="button" id="a50" class="btn btn-info btn-xs"
                                onclick="onmethod1()"> View </button> <button type="button" id="a51"
                                class="btn btn-info btn-xs" onclick="onmethod2()"> Update </button> </div>
                        <input type="file" class="form-control" id="notes" name="myFile1" onchange="fnUploadFile(this)"
                            ;> <!-- -->
                        <%--<b id="pdf2" onclick="fnImagesave2()"> Upload PDF </b>--%>
                    </td>
                    <td style="color:Red">NOTE:- FILENAME SHOULD NOT CONTAIN SPACE</td>
                </tr>
                <tr id="txtvideo">
                    <td align="right">
                        <label>Video Link&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font color="red" style="font-size:larger">
                                *</font></label>
                    </td>
                    <td style="width: 377px" colspan="4">
                        <textarea class="input-sm" style="width: 882px; height:75px;" rows="1"
                            id="txtnoticearea"></textarea>
                    </td>
                </tr>
                <tr>

                <tr>
                    <td colspan="7" align="center">
                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                        <input class="button" id="updatebtn" value="Submit" type="button" onclick="getexitingdata();"
                            style="display:none;" />
                        <input class="button btn-danger" id="btnclear" value="Clear" type="button"
                            onclick="location.reload();" />
                        <%-- <input class="button" id="Button1" value="Exit" type="button"
                            style="background-color:lightgrey" onclick="window.location='../Home/HomeDashboard'" />--%>
                        <input class="button" id="btnexit" value="Exit" type="button"
                            onclick="window.location = '../Home/HomPg.aspx'" />

                    </td>
                </tr>

            </table>

            <table style="width: 100%;color:blue;font-weight:bold;margin-top:25px; display:none;" class="data-table"
                id="Tablea" align="center" border="0">
                <tr>
                    <td style="width:5%"> SrNo </td>
                    <td style="width:10%"> Date </td>
                    <td style="width:10%"> Section </td>
                    <td style="width:10%"> Standard </td>
                    <td style="width:10%"> Division </td>
                    <td style="width:10%"> Book Name </td>
                    <td style="width:10%"> Topic Name </td>
                    <td style="width:25%"> Text </td>
                    <td style="width:10%"> Image </td>
                    <td style="width:10%"> PDF </td>
                    <td style="width:10%"> Video </td>
                    <td style="width:10%"> Edit </td>
                    <td style="width:10%"> Delete </td>
                </tr>
            </table>

            <table style="width: 70%;color:Black;font-weight:bold;margin-top:25px;" class="data-table" id="Table2"
                align="center" border="0">
                <tr>
                    <td style="height: 5px; display:none;" align="right" colspan="1">
                        <label id="Label2">
                            Date&nbsp;&nbsp;
                        </label>
                    </td>
                    <td style="width: 215px;display:none; ">
                        <input id="Text1" style="width:200px;" onfocus="DoFocus(this);" onblur="GetDayName();"
                            class="form-control input-sm" disabled="disabled" />
                    </td>
                    <td style="height: 5px; display:none;" align="right" colspan="1">
                        <label id="Label3">
                            Day&nbsp;&nbsp;
                        </label>
                    </td>
                    <td colspan=2; style="width: 200px;display:none;">
                        <input id="Text2" class="form-control input-sm" type="text" style="width:200px"
                            disabled="disabled" />
                        <%--<select id="txtday" style="width: 150px;">
                            <option value="SELECT">SELECT</option>

                            <option value="MONDAY">MONDAY</option>
                            <option value="TUESDAY">TUESDAY</option>
                            <option value="WENSDAY">WENSDAY</option>
                            <option value="THURSDAY">THURSDAY</option>
                            <option value="FRIDAY">FRIDAY</option>
                            <option value="SATURDAY">SATURDAY</option>

                            </select>--%>
                    </td>


                </tr>
                <tr>
                    <td style="height: 5px;" align="right" colspan="1">
                        Section &nbsp;&nbsp;
                    </td>
                    <td style="width: 403px">
                        <select id="ddlbatch1" class="form-control input-sm" style="width: 200px;">
                            <option value="0">YYY</option>

                        </select>
                    </td>

                    <td style="height: 5px; width:171px" align="right" colspan="1">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td colspan=2; class="Label" align="left">
                        <select id="ddlclass1" class="form-control input-sm" style="width: 200px;">
                            <option value="0">YYY</option>
                        </select>
                    </td>

                </tr>
                <tr>
                    <td style="height: 5px;" align="right" colspan="1">
                        Division&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left">
                        <select id="ddldivision1" class="form-control input-sm" style="width: 200px;">
                            <option>YYY</option>
                        </select>
                    </td>
                    <td style="height: 5px;" align="right" colspan="1">
                        Class Teacher&nbsp;&nbsp;
                    </td>
                    <td colspan=2; class="Label" align="left">
                        <select id="txtteacher1" class="form-control input-sm" style="width: 200px;">
                            <option>YYY</option>
                        </select>
                    </td>
                </tr>
                <tr>

                    <td id="Td1" align="right" class="Label" style="display:none"> For Semester </td>
                    <td id="Td2" style="display:none">
                        <%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;" />--%>
                        <select class="form-control input-sm" id="ddlsem1" style="width: 200px;">
                            <option value=" 0" selected>YYY</option>
                            <option value="1">First UNIT TEST</option>
                            <option value="2">Second UNIT TEST</option>
                        </select>

                    </td>
                    <td align="right" class="Label"> Subject Name </td>
                    <td>
                        <%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;" />--%>
                        <select class="form-control input-sm" id="txtSub1" style="width: 200px;">
                            <option value="0">YYY</option>
                        </select>

                    </td>

                    <td align="right" class="Label">Topic Name </td>
                    <td>
                        <%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;" />--%>
                        <select class="form-control input-sm" id="txttopic1" style="width: 200px;">
                            <option value="0">YYY</option>
                        </select>

                    </td>
                </tr>
                <tr>


                    <td></td>
                    <td></td>
                </tr>

                <tr>


                    <td colspan="5" align="center">
                        <input class="btn btn-primary" id="btnupdtion" type="button" value="Submit"
                            onclick="existhlydetail();" />
                        <input class="button" id="btnview" value="Print" type="button" style="display:none"
                            onclick="printDiv('autocompleteTable')" />
                        <input class="btn btn-warning" id="Button2" value="Clear" type="button"
                            onclick="window.location='../Entry/HomeWorkEntry.aspx'" />
                        <input class="btn btn-github" id="Button3" value="Exit" type="button"
                            onclick="window.location='../Home/HomeDashboard'" />


                    </td>
                </tr>

            </table>

            <%-- //------------------------------updation----------------------------------------------------------%>

                <div id="print-content">
                    <table id="autocompleteTable" class="data-table" align="center" style="width: 100%; ">
                        <thead>
                            <tr style=" color:Blue;">
                                <td style="width:1%;" align="center">
                                    <b>Sr No</b>
                                </td>
                                <td style="width: 2%;" align="center">
                                    <b>Date</b>
                                </td>
                                <td style="width: 5%;" align="center">
                                    <b>Section</b>
                                </td>
                                <td style="width: 8%;" align="center">
                                    <b>Standard</b>
                                </td>
                                <td style="width: 8%;" align="center">
                                    <b>Division</b>
                                </td>
                                <td style="width:8%;" align="center">
                                    <b>Subject</b>
                                </td>
                                <td style="width:8%;" align="center">
                                    <b>Teaching Updates</b>
                                </td>
                                <%----<td style="width: 10px;" align="center">
                                    <b>Text</b>
                                    </td>--%>
                                    <td style="width: 10px;display:none;" align="center">
                                        <b>Image File</b>
                                    </td>
                                    <td style="width: 10px;display:none;" align="center">
                                        <b>PDF File</b>
                                    </td>
                                    <td style="width: 10px;" align="center">
                                        <b>Video Link</b>
                                    </td>
                                    <td style="width: 10px;" align="center">
                                        <b>Edit</b>
                                    </td>
                                    <td style="width: 10px;" align="center">
                                        <b>Delete</b>
                                    </td>

                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
                <%--
                    //------------------------------updation----------------------------------------------------------%>


        </div>

        <div align="center" id="wait" style="display: none;">
            <div id="ChaleKy"
                style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
                <img src="../img/loader.gif" style="width: 80px; height: 80px;">
            </div>
        </div>

        <script>
            //use .one to ensure this only happens once
            $("#motiplay").one(function () {
                debugger;
                //as noted in addendum, check for querystring exitence
                var symbol = $("#babu")[0].src.indexOf("?") > -1 ? "&" : "?";
                //modify source to autoplay and start video
                $("#babu")[0].src += symbol + "autoplay=1";
            });    
        </script>
    </asp:Content>