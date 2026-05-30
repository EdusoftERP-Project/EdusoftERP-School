<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="SecoundaryMarksEntryForX.aspx.cs" Inherits="Entry_SecoundaryMarksEntryForX" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            //            GetMenuSubmDetails("17");
            $('#wait').hide();
            fngetbatchcodes("3");
            GetSubject();
            fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);


            $('#l1').show();
            $('#l2').show();
            $('#l3').show();
            $('#l4').show();
            $('#l5').show();
            $('#l6').show();
            $('#l7').show();
            $('#l8').show();


            $('#l1').html('<b>WRITTEN</b>');
            $('#l2').html('<b>ORAL</b>');
            $('#l3').html('<b>PRAC</b>');

            $('#l4').html('<b>PRAC/EXP</b>');
            $('#l5').html('<b>OBT</b>');
            $('#l6').html('<b>HCW</b>');
            $('#l7').html('<b>UT</b>');
            $('#l8').html('<b>OTHER</b>');
            $('#s1').hide();
            $('#s2').hide();
            $('#s3').hide();
            $('#s4').hide();
            $('#s5').hide();
            $('#s6').hide();
            $('#s7').hide();
            $('#s8').hide();

            var array;
            $('#ddlbatch').prop('disabled', 'disabled');
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });

            $('#ddlsubjectCode').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetexamid($('#ddlsubjectCode option:selected').text());

                }
            });


            function fngetStandard(BatchCode) {  //old
                debugger;
                $.ajax({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/GetStandard",
                    data: "{BatchCode:'" + BatchCode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlclass').children('option').remove();
                           // $("#ddlclass").append('<option value="0">SELECT</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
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

            function fngetbatchcodes(cnt) {
                $.ajax({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/GetBatchcodemastercourse",
                    data: "{ID: '" + cnt + "' }",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            //  $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                            fngetStandard(msg.d[0].BatchCode);
                        }


                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });

            }



            $('#ddlclass').bind('change', function () {
                if ($('#ddlclass').val() != "0") {
                    if ($('#ddlclass option:selected').text() == 'NINTH' || $('#ddlclass option:selected').text() == 'TENTH' || $('#ddlclass option:selected').text() == 'X') {
                        debugger;
                        $('#l1').html('<b>WRITTEN</b>');
                        $('#l2').html('<b>ORAL</b>');
                        $('#l3').html('<b>PRAC</b>');

                        $('#l4').html('<b>PRAC/EXP</b>');
                        $('#l5').html('<b>OBT</b>');
                        $('#l6').html('<b>HCW</b>');
                        $('#l7').html('<b>UT</b>');
                        $('#l8').html('<b>OTHER</b>');
                        $('#s1').hide();
                        $('#s2').hide();
                        $('#s3').hide();
                        $('#s4').hide();
                        $('#s5').hide();
                        $('#s6').hide();
                        $('#s7').hide();
                        $('#s8').hide();
                        // $('#l9').html('<b>INTERNAL</b>');
                        // $('#mina').html('<b> Min<br />(A)</b>');
                        // $('#minb').html('<b> Min<br />(B)</b>');

                    }
                    else {
                        $('#s1').html('<b>DDO</b>');
                        $('#s2').html('<b>OW</b>');
                        $('#s3').html('<b>ACT/PRO</b>');
                        $('#s4').html('<b>PRAC/EXP</b>');
                        $('#s5').html('<b>OBT</b>');
                        $('#s6').html('<b>HCW</b>');
                        $('#s7').html('<b>UT</b>');
                        $('#s8').html('<b>OTHER</b>');
                        $('#l1').hide();
                        $('#l2').hide();
                        $('#l3').hide();
                        $('#l4').hide();
                        $('#l5').hide();
                        $('#l6').hide();
                        $('#l7').hide();
                        $('#l8').hide();
                        // $('#Internal1').html('<b>INTERNAL</b>');
                    }
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        $('#CodeTable').html('');
                        if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='6' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHER </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width: 5%;' align='center'>MIN(A) </td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%;' align='center'>Min(B) </td></tr>");
                        } else {
                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'> Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHER </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        }
                        // addTableRow('#CodeTable', 0);
                    }
                    if ($('input[name=radiobutton]:checked').val() == "2")
                    // fnGetExistingDetails();
                    { }
                }
            });



            $('#ddlclass').bind('change', function () {
                debugger;
                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                    debugger;

                    $("option[value='2']").remove();
                    $("option[value='4']").remove();
                    //  $("#ddlsemester").append('<option value="4">First Preliminary</option>');
                    // $("#ddlsemester").append('<option value="2">Second Preliminary</option>');


                }
                else {
                    $("option[value='5']").remove();
                    $("option[value='6']").remove();
                    $("#ddlsemester").append('<option value="4">Second UNIT TEST</option>');
                    $("#ddlsemester").append('<option value="2">Second TERM</option>');


                }
            });

            function fngetDivison(batch, standard) {

                $.ajax
            ({
                type: "POST",
                url: "SecoundaryMarksEntryForX.aspx/GetDivision",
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



            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    GetSubject();
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    if ($('#ddlclass option:selected').text() == 'NINTH' || $('#ddlclass option:selected').text() == 'TENTH' || $('#ddlclass option:selected').text() == 'X') {
                        debugger;
                        $('#l1').show();
                        $('#l2').show();
                        $('#l3').show();
                        $('#l4').show();
                        $('#l5').show();
                        $('#l6').show();
                        $('#l7').show();
                        $('#l8').show();


                        $('#l1').html('<b>WRITTEN</b>');
                        $('#l2').html('<b>ORAL	</b>');
                        $('#l3').html('<b>PRAC</b>');

                        $('#l4').html('<b>PRAC/EXP</b>');
                        $('#l5').html('<b>OBT</b>');
                        $('#l6').html('<b>HCW</b>');
                        $('#l7').html('<b>UT</b>');
                        $('#l8').html('<b>OTHER</b>');
                        $('#s1').hide();
                        $('#s2').hide();
                        $('#s3').hide();
                        $('#s4').hide();
                        $('#s5').hide();
                        $('#s6').hide();
                        $('#s7').hide();
                        $('#s8').hide();
                        // $('#l9').html('<b>INTERNAL</b>');
                        // $('#mina').html('<b> Min<br />(A)</b>');
                        // $('#minb').html('<b> Min<br />(B)</b>');

                    }
                    else {
                        $('#s1').show();
                        $('#s2').show();
                        $('#s3').show();
                        $('#s4').show();
                        $('#s5').show();
                        $('#s6').show();
                        $('#s7').show();
                        $('#s8').show();

                        $('#s1').html('<b>DDO</b>');
                        $('#s2').html('<b>OW</b>');
                        $('#s3').html('<b>ACT/PRO</b>');
                        $('#s4').html('<b>PRAC/EXP</b>');
                        $('#s5').html('<b>OBT</b>');
                        $('#s6').html('<b>HCW</b>');
                        $('#s7').html('<b>UT</b>');
                        $('#s8').html('<b>OTHER</b>');
                        $('#l1').hide();
                        $('#l2').hide();
                        $('#l3').hide();
                        $('#l4').hide();
                        $('#l5').hide();
                        $('#l6').hide();
                        $('#l7').hide();
                        $('#l8').hide();
                        // $('#Internal1').html('<b>INTERNAL</b>');
                    }
                }
            });
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
                            fngetStudentCode($('#txtstudent'));
                        }
                    }
                }
            });
            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            });

            $('#txtdate').focus();

            //moti
            var hiddenSection = '<%=Session["Section"]%>';
            var hiddenStudentCode = '<%=Session["StudentCode"]%>';
            var hiddenStandard = '<%=Session["Standard"]%>';
            var hiddenDivision = '<%=Session["Division"]%>';
            var hiddenSemester = '<%=Session["Semester"]%>';
            var hiddenSubject = '<%=Session["Subject"]%>';
            var hiddenIsupdate = '<%= Session["Isupdate"]%>';
            if (hiddenSection != '' && hiddenStudentCode != '' && hiddenStandard != '' && hiddenStandard != '' && hiddenDivision != '' && hiddenSemester != '' && hiddenSubject != '' && hiddenIsupdate != '') {
                debugger;
                $('.header').hide();
                $('.moti143').hide();
                $('#table1').hide();                                
                $('#btnclear').hide();
                $('#btnexit').hide();
                $('#btnSave').show();
                fngetexamid(hiddenSemester, hiddenSubject, hiddenStandard);
                GetStudentDetail(hiddenSection, hiddenSemester, hiddenIsupdate, hiddenStudentCode, hiddenStandard, hiddenDivision);
            }
            //end
        });



        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }

        var hiddenSubjectav  = '<%=Session["Subject"]%>';       
        if (hiddenSubjectav != '') {
            function fngetexamid(hiddenSemester, hiddenSubject, hiddenStandard) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/getexamid",
                    data: "{subject:'" + hiddenSubject + "',std: '" + hiddenStandard + "',sem:'" + hiddenSemester + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            debugger;

                            for (var i = 0; i < msg.d.length; i++) {
                                if (msg.d[i].ClassFor == "8") {
                                    $("#Checkbox1").prop("checked", false);
                                    $("#Checkbox1").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "9") {
                                    $("#Checkbox2").prop("checked", false);
                                    $("#Checkbox2").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "10") {
                                    $("#Checkbox3").prop("checked", false);
                                    $("#Checkbox3").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "11") {
                                    $("#Checkbox4").prop("checked", false);
                                    $("#Checkbox4").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "12") {
                                    $("#Checkbox5").prop("checked", false);
                                    $("#Checkbox5").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "13") {
                                    $("#Checkbox6").prop("checked", false);
                                    $("#Checkbox6").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "14") {
                                    $("#Checkbox7").prop("checked", false);
                                    $("#Checkbox7").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "15") {
                                    $("#Checkbox8").prop("checked", false);
                                    $("#Checkbox8").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "16") {
                                    $("#Checkbox9").prop("checked", false);
                                    $("#Checkbox9").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "17") {
                                    $("#Checkbox10").prop("checked", false);
                                    $("#Checkbox10").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "18") {
                                    $("#Checkbox11").prop("checked", false);
                                    $("#Checkbox11").prop("disabled", "disabled");
                                }
                            }
                        }
                    },
                    //error: function (msg) {
                    //    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    //    });
                    //    return;
                    //}
                });
            }
        }
        else
        {
            function fngetexamid(subject) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/getexamid",
                    data: "{subject:'" + subject + "',std: '" + $('#ddlclass option:selected').val() + "',sem:'" + $('#ddlsemester option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            debugger;

                            for (var i = 0; i < msg.d.length; i++) {
                                if (msg.d[i].ClassFor == "8") {
                                    $("#Checkbox1").prop("checked", false);
                                    $("#Checkbox1").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "9") {
                                    $("#Checkbox2").prop("checked", false);
                                    $("#Checkbox2").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "10") {
                                    $("#Checkbox3").prop("checked", false);
                                    $("#Checkbox3").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "11") {
                                    $("#Checkbox4").prop("checked", false);
                                    $("#Checkbox4").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "12") {
                                    $("#Checkbox5").prop("checked", false);
                                    $("#Checkbox5").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "13") {
                                    $("#Checkbox6").prop("checked", false);
                                    $("#Checkbox6").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "14") {
                                    $("#Checkbox7").prop("checked", false);
                                    $("#Checkbox7").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "15") {
                                    $("#Checkbox8").prop("checked", false);
                                    $("#Checkbox8").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "16") {
                                    $("#Checkbox9").prop("checked", false);
                                    $("#Checkbox9").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "17") {
                                    $("#Checkbox10").prop("checked", false);
                                    $("#Checkbox10").prop("disabled", "disabled");
                                }
                                else if (msg.d[i].ClassFor == "18") {
                                    $("#Checkbox11").prop("checked", false);
                                    $("#Checkbox11").prop("disabled", "disabled");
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
        }


        function fngetStudentCodeOnEnter(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
                                GetSubject();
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
        function fngetStudentCode(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#ddlbatch option:selected').val() + "',std: '" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));


                            //                            $("#ddlclass")[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[5]));
                            //                            GetSubject();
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

        function fngetSubjectCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchidsemester",
                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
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
        var hiddenSubject = '<%=Session["Subject"]%>';
        if (hiddenSubject != '') {
            function GetStudentDetail(hiddenSection, hiddenSemester, hiddenIsupdate, hiddenStudentCode, hiddenStandard, hiddenDivision) {
                $('#wait').show();
                debugger;
                deleteRow('ExamTable');
                deleteRow('additionalmarksentry');                
                var ExamID = "";
                for (var i = 1; i < 12; i++) {
                    var checkbox = $('#Checkbox' + i)[0];
                    if (checkbox.checked == true) {
                        if (ExamID == "") {
                            ExamID = (i + 7);
                        }
                        else {
                            ExamID = ExamID + "," + (i + 7);
                        }
                    }
                }
                var subjectid = '<%=Session["subjectCodeid"]%>';
                $.ajax({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/GetStudentDetails",
                    data: "{BatchCode:'" + hiddenSection + "',SubjectCode:'" + subjectid + "',Semester:" + hiddenSemester + ",Isupdate:" + hiddenIsupdate + ",ExamID:'" + ExamID + "',studentCode:'" + hiddenStudentCode + "',ClassID:'" + hiddenStandard + "',Division:'" + hiddenDivision + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlsubjectCode option:selected').val() > 12) {
                                    if ($('#ddlclass option:selected').text() == 'NINTH' || $('#ddlclass option:selected').text() == "TENTH" || $('#ddlclass option:selected').text() == "NINTH" || $('#ddlclass option:selected').text() == "TENTH") {
                                        $('#ExamTable').hide();
                                        $('#additionalmarksentry').show();
                                        addTableRowAdditional($('#additionalmarksentry'), msg);
                                        $('#wait').hide();
                                    }
                                }

                                else {
                                    if (AddMaxMarks(false)) {


                                        addTableRow($('#ExamTable'), msg);
                                        $('#wait').hide();

                                    }
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#ddlsubjectCode').focus();
                                    $('#wait').hide();
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                                $('#wait').hide();
                            });
                        }
                    },
                    //error: function () {
                    //    $('#btnsubmit').prop('disabled', null);
                    //    $('#wait').hide();
                    //    alert('Error occured load.')
                    //}
                });
            }
        }
        else
        {
            function GetStudentDetail() {
                $('#wait').show();
                debugger;
                deleteRow('ExamTable');
                deleteRow('additionalmarksentry');
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {

                        $('#ddlbatch').focus()
                    });
                    return;
                }
                if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
                    jAlert('Please select class', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                        $('#wait').hide();
                    });
                    return;
                }
                if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") {
                    jAlert('Please select division', 'Information Message', function (r) {
                        $('#wait').hide();
                        $('#ddldivision').focus();
                    });
                    return;
                }
                if ($('#ddlsubjectCode').val() == "0") {
                    jAlert('Please select subject', 'Information Message', function (r) {
                        $('#ddlsubjectCode').focus();
                        $('#wait').hide(); $('#wait').hide();
                    });
                    return;
                }
                var ExamID = "";
                for (var i = 1; i < 12; i++) {
                    var checkbox = $('#Checkbox' + i)[0];
                    if (checkbox.checked == true) {
                        if (ExamID == "") {
                            ExamID = (i + 7);
                        }
                        else {
                            ExamID = ExamID + "," + (i + 7);
                        }
                    }
                }
                if (ExamID == "") {
                    $('#wait').hide();
                    jAlert('Please select exam', 'Information Message', function (r) {
                        $('#btnsubmit').prop('disabled', null);
                        $('#Checkbox1').focus();
                    });
                    return;
                }
                //            $('#btnsubmit').attr('disabled', 'disabled');
                $.ajax({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/GetStudentDetails",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",Isupdate:" + $('input[name=radiobutton]:checked').val() + ",ExamID:'" + ExamID + "',studentCode:'" + $('#txtstudent')[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlsubjectCode option:selected').val() > 12) {
                                    if ($('#ddlclass option:selected').text() == 'NINTH' || $('#ddlclass option:selected').text() == "TENTH" || $('#ddlclass option:selected').text() == "NINTH" || $('#ddlclass option:selected').text() == "TENTH") {
                                        $('#ExamTable').hide();
                                        $('#additionalmarksentry').show();
                                        addTableRowAdditional($('#additionalmarksentry'), msg);
                                        $('#wait').hide();
                                    }
                                }

                                else {
                                    if (AddMaxMarks(false)) {


                                        addTableRow($('#ExamTable'), msg);
                                        $('#wait').hide();

                                    }
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#ddlsubjectCode').focus();
                                    $('#wait').hide();
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                                $('#wait').hide();
                            });
                        }
                    },
                    error: function () {
                        $('#btnsubmit').prop('disabled', null);
                        $('#wait').hide();
                        alert('Error occured load.')
                    }
                });
            }
        }
        var hiddenSubject = '<%=Session["Subject"]%>';
        if (hiddenSubject != '') {
            function AddMaxMarks(Isexists) {
                debugger;
                var ExamID = "";


                for (var i = 1; i < 12; i++) {
                    var checkbox = $('#Checkbox' + i)[0];

                    if (checkbox.checked == true) {


                        if (i != "4" && i != "5" && i != "6" && i != "7" && i != "8") {
                            $('#tdCheckBox' + i).show();
                            $('#tdCheckBox' + i + 'Max').show();
                            if (ExamID == "") {
                                ExamID = (i + 7);
                            }
                            else {
                                ExamID = ExamID + "," + (i + 7);
                            }


                        }

                    }
                    else {
                        $('#tdCheckBox' + i).hide();
                        $('#tdCheckBox' + i + 'Max').hide();
                        $('#totalA').hide();
                        $('#totalA1').hide();
                        $('#totalA2').hide();
                        $('#outofA').hide();
                        $('#outofA1').hide();
                        $('#outofA2').hide();
                        $('#totalAmax').hide();
                        $('#totalA1max').hide();
                        $('#totalA2max').hide();
                        $('#outofAmax').hide();
                        $('#outofA1max').hide();
                        $('#outofA2max').hide();

                    }
                }
                var hiddenSection = '<%=Session["Section"]%>';
                var subjectid = '<%=Session["subjectCodeid"]%>';
                var hiddenStandard = '<%=Session["Standard"]%>';
                var hiddenSemester = '<%=Session["Semester"]%>'; 
                $.ajax
                ({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/GetMaxMarks",
                    data: "{BatchCode:'" + hiddenSection + "',SubjectCode:'" + subjectid + "',Semester:" + hiddenSemester + ",ExamID:'" + ExamID + "',strclass:'" + hiddenStandard + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                Isexists = true;
                                for (var z = 0; z < msg.d.length; z++) {
                                    var exam = parseInt(msg.d[z].Exam) - 7;
                                    $('#tdCheckBox' + exam + 'Max')[0].innerHTML = "(" + msg.d[z].MaxMarks + ")";
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        $('#totalA').show();
                                        $('#totalA1').show();
                                        $('#totalA2').show();
                                        $('#outofA').show();
                                        $('#outofA1').show();
                                        $('#outofA2').show();
                                        $('#totalAmax').show();
                                        $('#totalA1max').show();
                                        $('#totalA2max').show();
                                        $('#outofAmax').show();
                                        $('#outofA1max').show();
                                        $('#outofA2max').show();
                                    }
                                    else {
                                        $('#totalA').hide();
                                        $('#totalA1').hide();
                                        $('#totalA2').hide();
                                        $('#outofA').hide();
                                        $('#outofA1').hide();
                                        $('#outofA2').hide();
                                        $('#totalAmax').hide();
                                        $('#totalA1max').hide();
                                        $('#totalA2max').hide();
                                        $('#outofAmax').hide();
                                        $('#outofA1max').hide();
                                        $('#outofA2max').hide();
                                    }
                                }
                            }
                            else {
                                Isexists = false;
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#ddlsubjectCode').focus();
                                });
                            }
                        }
                        else {
                            Isexists = false;
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                            });
                        }
                    },
                    error: function () {
                        Isexists = false;
                        $('#btnsubmit').prop('disabled', null);
                        alert('Error occured load.')
                    }
                });
                return Isexists;
            }
        }
        else
        {
            function AddMaxMarks(Isexists) {
                debugger;
                var ExamID = "";


                for (var i = 1; i < 12; i++) {
                    var checkbox = $('#Checkbox' + i)[0];

                    if (checkbox.checked == true) {


                        if (i != "4" && i != "5" && i != "6" && i != "7" && i != "8") {
                            $('#tdCheckBox' + i).show();
                            $('#tdCheckBox' + i + 'Max').show();
                            if (ExamID == "") {
                                ExamID = (i + 7);
                            }
                            else {
                                ExamID = ExamID + "," + (i + 7);
                            }


                        }

                    }
                    else {
                        $('#tdCheckBox' + i).hide();
                        $('#tdCheckBox' + i + 'Max').hide();
                        $('#totalA').hide();
                        $('#totalA1').hide();
                        $('#totalA2').hide();
                        $('#outofA').hide();
                        $('#outofA1').hide();
                        $('#outofA2').hide();
                        $('#totalAmax').hide();
                        $('#totalA1max').hide();
                        $('#totalA2max').hide();
                        $('#outofAmax').hide();
                        $('#outofA1max').hide();
                        $('#outofA2max').hide();

                    }
                }
                $.ajax
                ({
                    type: "POST",
                    url: "SecoundaryMarksEntryForX.aspx/GetMaxMarks",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",ExamID:'" + ExamID + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                Isexists = true;
                                for (var z = 0; z < msg.d.length; z++) {
                                    var exam = parseInt(msg.d[z].Exam) - 7;
                                    $('#tdCheckBox' + exam + 'Max')[0].innerHTML = "(" + msg.d[z].MaxMarks + ")";
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        $('#totalA').show();
                                        $('#totalA1').show();
                                        $('#totalA2').show();
                                        $('#outofA').show();
                                        $('#outofA1').show();
                                        $('#outofA2').show();
                                        $('#totalAmax').show();
                                        $('#totalA1max').show();
                                        $('#totalA2max').show();
                                        $('#outofAmax').show();
                                        $('#outofA1max').show();
                                        $('#outofA2max').show();
                                    }
                                    else {
                                        $('#totalA').hide();
                                        $('#totalA1').hide();
                                        $('#totalA2').hide();
                                        $('#outofA').hide();
                                        $('#outofA1').hide();
                                        $('#outofA2').hide();
                                        $('#totalAmax').hide();
                                        $('#totalA1max').hide();
                                        $('#totalA2max').hide();
                                        $('#outofAmax').hide();
                                        $('#outofA1max').hide();
                                        $('#outofA2max').hide();
                                    }
                                }
                            }
                            else {
                                Isexists = false;
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#ddlsubjectCode').focus();
                                });
                            }
                        }
                        else {
                            Isexists = false;
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                            });
                        }
                    },
                    error: function () {
                        Isexists = false;
                        $('#btnsubmit').prop('disabled', null);
                        alert('Error occured load.')
                    }
                });
                return Isexists;
            }
        }






        function addTableRowAdditional(jQtable, msg) {
            debugger;
            var Access = '<%= Session["Access"] %>';
            jQtable.each(function () {
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length;
                for (var z = 0; z < msg.d.length; z++) {
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:30%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            default: if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<td style='width:8%;'align='center' >";
                                    if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2") {
                                        tds += "<input id='txtCheckboxadditional_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                    }
                                    else {
                                        tds += "<input id='txtCheckboxadditional_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' value='NAA' disabled='disabled' readonly/></td>";
                                    }
                                }
                                else {
                                    var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), 16);
                                    if (marks != "") {
                                        tds += "<td style='width:5%;'align='left' >";

                                        if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2") {
                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                        }
                                        else {
                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='NAA' disabled='disabled' readonly/></td>";
                                        }
                                    }
                                }




                                break;

                        }

                    }
                    tds += '</tr>';
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else
                        $(this).append(tds);
                }
            });
            $('#additionalmarksentry input:text').each(function (index) {
                debugger;
                var textbox = $(this)[0];
                fnkeydown1(textbox);
                Funmoti1(textbox);
            });
        }

        var hiddenSection = '<%=Session["Section"]%>';
        var hiddenStudentCode = '<%=Session["StudentCode"]%>';
        var hiddenStandard = '<%=Session["Standard"]%>';
        var hiddenDivision = '<%=Session["Division"]%>';
        var hiddenSemester = '<%=Session["Semester"]%>';        
        var hiddenIsupdate = '<%= Session["Isupdate"]%>';
        var hiddenSubject = '<%=Session["Subject"]%>';
        if (hiddenSubject != '') {
            function addTableRow(jQtable, msg) {
                debugger;
                var Access = '<%= Session["Access"] %>';
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length;
                    for (var z = 0; z < msg.d.length; z++) {
                        var tds;
                        if (((z + 1) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                        for (var i = 0; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:30%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 11:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotalA" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].num + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                case 12:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].UniformFee + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                case 16:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotalB" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].Phone + "'/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 17:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].BalanceFee + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                case 18:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotalC" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].Total1 + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                case 19:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].UniformFee2 + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                default:
                                    if (i != 4 && i != 5 && i != 6 && i != 7 && i != 8) {
                                        if (i < 13) {
                                            if ($('#Checkbox' + (i - 2))[0].checked == true) {
                                                if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML != "(NAA)" && $('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML != "") {
                                                    if (hiddenIsupdate == "1") {
                                                        tds += "<td style='width:8%;'align='center' >";
                                                        if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML.toLowerCase() == "(naa)" && $('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML.toLowerCase() == "")
                                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text' style='width:45px;'class='form-control input-sm' maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                        else
                                                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                                                //tds += "<input name='ddo' id='txtCheckbox"+(i-2)+"_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+(i+5)+ "' type='text'     style='width:35px;' maxlength='2'/></td>";    
                                                                if (hiddenSemester == "1" || hiddenSemester == "2") {
                                                                    if (i > 10)
                                                                        tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                    else {
                                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, hiddenDivision, (i + 5), hiddenIsupdate);
                                                                        tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' value='" + marks + "' /></td>";
                                                                    }
                                                                }
                                                                else {
                                                                    tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                }

                                                            }
                                                            else
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text' class='form-control input-sm'  style='width:45px;' maxlength='3'  /></td>";

                                                    }
                                                    else {
                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, hiddenDivision, (i + 5));
                                                        if (marks != "") {
                                                            tds += "<td style='width:5%;'align='left' >";

                                                            if (marks.toLowerCase() == "naa")
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "' /></td>";
                                                            else {
                                                                if (i > 10)
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() == "naa")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";


                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() == "0")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";

                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && hiddenIsupdate == 2 && hiddenSemester == "3")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && hiddenIsupdate == 2 && hiddenSemester == "1")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";



                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && hiddenIsupdate == 2 && hiddenSemester == "4")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && hiddenIsupdate == 2 && hiddenSemester == "2")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";

                                                            }
                                                        }
                                                        else {
                                                            $('#tdCheckBox' + (i - 2)).hide();
                                                            $('#tdCheckBox' + (i - 2) + 'Max').hide();
                                                            $('#Checkbox' + (i - 2))[0].checked = false;
                                                        }
                                                    }
                                                }
                                                else {
                                                    tds += "<td style='width:5%;'align='left' >";
                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                }
                                            }

                                            else {
                                            }
                                        }
                                        else {
                                            if ($('#Checkbox' + (i - 4))[0].checked == true) {
                                                if ($('#tdCheckBox' + (i - 4) + 'Max')[0].innerHTML != "(NAA)") {
                                                    if (hiddenIsupdate == "1") {
                                                        tds += "<td style='width:8%;'align='center' >";
                                                        if ($('#tdCheckBox' + (i - 4) + 'Max')[0].innerHTML.toLowerCase() == "(naa)")
                                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text' style='width:45px;'class='form-control input-sm' maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                        else
                                                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                                                //tds += "<input name='ddo' id='txtCheckbox"+(i)+"_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+(i+5)+ "' type='text'     style='width:35px;' maxlength='2'/></td>";    
                                                                if (hiddenSemester == "1" || hiddenSemester == "2") {
                                                                    if (i > 10)
                                                                        tds += "<input id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                    else {
                                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, hiddenDivision, (i + 3), hiddenIsupdate);
                                                                        tds += "<input id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' value='" + marks + "' /></td>";
                                                                    }
                                                                }
                                                                else {
                                                                    tds += "<input id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                }

                                                            }
                                                            else
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text' class='form-control input-sm'  style='width:45px;' maxlength='3'  /></td>";

                                                    }
                                                    else {
                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, hiddenDivision, (i + 3));
                                                        if (marks != "") {
                                                            tds += "<td style='width:5%;'align='left' >";

                                                            if (marks.toLowerCase() == "naa")
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "' /></td>";
                                                            else {
                                                                if (i > 10)
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() == "naa")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "naa")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";

                                                            }
                                                        }
                                                        else {
                                                            $('#tdCheckBox' + (i - 4)).hide();
                                                            $('#tdCheckBox' + (i - 4) + 'Max').hide();
                                                            $('#Checkbox' + (i - 4))[0].checked = false;
                                                        }
                                                    }
                                                }
                                                else {
                                                    tds += "<td style='width:5%;'align='left' >";
                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                }
                                            }

                                            else {
                                            }
                                        }
                                        break;
                                    }
                            }
                        }
                        tds += '</tr>';
                        if ($('tbody', this).length > 0) {
                            $('tbody', this).append(tds);
                        }
                        else
                            $(this).append(tds);
                    }
                });
                $('#ExamTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                    fnkeydown(textbox);
                    Funmoti(textbox);
                });
            }
        }
        else {
            function addTableRow(jQtable, msg) {
                debugger;
                var Access = '<%= Session["Access"] %>';
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length;
                    for (var z = 0; z < msg.d.length; z++) {
                        var tds;
                        if (((z + 1) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                        for (var i = 0; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:30%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 11:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotalA" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].num + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 12:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].UniformFee + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 16:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotalB" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].Phone + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 17:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].BalanceFee + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 18:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotalC" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].Total1 + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 19:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='inputText'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].UniformFee2 + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                default:
                                    if (i != 4 && i != 5 && i != 6 && i != 7 && i != 8) {
                                        if (i < 13) {
                                            if ($('#Checkbox' + (i - 2))[0].checked == true) {
                                                if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML != "(NAA)" && $('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML != "") {
                                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                                        tds += "<td style='width:8%;'align='center' >";
                                                        if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML.toLowerCase() == "(naa)" && $('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML.toLowerCase() == "")
                                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text' style='width:45px;'class='form-control input-sm' maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                        else
                                                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                                                //tds += "<input name='ddo' id='txtCheckbox"+(i-2)+"_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+(i+5)+ "' type='text'     style='width:35px;' maxlength='2'/></td>";    
                                                                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2") {
                                                                    if (i > 10)
                                                                        tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                    else {
                                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), (i + 5), $('input[name=radiobutton]:checked').val());
                                                                        tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' value='" + marks + "' disabled='disabled' readonly/></td>";
                                                                    }
                                                                }
                                                                else {
                                                                    tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                }

                                                            }
                                                            else
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text' class='form-control input-sm'  style='width:45px;' maxlength='3'  disabled='disabled'/></td>";

                                                    }
                                                    else {
                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), (i + 5));
                                                        if (marks != "") {
                                                            tds += "<td style='width:5%;'align='left' >";

                                                            if (marks.toLowerCase() == "naa")
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "' disabled='disabled'/></td>";
                                                            else {
                                                                if (i > 10)
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() == "naa")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'disabled='disabled'/></td>";


                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() == "0")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";

                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && $('input[name=radiobutton]:checked').val() == 2 && $('#ddlsemester option:selected').val() == "3")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && $('input[name=radiobutton]:checked').val() == 2 && $('#ddlsemester option:selected').val() == "1")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'disabled='disabled'/></td>";



                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && $('input[name=radiobutton]:checked').val() == 2 && $('#ddlsemester option:selected').val() == "4")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "0" && $('input[name=radiobutton]:checked').val() == 2 && $('#ddlsemester option:selected').val() == "2")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'disabled='disabled'/></td>";

                                                            }
                                                        }
                                                        else {
                                                            $('#tdCheckBox' + (i - 2)).hide();
                                                            $('#tdCheckBox' + (i - 2) + 'Max').hide();
                                                            $('#Checkbox' + (i - 2))[0].checked = false;
                                                        }
                                                    }
                                                }
                                                else {
                                                    tds += "<td style='width:5%;'align='left' >";
                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                }
                                            }

                                            else {
                                            }
                                        }
                                        else {
                                            if ($('#Checkbox' + (i - 4))[0].checked == true) {
                                                if ($('#tdCheckBox' + (i - 4) + 'Max')[0].innerHTML != "(NAA)") {
                                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                                        tds += "<td style='width:8%;'align='center' >";
                                                        if ($('#tdCheckBox' + (i - 4) + 'Max')[0].innerHTML.toLowerCase() == "(naa)")
                                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text' style='width:45px;'class='form-control input-sm' maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                        else
                                                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                                                //tds += "<input name='ddo' id='txtCheckbox"+(i)+"_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+(i+5)+ "' type='text'     style='width:35px;' maxlength='2'/></td>";    
                                                                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2") {
                                                                    if (i > 10)
                                                                        tds += "<input id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                    else {
                                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), (i + 3), $('input[name=radiobutton]:checked').val());
                                                                        tds += "<input id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' value='" + marks + "' disabled='disabled' readonly/></td>";
                                                                    }
                                                                }
                                                                else {
                                                                    tds += "<input id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='3' /></td>";
                                                                }

                                                            }
                                                            else
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text' class='form-control input-sm'  style='width:45px;' maxlength='3'  disabled='disabled'/></td>";

                                                    }
                                                    else {
                                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), (i + 3));
                                                        if (marks != "") {
                                                            tds += "<td style='width:5%;'align='left' >";

                                                            if (marks.toLowerCase() == "naa")
                                                                tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "' disabled='disabled'/></td>";
                                                            else {
                                                                if (i > 10)
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() == "naa")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'disabled='disabled'/></td>";
                                                                if (i <= 10 && marks.toLowerCase() != "naa" && marks.toLowerCase() != "naa")
                                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 3) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' value='" + marks + "'/></td>";

                                                            }
                                                        }
                                                        else {
                                                            $('#tdCheckBox' + (i - 4)).hide();
                                                            $('#tdCheckBox' + (i - 4) + 'Max').hide();
                                                            $('#Checkbox' + (i - 4))[0].checked = false;
                                                        }
                                                    }
                                                }
                                                else {
                                                    tds += "<td style='width:5%;'align='left' >";
                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 4) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' class='form-control input-sm' style='width:45px;'  maxlength='3' disabled='disabled' value='NAA'/></td>";
                                                }
                                            }

                                            else {
                                            }
                                        }
                                        break;
                                    }
                            }
                        }
                        tds += '</tr>';
                        if ($('tbody', this).length > 0) {
                            $('tbody', this).append(tds);
                        }
                        else
                            $(this).append(tds);
                    }
                });
                $('#ExamTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                    fnkeydown(textbox);
                    Funmoti(textbox);
                });
            }
        }
        function CountTotal(splitValue) {
            debugger;
            var TotalA = 0, TotalB = 0, TotalC = 0;

            //            TotalC = parseInt($('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == "" ? "0" : $('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == "NA" ? "0" : $('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val()) +
            //                    parseInt($('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == "" ? "0" : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == "NA" ? "0" : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val()) +
            //                    parseInt($('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == "" ? "0" : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == "NA" ? "0" : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val()) +
            //                    parseInt($('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == "" ? "0" : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == "NA" ? "0" : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val()) +
            //                    parseInt($('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == "" ? "0" : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == "NA" ? "0" : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val()) +
            //                    parseInt($('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == "" ? "0" : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == "NA" ? "0" : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val()) +
            //                    parseInt($('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == "" ? "0" : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == "NA" ? "0" : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val()) +
            //                    parseInt($('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val() == "" ? "0" : $('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val() == "NA" ? "0" : $('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val()) +
            //                    parseInt($('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val() == "" ? "0" : $('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val() == "NA" ? "0" : $('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val()) +
            //                    parseInt($('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val() == "" ? "0" : $('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val() == "NA" ? "0" : $('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val()) +
            //                    parseInt($('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val() == "" ? "0" : $('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val() == "NA" ? "0" : $('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val());

            TotalA = parseInt($('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == "" ? "0" : $('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == "NAA" ? "0" : $('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == undefined ? "0" : $('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val()) +
                    parseInt($('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == "" ? "0" : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == "NAA" ? "0" : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == undefined ? "0" : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val()) +
                    parseInt($('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == "" ? "0" : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == "NAA" ? "0" : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == undefined ? "0" : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val()) +
                    parseInt($('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == "" ? "0" : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == "NAA" ? "0" : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == undefined ? "0" : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val()) +
                    parseInt($('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == "" ? "0" : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == "NAA" ? "0" : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == undefined ? "0" : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val()) +
                    parseInt($('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == "" ? "0" : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == "NAA" ? "0" : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == undefined ? "0" : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val()) +
                    parseInt($('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == "" ? "0" : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == "NAA" ? "0" : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == undefined ? "0" : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val()) +
                    parseInt($('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val() == "" ? "0" : $('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val() == "NAA" ? "0" : $('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val() == undefined ? "0" : $('#txtCheckbox8_' + splitValue[1] + '_' + splitValue[2] + '_15').val());

            TotalB = parseInt($('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val() == "" ? "0" : $('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val() == "NAA" ? "0" : isNaN($('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val()) ? 0 : $('#txtCheckbox9_' + splitValue[1] + '_' + splitValue[2] + '_16').val()) +
                    parseInt($('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val() == "" ? "0" : $('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val() == "NAA" ? "0" : isNaN($('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val()) ? 0 : $('#txtCheckbox10_' + splitValue[1] + '_' + splitValue[2] + '_17').val()) +
                    parseInt($('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val() == "" ? "0" : $('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val() == "NAA" ? "0" : isNaN($('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val()) ? 0 : $('#txtCheckbox11_' + splitValue[1] + '_' + splitValue[2] + '_18').val());



            if (isNaN(TotalA)) {
                TotalA = 0;
            }
            if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                $('#txttotalA' + splitValue[1] + '_' + splitValue[2])[0].value = parseInt(TotalA);
            }
            if (isNaN(TotalB)) {
                TotalB = 0;

            }
            if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                $('#txttotalB' + splitValue[1] + '_' + splitValue[2])[0].value = parseInt(TotalB);
            }
            TotalC = TotalA + TotalB;
            if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                $('#txttotalC' + splitValue[1] + '_' + splitValue[2])[0].value = parseInt(TotalC);
            }
        }
        var hiddenSection = '<%=Session["Section"]%>';        
        var hiddenStandard = '<%=Session["Standard"]%>';        
        var hiddenSemester = '<%=Session["Semester"]%>';
        var hiddenIsupdate = '<%= Session["Isupdate"]%>';
        var hiddenSubject = '<%=Session["Subject"]%>'; 
        var hiddensubjectCodeid = '<%= Session["subjectCodeid"]%>';
        if (hiddenSubject != '') {
            function fngetObtainedMarks(studentcode, rollnumber, division, exam) {
                debugger;
                var Marks = "0";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + hiddensubjectCodeid + "',studentcode:" + studentcode + ",RollNumber:" + rollnumber + ",Exam:" + exam + ",Semester:" + hiddenSemester + ",BatchCode:'" + hiddenSection + "',strclass:'" + hiddenStandard + "',Division:'" + division + "',isupdate:'" + hiddenIsupdate + "'}",
                    url: "SecoundaryMarksEntryForX.aspx/GetMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        debugger;
                        Marks = msg.d;
                    },
                    error: function (msg) {
                        alert(msg.d);
                    }
                });
                return Marks;
            }
        }
        else {
            function fngetObtainedMarks(studentcode, rollnumber, division, exam) {
                debugger;
                var Marks = "0";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',studentcode:" + studentcode + ",RollNumber:" + rollnumber + ",Exam:" + exam + ",Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',Division:'" + division + "',isupdate:'" + $('input[name=radiobutton]:checked').val() + "'}",
                    url: "SecoundaryMarksEntryForX.aspx/GetMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        debugger;
                        Marks = msg.d;
                    },
                    error: function (msg) {
                        alert(msg.d);
                    }
                });
                return Marks;
            }
        }
        function deleteRow(tableID) {
            for (var i = 1; i < 12; i++) {
                $('#tdCheckBox' + i + 'Max')[0].innerHTML = "";
            }
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (i = 2; i < rowCount; i++) {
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
            $('#hiddenBatchID')[0].value = "";
            //            $('#Checkbox12').prop('checked', false);
            $('#ddldivision').val("0");
            $('#tdCheckBox11Max')[0].innerHtml = "";
            $('#ddlsubjectCode').val("0");
            fngetbatchcodesexam("3");
            $('#btnsubmit').prop('disabled', null);
            $('#table1 input:text,checkbox').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            //            for (var i = 1; i < 12; i++) {
            //                $('#Checkbox' + i).prop('checked', null);
            //            }
            $('#txtbatchfor')[0].innerHTML = "";
            $('#ddlsemester').val("3");
            $('#txtname')[0].innerHTML = "";
            $('#txtstudent')[0].value = "YYY";
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            deleteRow('ExamTable');
            deleteRow('additionalmarksentry');
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#ddlsemester').val("3");
                fngetbatchcodes("3");
                if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') && $('#Checkbox8').prop('checked') && $('#Checkbox9').prop('checked') && $('#Checkbox10').prop('checked') && $('#Checkbox11').prop('checked') == true) {
                    $('#totalA').show();
                    $('#totalA1').show();
                    $('#totalA2').show();
                    $('#outofA').show();
                    $('#outofA1').show();
                    $('#outofA2').show();
                    $('#totalAmax').show();
                    $('#totalA1max').show();
                    $('#totalA2max').show();
                    $('#outofAmax').show();
                    $('#outofA1max').show();
                    $('#outofA2max').show();
                }

            }
            else {
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }
            for (i = 1; i < 12; i++) {
//                $('#tdCheckBox' + i).show();
//                $('#tdCheckBox' + 1 + 'Max').show();
            }
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').focus();
        }
        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if ((key >= 96 && key <= 105) || (key >= 48 && key <= 57) || (key == 9) || (key == 65) || (key == 78)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if (key == 13) {
                    debugger;
                    if (onblurcheckvalue(control)) {
                        var splitValue = control.id.split('_');
                        if (control.value != "") {
                            CountTotal(splitValue);
                            fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                        }
                    }
                    else
                        return false;
                }
            });
        }




        function fnkeydown1(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;

                if (key == 13) {

                    var splitValue = control.id.split('_');
                    if (control.value != "") {
                        // CountTotal(splitValue);
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                    }
                }

            });
        }
        function keypress(control) {
            debugger;
            $(control).bind('keyup', function (e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "")
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                }
            });
        }
        //moti
        function Funmoti1(control) {
            debugger;
            $(control).on('change', function (e) {
                var splitValue = control.id.split('_');
                if (control.value != "") {
                    // CountTotal(splitValue);
                    fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                }
            });
        }
        function Funmoti(control) {
            debugger;
            $(control).on('change', function (e) {
                if (onblurcheckvalue(control)) {
                    debugger;
                    var splitValue = control.id.split('_');
                    if (control.value != "")
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                }
            });
        }
        //end
        $.fn.focusNextInputField = function () {
            debugger;
            return this.each(function () {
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

        var hiddenSubject = '<%=Session["Subject"]%>';
        var hiddensubjectCodeid = '<%=Session["subjectCodeid"]%>';
        var hiddenIsupdate = '<%=Session["Isupdate"]%>';
        var hiddenDivision = '<%=Session["Division"]%>';
        if (hiddenSubject != '' && hiddensubjectCodeid != '') {
            function fninsertmarks(studentcode, RollNumber, Exam, Marks, control) {
                debugger;
                $('#wait').show();
                var ListDetails = [
                hiddenSection,
                studentcode,
                RollNumber,
                Exam,
                hiddenSemester,
                hiddensubjectCodeid,
                Marks, 0, hiddenIsupdate,
                    hiddenStandard, hiddenDivision];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax
                ({
                    type: "POST",
                    data: jsonText,
                    url: "SecoundaryMarksEntryForX.aspx/InsertupdateMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d == "-2") {
                                        $('#' + control.id).focusNextInputField();
                                    }
                                    if (msg.d == "-3") {
                                        jAlert('Course master not created for selected Section.', 'Information Message', function (r) {
                                            $(control).focus();
                                        });
                                    }
                                    else {
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "1":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffffcc");
                                                $('#wait').hide();
                                                break;
                                            case "2":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffffcc");
                                                $('#wait').hide();
                                                break;
                                            default:
                                                jAlert('Mark details  not updated.', 'Information Message', function (r) {
                                                    $('#wait').hide();
                                                });
                                                break;
                                        }
                                    }
                                }
                                else {
                                    jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                    $('#wait').hide();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                                $('#wait').hide();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        $('#wait').hide();
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
        }
        else
        {
            function fninsertmarks(studentcode, RollNumber, Exam, Marks, control) {
                debugger;
                if ($('#ddlsubjectCode').val() == "") {
                    jAlert('Please enter subject code', 'Information Message', function (r) {
                        $('#ddlsubjectCode').focus();
                    });
                    return;
                }
                var ListDetails = [
                $('#ddlbatch option:selected').val(),
                studentcode,
                RollNumber,
                Exam,
                $('#ddlsemester option:selected').val(),
                $('#ddlsubjectCode option:selected').val(),
                Marks, 0, $('input[name=radiobutton]:checked').val(),
                    $('#ddlclass option:selected').val(), $('#ddldivision option:selected').text()];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax
                ({
                    type: "POST",
                    data: jsonText,
                    url: "SecoundaryMarksEntryForX.aspx/InsertupdateMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d == "-2") {
                                        $('#' + control.id).focusNextInputField();
                                    }
                                    if (msg.d == "-3") {
                                        jAlert('Course master not created for selected Section.', 'Information Message', function (r) {
                                            $(control).focus();
                                        });
                                    }
                                    else {
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "1":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffffcc");
                                                break;
                                            case "2":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffffcc");
                                                break;
                                            default:
                                                jAlert('Mark details  not updated.', 'Information Message', function (r) {
                                                });
                                                break;
                                        }
                                    }
                                }
                                else {
                                    jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
        }
        function funcheckall(control) {
            for (var i = 1; i < 12; i++) {

                var checkbox = $('#Checkbox' + i)[0];
                if (checkbox != null) {
                    if (control.checked == true)
                        checkbox.checked = true;
                    else
                        checkbox.checked = false;
                }
            }
        }
        function fnClearsubjectocde() {
            $('#ddlsubjectCode').val("0");
            //            $('#hiddenSubjectCode')[0].value = "";
            GetSubject();
            if ($('#ddlbatch option:selected').val() != "0")
                $('#ddlsubjectCode').focus();
            else
                $('#ddlbatch').focus()
        }
        function onblurcheckvalue(fld) {
            debugger;
            //            fld.className = 'normalfld';
            var IsCorrect = true;
            if (fld.value == "a" || fld.value == "A")
                fld.value = "A";
            else if (fld.value == "b" || fld.value == "B")
                fld.value = "B";
            else if (fld.value == "c" || fld.value == "C")
                fld.value = "C";
            else if (fld.value == "d" || fld.value == "D")
                fld.value = "D";
            else if (fld.value == "e" || fld.value == "E")
                fld.value = "E";
            else if (fld.value == "a+" || fld.value == "A+")
                fld.value = "A+";
            else if (fld.value == "b+" || fld.value == "B+")
                fld.value = "B+";
            else if (fld.value == "c+" || fld.value == "C+")
                fld.value = "C+";
            else if (fld.value == "d+" || fld.value == "D+")
                fld.value = "D+";
            else if (fld.value == "e+" || fld.value == "E+")
                fld.value = "E+";
            else if (fld.value.toLowerCase().indexOf('naa') != -1)
                fld.value = "NAA";
            else if (fld.value.toLowerCase().indexOf('n') != -1)
                fld.value = "N";

            if (fld.value != "A" && fld.value != "NAA" && fld.value != "" && fld.value != "B" && fld.value != "C" && fld.value != "D" &&
              fld.value != "E" && fld.value != "A+" && fld.value != "B+" && fld.value != "C+" && fld.value != "D+" && fld.value != "E+") {
                debugger;
                var splitValue = fld.id.split('_');
                var MaxMarks = fnGetMaxMarks(splitValue[3]);
                if (parseInt(MaxMarks) < parseInt(fld.value)) {
                    jAlert('&emsp;&emsp;Please check marks,\n its exceed than max marks.', 'Information Message', function (r) {
                        IsCorrect = false;
                        fld.value = "";
                        fld.focus();
                    });
                    return;
                }
            }
            return IsCorrect;

        }




        //        function onblurcheckvalue(fld) {
        //            debugger;
        //            //            fld.className = 'normalfld';
        //            var IsCorrect = true;
        //            if (fld.value == "a" || fld.value == "A")
        //                fld.value = "A";
        //            else if (fld.value == "b" || fld.value == "B")
        //                fld.value = "B";
        //            else if (fld.value == "c" || fld.value == "C")
        //                fld.value = "C";
        //            else if (fld.value == "d" || fld.value == "D")
        //                fld.value = "D";
        //            else if (fld.value == "e" || fld.value == "E")
        //                fld.value = "E";
        //            else if (fld.value == "a+" || fld.value == "A+")
        //                fld.value = "A+";
        //            else if (fld.value == "b+" || fld.value == "B+")
        //                fld.value = "B+";
        //            else if (fld.value == "c+" || fld.value == "C+")
        //                fld.value = "C+";
        //            else if (fld.value == "d+" || fld.value == "D+")
        //                fld.value = "D+";
        //            else if (fld.value == "e+" || fld.value == "E+")
        //                fld.value = "E+";
        //            else if (fld.value.toLowerCase().indexOf('na') != -1)
        //                fld.value = "NA";
        //            else if (fld.value.toLowerCase().indexOf('n') != -1)
        //                fld.value = "N";

        //            if (fld.value != "A" && fld.value != "NA" && fld.value != "" && fld.value != "B" && fld.value != "C" && fld.value != "D" &&
        //              fld.value != "E" && fld.value != "A+" && fld.value != "B+" && fld.value != "C+" && fld.value != "D+" && fld.value != "E+") {
        //                debugger;
        //                var splitValue = fld.id.split('_');
        //                var MaxMarks = fnGetMaxMarks(splitValue[3]);
        //                if (parseInt(MaxMarks) < parseInt(fld.value)) {
        //                    jAlert('&emsp;&emsp;Please check marks,\n its exceed than max marks.', 'Information Message', function (r) {
        //                        IsCorrect = false;
        //                        fld.value = "";
        //                        fld.focus();
        //                    });
        //                    return;
        //                }
        //            }
        //            return IsCorrect;
        //            if($('#ddlsubjectCode option:selected').val() > 12)
        //			
        //			{
        //			if ($('#ddlclass option:selected').text() == 'NINTH' || $('#ddlclass option:selected').text() == "TENTH" || $('#ddlclass option:selected').text() == "NINTH" || $('#ddlclass option:selected').text() == "TENTH") {

        //			    if (fld.value == "A" && fld.value != "NA" && fld.value != "" && fld.value == "B" && fld.value != "C" && fld.value == "D" &&
        //			fld.value == "E" && fld.value == "A+" && fld.value == "B+" && fld.value == "C+" && fld.value == "D+" && fld.value == "E+") {
        //			    }
        //			
        //			}
        //			
        //			}

        //        }
        var hiddenSubjectav  = '<%=Session["Subject"]%>';
        var hiddenSection = '<%=Session["Section"]%>';        
        var hiddenStandard = '<%=Session["Standard"]%>';        
        var hiddenSemester = '<%=Session["Semester"]%>';  
        var hiddenSubjectav = '<%= Session["subjectCodeid"]%>';
        if (hiddenSubjectav != '') {
            function fnGetMaxMarks(exam) {
                debugger;
                var MaxMarks = "";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + hiddenSubjectav + "',Exam:" + exam + ",Semester:" + hiddenSemester + ",BatchCode:'" + hiddenSection + "',strclass:'" + hiddenStandard + "'}",
                    url: "SecoundaryMarksEntryForX.aspx/GetMaxMarksone",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        debugger;
                        MaxMarks = msg.d;
                    },
                    error: function (msg) {
                        alert(msg.d);
                    }
                });
                return MaxMarks;
            }
        }
        else
        {
            function fnGetMaxMarks(exam) {
                debugger;
                var MaxMarks = "";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + $('#ddlsubjectCode option:selected').text() + "',Exam:" + exam + ",Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                    url: "SecoundaryMarksEntryForX.aspx/GetMaxMarksone",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        debugger;
                        MaxMarks = msg.d;
                    },
                    error: function (msg) {
                        alert(msg.d);
                    }
                });
                return MaxMarks;
            }
        }
        function ClearForm() {
            //            $('#hiddenSubjectCode')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            deleteRow('ExamTable');
            $('#ddlsubjectCode').val("0")
            //            for (var i = 1; i < 11; i++) {
            //                $('#tdCheckBox' + i).show();
            //                $('#tdCheckBox' + 1 + 'Max').show();
            //            }
            //            for (var i = 1; i < 12; i++) {
            //                $('#Checkbox' + i).prop('checked', null);
            //            }
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).option[0] = new option("select", "0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddlsubjectCode').focus();
        }
        function GetSubject() {
            $.ajax
		({
		    type: "POST",
		    url: "SecoundaryMarksEntryForX.aspx/GetSubjectType",
		    data: "{Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
		            });
		        }
		        else {
		            jAlert('Please Create Course Master.', 'Information Message', function (r) {
		                $('#ddlsubjectCode').focus();
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
        }
             
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination >> Secondary Marks </span>


        <div class="header" style="padding-left: 0%;">
        <table style="font-size: 16px;" align="center">
            <tr>
            <%--     <td id="Td3"--%> <%--style="display: none;"--%>
                 <%--<a href="kindergardenmarksentry.aspx">
                        <input type="radio" value="4" id="Radio1" class="inputRadio" 
                            name="menu" onclick="window.open('kindergardenmarksentry.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
                </td>---%>
                <td id="Td1" >
                    <a href="PrePrimaryMarksEntry.aspx">
                        <input type="radio" value="1" id="Radio2" class="inputRadio" 
                            name="menu" onclick="window.open('PrePrimaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="Td2" <%--style="display: none;"--%>>
                    <a href="PrimaryMarksEntry.aspx">
                        <input type="radio" value="2" id="Radio3" class="inputRadio" name="menu" onclick="window.open('PrimaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="Td4" <%--style="display: none;"--%>>
                    <a href="SecoundaryMarksEntry.aspx">
                        <input type="radio" value="3" id="Radio4" class="inputRadio" checked="checked" name="menu" onclick="window.open('SecoundaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
                </td>
                <td id="g20" style="display: none;">
                    <a href="JuniorCollegeMarksEntry.aspx">
                        <input type="radio"  value="5" id="Radio5" class="inputRadio" name="menu"
                            onclick="window.open('JuniorCollegeMarksEntry.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>
                </td>
            </tr>
        </table>
    </div>


          <div class="header" style="    background: darkcyan;padding-left: 46%;">
        <table style="font-size: 16px;">
            <tr id="tr1">
                
             
              <td id="Td3" >
                 <a  href="SecoundaryMarksEntry.aspx" > <input type="radio"  value="9" id="Radio1"    class="inputRadio"
                   onclick="window.open('SecoundaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;V-X</a>&nbsp;&nbsp;
            </td>
            <td id="Td5">
                <a  href="SecoundaryMarksEntryForX.aspx"><input type="radio" checked="checked" value="3" id="Radio6" class="inputRadio" 
             onclick="window.open('SecoundaryMarksEntryForX.aspx','_self');" />&nbsp;&nbsp;X-PRELIMINARY</a>&nbsp;&nbsp;
            </td>
       
            </tr>
        </table>
    </div>


    <div class="header" style="background-color: #D6E5F5; padding-left: 0%; color: #050D14;">
    <center>
        <input type="radio" value="1" id="rbtnew" class="inputRadio"  checked="checked" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio"  onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION&nbsp;
                </center>
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 10%;">
                    Date&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 135px" />
                </td>

                  <td class="col-sm-2" align="right" style=" width: 13%;">
                    Standard&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <select id="ddlclass" style="width: 135px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
               
            </tr>
            <tr style="display: none;">
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
              
                <td class="col-sm-2" align="right" style="width: 10%;">
                    Division&nbsp;
                </td>
                <td colspan="1"  style="width: 15%;">
                    <select id="ddldivision" style="width: 180px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                <td class="col-sm-2" align="right" style="width: 13%;">
                    Student For&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 180px" value="YYY" />
                </td>

            </tr>
            <tr>
                
                <td class="Label" id="txtname" colspan="2" style="display:none;">
                </td>
            <%--</tr>
            <tr>--%>


            

 <td class="col-sm-2" align="right" style="width: 13%;">
                    Semester&nbsp;
                </td>
                <td colspan="1">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 180px;" onchange="fnClearsubjectocde();">
                   <%--     <option value="3">First Unit Test</option>
                        <option value="1">First Term</option>--%>
                        <option value="4">First Preliminary</option>
                        <option value="2">Second Preliminary</option>
                    </select>
                </td>

                 

                <td class="col-sm-2" align="right" style="width: 15%;">
                    Subject&nbsp;
                </td>
                <td colspan="1">
                    <%--<input id="txtsubjectCode" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 135px"
                        class="form-control input-sm" />--%>
                    <select id="ddlsubjectCode" style="width: 180px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
             <tr>
            <td colspan="4" align="center">
            <span style="color:Red; font-weight:bold;">Note :"Press Enter key After Enter The Value."</span>
            </td>
            </tr>

        </table>
        <table class="data-table" style="width: 100%;">
            <tr class="moti143" style="display:none;">
                <td colspan="4" style="background-color: #D6E5F5; color: Navy;" align="right">
                    SELECT EXAM TO ENTER THE MARKS
                </td>
                <td style="background-color: #D6E5F5; color: Navy;" align="right">
                    ALL EXAMS
                </td>
                <td align="left" style="background-color: #D6E5F5; color: Navy;">
                    <input type="checkbox" checked="checked" id="Checkbox12" onclick="funcheckall(this);" />
                </td>
                <td style="background-color: #D6E5F5; color: Navy;" colspan="2">
                </td>
            </tr>


            <tr class="moti143" style="display: none;">
                <td class="Label" align="right" style="width: 246px; color: Red">THEORY
                </td>
                <td align="left" style="color: Red; display: inline-flex;">
                    <b style="padding-right: 62%;">WRITTEN</b>
                    <input type="checkbox" checked="checked" id="Checkbox1" />
                </td>
                <td class="Label" align="right" style="width: 145px; color: Red">INTERNAL
                </td>
                <td style="color: Red; display: inline-flex;">
                    <b style="padding-right: 41%;">ORAL</b>
                    <input type="checkbox" checked="checked" id="Checkbox2" />
                </td>
                <td class="Label" align="right" style="color: Red">PRACTICAL
                </td>
                <td style="color: Red; display: inline-flex;">
                    <b style="padding-right: 67%;">PRAC</b>
                    <input type="checkbox" checked="checked" id="Checkbox3" />
                </td>
                <td class="Label" align="right" style="display: none; color: Green">THEORY 
                </td>
                <td colspan="3" style="display: none; color: Green">
                    <b style="padding-right: 40%;">WRITTEN</b>
                    <input type="checkbox" checked="checked" id="Checkbox9" />
                </td>
            </tr>




            <tr style="display:none;">
                <td class="Label" align="right" style="width: 246px; color:Red">
                ORAL WORK
                </td>
                <td style="color:Red;">
                 <b style="padding-right:68%;"> OW</b>   <input type="checkbox" checked="checked" id="Checkbox4" />
                </td>
                <td class="Label" align="right" style="width: 145px; color:Red">
                      OPEN BOOK TEST
                </td>
                <td style="color:Red">
                  <b style="padding-right:63%;"> OBT</b>  <input type="checkbox" checked="checked" id="Checkbox5" />
                </td>
                <td class="Label" align="right" style="color:Red">
           OTHER 
                </td>
                <td style="color:Red">
                 <b style="padding-right:41%;"> OTHER</b>   <input type="checkbox" checked="checked" id="Checkbox6" />
                </td>
                <td class="Label" align="right" style="color:Green">
                    INTERNAL
                </td>
                <td style="color:Green">
                   <b style="padding-right:59%;"> ORAL</b> <input type="checkbox" checked="checked" id="Checkbox10" />
                </td>
            </tr>
            <tr style=" display:none; color:Red">
                <td class="Label" align="right" style="width: 246px; color:Red">
                    ACTIVITY/PROJECT
                </td>
                <td style="color:Red">
                   <b style="padding-right:40%;"> ACT/PRO</b> <input type="checkbox" checked="checked" id="Checkbox7" />
                </td>
                <td class="Label" align="right" style="width: 145px; color:Red;">
                   HOME/CLASS WORK 
                </td>
                <td style="color:Red">
                   <b style="padding-right:59%;"> HCW</b> <input type="checkbox" checked="checked" id="Checkbox8" />
                </td>
                <td></td>
                <td></td>
                <td class="Label" align="right" style="width: 145px; color:green;">
                   PRACTICAL 
                </td>
                <td colspan="3" style="color:green">
                <b style="padding-right:60%;"> PRAC</b>    <input type="checkbox" checked="checked" id="Checkbox11" />
                </td>
            </tr>

            <tr style="display:none;">
                <td align="right" style="width: 246px">
                    Daily Observation -
                </td>
                <td align="left" class="style1">
                    <b>DO</b>
                </td>
                <td class="style3" align="right">
                    Oral Work -
                </td>
                <td class="style2">
                    <b>O W</b>
                </td>
                <td class="style4" align="right">
                    Practical Experiance -
                </td>
                <td class="style5">
                    <b>PRAC/EXP</b>
                </td>
                <td align="right">
                    Activity -
                </td>
                <td colspan="3">
                    <b>ACT</b>
                </td>
            </tr>
            <tr style="display:none;">
                <td align="right" style="width: 246px">
                    Projects -
                </td>
                <td class="style1">
                    <b>PROJ</b>
                </td>
                <td class="style3" align="right">
                    Test/Open Book -
                </td>
                <td class="style2">
                    <b>TOB</b>
                </td>
                <td class="style4" align="right">
                    Home/Class Work -
                </td>
                <td class="style5">
                    <b>HCW</b>
                </td>
                <td align="right">
                    Others -
                </td>
                <td>
                    <b>OTHR</b>
                </td>
            </tr>
            <tr style="display:none;">
                <td align="right" style="width: 246px">
                    Theory -
                </td>
                <td class="style1">
                    <b>THEO</b>
                </td>
                <td class="style3" align="right">
                    Oral Practical -
                </td>
                <td>
                    <b>Oral </b>&nbsp;</td>
                <td class="style3" align="right">
                    Practical -
                </td>
                <td colspan="3">
                    <b>PRAC</b>
                </td>
            </tr>
            <tr class="moti143">
                <td colspan="8" align="center">
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(1);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <div style="font-size: 13px;">
            <table class="data-table" id="ExamTable" style="width: 100%">
                <tr>
                    <td class="Label" style="width: 5%; font-weight: bold;">
                        STUDENT CODE
                    </td>
                    <td class="Label" style="width: 5%; font-weight: bold;">
                       ROLL NO
                    </td>
                    <td class="Label" align="center" style="width: 30%; font-weight: bold; text-align: center;">
                      STUDENT NAME
                    </td>
                    <td  class="Label" id="tdCheckBox1" style="width: 8%; font-weight: bold; text-align: center; color:Red">
                           <label id="l1" ></label>
                           <label id="s1" ></label>
                           
                    </td>
                    <td class="Label" id="tdCheckBox2" style="width: 8%; font-weight: bold; text-align: center; color:Red">
                     <label id="l2" ></label>
                           <label id="s2" ></label>
                       <%-- Prac/Exp.--%>
                    </td>
                    <td class="Label" id="tdCheckBox3" style="width: 8%; font-weight: bold; text-align: center; color:Red">
                    <label id="l3" ></label>
                           <label id="s3" ></label>
                     <%--Act--%>
                    </td>





                    <td class="Label" id="tdCheckBox4" style=" display:none; width: 8%; font-weight: bold; text-align: center; color:Red">
                    <label id="l4" ></label>
                           <label id="s4" ></label>
                          <%--Proj--%>
                    </td>
                    <td class="Label" id="tdCheckBox5" style="display:none;width: 8%; font-weight: bold; text-align: center; color:Red">
                    <label id="l5" ></label>
                           <label id="s5" ></label>
                      <%--  TOB--%>
                    </td>
                    <td class="Label" id="tdCheckBox6" style="display:none;width: 8%; font-weight: bold; text-align: center; color:Red">
                    <label id="l6" ></label>
                           <label id="s6" ></label>
                   <%--   HCW--%>
                    </td>
                    <td class="Label" id="tdCheckBox7" style="display:none;width: 8%; font-weight: bold; text-align: center; color:Red">
                    <label id="l7" ></label>
                           <label id="s7" ></label>
                   <%--  UT--%>
                    </td>
                    <td class="Label" id="tdCheckBox8" style="display:none;width: 8%; font-weight: bold; text-align: center; color:Red">
                    <label id="l8" ></label>
                           <label id="s8" ></label>
                      <%--  Othr--%>
                    </td>
                    <td class="Label" style="width: 8%; font-weight: bold; text-align: center;" id="totalA">
                        TOTAL<BR/>(A)
                    </td>
                           <td class="Label" style="width: 8%; font-weight: bold; text-align: center;" id="outofA">
                           OUT OF<BR/>(A)
                    </td>
                      <td class="Label" id="tdCheckBox9" style="width: 8%; font-weight: bold; text-align: center; color:green">
                          WRITTEN
                    </td>
                    <td class="Label" id="tdCheckBox10" style="width: 8%; font-weight: bold; text-align: center;  color:green">
                        ORAL</td>
                    <td class="Label" id="tdCheckBox11" style="width: 8%; font-weight: bold; text-align: center;  color:green">
                        PRAC
                    </td>
                  
                    <td class="Label" style="width: 8%; font-weight: bold; text-align: center;" id="totalA1">
                        TOTAL<BR/>(B)
                    </td>
                       <td class="Label" style="width: 8%; font-weight: bold; text-align: center;" id="outofA1">
                           OUT OF<BR/>(B)
                    </td>
                           <td class="Label" style="width: 8%; font-weight: bold; text-align: center;" id="totalA2">
                           TOTAL<BR/>(A+B)
                    </td>
                           <td class="Label" style="width: 8%; font-weight: bold; text-align: center;" id="outofA2">
                           OUT OF<BR/>(A+B)
                    </td>
                </tr>
                <tr>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label" id="tdCheckBox1Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox2Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox3Max" style="text-align: center; font-weight: bold;">



                    </td>
                    <td class="Label" id="tdCheckBox4Max" style="display:none;text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox5Max" style="display:none;text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox6Max" style="display:none;text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox7Max" style="display:none;text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox8Max" style="display:none;text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="totalAmax"></td>
                    <td class="Label" id="outofAmax"></td>
                         <td class="Label" id="tdCheckBox9Max" style="text-align: center; font-weight: bold;">
                    <td class="Label" id="tdCheckBox10Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox11Max" style="text-align: center; font-weight: bold;">
                    </td>
               
                    </td>
                    <td class="Label" id="totalA1max">
                    </td>
                     <td class="Label" id="outofA1max">
                    </td>
                    <td class="Label" id="totalA2max"></td>
                    <td class="Label" id="outofA2max"></td>
                </tr>
            </table>
        </div>
            <div style="font-size: 13px;" >
            <table class="data-table" style="width: 100%; display:none;"id="additionalmarksentry">
                <tr>
                 <td class="Label" style="width: 5%; font-weight: bold;">
                        Student Code
                    </td>
                    <td class="Label" style="width: 5%; font-weight: bold;">
                        R N.
                    </td>
                    <td class="Label" align="center" style="width: 30%; font-weight: bold; text-align: center;">
                        Name
                    </td>
                      <td class="Label" id="tdCheckBox1additional" style="width: 8%; font-weight: bold; text-align: center;">
                ADDITIONAL SUBJECT
                    </td>
                </tr>
                  <tr>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                     <td class="Label" id="td1additional" style="text-align: center; font-weight: bold;"></td>
                    </tr>
                </table>

    </div>

          <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 50%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

