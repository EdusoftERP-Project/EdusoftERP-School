<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SemesteEndreexam.aspx.cs" Inherits="Entry_SemesteEndreexam" Title="SHRI G P M DEGREE COLLEGE" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">

        $(document).ready(function() {
            BindAcadmicyear();
            $('#rbtlatefees').hide();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            // $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtdate")[0].value = fngetDate();

            // $("#txtchequedate")[0].value = fngetDate();
            //fngetBatchCode($('#txtbatchno'));

//            $('#txtbatchno').bind('keyup', function(e) {
//                debugger;
//                if ($('#txtbatchno')[0].value != "") {
//                    if ($('#txtbatchno')[0].value.length >= 1) {
//                        debugger;
//                        fngetBatchCode($('#txtbatchno'));
//                    }
//                }
//            }
//            );

            //fngetStudentCode($('#txtapplicant'));
            $('#txtapplicant').bind('keyup', function(e) {
                debugger;
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }
            });

//            fngetBatchCode($('#txtbatchcode'));

            debugger;
            BindAcadmicyear();
            $('#txtbatchno').focus();
            $("#txtdate").blur(function() {
                if ($("#txtdate")[0].value == "") {
                    jAlert('Please Enter date', 'Enter Date', function(r) {
                        $("#txtdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtdate")[0].value, $("#txtdate"));
                }
            });


            $('#txtapplicant').bind('keydown', function(e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        if ($('#txtapplicant')[0].value != "") {
                            var loc_array = $('#txtapplicant')[0].value.split('|');
                            if (loc_array.length > 0)
                                $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));          //fnGetExistingDetails();
                        }
                    }
                    else {
                        var loc_array = $('#txtapplicant')[0].value.split('|');
                        if (loc_array.length > 0)
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
                        GetDetailsOnStudentCode($('#txtapplicant'));
                    }
                }
            });
            $("#txtapplicant").blur(function() {
                if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        var loc_array = $('#txtapplicant')[0].value.split('|');
                        if (loc_array.length > 0)
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));

                        //fnGetExistingDetails();
                    }
                    else {
                        var loc_array = $('#txtapplicant')[0].value.split('|');
                        if (loc_array.length > 0)
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
                        GetDetailsOnStudentCode($('#txtapplicant'));
                    }
                }
            });

            $('#txtbatchcode').bind('keydown', function(e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchcode')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function(r) {
                            $('#txtbatchcode').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtbatchcode')[0].value.length < 5) {
                            fngetdataOnBatchCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

            $('#txtreceiptno').bind('keydown', function(e) {
                debugger;
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function(r) {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingDetails();
                    }
                }
            });
        });


        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }

        $('#txtbatchno').bind('keyup', function(e) {
            debugger;
            if ($('#txtbatchno')[0].value != "") {
                if ($('#txtbatchno')[0].value.length >= 1) {
                    debugger;
                    fngetBatchCode($('#txtbatchno'));
                }
            }
        }
            );
        
        
        
        
        function fngetStudentCode(control) {
            debugger;
            var url, data;
            if ($('input[name=radioExam]:checked').val() == "2") {
                url = "SemesteEndreexam.aspx/GetStudentCode ";
                data = "{surname:'" + $(control)[0].value + "',Year:'" + $('#ddlyear option:selected').val() + "',batchid:'" + $('#hiddenBatchId')[0].value + "'}";

            }
            else {
                url = "../MasterPage/Default.aspx/GetStudentCodeonEnterstudentcodewithBatchcode2";
                data = "{isCondition:3,studentcode:'" + $(control)[0].value + "',batchid:'" + $('#hiddenBatchId')[0].value + "',Year:'" + $('#ddlyear option:selected').val() + "'}";
            }
            $.ajax({
                type: "POST",
                url: url,

                data: data,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));

                                $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[1])) + "  " + LTrim(RTrim(loc_array[2])) + "  " + LTrim(RTrim(loc_array[3]));
                                $('#txtgrnumber')[0].innerHTML = LTrim(RTrim(loc_array[4]));
                                $('#txtrollnumber')[0].innerHTML = LTrim(RTrim(loc_array[5]));
                                $('#tdcontact')[0].innerHTML = "(Self) : " + LTrim(RTrim(loc_array[6])) + " (Father) : " + LTrim(RTrim(loc_array[7])) + " (Mother) : " + LTrim(RTrim(loc_array[8]));

                                $('#trgrnumber').show();
                                $('#trrollnumber').show();
                                $('#trcontact').show();

                            }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }


        function fngetBatchCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter2",
                data: "{BatchCode:'" + $(control)[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete(
                    {
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {

                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#tdstd')[0].innerHTML = LTrim(RTrim(loc_array[2]));
                                $('#tddivision')[0].innerHTML = LTrim(RTrim(loc_array[3]));
                                //                                $('#ddlyear').val(LTrim(RTrim(loc_array[8])));
                                fngetSubjectCode();
                                $('#txtapplicant').focus();
                            }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function OnRadioClick(ratio) {
            $('#table1 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#txtfeepaid')[0].value = "0.00";
            $('#btnsubmit').prop('disabled', null);
            $('#hiddenBatchId')[0].value = "";
            $('#txtname')[0].innerHTML = "";
            $('#txtgrnumber')[0].innerHTML = "";
            $('#txtrollnumber')[0].innerHTML = "";
            $('#tdcontact')[0].innerHTML = "";
            $('#txtbatchfor')[0].innerHTML = "";
            $('#tdtotalfee')[0].value = "0.00";
            $('#tdstd')[0].innerHTML = "";
            $('#tddivision')[0].innerHTML = "";
            $('#trgrnumber').hide();
            $('#trrollnumber').hide();
            $('#trcontact').hide();
            $("#txtdate")[0].value = fngetDate();
            $('#ddlsemester').val("0");
            deleteRow('ExamTable');
            $('#ddlyear').val("0");
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#txtreceiptno').prop('readonly', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtapplicant').attr('disabled', 'disabled');
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $("#txtdate")[0].value = fngetDate();
                $('#txtapplicant').attr('disabled', null);
                $('#txtreceiptno')[0].value = '000';
                $('#txtreceiptno').attr('readonly', 'readonly');

                $('#txtbatchno').focus();
            }
            $('#txtfeepaid')[0].value = "0.00";
        }
        function BindAcadmicyear() {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                $('#ddlyear').get(0).options[0] = new Option("Select", "0");
                                $.each(msg.d, function(index, item) {
                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                                });
                            }
                        }
                    }
                },
                error: function(msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function(r) {
                        $('#ddlyear').focus();
                    });
                    return;
                }
            });
        }
        function fngetSubjectCode() {
            debugger;
            deleteRow('ExamTable');
            $.ajax({
                type: "POST",
                url: "SemesteEndreexam.aspx/GetSubjectCodewithbatchid",
                data: "{batch:'" + $('#hiddenBatchId')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "',DegJun:'" + $('input[name=RadioDegreeJunior]:checked').val() + "',Year:'" + $('#ddlyear option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('ExamTable');
                                addTableRow('#ExamTable', msg);
                            }
                            else {
                                jAlert('Course details not added for selected batch', 'Information Message', function(r) {
                                    $('#txtbatchno').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Course details not added for selected batch', 'Information Message', function(r) {
                                $('#txtbatchno').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Course details not added for selected batch', 'Information Message', function(r) {
                            $('#txtbatchno').focus();
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function(r) {
                        $('#txtbatchno').focus();
                    });
                    return;
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg, Iscondition) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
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
                                tds += "<td style='width:25%;'align='center'>";
                                tds += msg.d[z].SubjectCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:50%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='checkbox' class='checkbox12' name=checkbox" + count + " id='chk_internal_" + msg.d[z].SubjectCode + "' value='' /> ";
                                //                                tds += createcheckBox(count, "" + msg.d[z].SubjectCode);


                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='checkbox' class='checkbox12' name=checkbox" + count + " id='chk_semester_" + msg.d[z].SubjectCode + "' value='' /> ";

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
            $('#ExamTable input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                $(checkbox).bind('click', function(e) {
                    fnclickcheckbox(checkbox);
                });
            });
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
        function fnclickcheckbox(control) {
            if ($('#FineAmt')[0].value == "") {
                jAlert('Please enter the fine amount ', 'Warning Message', function(r) {
                    $('#FineAmt').focus();
                });
                control.checked = false;
                return;
            }
            if (control.checked == true) {


                //                if ($('#FineAmt')[0].checked != "")
                //                {
                //                   // $('#tdtotalfee')[0].value = parseInt($('#tdtotalfee')[0].value) + 500;
                //                    $('#tdtotalfee')[0].value = parseInt($('#tdtotalfee')[0].value) + parseInt($('#FineAmt')[0].value);              
                //                 }
                //                else{
                // $('#tdtotalfee')[0].value = parseInt($('#tdtotalfee')[0].value) + 100;
                // if(parseInt($('#FineAmt')[0].value)<="550")   //changes
                //  {
                $('#tdtotalfee')[0].value = parseInt($('#FineAmt')[0].value); //+  parseInt($('#tdtotalfee')[0].value); changes
                //  }
                //  else
                //  {
                // $('#tdtotalfee')[0].value="550.00"   //changes
                //   }
                //}
            }
            else if (control.checked == false) {
                //             if ($('#rbtlatefees')[0].checked == true)
                //             {
                //                 //$('#tdtotalfee')[0].value = parseInt($('#tdtotalfee')[0].value) - 500;
                //                 $('#tdtotalfee')[0].value = parseInt($('#tdtotalfee')[0].value) - parseInt($('#FineAmt')[0].value);   
                //             
                //              }
                //                else
                //              {
                // $('#tdtotalfee')[0].value = parseInt($('#tdtotalfee')[0].value) - 100;

                //changes
                //+  parseInt($('#tdtotalfee')[0].value); changes
                //
                //  $('#tdtotalfee')[0].value="550.00"   //changes



                $('#tdtotalfee')[0].value = parseInt($('#FineAmt')[0].value); //- parseInt($('#tdtotalfee')[0].value); changes


                var cnt = $('input[class="checkbox12"]:checked').length;

                if (parseInt(cnt) < 1) {
                    $('#tdtotalfee')[0].value = "0.00";
                }

                //              if(chk==false)
                //              {
                //                 
                //                }



            }


            if ($('#tdtotalfee')[0].value.indexOf(".") == -1)
                $('#tdtotalfee')[0].value = $('#tdtotalfee')[0].value + ".00";



            $('#txtfeepaid')[0].value = "0";
            // $('#txtfeepaid').focus();
        }
        function CalLateFees() {
            var total = 0;
            $('#ExamTable input:checkbox').each(function(index) {
                var checkbox = $(this)[0];

                if (checkbox.checked == true) {
                    total += 1;
                }

            });

        }

        function DoColulationBlur(control) {
            if (control.value != "") {
                control.className = 'normalfld';
                if ($('#tdtotalfee')[0].value != "" || $('#tdtotalfee')[0].value != "0.00") {
                    if (parseFloat($('#txtfeepaid')[0].value) != parseFloat($('#tdtotalfee')[0].value)) {
                        jAlert('Please enter proper paid fee amount', 'Warning Message', function(r) {
                            $('#txtfeepaid').focus();
                        });
                        return;
                    }
                }
            }
            else {
                $(control).focus();
            }
        }
        function fninsertReexamDetails() {
            var getsem;
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date', 'Warning Message', function(r) {
                    $('#txtdate').focus();
                });
                return;
            }

            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Warning Message', function(r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#tdtotalfee')[0].value == "0.00")
                $('#txtfeepaid')[0].value = "0.00";

            if ($('#txtfeepaid')[0].value == "") {
                jAlert('Please enter paid fee amount', 'Warning Message', function(r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            //get subject code
            var Isinternal = 0, Issemester = 0;
            var internalsubject = "", semestersubject = "";
            $('#ExamTable input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                if (checkbox.checked) {
                    var valueArr = checkbox.id.split('_');
                    if (valueArr.length > 0) {
                        if (valueArr[1] == "internal") {
                            if (internalsubject == "")
                                internalsubject += valueArr[2]
                            else
                                internalsubject += "," + valueArr[2];
                            Isinternal = 1;
                        }
                        if (valueArr[1] == "semester") {
                            if (semestersubject == "")
                                semestersubject += valueArr[2]
                            else
                                semestersubject += "," + valueArr[2];

                            Issemester = 1;
                        }
                    }
                }
            });

            if ($('input[name=radiobutton]:checked').val() == "1") {
                if (Isinternal == 0 && Issemester == 0) {
                    jAlert('Please enter subject code', 'Warning Message', function(r) {
                        //$('#txtapplicant').focus();
                    });
                    return;
                }
            }

            if (document.getElementById("JR").checked == true) {
                getsem = 0;
            }
            else {
                getsem = $('#ddlsemester option:selected')[0].value;

            }
            //if update then delete the record
            if ($('input[name=radiobutton]:checked').val() == "2")
                FunctionDelete();
            var ExamAttempt = 0;
            if ($('input[name=RadioDegreeJunior]:checked').val() == 1) {
                ExamAttempt = $('#ddlAttepmt option:selected').val();
            }
            var ListDetails =
            [
                    $('#hiddenBatchId')[0].value,
                    $('#txtapplicant')[0].value,
                     $('#txtname')[0].innerHTML,
                    $('#txtgrnumber')[0].innerHTML,
                    $('#txtrollnumber')[0].innerHTML,
                    $('#tdstd')[0].innerHTML, //5
                    $('#tddivision')[0].innerHTML,
                    Isinternal,
                    Issemester,
                    $('#tdtotalfee')[0].value,
                     $('#txtfeepaid')[0].value, //10
                    0, //balance
                    "", //duedate
                    0, //chequeno
                    "", //chequedate
                    "", //bankname
                    "", //branch name
                    $('#ddlyear option:selected')[0].value,
                    $('input[name=radiobutton]:checked').val(), //18
                   getsem,
                    internalsubject, //20
                    semestersubject,
                    $('#hiddenAmount')[0].value,
                    $('#hiddenDate')[0].value,
                    $('#txtreceiptno')[0].value,
                    $('input[name=radioExam]:checked').val(), //25
                    $('#ddlsemester option:selected').val(),
                    ExamAttempt,
                     $('#hiddencreated_on')[0].value
                ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            if ($('#txtfeepaid')[0].value != "0.00")
            //                {    
            //call ajax methode tom update
                $('#btnsubmit').prop('disabled', 'disabled');
            $.ajax
                    ({
                        type: "POST",
                        data: jsonText,
                        url: "SemesteEndreexam.aspx/InsertupdateReexamtudentDetails",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d != "") {
                                if (msg.d != "Error") {
                                    if (msg.d != "null" && msg.d != null) {
                                        if (msg.d == "-2") {
                                            jAlert('Exam student already exists.', 'Information Message', function(r) {
                                                OnRadioClick($('input[name=radiobutton]:checked').val());
                                                $('#btnsubmit').prop('disabled', null);
                                                $('#txtapplicant').focus();
                                            });
                                        }
                                        else {
                                            switch ($('input[name=radiobutton]:checked').val()) {
                                                case "1":
                                                    jAlert('Exam student details inserted.' + msg.d, 'Information Message', function(r) {
                                                        $('#btnsubmit').prop('disabled', 'disabled');
                                                        $('#txtreceiptno')[0].value = msg.d;
                                                        $('#btnview').prop('disabled', null);
                                                        $('#btnview').focus();
                                                    });
                                                    break;
                                                case "2":
                                                    jAlert('Exam student details updated.', 'Information Message', function(r) {
                                                        $('#btnsubmit').prop('disabled', 'disabled');
                                                        $('#txtreceiptno')[0].value = msg.d;
                                                        $('#btnview').prop('disabled', null);
                                                        $('#btnview').focus();
                                                    });
                                                    break;
                                                default:
                                                    jAlert('Exam student details  not updated.', 'Information Message', function(r) {
                                                        $('#txtapplicant').focus();
                                                    });
                                                    break;
                                            }
                                        }
                                    }
                                    else {
                                        jAlert('Error occured while inserting Exam student details', 'Error Message', function(r) {
                                            $('#txtapplicant').focus();
                                        });
                                        return;
                                    }
                                }
                                else {
                                    jAlert('Error occured while inserting Exam student details', 'Error Message', function(r) {
                                        $('#txtapplicant').focus();
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                                });
                                return;
                            }
                        },
                        error: function(msg) {
                            jAlert('Error Discription:' + msg.d, 'Error Message', function(r) {
                            });
                            return;
                        }
                    });
            //            }
            //            else
            //            {
            //                jAlert('Record not inserted or updated. The Fee Paid Amount cant be zero' , 'Error Message', function(r) 
            //                {
            //                });
            //                return;
            //            }            

        }
        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "SemesteEndreexam.aspx/GetExistingReExamDetails",
                //data: "{BatchID:'" + $('#hiddenBatchId')[0].value + "',StudentCode:'" + $('#txtapplicant')[0].value + "',Semester:'" + $('#ddlsemester option:selected')[0].value + "'}",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',type:'" + $('input[name=radioExam]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtapplicant').focus();
                        });
                    }
                },
                error: function() {
                    jAlter('Loading Error', 'Error Message', function(r) { $('#txtapplicant').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            $('#trgrnumber').show();
            $('#trrollnumber').show();
            $('#trcontact').show();
            $('#ddlsemester').val(item.Semster);
            $('#txtdate')[0].value = item.Date;
            $('#hiddenBatchId')[0].value = item.BatchID;
            $('#txtapplicant')[0].value = item.StudentCode;
            $('#txtname')[0].innerHTML = item.Name;
            $('#txtgrnumber')[0].innerHTML = item.GRNumber;
            $('#txtrollnumber')[0].innerHTML = item.RollNumber;
            $('#tdstd')[0].innerHTML = item.strClass;
            $('#tddivision')[0].innerHTML = item.Division;
            $('#tdcontact')[0].innerHTML = "";
            $('#txtbatchfor')[0].innerHTML = item.BatchFor;
            $('#txtbatchno')[0].value = item.BatchCode;
            $('#tdtotalfee')[0].value = item.TotalFee;
            $('#txtfeepaid')[0].value = item.PaidFee;
            //          $('#txtbalance')[0].value = item.BalanceFee;
            $('#hiddenAmount')[0].value = item.PaidFee;
            $('#hiddenDate')[0].value = item.Date;
            $('#ddlyear').val(item.Year);
            $('#hiddenReExamID')[0].value = item.ID;

            fngetSubjectCode();
            fnGetreexamsubject(item.ID);
            //$('#txtfeepaid').focus();
        }

        function fnGetreexamsubject(ReExamID) {
            var ExamAttempt = 0;
            if ($('input[name=RadioDegreeJunior]:checked').val() == 1) {
                ExamAttempt = $('#ddlAttepmt option:selected').val();
            }

            $.ajax({
                type: "POST",
                url: "SemesteEndreexam.aspx/GetExistingReExamsubjectDetails",
                data: "{ID:'" + ReExamID + "',type:'" + $('input[name=radioExam]:checked').val() + "',ExamAttempt:" + ExamAttempt + " }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        fnCheckcheckboxofsubjectcode(msg);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtapplicant').focus();
                        });
                    }
                },
                error: function() {
                    jAlter('Loading Error', 'Error Message', function(r) { $('#txtapplicant').focus(); });
                }
            });
        }

        function fnCheckcheckboxofsubjectcode(msg) {
            $('#ExamTable input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                var valueArr = checkbox.id.split('_');
                if (valueArr.length > 0) {
                    for (var i = 0; i < msg.d.length; i++) {
                        if (valueArr[1] == "internal") {
                            if (msg.d[i].Exam == "1") {
                                if (valueArr[2] == msg.d[i].SubjectCode) {
                                    //checkbox.checked = true;
                                    if ($('input[name=radiobutton]:checked')[0].value == 1) {
                                        //checkbox.checked = true;
                                        //checkbox.disabled = true;
                                    }
                                    else {
                                        checkbox.checked = true;
                                        //checkbox.disabled = false;
                                    }
                                    break;
                                }
                                else {
                                    if ($('input[name=radiobutton]:checked')[0].value == 2) {
                                        //checkbox.disabled = true;
                                    }
                                }
                            }
                            else {
                                if ($('input[name=radiobutton]:checked')[0].value == 2) {
                                    //checkbox.disabled = true;
                                }
                            }
                        }
                        if (valueArr[1] == "semester") {
                            if (msg.d[i].Exam == "2") {
                                if (valueArr[2] == msg.d[i].SubjectCode) {
                                    if ($('input[name=radiobutton]:checked')[0].value == 1) {
                                        //checkbox.checked = true;
                                        //checkbox.disabled = true;
                                    }
                                    else {
                                        checkbox.checked = true;
                                        //checkbox.disabled = false;
                                    }
                                    break;
                                }
                                else {
                                    if ($('input[name=radiobutton]:checked')[0].value == 2) {
                                        //checkbox.disabled = true;
                                    }
                                }
                            }
                            else {
                                if ($('input[name=radiobutton]:checked')[0].value == 2) {
                                    //checkbox.disabled = true;
                                }
                            }
                        }
                    }
                }
            });
        }
        function FunctionDelete() {
            $.ajax({
                type: "POST",
                url: "SemesteEndreexam.aspx/FunctionDelete",
                data: "{ID:'" + $('#hiddenReExamID')[0].value + "',type:'" + $('input[name=radioExam]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function(msg) {

                },
                error: function() {
                    jAlter('Loading Error', 'Error Message', function(r) { $('#txtbatchcode').focus(); });
                }
            });
        }
        function ShowmodaldialogueBox() {

            if ($('#rbtlatefees')[0].checked == true) {
                var feestatus = 1;
            }
            else
                var feestatus = 0;

            //window.showModalDialog('../Entry/ReceiptViewer.aspx?FileName=semesterreexamreceipt.txt', null, 'status:no;dialogWidth:450px;dialogHeight:380px;dialogHide:true;help:no;scroll:no');
            $.ajax({
                type: "POST",
                url: "SemesteEndreexam.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',type:'" + $('input[name=radioExam]:checked').val() + "',feeStatus:'" + feestatus + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=semesterreexamreceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function() {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function GetDetailsOnStudentCode(control) {
            var ExamAttempt = 0, semester = 0;
            if ($('input[name=RadioDegreeJunior]:checked').val() == 1) {
                ExamAttempt = $('#ddlAttepmt option:selected')[0].value;

            }
            else
                semester = $('#ddlsemester option:selected')[0].value;
            var loc_array = $('#txtapplicant')[0].value.split('|');
            if (loc_array.length == 1) {
                $.ajax({
                    type: "POST",
                    url: "SemesteEndreexam.aspx/GetDetailsOnStudentCode",
                    data: "{studentcode:'" + $('#txtapplicant')[0].value + "',Semester:'" + semester + "',type:'" + $('input[name=radioExam]:checked').val() + "',Examattempt:" + ExamAttempt + "}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        if (msg != null && msg != "" && msg != "null") {
                            if (msg.d != null && msg.d != "" && msg.d != "null") {
                                if (msg.d.length > 0) {
                                    $('#txtname')[0].innerHTML = msg.d[0].Name + "  " + msg.d[0].FatherName + "  " + msg.d[0].SurName;
                                    $('#txtgrnumber')[0].innerHTML = msg.d[0].GRNumber;
                                    $('#txtrollnumber')[0].innerHTML = msg.d[0].RollNumber;
                                    $('#tdcontact')[0].innerHTML = "(Self) : " + msg.d[0].SelfMobile + " (Father) : " + msg.d[0].FatherMobile + " (Mother) : " + msg.d[0].MotherMobile;
                                    $('#trgrnumber').show();
                                    $('#trrollnumber').show();
                                    $('#trcontact').show();
                                    $('#ddlsemester').focus();
                                    // $('#AlreadyPaidAmount')[0].innerHTML = msg.d[0].PaidFee + ".00";

                                    if (msg.d[0].Exam != "") {
                                        //fngetSubjectCode();
                                        fnGetreexamsubject(msg.d[0].Exam);
                                    }
                                }
                                else {
                                    jAlert('Record not found', 'Information Message', function(r) {
                                        //                                    $('#txtapplicant').focus();
                                        //                                    $('#txtapplicant')[0].value="";
                                        //                                    $('#txtfeepaid')[0].value="0.00"
                                        //                                    $('#txtname')[0].value="";                                    
                                        //                                    $('#txtgrnumber')[0].innerHTML="";
                                        //                                    $('#txtrollnumber')[0].innerHTML="";
                                        //                                    $('#tdcontact')[0].innerHTML ="";                                    
                                        //                                    $('#trgrnumber').hide();
                                        //                                    $('#trrollnumber').hide();
                                        //                                    $('#trcontact').hide();                                    
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Record not found', 'Information Message', function(r) {
                                    //                                $('#txtapplicant').focus();
                                    //                                $('#txtapplicant')[0].value="";
                                    //                                $('#txtname')[0].value="";
                                    //                                $('#txtfeepaid')[0].value="0.00"
                                    //                                $('#txtgrnumber')[0].innerHTML="";
                                    //                                $('#txtrollnumber')[0].innerHTML="";
                                    //                                $('#tdcontact')[0].innerHTML ="";                                    
                                    //                                $('#trgrnumber').hide();
                                    //                                $('#trrollnumber').hide();
                                    //                                $('#trcontact').hide();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function(r) {
                                //                            $('#txtapplicant').focus();
                                //                            //$('#txtapplicant')[0].value="";
                                //                            $('#txtname')[0].value="";
                                //                            $('#txtfeepaid')[0].value="0.00"
                                //                            $('#txtgrnumber')[0].innerHTML="";
                                //                            $('#txtrollnumber')[0].innerHTML="";
                                //                            $('#tdcontact')[0].innerHTML ="";                                    
                                //                            $('#trgrnumber').hide();
                                //                            $('#trrollnumber').hide();
                                //                            $('#trcontact').hide();
                            });
                            return
                        }
                    },
                    error: function(msg) {
                        //                    $('#txtapplicant').focus();
                        //                  //$('#txtapplicant')[0].value="";
                        //                    $('#txtname')[0].value="";
                        //                    $('#txtfeepaid')[0].value="0.00"
                        //                    $('#txtgrnumber')[0].innerHTML="";
                        //                    $('#txtrollnumber')[0].innerHTML="";
                        //                    $('#tdcontact')[0].innerHTML ="";                    
                        //                    $('#trgrnumber').hide();
                        //                    $('#trrollnumber').hide();
                        //                    $('#trcontact').hide();
                    }
                });
            }
        }
        function fnOnChange() {
            if ($('#ddlsemester option:selected').val() != "0") {
                if ($('#hiddenBatchId')[0].value != "")
                    fngetSubjectCode();
            }
            $('#txtbatchno').focus();

        }

        function BindAcadmicyear() {
            $.ajax({
                type: "POST",
                url: "SemesteEndreexam.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                var selectedyear = "";
                                $.each(msg.d, function(index, item) {
                                    if (item.Isselected) {
                                        selectedyear = item.ID;
                                    }
                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);

                                });

                                $("#ddlyear")[0].value = selectedyear;
                            }
                        }
                    }
                },
                error: function(msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function(r) {
                        $('#ddlyear').focus();
                    });
                    return;
                }
            });
        }



        function JuniorReeexam() {

            $('#h1').hide();
            $('#batch_type')[0].value = "J";
            document.getElementById("JR").checked = true;
            document.getElementById("Deg").checked = false;
            document.getElementById("rbtRe").checked = true;
            $('#HforJR').hide();
            $('#TrAttempt').show();
            OnRadioClick(1);

        }

        function Degree() {
            $('#TrAttempt').hide();
            $('#HforJR').show();
            document.getElementById("Deg").checked = true;
            document.getElementById("JR").checked = false;
            document.getElementById("rbtRe").checked = true;
            $('#h1').show();
            $('#batch_type')[0].value = "D";
            OnRadioClick(1);
        }
        
    </script>

    <input type="hidden" id="batch_type" enableviewstate="true" />
    <input type="hidden" id="hiddencreated_on" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <input type="hidden" id="hiddenReExamID" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>ENTRY</a></li>
            <li><a href="#" style="z-index: 8;">SEMESTER RE-EXAM/ATKT ENTRY</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle">
                    <input type="radio" value="2" id="Deg" class="inputRadio" name="RadioDegreeJunior"
                        checked="checked" onclick="Degree();" />&nbsp;&nbsp;DEGREE<input type="radio" value="1"
                            id="JR" name="RadioDegreeJunior" onclick="JuniorReeexam();" />&nbsp;&nbsp;JUNIOR
                </td>
            </tr>
            <%-- <tr id="TrAttempt" style="display: none">
                <td align="center" colspan="4" valign="middle">
                    <input type="radio" value="1" id="rbtA1" checked="checked" class="inputRadio" name="RadioAttempt" />RE-EXAM
                    1st ATTEMPT <span id="Span1">
                        <input type="radio" value="2" id="rbtA2" class="inputRadio" name="RadioAttempt" />&nbsp;&nbsp;RE-EXAM
                        2nd ATTEMPT </span>
                </td>
            </tr>--%>
            <tr id="TrAttempt" style="display: none">
                <td colspan="4" align="center">
                    Re-exam Attempt&nbsp;&nbsp;
                    <select class="inputText" id="ddlAttepmt" style="width: 70px;">
                        <option value="1">1st</option>
                        <option value="2">2nd</option>
                        <option value="3">3rd</option>
                        <%-- <option value="4">4th</option>--%>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION<input type="radio" value="2"
                            id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
            <tr id="HforJR">
                <td align="center" colspan="4" valign="middle">
                    <input type="radio" value="1" id="rbtRe" checked="checked" class="inputRadio" name="radioExam" />&nbsp;&nbsp;RE-EXAM
                    <span id="Jrhide">
                        <input type="radio" value="2" id="rbtAtkt" class="inputRadio" name="radioExam" />&nbsp;&nbsp;ATKT
                    </span>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 10%;">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td style="width: 15%;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td colspan="3" class="Label">
                    <input id="txtreceiptno" onfocus="DoFocus(this);" class="inputText" readonly="readonly"
                        value="000" />
                </td>
            </tr>
            <tr id="h1">
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select class="inputText" id="ddlsemester" style="width: 200px;" onchange="fnOnChange();">
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">Third Semester</option>
                        <option value="4">Forth Semester</option>
                        <option value="5">Fifth Semester</option>
                        <option value="6">Sixth Semester</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select class="inputText" id="ddlyear" style="width: 200px;">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr id="trgrnumber" style="display: none;">
                <td class="Label" align="right">
                    GR Number&nbsp;&nbsp;
                </td>
                <td id="txtgrnumber" class="Label">
                </td>
                <td class="Label" align="right">
                    Roll No&nbsp;&nbsp;
                </td>
                <td id="txtrollnumber" class="Label">
                </td>
            </tr>
            <tr id="trrollnumber" style="display: none;">
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td id="tdstd" class="Label" align="left">
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" id="tddivision">
                </td>
            </tr>
            <tr id="trcontact" style="display: none;">
                <td class="Label" align="right">
                    Contact Number&nbsp;&nbsp;
                </td>
                <td class="Label" id="tdcontact" align="left" colspan="3">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student&nbsp;&nbsp;
                </td>
                <td align="left" class="Label">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td id="txtname" class="Label" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    FEES/EXAM
                </td>
                <td colspan="4">
                    <input name="Latefees" type="checkbox" id="rbtlatefees" value="3" class="inputText" />
                    <input id="FineAmt" type="text" />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="left" style="background-color: Silver;">
                    SUBJECT APPLIED FOR
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <table class="data-table" id="ExamTable">
                        <tr align="center">
                            <td class="Label">
                                #
                            </td>
                            <td class="Label">
                                Subject Code
                            </td>
                            <td class="Label">
                                Title
                            </td>
                            <td class="Label" style="width: 10%;" align="center">
                                Internal Assesment
                            </td>
                            <td class="Label" style="width: 10%;" align="center">
                                Semester End
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="right" id="AlreadyPaidAmount">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="left" style="background-color: Silver; height: 25px;">
                    PAYMENT DETAILS
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Total Fee Amount&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="tdtotalfee" onfocus="DoFocus(this);" class="inputText" onkeydown="fnNumericvalidation(this);"
                        value="0" />
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Fee Paid&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);"
                        class="inputText" onkeydown="fnNumericvalidation(this);" value="0" />
                </td>
            </tr>
            <%--  <tr>
                <td class="Label" align="right">
                    Balance Payable&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" disabled="disabled" />
                </td>
                <td class="Label" align="right">
                    <table>
                        <tr>
                            <td class="Label" align="right">
                                Due On&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtduedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Cheque / DD No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtchequeno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="Label" align="right">
                    <table>
                        <tr>
                            <td class="Label" align="right">
                                Date&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtchequedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Bank Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbankname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="right">
                    <table>
                        <tr>
                            <td class="Label" align="right">
                                Branch&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" style="height: 30px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertReexamDetails();" />
                    <input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='entrymenu.aspx'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
