<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ProfessorSubjectMaster.aspx.cs" Inherits="HR_ProfessorSubjectMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

   <%-- <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>--%>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
<%--    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />--%>
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
 <%--   <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />--%>
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            debugger;
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
            //            $('#subHead').text('Professor Subject Master');
            //<input type="hidden" value="Masters" class="pageHead" /> 
            $("#txtprofessorname").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtprofessorname').bind('keyup', function (e) {

                if ($('#txtprofessorname')[0].value != "") {
                    if ($('#txtprofessorname')[0].value.length >= 1) {
                        fngetProfessor_NameOnKeyPress1($('#txtprofessorname'));
                      
                    }
                }
            });

        });

        function fngetSubjectCode(control) {
            var ctrl = control.id;
            var loc = ctrl.split('_');
            var cn = loc[1];
            var Subject = $("#txtsubjectcode_" + cn + "")[0].value;
            
            var batch = $('#ddlbatch option:selected').text();
            var classname = $('#ddlclass option:selected').text();
            $.ajax({
                type: "POST",
                url: "ProfessorSubjectMaster.aspx/GetSubjectCodewithbatchidsemester",
                data: "{batch:'" + batch + "',Classname:'" + classname + "',Subject:'" + Subject + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //   alert("a");
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            var id1 = control.id.split("_");
                            $("#hiddensubjectcode_" + id1[1])[0].value = LTrim(RTrim(loc_array[0]));
                            // fnGetExistingDetails();
                            $('#' + control.id).focusNextInputField();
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

        function fngetProfessor_NameOnKeyPress1(control) {
            debugger;
            if ($('#txtprofessorname')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtprofessorname').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "ProfessorSubjectMaster.aspx/GetProfessorName",
                    data: "{Professor_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[1];
                                $("#hiddenProfessorId")[0].value = loc_array[0];

                                fnGetExistingDetails();
                                addTableRow1('#CodeTable', msg);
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
        }

        function fnGetExistingDetails() {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                if ($('#txtprofessorname')[0].value != "") {
                    $.ajax({
                        type: "POST",
                        url: "ProfessorSubjectMaster.aspx/GetExistingProfesorSubjectDetails",
                        data: "{Professor_Name:'" + $('#hiddenProfessorId')[0].value + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d.length > 0) {
                                //AssignvalueTextBoxes(msg.d[0]);
                                addTableRowwithvalue('#CodeTable', msg);
                            } else {
                                deleteRow('CodeTable', 0);
                                jAlert('Record not found', 'Information Message', function (r) { $('#txtprofessorname').focus(); });

                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); $('#txtcode').focus(); });
                        }
                    });
                }
                else {
                    $('#txtprofessorname').focus();
                }
            }
        }


        //add /del col in table
        function addTableRowwithvalue(jQtable, msg) {
            deleteRow('CodeTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length - 1;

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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count + 1;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<select type='select' name='semester' id='ddlsemester_" + count + "' style='width: 140px;' value=" + msg.d[z].Semester + ">";
                                if (msg.d[z].Semester == 0) {
                                    tds += "<option value='0' selected='selected'>select</option><option value='1'>First Semester</option><option value='2'>Second Semester</option>";
                                    tds += "<option value='3'>Third Semester</option><option value='4'>Fourth Semester</option><option value='5'>Fifth Semester</option><option value='6'>Sixth Semester</option>";
                                }
                                else if (msg.d[z].Semester == 1) {
                                    tds += "<option value='0'>select</option><option value='1' selected='selected'>First Semester</option><option value='2'>Second Semester</option>";
                                    tds += "<option value='3'>First Semester</option><option value='4'>Fourth Semester</option><option value='5'>Fifth Semester</option><option value='6'>Sixth Semester</option>";

                                }
                                else if (msg.d[z].Semester == 2) {
                                    tds += "<option value='0'>select</option><option value='1'>First Semester</option><option value='2' selected='selected'>Second Semester</option>";
                                    tds += "<option value='3'>Second Semester</option><option value='4'>Fourth Semester</option><option value='5'>Fifth Semester</option><option value='6'>Sixth Semester</option>";

                                }
                                else if (msg.d[z].Semester == 3) {
                                    tds += "<option value='0'>select</option><option value='1'>First Semester</option><option value='2'>Second Semester</option>";
                                    tds += "<option value='3' selected='selected'>Third Semester</option><option value='4'>Fourth Semester</option><option value='5'>Fifth Semester</option><option value='6'>Sixth Semester</option>";

                                }
                                else if (msg.d[z].Semester == 4) {
                                    tds += "<option value='0'>select</option><option value='1' >First Semester</option><option value='2'>Second Semester</option>";
                                    tds += "<option value='3'>Four Semester</option><option value='4' selected='selected'>Fourth Semester</option><option value='5'>Fifth Semester</option><option value='6'>Sixth Semester</option>";

                                }
                                else if (msg.d[z].Semester == 5) {
                                    tds += "<option value='0'>select</option><option value='1' >First Semester</option><option value='2'>Second Semester</option>";
                                    tds += "<option value='3'>Five Semester</option><option value='4'>Five Semester</option><option value='5' selected='selected'>Fifth Semester</option><option value='6'>Sixth Semester</option>";

                                }
                                else if (msg.d[z].Semester == 6) {
                                    tds += "<option value='0'>select</option><option value='1'>First Semester</option><option value='2'>Second Semester</option>";
                                    tds += "<option value='3'>Six Semester</option><option value='4'>Six Semester</option><option value='5'>Fifth Semester</option><option value='6' selected='selected'>Sixth Semester</option>";

                                }
                                tds += "</select>";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='center'>";
                                tds += "<input type='text'  name='batchcode' id='txtbatchcode_" + count + "' style='width: 140px;' value=" + msg.d[z].BatchCode + " onkeyup='fngetBatchCode(this)'>";
                                tds += "<input type='hidden'  id='txtbatchid_" + count + "' value=" + msg.d[z].BatchID + ">";
                                //                              //tds += createTextboxwithvalue(count, "BatchCode", "140px", msg.d[z].BatchCode);
                                tds += "</td>";
                                break;
                            case 4:

                                tds += "<td style='width:15%;'align='center' >";
                                tds += "<input type='text'  name='subjects' id='txtsubjectcode_" + count + "' style='width: 300px;' value='" + msg.d[z].Title + "' onkeyup='fngetSubjectCode(this)'>";
                                tds += "<input type='hidden'  id='hiddensubjectcode_" + count + "' value=" + msg.d[z].Subject + ">";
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
            //add keydownenven to textbox
            $('#CodeTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }





        //add /del col in table

        function OnRadioClick(ratio) {
            deleteRow('CodeTable', 0);
            if (ratio.value == "2") {
                //fngetBatchCode($('#txtbatchno'));
                if ($('#txtprofessorname')[0].value != "") {
                    if ($('#txtprofessorname')[0].value.length > 1) {
                        fngetProfessor_NameOnKeyPress1($('#txtprofessorname'));
                    }
                }
            }
            $('#hiddenProfessorId')[0].value = "";
            $('#btnsubmit').prop('disabled', null);

            $('#ddlsemester').val("0");
            $('#btnsubmit').prop('disabled', null);

            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $("#plus").css("display", "none");
                $("#minus").css("display", "none");
            }
            else {
                $("#plus").css("display", "inline");
                $("#minus").css("display", "inline");
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }
            $('#txtprofessorname')[0].value = "";
            $('#txttxtprofessorname').focus();
        }

        function FunctionUpdate() {
            var professorid = $('#hiddenProfessorId')[0].value;

            $.ajax({
                type: "POST",
                url: "ProfessorSubjectMaster.aspx/functionupdate",
                data: "{Professor_id:" + professorid + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {

                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtprofessorname').focus(); });
                }
            });
        }

        function fngetBatchCode1(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodewithBatchFor",
                data: "{Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            var id1 = control.id.split("_");
                            var batchid1 = "#txtbatchid_" + id1[1];
                            $(batchid1)[0].value = loc_array[2];
                            $("#txtsubjectcode_" + id1[1])[0].value = "";
                            $("#hiddensubjectcode_" + id1[1])[0].value = "";

                            $('#' + control.id).focusNextInputField(); return false;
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

        function fngetBatchCode2(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodewithBatchFor",
                data: "{Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            var id1 = control.id.split("_");
                            var batchid1 = "#txtbatchid_" + id1[1];
                            $(batchid1)[0].value = loc_array[2];
                            $("#txtsubjectcode_" + id1[1])[0].value = "";
                            $("#hiddensubjectcode_" + id1[1])[0].value = "";

                            $('#' + control.id).focusNextInputField(); return false;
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

        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodewithBatchFor",
                data: "{Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            var id1 = control.id.split("_");
                            var batchid1 = "#txtbatchid_" + id1[1];
                            $(batchid1)[0].value = loc_array[2];
                            $("#txtsubjectcode_" + id1[1])[0].value = "";
                            $("#hiddensubjectcode_" + id1[1])[0].value = "";

                            $('#' + control.id).focusNextInputField(); return false;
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


        function fninsertprofessorsubjectdetails() {
        debugger;
            var table = document.getElementById('CodeTable');



            var result = "";
            var rows = $('#CodeTable tr:gt(0)');
            //if update then delete the record
            if ($('input[name=radiobutton]:checked').val() == "2")
                FunctionUpdate();

            rows.each(function (index) {
                var semester = "", batchcode = "", subjects = "";
                $(this).children("td").each(function () {

                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text" || this.childNodes[0].type == "select-one" || this.childNodes[0].type == "select") {
                            if (this.childNodes[0].name == "semester") {
                                semester = this.childNodes[0].value;
                                if (semester == "") {
                                    jAlert('Please select semester properly', 'Warning Message', function (r) {
                                        //                                      this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "batchcode") {
                                batchcode = this.childNodes[1].value;
                                // alert("Batch" + batchcode);
                                if (batchcode == "") {
                                    jAlert('Please select batchcode', 'Warning Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "subjects") {
                                subjects = this.childNodes[1].value;
                                // alert("subjects" + subjects);
                                if (subjects == "") {
                                    jAlert('Please enter subjects', 'Warning Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            // alert("a");
                            if (semester != "" && batchcode != "" && subjects != "") {
                                //alert("b");
                                var ListDetails = [
                    $('#hiddenProfessorId')[0].value,
                  semester,
                   batchcode,
                   subjects,
                   $('input[name=radiobutton]:checked').val()];

                                var jsonText = JSON.stringify({ ilist: ListDetails });

                                //call ajax methode tom update
                                debugger;
                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "ProfessorSubjectMaster.aspx/InsertupdateProfessorSubjectDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function (msg) {
                                        result = msg.d;
                                    },
                                    error: function (msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                            //ClearForm();
                                        });
                                        return;
                                    }
                                });
                            }
                        }
                    }
                });
            });
            //message
            //alert(result);
            if (result == "") {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                    //ClearForm();
                });
                return;
            }
            else {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Subjects not inserted.', 'Information Message', function (r) {
                            });
                            //else{}
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Subjects details inserted.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        // $('#txtbatchcode')[0].value = msg.d;
                                    });
                                    break;
                                case "2":
                                    jAlert('Subjects details updated.', 'Information Message', function (r) {
                                        // $('#txtcode').focus();
                                    });
                                    break;
                                default:
                                    jAlert('Subjects details  not updated.', 'Information Message', function (r) {
                                        // $('#txtcode').focus();
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting subject details', 'Error Message', function (r) {
                            $('#txtprofessorname').focus();
                        });
                        return;
                    }
                }

            }

        }


        function addTableRow1(jQtable, count) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            //var count = table.rows.length - 1;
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
                            tds += "<td style='width:10%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += " <select id='ddlbatch' onchange='standard(this);' class='text-uppercase form-control input-sm ddlbox'> <option value='0'>Select</option><option>JR.COLLEGE</option><option>PRE-PRIMARY </option><option>PRIMARY</option><option>SECONDARY</option></select>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "  <select id='ddlclass' onchange='division(this);' style='width: 140px;'><option value='0'>Select</option></select>";
                            tds += "</select>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "  <select id='ddldivision' style='width: 140px;'><option value='0'>Select</option></select>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='left' disabled='disabled' >";
                            tds += " <select id='ddsemester' disabled='disabled' style='width: 140px;'>";
                                tds += "<option value='0'>Select</option><option value='1'>First Semester</option><option value='2'>Second Semester</option>";
                                tds += "</select></td>";
                            break;
                        case 6:
                            if ($('input[name=radiobutton]:checked').val() == "1") {
                                tds += "<td style='width:15%;'align='left' >";
                                tds += "<input type='text' class='form-control input-sm' name='subjects' id='txtsubjectcode_" + count + "' style='width: 300px;' onkeyup='fngetSubjectCode(this)'>";
                                tds += "<input type='hidden' class='form-control input-sm' id='hiddensubjectcode_" + count + "'>";
                                tds += "</td>";
                            }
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
            //add keydownenven to textbox
            $('#CodeTable tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
            $('#CodeTable tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function semester() {
            if ($('#ddlbatch option:selected').text() == "JR.COLLEGE") {
                $('#ddsemester').prop('disabled', null); 
            } else {
                $('#ddsemester').prop('disabled', 'disabled'); 
            }
        }
        function Batchcode(str) {
            debugger;
            fngetbatchcode("2");
        }

        function division(dft) {
                debugger;

                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text());
                semester();
        }
        function standard(fdf) {
            debugger;
          
                fngetStandard($('#ddlbatch option:selected').text());

            }

            function fngetDivison(batch, standard) {
                debugger;
                $.ajax({
                type: "POST",
                url: "ProfessorSubjectMaster.aspx/GetDivision",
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
                        $('#ddldivision').focus();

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

          
        function fngetStandard(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "ProfessorSubjectMaster.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                         $("#ddlclass").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor) + "</option>");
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
        function keypress(control) {
            // if (event.keyCode == 13) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (control.id.indexOf('txtNumeric') != -1) {
                    if (key != 13) {
                        if (
                            (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                            (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                            (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                            //e.preventDefault();
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                    else if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
                else {
                    if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
            });
        }
        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else if (fields.eq(index + 2)[0].disabled == false)
                        fields.eq(index + 2).focus();
                }
                return false;
            });
        };

        function deleteRow(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }
        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
        } 
    </script>
    <input type="hidden" id="hiddenBatchCode" enableviewstate="true" />
    <input type="hidden" id="hiddenProfessorId" enableviewstate="true" />
    <input type="hidden" value="HR" class="pageHead" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
          HR >> Profsser Subject Master</span> --%>
    <div>
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
            <tr>
                <td style="width: 40%; padding-left:20%;">
                    Professor Name&nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtprofessorname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:250px;"/>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow1('#CodeTable',1)"
                        style="font-size: 1em; font-weight: bold; text-align: center;" title='Add subject details'
                        class="btn btn-primary" onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="font-size: 1em; font-weight: bold; text-align: center;" title='Remove checked enter subject details'                        
                        class="btn btn-primary" onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <table class="data-table" id="CodeTable">
            <tr>
                <td style="width: 1%;" align="center">
                </td>
                <td style="width: 5%;" align="center">
                    Sr No
                </td>
                 <td style="width: 20%;" align="center">
                    Section
                </td>
                 <td style="width: 20%;" align="center">
                   Standard
                </td>
                 <td style="width: 20%;" align="center">
                   Division
                </td>
                <td style="width: 20%;" align="center">
                    Semester
                </td>
                <td style="width: 20%;" align="center">
                    Subjects
                </td>
            </tr>
        </table>
        <table class="data-table">
            <tr>
                <td align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fninsertprofessorsubjectdetails();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
