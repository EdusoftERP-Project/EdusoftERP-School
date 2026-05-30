<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PrePrimaryMarksEntry.aspx.cs" Inherits="Entry_PrePrimaryMarksEntry"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
            $('#wait').hide();
            //            GetMenusDetails();
            var array;
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            // $('#ddlbatch').prop('disabled', 'disabled');
            fngetbatchcodes("1");
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
                            fngetStudentCode($('#txtstudent'));
                        }
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetSubjectCode($('#txtsubjectCode'));
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            $('#txtsubjectCode').bind('keyup', function (e) {
                if (LTrim(RTrim($('#txtsubjectCode')[0].value)) != "" && $('#txtsubjectCode')[0].value.length > 0) {
                    fngetSubjectCode($('#txtsubjectCode'));
                }

            });


            $('#txtsubjectCode').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {

                    fngetexamid($('#txtsubjectCode option:selected').text());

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
            //fnGetClass(0);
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
                //masterpage change
                $('.sms-head').hide();
                $('.navbar-inverse').hide();
                $('.abc').hide();
                $('.abc1').hide();
                $('#SpanTitle').hide();
                //end masterpage change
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
                    url: "PrePrimaryMarksEntry.aspx/getexamid",
                    data: "{subject:'" + hiddenSubject + "',std: '" + hiddenStandard + "',sem:'" + hiddenSemester + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            debugger;

                            for (var i = 0; i < msg.d.length; i++) {
                                //                            if (msg.d[i].ClassFor == "8") {
                                //                                $("#Checkbox1").prop("checked", false);
                                //                                $("#Checkbox1").prop("disabled", "disabled");
                                //                            }
                                //                            else 

                                if (msg.d[i].ClassFor == "9") {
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
                    url: "PrePrimaryMarksEntry.aspx/getexamid",
                    data: "{subject:'" + subject + "',std: '" + $('#ddlclass option:selected').val() + "',sem:'" + $('#ddlsemester option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            debugger;

                            for (var i = 0; i < msg.d.length; i++) {
                                //                            if (msg.d[i].ClassFor == "8") {
                                //                                $("#Checkbox1").prop("checked", false);
                                //                                $("#Checkbox1").prop("disabled", "disabled");
                                //                            }
                                //                            else 

                                if (msg.d[i].ClassFor == "9") {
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
                data: "{surname:'" + $(control)[0].value + "',Class:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                //                            $("#ddldivision")[0].value = msg.d[0].Division;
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
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#ddlbatch option:selected').val() + "',std: '" + $('#ddlclass option:selected').text() + "'}",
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

                            //                            $("#ddldivision")[0].value = LTrim(RTrim(loc_array[6]));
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
//        function fngetSubjectCode(control) {
//            debugger;
//            $.ajax({
//                type: "POST",
//                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchidsemester",
//                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    $('#txtsubjectCode').autocomplete({ source: msg.d,
//                        select: function (event, ui) {
//                            var loc_array = ui.item.value.split('|');
//                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
//                            $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[0]));
//                            return false;
//                        }
//                    });
//                },
//                error: function (msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

//                    });
//                    return;
//                }
//            });
//        }
        function fngetSubjectCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchidsemester",
                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#txtsubjectCode').get(0).options.length = 0
                        $('#txtsubjectCode').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#txtsubjectCode').get(0).options[$('#txtsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
                        });
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtsubjectCode').focus();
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
        var hiddenSubject = '<%=Session["Subject"]%>';
        if (hiddenSubject != '') {
            function GetStudentDetail(hiddenSection, hiddenSemester, hiddenIsupdate, hiddenStudentCode, hiddenStandard,hiddenDivision) {
                debugger;
                $('#wait').show();
                deleteRow('ExamTable');
                var ExamID = "";
                for (var i = 1; i < 8; i++) {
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
                    url: "PrePrimaryMarksEntry.aspx/GetStudentDetails",
                    data: "{BatchID:'" + hiddenSection + "',SubjectCode:'" + subjectid + "',Semester:" + hiddenSemester + ",Isupdate:" + hiddenIsupdate + ",ExamID:'" + ExamID + "',studentCode:'" + hiddenStudentCode + "',ClassID:'" + hiddenStandard + "',Division:'" + hiddenDivision + "'}",                    
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if (AddMaxMarks(false)) {
                                    $('#wait').hide();
                                    addTableRow($('#ExamTable'), msg);
                                }
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#txtsubjectCode').focus();
                                });
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtsubjectCode').focus();
                            });
                        }
                    },
                    error: function (e) {
                        $('#wait').hide();
                        jAlert('Error occured load.' + e, 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                        });


                    }
                });
            }
        }
        else
        {
            function GetStudentDetail() {
                debugger;
                $('#wait').show();
                deleteRow('ExamTable');

                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {
                        $('#wait').hide();
                        $('#ddlbatch').focus()
                        $('#btnsubmit').prop('disabled', null);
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
                if ($('#txtsubjectCode')[0].value == "") {
                    jAlert('Please enter subject', 'Information Message', function (r) {
                        $('#wait').hide();
                        $('#txtsubjectCode').focus();
                    });
                    return;
                }
                var ExamID = "";
                for (var i = 1; i < 8; i++) {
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
                        $('#wait').hide();
                        $('#Checkbox1').focus();
                    });
                    return;
                }
                // $('#btnsubmit').attr('disabled', 'disabled');
                $.ajax({
                    type: "POST",
                    url: "PrePrimaryMarksEntry.aspx/GetStudentDetails",
                    data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#txtsubjectCode option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",ExamID:'" + ExamID + "',studentCode:'" + $('#txtstudent')[0].value + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if (AddMaxMarks(false)) {
                                    $('#wait').hide();
                                    addTableRow($('#ExamTable'), msg);
                                }
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#txtsubjectCode').focus();
                                });
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtsubjectCode').focus();
                            });
                        }
                    },
                    error: function (e) {
                        $('#wait').hide();
                        jAlert('Error occured load.' + e, 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                        });


                    }
                });
            }
        }
        var hiddenSubject = '<%=Session["Subject"]%>';
        if (hiddenSubject != '') {
            function AddMaxMarks(Isexists) {
                debugger;
                var ExamID = "";
                for (var i = 1; i < 8; i++) {
                    var checkbox = $('#Checkbox' + i)[0];
                    if (checkbox.checked == true) {
                        $('#tdCheckBox' + i).show();
                        $('#tdCheckBox' + i + 'Max').show();
                        if (ExamID == "") {
                            ExamID = (i + 7);
                        }
                        else {
                            ExamID = ExamID + "," + (i + 7);
                        }
                    }
                    else {
                        $('#tdCheckBox' + i).hide();
                        $('#tdCheckBox' + i + 'Max').hide();
                        $('#td1').hide();
                        $('#td2').hide();
                        $('#total1').hide();
                        $('#total2').hide();


                    }
                }
                var hiddenSection = '<%=Session["Section"]%>';
                var subjectid = '<%=Session["subjectCodeid"]%>';
                var hiddenStandard = '<%=Session["Standard"]%>';
                var hiddenSemester = '<%=Session["Semester"]%>'; 
                $.ajax
                ({
                    type: "POST",
                    url: "PrePrimaryMarksEntry.aspx/GetMaxMarks",                    
                    data: "{BatchID:'" + hiddenSection + "',SubjectCode:'" + subjectid + "',Semester:" + hiddenSemester + ",ExamID:'" + ExamID + "',strclass:'" + hiddenStandard + "'}",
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
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                                        $('#td1').show();
                                        $('#td2').show();
                                        $('#total1').show();
                                        $('#total2').show();
                                    }
                                    else {
                                        $('#td1').hide();
                                        $('#td2').hide();
                                        $('#total1').hide();
                                        $('#total2').hide();
                                        $('#txttotal').hide();
                                    }
                                }
                            }
                            else {
                                if (ExamID == 8) {
                                    Isexists = true;
                                }
                                else {
                                    Isexists = false;
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtsubjectCode').focus();
                                    });
                                }
                            }
                        }
                        else {
                            Isexists = false;
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtsubjectCode').focus();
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
        else {
            function AddMaxMarks(Isexists) {
                debugger;
                var ExamID = "";
                for (var i = 1; i < 8; i++) {
                    var checkbox = $('#Checkbox' + i)[0];
                    if (checkbox.checked == true) {
                        $('#tdCheckBox' + i).show();
                        $('#tdCheckBox' + i + 'Max').show();
                        if (ExamID == "") {
                            ExamID = (i + 7);
                        }
                        else {
                            ExamID = ExamID + "," + (i + 7);
                        }
                    }
                    else {
                        $('#tdCheckBox' + i).hide();
                        $('#tdCheckBox' + i + 'Max').hide();
                        $('#td1').hide();
                        $('#td2').hide();
                        $('#total1').hide();
                        $('#total2').hide();


                    }
                }
                $.ajax
                ({
                    type: "POST",
                    url: "PrePrimaryMarksEntry.aspx/GetMaxMarks",
                    data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#txtsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",ExamID:'" + ExamID + "',strclass:'" + $('#ddlclass option:selected').text() + "'}",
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
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                                        $('#td1').show();
                                        $('#td2').show();
                                        $('#total1').show();
                                        $('#total2').show();
                                    }
                                    else {
                                        $('#td1').hide();
                                        $('#td2').hide();
                                        $('#total1').hide();
                                        $('#total2').hide();
                                        $('#txttotal').hide();
                                    }
                                }
                            }
                            else {
                                if (ExamID == 8) {
                                    Isexists = true;
                                }
                                else {
                                    Isexists = false;
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtsubjectCode').focus();
                                    });
                                }
                            }
                        }
                        else {
                            Isexists = false;
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtsubjectCode').focus();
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
                        debugger;
                        var tds;
                        if (((z + 1) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                        for (var i = 0; i < n; i++) {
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
                                case 10:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='form-control input-sm'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].num + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                case 11:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='form-control input-sm'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].UniformFee + "' />";
                                        tds += "</td>";
                                    }
                                    break;
                                default:
                                    if ($('#Checkbox' + (i - 2))[0].checked == true) {
                                        if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML != "(NAA)") {
                                            if (hiddenIsupdate == "1") {
                                                tds += "<td style='width:8%;'align='left' >";
                                                if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML.toLowerCase() == "(naa)")
                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text' style='width:45px;' maxlength='2' disabled='disabled' value='NAA'/></td>";
                                                else
                                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                                        //tds += "<input name='ddo' id='txtCheckbox"+(i-2)+"_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+(i+5)+ "' type='text'     style='width:35px;' maxlength='2'/></td>";    
                                                        tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='2' /></td>";
                                                    else
                                                        tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'   style='width:45px;' maxlength='2' class='form-control input-sm' /></td>";

                                            }
                                            else {
                                                var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, hiddenDivision, (i + 5));
                                                if (marks != "") {
                                                    tds += "<td style='width:5%;'align='left' >";

                                                    if (marks.toLowerCase() == "naa")
                                                        tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='2' value='" + marks + "' /></td>";
                                                    else
                                                        tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;' maxlength='2'  value='" + marks + "'/></td>";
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
                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:35px;' class='form-control input-sm'  maxlength='2' disabled='disabled' value='NAA'/></td>";
                                        }
                                    }
                                    else {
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
                $('#ExamTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                    fnkeydown(textbox);
                    Funmoti(textbox);
                });
            }
        }
        else
        {
            function addTableRow(jQtable, msg) {
                debugger;
                var Access = '<%= Session["Access"] %>';
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length;
                    for (var z = 0; z < msg.d.length; z++) {
                        debugger;
                        var tds;
                        if (((z + 1) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                        for (var i = 0; i < n; i++) {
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
                                case 10:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='form-control input-sm'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].num + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                case 11:
                                    if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                                        tds += "<td style='width:30%;'align='left' >";
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' id='txttotal" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "' class='form-control input-sm'  type='text' style='width:45px' maxlength='4'  value='" + msg.d[z].UniformFee + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                    break;
                                default:
                                    if ($('#Checkbox' + (i - 2))[0].checked == true) {
                                        if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML != "(NAA)") {
                                            if ($('input[name=radiobutton]:checked').val() == "1") {
                                                tds += "<td style='width:8%;'align='left' >";
                                                if ($('#tdCheckBox' + (i - 2) + 'Max')[0].innerHTML.toLowerCase() == "(naa)")
                                                    tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text' style='width:45px;' maxlength='2' disabled='disabled' value='NAA'/></td>";
                                                else
                                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                                        //tds += "<input name='ddo' id='txtCheckbox"+(i-2)+"_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+(i+5)+ "' type='text'     style='width:35px;' maxlength='2'/></td>";    
                                                        tds += "<input id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' name='ddo' type='text' class='form-control input-sm' style='width:45px;' maxlength='2' /></td>";
                                                    else
                                                        tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'   style='width:45px;' maxlength='2' class='form-control input-sm' /></td>";

                                            }
                                            else {
                                                var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), (i + 5));
                                                if (marks != "") {
                                                    tds += "<td style='width:5%;'align='left' >";

                                                    if (marks.toLowerCase() == "naa")
                                                        tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='2' value='" + marks + "' /></td>";
                                                    else
                                                        tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;' maxlength='2'  value='" + marks + "'/></td>";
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
                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:35px;' class='form-control input-sm'  maxlength='2' disabled='disabled' value='NAA'/></td>";
                                        }
                                    }
                                    else {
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
                $('#ExamTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                    fnkeydown(textbox);
                    Funmoti(textbox);
                });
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
                var Marks = "0";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + hiddensubjectCodeid + "',studentcode:" + studentcode + ",RollNumber:" + rollnumber + ",Exam:" + exam + ",Semester:" + hiddenSemester + ",BatchID:'" + hiddenSection + "',strclass:'" + hiddenStandard + "',Division:'" + division + "'}",
                    url: "PrePrimaryMarksEntry.aspx/GetMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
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
                var Marks = "0";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + $('#txtsubjectCode option:selected').val() + "',studentcode:" + studentcode + ",RollNumber:" + rollnumber + ",Exam:" + exam + ",Semester:" + $('#ddlsemester option:selected').val() + ",BatchID:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',Division:'" + division + "'}",
                    url: "PrePrimaryMarksEntry.aspx/GetMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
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
            for (var i = 1; i < 8; i++) {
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
            $('#hiddenBatchID')[0].value = "";
            $('#hiddenSubjectCode')[0].value = "";
          //  $('#Checkbox11').prop('checked', false);
            $('#ddldivision').val("0");
            $('#txtsubjectCode').val("0");
            fngetbatchcodes("1");
            $('#btnsubmit').prop('disabled', null);
            $('#table1 input:text,checkbox').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
//            for (var i = 1; i < 12; i++) {
//                $('#Checkbox' + i).prop('checked', null);
            //            }


            // fngetBatchCode($('#txtbatchno'));
            $('#txtbatchfor')[0].innerHTML = "";
            $('#txtname')[0].innerHTML = "";
            $('#txtstudent')[0].value = "YYY";
            $('#ddlsemester').val("3");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            deleteRow('ExamTable');
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#ddlsemester').val("3");
                fngetbatchcodes("1");
                if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                    $('#td1').show();
                    $('#td2').show();
                    $('#total1').show();
                    $('#total2').show();
                }
            }
            else {
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }
            for (i = 1; i < 11; i++) {
                $('#tdCheckBox' + i).show();
                $('#tdCheckBox' + 1 + 'Max').show();
            }
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').focus();
        }
        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    //                    if ((key >= 48 && key <= 57) || (key >= 96 && key <= 105) || (key == 8) || (key == 9) ||(key == 12) || (key == 27) 
                    //                    || (key == 43) ||  (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)
                    //                       || (key >= 65 && key <= 69) || (key >= 97 && key <= 101)) 
                    //                    {
                    //                        return true;
                    //                    }
                    //                    else 
                    //                    {
                    //                        return false;
                    //                    }
                }
                else if (key == 13) {
                    if (onblurcheckvalue(control)) {
                        var splitValue = control.id.split('_');
                        if (control.value != "")
                            CountTotal(splitValue);
                            fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                    }
                    else
                        return false;
                }
            });
        }
        function keypress(control) {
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
        var hiddenSubject  = '<%=Session["Subject"]%>';
        var hiddensubjectCodeid  = '<%=Session["subjectCodeid"]%>';  
        var hiddenIsupdate  = '<%=Session["Isupdate"]%>';  
        var hiddenDivision  = '<%=Session["Division"]%>';  
        if (hiddenSubject != '') {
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
                    url: "PrePrimaryMarksEntry.aspx/InsertupdateMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d == "-2") {
                                        $('#' + control.id).focusNextInputField();
                                    }
                                    if (msg.d == "-3") {
                                        $('#wait').hide();
                                        jAlert('Course master not created for selected Section.', 'Information Message', function (r) {
                                            $(control).focus();
                                        });
                                    }
                                    else {
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "1":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffccff");
                                                $('#wait').hide();
                                                break;
                                            case "2":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffccff");
                                                $('#wait').hide();
                                                break;
                                            default:
                                                $('#wait').hide();
                                                jAlert('Mark details  not updated.', 'Information Message', function (r) {
                                                });
                                                break;
                                        }
                                    }
                                }
                                else {
                                    $('#wait').hide();
                                    jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                    });
                                    return;
                                }
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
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
                $('#wait').show();
                if ($('#txtsubjectCode').val() == "") {
                    jAlert('Please enter subject code', 'Information Message', function (r) {
                        $('#txtsubjectCode').focus();
                    });
                    return;
                }
                var ListDetails = [$('#ddlbatch option:selected').val(), studentcode, RollNumber, Exam, $('#ddlsemester option:selected').val(),
                            $('#txtsubjectCode option:selected').val(), Marks, 0, $('input[name=radiobutton]:checked').val(),
                    $('#ddlclass option:selected').text(), $('#ddldivision option:selected').text()];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax
                ({
                    type: "POST",
                    data: jsonText,
                    url: "PrePrimaryMarksEntry.aspx/InsertupdateMarkDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d == "-2") {
                                        $('#' + control.id).focusNextInputField();
                                    }
                                    if (msg.d == "-3") {
                                        $('#wait').hide();
                                        jAlert('Course master not created for selected Section.', 'Information Message', function (r) {
                                            $(control).focus();
                                        });
                                    }
                                    else {
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "1":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffccff");
                                                $('#wait').hide();
                                                break;
                                            case "2":
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffccff");
                                                $('#wait').hide();
                                                break;
                                            default:
                                                $('#wait').hide();
                                                jAlert('Mark details  not updated.', 'Information Message', function (r) {
                                                });
                                                break;
                                        }
                                    }
                                }
                                else {
                                    $('#wait').hide();
                                    jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                    });
                                    return;
                                }
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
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
        function funcheckall(control) {
            for (var i = 1; i < 8; i++) {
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
            $('#txtsubjectCode').val("0");
            $('#hiddenSubjectCode')[0].value = "";
            fngetSubjectCode($('#txtsubjectCode'));
            if ($('#ddlbatch option:selected').val() != "0")
                $('#txtsubjectCode').focus();
            else
                $('#ddlbatch').focus()
        }
        function onblurcheckvalue(fld) {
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
            else if (fld.value.toLowerCase().indexOf('na') != -1)
                fld.value = "NA";
            else if (fld.value.toLowerCase().indexOf('n') != -1)
                fld.value = "N";

            if (fld.value != "A" && fld.value != "NA" && fld.value != "" && fld.value != "B" && fld.value != "C" && fld.value != "D" &&
              fld.value != "E" && fld.value != "A+" && fld.value != "B+" && fld.value != "C+" && fld.value != "D+" && fld.value != "E+") {
                var splitValue = fld.id.split('_');
                var MaxMarks = fnGetMaxMarks(splitValue[3]);
                if (parseInt(MaxMarks) < parseInt(fld.value)) {
                    jAlert('&emsp;&emsp;Please check marks,\n its exceed than max marks.', 'Information Message', function (r) {
                        IsCorrect = false;
                        fld.focus();
                    });
                    return;
                }
            }
            return IsCorrect;
        }
        var hiddenSubjectav  = '<%=Session["subjectCodeid"]%>';
        var hiddenSection = '<%=Session["Section"]%>';        
        var hiddenStandard = '<%=Session["Standard"]%>';        
        var hiddenSemester = '<%=Session["Semester"]%>';                    
        if (hiddenSubjectav != '' && hiddenSemester !='') {
            function fnGetMaxMarks(exam) {
                var MaxMarks = "";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + hiddenSubjectav + "',Exam:" + exam + ",Semester:" + hiddenSemester + ",BatchID:'" + hiddenSection + "',strclass:'" + hiddenStandard + "'}",                    
                    url: "PrePrimaryMarksEntry.aspx/GetMaxMarksone",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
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
                var MaxMarks = "";
                $.ajax
                ({
                    type: "POST",
                    data: "{SubjectCode:'" + $('#txtsubjectCode option:selected').val() + "',Exam:" + exam + ",Semester:" + $('#ddlsemester option:selected').val() + ",BatchID:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "'}",
                    url: "PrePrimaryMarksEntry.aspx/GetMaxMarksone",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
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
            $('#hiddenSubjectCode')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            deleteRow('ExamTable');
            $('#txtsubjectCode')[0].value = "";
            for (var i = 1; i < 11; i++) {
                $('#tdCheckBox' + i).show();
                $('#tdCheckBox' + 1 + 'Max').show();
            }
            for (var i = 1; i < 12; i++) {
                $('#Checkbox' + i).prop('checked', null);
            }
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).option[0] = new option("select", "0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtsubjectCode').focus();
        }
        function GetMenusDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 17 + '"}',
                success: function (msg) {
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "17")
                                pre = 1;
                            if (parseInt(ad) > "17" && parseInt(ad) < "19")
                                pri = 1;
                            if (parseInt(ad) > "18" && parseInt(ad) < "20")
                                sec = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 17; k < 20; k++) {
                                var b = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        b = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (b) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];

                        if (data == "PrePrimaryMarksEntry.aspx" && parseInt(pre) == "1")
                            return false;
                        else if (data == "PrimaryMarksEntry.aspx" && parseInt(pri) == "1")
                            return false;
                        else if (data == "SecoundaryMarksEntry.aspx" && parseInt(sec) == "1")
                            return false;
                        else if (data == "kindergardenmarksentry.aspx" && parseInt(kin) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Entry/PrePrimaryMarksEntry.aspx";
                        else if (parseInt(pre) != "1" && (parseInt(pri) == "1" || parseInt(sec) == "1"))
                            window.parent.location = "../Entry/PrimaryMarksEntry.aspx";
                        else if (parseInt(pre) == "1" || parseInt(pri) != "1" || parseInt(sec) == "1")
                            window.parent.location = "../Entry/SecoundaryMarksEntry.aspx";
                        else if (parseInt(pre) == "1" || parseInt(pri) != "1" || parseInt(sec)!= "1")
                            window.parent.location = "../Entry/kindergardenmarksentry.aspx";
                    }
                    else {
                        for (var k = 17; k < 20; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function CountTotal(splitValue) {
            debugger;
            var Total = 0;

            Total = parseInt($('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == "" ? "0" : $('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val() == "NA" ? "0" : isNaN($('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val())?0:$('#txtCheckbox1_' + splitValue[1] + '_' + splitValue[2] + '_8').val()) +
                    parseInt($('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == "" ? "0" : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val() == "NA" ? "0" : isNaN($('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val()) ? 0 : $('#txtCheckbox2_' + splitValue[1] + '_' + splitValue[2] + '_9').val()) +
                    parseInt($('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == "" ? "0" : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val() == "NA" ? "0" : isNaN($('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val()) ? 0 : $('#txtCheckbox3_' + splitValue[1] + '_' + splitValue[2] + '_10').val()) +
                    parseInt($('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == "" ? "0" : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val() == "NA" ? "0" : isNaN($('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val()) ? 0 : $('#txtCheckbox4_' + splitValue[1] + '_' + splitValue[2] + '_11').val()) +
                    parseInt($('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == "" ? "0" : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val() == "NA" ? "0" : isNaN($('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val()) ? 0 : $('#txtCheckbox5_' + splitValue[1] + '_' + splitValue[2] + '_12').val()) +
                    parseInt($('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == "" ? "0" : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val() == "NA" ? "0" : isNaN($('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val()) ? 0 : $('#txtCheckbox6_' + splitValue[1] + '_' + splitValue[2] + '_13').val()) +
                    parseInt($('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == "" ? "0" : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val() == "NA" ? "0" : isNaN($('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val()) ? 0 : $('#txtCheckbox7_' + splitValue[1] + '_' + splitValue[2] + '_14').val());

            if ($('#Checkbox1').prop('checked') && $('#Checkbox2').prop('checked') && $('#Checkbox3').prop('checked') && $('#Checkbox4').prop('checked') && $('#Checkbox5').prop('checked') && $('#Checkbox6').prop('checked') && $('#Checkbox7').prop('checked') == true) {
                $('#txttotal' + splitValue[1] + '_' + splitValue[2])[0].value = parseInt(Total);
            }
        }
       
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Examination >> Pre-Primary Marks Entry For Result</span>
    <div class="header" style="padding-left: 0%; ">
        <table style="font-size: 16px;"   align="center">
            <tr>
            <%--     <td id="Td3"--%> <%--style="display: none;"--%>
                 <%--<a href="kindergardenmarksentry.aspx">
                        <input type="radio" value="4" id="Radio1" class="inputRadio" 
                            name="menu" onclick="window.open('kindergardenmarksentry.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
                </td>---%>
                 <td id="Td3" >
                    <a href="PrePrimaryMarksEntry.aspx">
                        <input type="radio" value="1" id="Radio2" class="inputRadio"  checked="checked"
                            name="menu" onclick="window.open('PrePrimaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="Td4" <%--style="display: none;"--%>>
                    <a href="PrimaryMarksEntry.aspx">
                        <input type="radio" value="2" id="Radio3" class="inputRadio" name="menu" onclick="window.open('PrimaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="Td5" <%--style="display: none;"--%>>
                    <a href="SecoundaryMarksEntry.aspx">
                        <input type="radio" value="3" id="Radio4" class="inputRadio"  name="menu" onclick="window.open('SecoundaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
                </td>
                <%--<td id="g20" >
                    <a href="JuniorCollegeMarksEntry.aspx">
                        <input type="radio"  value="5" id="Radio5" class="inputRadio" name="menu"
                            onclick="window.open('JuniorCollegeMarksEntry.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>
                </td>--%>
               
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE&nbsp;</center>
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="col-sm-2" align="right" style="width: 0%;">
                    Date&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 135px"
                        class="form-control input-sm" />
                </td>

               
                <td class="col-sm-2" align="right" style="width: 10%;">
                    Standard&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <select id="ddlclass" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
               
            </tr>
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Section&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
             <tr>
                <td class="col-sm-2" align="right" style="width: 13%;">
                    Division&nbsp;
                </td>
                <td colspan="1">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                 <td class="col-sm-2" align="right" style="width: 0%;">
                    Semester&nbsp;
                </td>
           
                <td colspan="1" >
                    <select class="form-control input-sm" id="ddlsemester" style="width: 140px;" onchange="fnClearsubjectocde();">
                      <option value="3">FIRST TERM</option>
                       <option value="1">SECOND TERM</option>
                       <%--<option value="3">Ist Term</option>
                        <option value="1">2nd Term</option>--%>
                       
                    </select>
                </td>

            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 10%;">
                    Student For&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" style="width: 135px" onblur="DoBlur(this);"
                        class="form-control input-sm" value="YYY" />
                </td>

                 <td class="col-sm-2" align="right" style="width: 0%;">
                    Subject&nbsp;
                </td>
                <td class="Label" style="width: 15%;" colspan="1">
             <%--       <input id="txtsubjectCode" onfocus="DoFocus(this);" style="width: 135px" onblur="DoBlur(this);"
                        class="form-control input-sm" />--%>
                        <select id="txtsubjectCode" style="width: 135px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>



                <td class="Label" style="display:none;" id="txtname" colspan="2">
                </td>
            </tr>
            
        </table>
        <table class="data-table" style="width: 100%;">
            <tr class="moti143" style="display:none;">
                <td colspan="4" style="background-color: #D6E5F5; color: Navy;" align="right">
                    SELECT EXAM TO ENTER THE MARKS
                <td style="background-color: #D6E5F5; color: Navy;" align="right">
                    ALL EXAMS
                </td>
                <td align="left" style="background-color: #D6E5F5; color: Navy;">
                    <input type="checkbox" checked="checked" id="Checkbox11" onclick="funcheckall(this);" />
                </td>
                <td style="background-color: #D6E5F5; color: Navy;" colspan="2">
                </td>
            </tr>
            <tr class="moti143" style="display:none;">
                <td class="Label" align="right" style="width: 246px">
                   Day To Day Observation/ Uniform(DDO)
                </td>
                <td align="left">
                    <input type="checkbox"  checked="checked"id="Checkbox1" />
                </td>
                <td class="Label" align="right" style="width: 145px">
                    Behaviour(BHR)
                </td>
                <td>
                    <input type="checkbox" checked="checked" id="Checkbox2" />
                </td>
                <td class="Label" align="right">
                    Submission(SBM)
                </td>
                <td>
                    <input type="checkbox" checked="checked" id="Checkbox3" />
                </td>
                <td class="Label" align="right">
                    Attendence(ATD)
                </td>
                <td colspan="3">
                    <input type="checkbox" checked="checked" id="Checkbox4" />
                </td>
            </tr>
            <tr class="moti143" style="display:none;">
                <td class="Label" align="right" style="width: 246px">
                    Practical(PRAC)
                </td>
                <td>
                    <input type="checkbox" checked="checked" id="Checkbox5" />
                </td>
                <td class="Label" align="right" style="width: 145px">
                    Written(WRN)
                </td>
                <td>
                    <input type="checkbox" checked="checked" id="Checkbox6" />
                </td>
                <td class="Label" align="right">
                    Oral
                </td>
                <td>
                    <input type="checkbox" checked="checked" id="Checkbox7" />
                </td>
            </tr>
            <tr class="moti143">
                <td colspan="8" align="center">
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(1);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <div style="font-size: 13px;">
            <table class="data-table" id="ExamTable" style="width: 100%">
                <tr>
                    <td style="color:Blue;  font-weight:bold;" class="Label" style="width: 5%;">
                        Student Code
                    </td>
                    <td class="Label" style="width: 5%;color:Blue;  font-weight:bold;">
                        Roll Number
                    </td>
                    <td class="Label" align="center" style=color:Blue;  font-weight:bold;"width: 30%;">
                       Student Name
                    </td>
                    <td class="Label" id="tdCheckBox1" style="color:Blue;  font-weight:bold;width: 8%;">
                      DDO
                    </td>
                    <td class="Label" id="tdCheckBox2" style="color:Blue;  font-weight:bold;width: 8%;">
                        Behaviour
                    </td>
                    <td class="Label" id="tdCheckBox3" style="color:Blue;  font-weight:bold;width: 8%;">
                        Submission
                    </td>
                    <td class="Label" id="tdCheckBox4" style="color:Blue;  font-weight:bold;width: 8%;">
                        Attendence
                    </td>
                    <td class="Label" id="tdCheckBox5" style="color:Blue;  font-weight:bold;width: 8%;">
                        Practical
                    </td>
                    <td class="Label" id="tdCheckBox6" style="color:Blue;  font-weight:bold;width: 8%;">
                        Written
                    </td>
                    <td class="Label" id="tdCheckBox7" style="color:Blue;  font-weight:bold;width: 8%;">
                        Oral
                    </td>
                         <td class="Label" id="td1" style="color:Blue;  font-weight:bold;width: 8%;">
                        TOTAL
                    </td>
                         <td class="Label" id="td2" style="color:Blue;  font-weight:bold;width: 8%;">
                             OUT OF
                    </td>
                </tr>
                <tr>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label" id="tdCheckBox1Max">
                    </td>
                    <td class="Label" id="tdCheckBox2Max">
                    </td>
                    <td class="Label" id="tdCheckBox3Max">
                    </td>
                    <td class="Label" id="tdCheckBox4Max">
                    </td>
                    <td class="Label" id="tdCheckBox5Max">
                    </td>
                    <td class="Label" id="tdCheckBox6Max">
                    </td>
                    <td class="Label" id="tdCheckBox7Max">
                    </td>
                     <td class="Label" id="total1">
                    </td>
                     <td class="Label" id="total2">
                    </td>
                </tr>
            </table>
        </div>
    </div>

          <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>
