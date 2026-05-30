<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ExamTimeTableEntry.aspx.cs" Inherits="Entry_ExamTimeTableEntry"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.10/jquery.mask.js"></script>
     <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 	
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>
    
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            //           onclickMenu(1);

            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate")[0].value = fngetDate();



//            $('#ddlclass').bind('change', function () {
//                debugger;
//               if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
//                        debugger;
////                        $("option[value='2']").remove();
////                        $("option[value='4']").remove();

//                        $("#ddlsemester option[value='2']").remove();
//                        $("#ddlsemester option[value='4']").remove();

//                          $("#ddlsemester").append('<option value="4">FIRST PRELIMINARY</option>');
//                          $("#ddlsemester").append('<option value="2">SECOND PRELIMINARY</option>');


//                    }
//                      else {
//                          $("#ddlsemester option[value='2']").remove();
//                          $("#ddlsemester option[value='4']").remove();

//                        $("#ddlsemester").append('<option value="4">SECOND UNIT TEST</option>');
//                        $("#ddlsemester").append('<option value="2">SECOND TERM</option>');
//                    }

//                }
//            });





            $('#ddlclass').bind('change', function () {
                debugger;
                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                    debugger;
                    //                        $("option[value='2']").remove();
                    //                        $("option[value='4']").remove();

                    $("#ddlsemester option[value='2']").remove();
                    $("#ddlsemester option[value='4']").remove();

                    $("#ddlsemester").append('<option value="4">FIRST PRELIMINARY</option>');
                    $("#ddlsemester").append('<option value="2">SECOND PRELIMINARY</option>');


                }
                else {
                    $("#ddlsemester option[value='2']").remove();
                    $("#ddlsemester option[value='4']").remove();

                    $("#ddlsemester").append('<option value="4">SECOND UNIT TEST</option>');
                    $("#ddlsemester").append('<option value="2">SECOND TERM</option>');
                }


            });


            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $('#ddlbatch').val("0");
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                    $('#ddlclass').focus();
                }
            });
            $('#ddlclass').bind('change', function () {
                if ($('#ddlclass')[0].value != "" || ($('#ddlclass')[0].value != "0")) {
                    GetcourseDetail(0);
                }
            });
            $('#ddlsemester').bind('change', function () {
                if ($('#ddlsemester')[0].value != "" || ($('#ddlsemester')[0].value != "0")) {
                    GetcourseDetail(0);
                }
            });
            $('#txtdate').focus();

        });
        
        function GetcourseDetail(isUpdate) {

            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class', 'Information Message', function(r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            $.ajax
            ({
                type: "POST",
                url: "ExamTimeTableEntry.aspx/GetCourseCodeDetails",
                data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',IsUpdate:'" + $('input[name=radiobutton]:checked').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#ExamTable', msg, isUpdate);
                            $('#ddlbatch').focusNextInputField();
                        }
                        else {
                          //  jAlert('Course Master Not Created.', 'Information Message', function (r) {
                            jAlert('No course pending to update.', 'Information Message', function(r) {
                                $('#ddlbatch').focus();
                                deleteRow('ExamTable');
                            });
                        }
                    }
                    else {
                      //  jAlert('No course pending to update.', 'Information Message', function (r) {
                        jAlert('Course Master Not Created.', 'Information Message', function(r) {
                            $('#ddlbatch').focus();
                            deleteRow('ExamTable');
                        });
                    }
                },
                error: function(msg) {
                    alert('Error occured load.' + msg.d)
                }
            });
        }
        debugger;
        function addTableRow(jQtable, msg) {
            deleteRow('ExamTable');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            debugger;
            var Access = '<%= Session["Access"] %>';
            jQtable.each(function() {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].SubjectCode;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 2:

                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='date' id='txtDate_" + msg.d[z].SubjectCode + "' type='text' onfocus='DoFocus(this);' class='form-control input-sm' style='width:130px;' placeholder='dd/mm/yyyy'/></td>";
                                    else
                                        tds += "<input name='date' id='txtDate_" + msg.d[z].SubjectCode + "' type='text' onfocus='DoFocus(this);' class='form-control input-sm' style='width:130px;' disabled='disabled' placeholder='dd/mm/yyyy' /></td>";
                                    tds += "</td>";
                                }
                                else {

                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='date' id='txtDate_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' value='" + msg.d[z].Date + "' placeholder='dd/mm/yyyy'/></td>";
                                    else
                                        tds += "<input name='date' id='txtDate_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' value='" + msg.d[z].Date + "' disabled='disabled' placeholder='dd/mm/yyyy'/></td>";
                                    tds += "</td>";
                                }

                                break;
                            case 3:
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='starttime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' placeholder='HH:MM__' /></td>";
                                    else
                                        tds += "<input name='starttime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' disabled='disabled' placeholder='HH:MM__'/></td>";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='starttime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' value='" + msg.d[z].Time + "' placeholder='HH:MM__'/></td>";
                                    else
                                        tds += "<input name='starttime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' value='" + msg.d[z].Time + "' disabled='disabled' placeholder='HH:MM__'/></td>";
                                    tds += "</td>";

                                }
                                break;
                            case 4:
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='endtime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' placeholder='HH:MM__' /></td>";
                                    else
                                        tds += "<input name='endtime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' disabled='disabled' placeholder='HH:MM__'/></td>";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='endtime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' value='" + msg.d[z].Remark1 + "' placeholder='HH:MM__'/></td>";
                                    else
                                        tds += "<input name='endtime' id='txtTime_" + msg.d[z].SubjectCode + "' type='text' class='form-control input-sm' style='width:130px;' value='" + msg.d[z].Remark1 + "' disabled='disabled' placeholder='HH:MM__'/></td>";
                                    tds += "</td>";
                                }
                                break;
                            case 5:
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='txtblockid' id='txtblockid'" + msg.d[z].SubjectCode + "' type='text' class='form-control' style='width:130px;' placeholder='Enter Block No.'/></td>";
                                    else
                                        tds += "<input name='txtblockid' id='txtblockid'" + msg.d[z].SubjectCode + "' type='text' class='form-control' style='width:130px;' placeholder='Enter Block No.'/></td>";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:15%;'align='center' >";
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<input name='txtblockid' id='txtblockid'" + msg.d[z].SubjectCode + "' type='text' class='form-control' style='width:130px;' value='" + msg.d[z]._Stdand + "' placeholder='Enter Block No.'/></td>";
                                    else
                                        tds += "<input name='txtblockid' id='txtblockid'" + msg.d[z].SubjectCode + "' type='text' class='form-control' style='width:130px;' value='" + msg.d[z]._Stdand + "' placeholder='Enter Block No.'/></td>";
                                    tds += "</td>";
                                }
                                break;



                                //tds += "<td style='width:15%;'align='centre' >";                              
                                //tds += "<input name='txtblockid' id='txtblockid_' " + msg.d[z].SubjectCode + "' type='text' class='form-control ' style='width:130px;' value='" + msg.d[z]._Stdand + "'  /></td>";
                                //tds += "</td>";                             
                                //break;
                        }
                    }
                    tds += '</tr>';

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                }
            });
            $('#ExamTable input:text').each(function(index) {
                var textbox = $(this)[0];
                if (textbox != null) {
                    keypress(textbox);
                    if ($(textbox)[0].id == $('#txtblockid')[0].id)
                    {
                      
                    }
                    else
                    {
                        GenerateDatePicker(textbox);
                    }
                }
            });
        }
        function GenerateDatePicker(FieldName) {
            if ($(FieldName)[0].id.indexOf('txtDate') != -1) {
                $(FieldName).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                $(FieldName).click(function() {
                    return validateDate($(FieldName)[0].value, FieldName);
                });
                $(FieldName).blur(function() {
                    return validateDate($(FieldName)[0].value, FieldName);
                });
            }
            else {
                $.mask.definitions['P'] = "[AaPp]";
                $.mask.definitions['p'] = "[Mm]";
                $(FieldName).mask("99:99 Pp", { placeholder: 'hh:mm __' });
            }
        }
        function validateDate(FromDate, FieldName) {
            if (FromDate != "" && FromDate != "dd/mm/yyyy") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                    return true;
                }
                else {
                    jAlert('Please enter valid date', 'Information Message', function(r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                        $(FieldName).focus();
                    });
                    return false;
                }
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
            } catch (e) {
                alert(e);
            }
        }
        debugger;
        function OnRadioClick(ratio) {
            $('#hiddenBatchID')[0].value = "";
            $('#ddlbatch').val("0");
            $('#table1 input:text,checkbox').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#txtdate')[0].value = fngetDate();
            $('#txtbatchfor')[0].innerHTML = "";
             fngetbatchcode($('input[name=radiobutton]:checked').val());
            deleteRow('ExamTable');
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#ddlclass').val("0");
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                 fngetbatchcode($('input[name=radiobutton]:checked').val());
            }
            else if (ratio.value == "1") {
                $('#rbtnew').prop('checked', 'checked');
                $('#btnsubmit').prop('disabled', null);
                $('#rbtexisting').prop('checked', null);
            }
            $('#txtdate').focus();
        }
        function fnkeydown(control) {
            $(control).bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.id.indexOf('txtDate') != -1) {
                        if (control.value != "" && control.value != "dd/mm/yyyy") {
                            if (validateDate(control.value, control))
                                fninsertTimetableDteails(splitValue[1], control.value, control);
                        }
                    }
                    else {
                        if (control.value != "" && control.value != "hh:mm __") {
                        }
                    }
                }
            });
        }
        function keypress(control) {
            // if (event.keyCode == 13) {
            $(control).bind('keyup', function(e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "") {
                        $(control).focusNextInputField();
                    }
                }
            });
        }

        $.fn.focusNextInputField = function() {
            return this.each(function() {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {

                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else
                        if (fields.eq(index + 2)[0].disabled == false)
                        fields.eq(index + 2).focus();
                }
                return false;
            });
        };
        debugger;
        function fninsertTimetableDteails() 
        {
            var table = document.getElementById('ExamTable');
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            else if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please Select the class ', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            var count = table.rows.length
            if (count == 1) {
                alert('Please add course details.');
                //$('#txtbatchcode').focus();
                return;
            }
            var result;
            var rows = $('#ExamTable tr:gt(0)');

            rows.each(function(index) {
                var date = "";
                var starttime = "";
                var endtime = "";
                var subjectcode = "";
                var blockid = "";
                $(this).children("td").each(function() {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text") {
                            //  alert(this.childNodes[0].value);
                            
                            if (this.childNodes[0].name == "date") 
                            {
                                date = this.childNodes[0].value;
                                var splitVal = this.childNodes[0].id.split('_');
                                subjectcode = splitVal[1];

                                if (date == "" && date == "dd/mm/yyyy") 
                                {
                                    jAlert('Please enter date', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "starttime") {
                                starttime = this.childNodes[0].value;
                                if (starttime == "" && starttime == "hh:mm __") {
                                    jAlert('Please enter start time', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }

                            }
                            else if (this.childNodes[0].name == "endtime") {
                                endtime = this.childNodes[0].value;
                                if (endtime == "" && endtime == "hh:mm __") {
                                    jAlert('Please enter end time', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "txtblockid") {
                                blockid = this.childNodes[0].value;
                                if (blockid == "") {
                                    jAlert('Please enter block id', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            debugger;
                            if (date != "" && starttime != "" && endtime != "" && blockid != "")
                             {
                                var ListDetails = [
                                $('#ddlbatch option:selected').val(),
                                subjectcode,
                                $('#ddlsemester option:selected').val(),
                                date,
                                $('input[name=radiobutton]:checked').val(),
                                0,
                                $('#ddlclass option:selected').val(),
                                starttime,
                                endtime, blockid];
                                $('#btnsubmit').prop('disabled', 'disabled');
                                var jsonText = JSON.stringify({ ilist: ListDetails });

                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "ExamTimeTableEntry.aspx/InsertupdateExamtimeTableDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function(msg) {
                                        result = msg.d;
                                    },
                                    error: function(msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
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
            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Timetable details already exists.', 'Information Message', function(r) {
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Timetable Added Successful.', 'Information Message', function (r) {
                                        window.location.href = "ExamTimeTableEntry.aspx";                                      
                                    });
                                    break;
                                case "2":
                                    jAlert('Timetable Updated Successful.', 'Information Message', function (r) {
                                        window.location.href = "ExamTimeTableEntry.aspx";
                                    });
                                    break;
                                default:
                                    jAlert('Timetable details not updated.', 'Information Message', function (r) {
                                        window.location.href = "ExamTimeTableEntry.aspx";
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting Timetable details', 'Error Message', function(r) {
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting Timetable details', 'Error Message', function(r) {
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                });
                return;
            }
        }
         
           
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
             Examination >> Time Table Entry For Examination </span>--%>
    <div class="header" style="color:FloralWhite;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE</center>
    </div>
    <div class="form">
        <table id="table1" class="data-table" style="width:100%">
            <tr>
                <td class="Label" align="right" style="width: 12%;">
                    Date&nbsp;
                </td>
                <td class="Label" style="width: 3%;">
                    <input id="txtdate"   style="width:140px;" class="form-control input-sm" />
                </td>


                <td class="col-sm-2" align="right" style="width: 0%;">
                                        Section
                </td>
                <td  align="left" style="width: 15%;">
                    <select id="ddlbatch" style="width: 190px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>


          
               
            </tr>
            <tr>
                

          
          
                <td class="col-sm-2" align="right" style="width: 2%;">
                    Standard&nbsp;
                </td>
                <td align="left"  style="width: 0%;">
                    <select id="ddlclass" style="width: 190px;" class="form-control input-sm"> 
                        <option value="0">Select</option>
                    </select>
                </td>


                 <td class="Label" align="right" style="width: 2%;">
                    Semester</td>
                <td colspan="2" align="left" style="width: 35%;">
                    <select class="form-control input-sm" id="ddlsemester" style="width:190px;">
                        <option value="3">First Unit Test</option>
                        <option value="1">First Term</option>


                        

                    </select>
                </td>
               
            </tr>
            <tr>
            <td colspan="4" align="center">
            <span style="color:Red">Note :"After Enter The Value Press Submit Button. "</span>
            </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertTimetableDteails();" />
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table style="width:80%;" align="center" class="table table-condensed table-bordered data-table" id="ExamTable">
            <tr>
                <td class="Label" style="width:5%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Sr No</b>
                </td>
<%--                <td class="Label" style="width:5%;">
                    <b>Course Code</b>
                </td>--%>
                <td class="Label" align="center" style="width:15%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Subject</b>
                </td>
                <td class="Label" align="center" style="width:15%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Exam Date</b>
                </td>
                <td class="Label" align="center" style="width:15%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                    <b>Exam Start Time</b>
                </td>
                <td class="Label" align="center" style="width:15%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Exam End Time</b>
                </td>
                <td class="Label" align="center" style="width:15%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Block Number</b>
                </td>
            </tr>
        </table>
         <%--<table style="width: 100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertTimetableDteails();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>--%>
    </div>
</asp:Content>
