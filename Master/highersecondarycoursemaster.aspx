<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="highersecondarycoursemaster.aspx.cs" Inherits="Master_highersecondarycoursemaster" %>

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
        .style1
        {
            width: 64px;
        }
        .style2
        {
            width: 102px;
        }
        .style3
        {
            font-size: 0.9em;
            color: #000000;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 162px;
        }
        .style4
        {
            font-size: 0.9em;
            color: #000000;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 224px;
        }
        .style5
        {
            width: 62px;
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {
            //            GetMenuSubmDetails("38");
            $('#ddlbatch').show();
            $('#ddlsemester').prop('disabled', 'disabled');
            $('#ddlclass').focus();
            // $('#ddlbatch').prop('disabled', 'disabled');
            $('#btndownload').hide();
            fngetbatchcodes("4");
            var Controlarr = new Array("#btnsubmit", "rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            $('#plus').prop('disabled', null);
            $('#minus').prop('disabled', null);
            $('rbtcomputer').prop('checked', true);
            //				fngetStandard($('#ddlbatch option:selected').text());
            $('#ddlclass').bind('change', function () {
                if ($('#ddlclass').val() != "0") {
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        $('#CodeTable').html('');
                        $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT</td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        // addTableRow('#CodeTable', 0);
                    }
                    if ($('input[name=radiobutton]:checked').val() == "2")
                        fnGetExistingDetails();
                }
            });
            $('#ddlsemester').bind('change', function () {
                $('#CodeTable').html('');
                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT</td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                $('#ddlclass').focus();
                if ($('input[name=radiobutton]:checked').val() == "2")
                    fnGetExistingDetails();
            });
            $('#ddlclass').bind('change', function () {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    fngetsubject();
                }
            });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
        });
        function fngetsubject() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PrimaryCourseMaster.aspx/getsubject",
                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "3") {
                        $('#rbtnew').attr('disabled', true);
                        $('#rbtexisting').attr('checked', 'checked');
                        fngetbatchcodes("4");
                        $('#plus').prop('disabled', 'disabled');
                        $('#ddlsemester').prop('disabled', null);
                        $('#minus').prop('disabled', 'disabled');
                        $('#btnsubmit')[0].value = "Update";
                        $('#ddlclass').get(0).options.length = 0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                        $('#ddlclass').focus();
                        deleteRow('CodeTable', 0);
                        $('#CodeTable').html('');
                        $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'> O W </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");



                    }
                    else {

                        $('#rbtnew').attr('checked', 'checked');
                        $('#rbtexisting').prop('checked', null);

                        $('#plus').prop('disabled', false);
                        $('#ddlsemester').prop('disabled', 'disabled');
                        $('#minus').prop('disabled', false);
                        $('#btnsubmit')[0].value = "Submit";

                        deleteRow('CodeTable', 0);

                        $('#btnsubmit').prop('disabled', null);
                        $('#CodeTable').html('');
                        $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP  </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        addTableRow('#CodeTable', 0);

                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Information Message', function (r) { });
                }
            });
        }
        function OnRadioClick(ratio) {
            deleteRow('CodeTable', 0);
            $('#ddlsemester').val("3");
            fngetbatchcodes("4");
            $('#ddlsemester').prop('disabled', 'disabled');
            $('#plus').prop('disabled', null);
            $('#minus').prop('disabled', null);
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#CodeTable').html('');
            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");



            if (ratio.value == "2") {
                //			$('#ddlbatch').val("0");
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                fngetbatchcodes("4");
                $('#plus').prop('disabled', 'disabled');
                $('#ddlsemester').prop('disabled', null);
                $('#minus').prop('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Update";
                $('#ddlclass').get(0).options.length = 0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                $('#ddlclass').focus();
                //			$('#ddlbatch').val("0");          
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#ddlclass').get(0).options.length = 0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");

            }
            $('#ddlclass').focus();
        }
        function FunctionDelete() {
            debugger;
            $.ajax({
                type: "POST",
                url: "highersecondarycoursemaster.aspx/FunctionDelete",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    debugger;
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
        }
        function fninsertcourse() {
            debugger;

            var table = document.getElementById('CodeTable');
            var count = table.rows.length

            if (count == 1) {
                alert('Please add course details.');
                return;
            }
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard.', 'Information Message', function (r) {
                });
                return;
            }
            var result;

            var rows = $("#CodeTable tr:gt(0)");
            if ($('input[name=radiobutton]:checked').val() == "2")
                debugger;
            FunctionDelete();

            rows.each(function (index) {
                debugger;
                var cd = "", code = "", ddomin = "", ddomax = "", owmin = "", owmax = "", pracmin = "", pracmax = "", actmin = "", actmax = "", projmin = "", projmax = "", tobmin = "", tobmax = "", hcwmin = "", hcwmax = "", othmin = "", othmax = "", themin = "", themax = "", oralmin = "", oralmax = "0", pramax = "", totalA = "0", oralmaxtotB = "0", oralmaxtotC = "0";
                $(this).children("td").each(function () {
                    debugger;

                    if (this.childNodes.length > 0) {
                        debugger;
                        if (this.childNodes[0].type == "text") {
                            debugger;
                            if (this.childNodes[0].name == "cd") {
                                debugger;
                                cd = this.childNodes[0].value;
                                if (cd == "") {
                                    jAlert('Please enter code', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "code") {
                                debugger;
                                code = this.childNodes[0].value;
                                if (code == "") {
                                    jAlert('Please enter subject code', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "ddo") {
                                debugger;
                                ddomin = this.childNodes[0].value;
                                if (ddomin == "") {
                                    jAlert('Please enter day to day observation marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "ow") {
                                debugger;
                                owmin = this.childNodes[0].value;
                                if (owmin == "") {
                                    jAlert('Please enter oral work marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "prac") {
                                debugger;
                                pracmin = this.childNodes[0].value;
                                if (pracmin == "") {
                                    jAlert('Please enter practical experince marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "act") {
                                debugger;
                                actmin = this.childNodes[0].value;
                                if (actmin == "") {
                                    jAlert('Please enter activity marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "proj") {
                                debugger;
                                projmin = this.childNodes[0].value;
                                if (projmin == "") {
                                    jAlert('Please enter project marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "tob") {
                                debugger;
                                tobmin = this.childNodes[0].value;
                                if (tobmin == "") {
                                    jAlert('Please enter test open book marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "hcw") {
                                debugger;
                                hcwmin = this.childNodes[0].value;
                                if (hcwmin == "") {
                                    jAlert('Please enter home class work marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "oth") {
                                debugger;
                                othmin = this.childNodes[0].value;
                                if (othmin == "") {
                                    jAlert('Please enter others marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }

                            else if (this.childNodes[0].name == "totA") {
                                debugger;
                                totalA = this.childNodes[0].value;
                                if (totalA == "") {
                                    jAlert('Please enter oral marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "the") {
                                debugger;
                                themin = this.childNodes[0].value;
                                if (themin == "") {
                                    jAlert('Please enter theory marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "op") {
                                debugger;
                                oralmin = this.childNodes[0].value;
                                if (oralmin == "") {
                                    jAlert('Please enter oral marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "pra") {
                                debugger;
                                pramax = this.childNodes[0].value;
                                if (pramax == "") {
                                    jAlert('Please enter minimum marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            //                                                                else if (this.childNodes[0].name == "MinMarks") {
                            //                                                                    oralmax = this.childNodes[0].value;
                            //                                                                    if (oralmax == "") {
                            //                                                                        jAlert('Please enter minimum marks', 'Information Message', function (r) {
                            //                                                                            this.childNodes[0].focus();
                            //                                                                        });
                            //                                                                        return;
                            //                                                                    }
                            //                                                                }
                            else if (this.childNodes[0].name == "totB") {
                                debugger;
                                oralmaxtotB = this.childNodes[0].value;
                                if (oralmaxtotB == "") {
                                    jAlert('Please enter semester marks', 'Informaion Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;

                                }
                            }
                            else if (this.childNodes[0].name == "totC") {
                                debugger;
                                oralmaxtotC = this.childNodes[0].value;
                                if (oralmaxtotC == "") {
                                    jAlert('Please enter Total marks', 'Informaion Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;

                                }
                            }
                            if (cd != "" && code != "" && ddomin != "" && owmin != "" && pracmin != "" && actmin != "" && projmin != "" && tobmin != "" && hcwmin != "" && othmin != "" && themin != "" && oralmin != "" && pramax != "" && totalA != "" && oralmaxtotB != "" && oralmaxtotC != "") {
                                debugger;
                                var rtn = "success";
                                var ListDetails = [
							$('#ddlbatch option:selected').val(),
							$('#ddlsemester option:selected').val(),
							code,
							ddomin, //3
							owmin,
							pracmin,
							actmin,
							projmin,
							tobmin, //8
							hcwmin, //9
							othmin, //10
							themin, //11
							oralmin, //12

                            pramax, //13
							$('input[name=radiobutton]:checked').val(), //14
							$('#ddlclass option:selected').val(), //15
							cd, //16
                            ];
                                $('#btnsubmit').prop('disabled', 'disabled');
                                var jsonText = JSON.stringify({ ilist: ListDetails });

                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "highersecondarycoursemaster.aspx/InsertupdateCourseDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function (msg) {
                                        debugger;

                                        if (msg.d == "-2")
                                            result = "1";
                                        else
                                            result = msg.d;
                                    },
                                    error: function (msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                                        });
                                        return;
                                    }
                                });
                            }
                        }
                    }
                });
            });
            //            e.StopProgation;

            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Subject already exists or Subject code already exists .', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtcode').focus();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Course details inserted.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "2":
                                    jAlert('Course details updated.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Course details  not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured 1', 'Error Message', function (r) {
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured 2', 'Error Message', function (r) {
                    });
                    return;
                }
            }
            else {
                jAlert('Error occured 3', 'Error Message', function (r) {
                });
                return;
            }
        }
        function fnGetExistingDetails() {
            debugger;
            if ($('input[name=radiobutton]:checked').val() == "2") {
                $('#ddlclass').focus();

                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select class.', 'Information Message', function (r) {
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    url: "highersecondarycoursemaster.aspx/GetExistingCourseDetails",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            //                            $('#CodeTable').show();
                            $('#CodeTable').html('');
                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ</td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                            if ($('#ddlsemester option:selected').val() == "3") {
                                $('#plus').prop('disabled', false);

                                $('#minus').prop('disabled', false);
                            }
                            else {
                                $('#plus').prop('disabled', 'disabled');

                                $('#minus').prop('disabled', 'disabled');
                            }
                            addTableRowwithvalue('#CodeTable', msg);
                        } else {
                            //                            deleteRow('CodeTable', 0);
                            jAlert('Record not found', 'Information Message', function (r) {
                            });

                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenCode')[0].value = item.ID;
            $('#ddlbatch')[0].value = item.BatchCode;
        }
        function CountTotal(id, count) {
            debugger;

            var Total_A = parseInt($('#txtNumericddo_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericddo_' + count).val()) +
            parseInt($('#txtNumericow_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericow_' + count).val()) +
            parseInt($('#txtNumericprac_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericprac_' + count).val()) +
            parseInt($('#txtNumericact_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericact_' + count).val()) +
            parseInt($('#txtNumericproj_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericproj_' + count).val()) +
            parseInt($('#txtNumerictob_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumerictob_' + count).val()) +
            parseInt($('#txtNumerichcw_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumerichcw_' + count).val()) +
             parseInt($('#txtNumericoth_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericoth_' + count).val());

            var Total_B = parseInt($('#txtNumericop_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericop_' + count).val()) +
            parseInt($('#txtNumericthe_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericthe_' + count).val()) +
            parseInt($('#txtNumericpra_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericpra_' + count).val());

            $('#txtNumerictotA_' + count)[0].value = Total_A;
            $('#txtNumerictotB_' + count)[0].value = Total_B;
            $('#txtNumerictotC_' + count)[0].value = Total_A + Total_B;
        }
        function addTableRow(jQtable, count) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:3%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left'>";
                            if ((count - 1) < 10)
                                tds += createTextboxwithvalueDisabled(count, "cd", "95%", '0' + (count - 1));
                            else
                                tds += createTextboxwithvalueDisabled(count, "cd", "95%", +(count - 1));
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += createTextboxwithvalue(count, "code", "90%", '');
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:5%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:8%;'align='left' >";
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totA' id='txtNumerictotA_" + count + "' style='width:70%' maxlength='4'  value='0' readonly/>";
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='width:7%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:7%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td style='width:7%;'align='left' >";
                            if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' readonly/>";
                            else
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='NA' />";
                            tds += "</td>";
                            break;
                        case 15:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totB' id='txtNumerictotB_" + count + "' style='width:70%' maxlength='4'  value='0' readonly/>";
                            tds += "</td>";

                            break;
                        case 16:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totC' id='txtNumerictotC_" + count + "' style='width:70%' maxlength='4'  value='0' readonly/>";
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
            $('#CodeTable tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function addTableRowwithvalue(jQtable, msg) {
            debugger;
            //            deleteRow('CodeTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;

                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;

                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:3%;'align='center'>";
                                //                                                                tds += createcheckBox(count, "_" + count);
                                if ($('#ddlsemester option:selected').val() == "3")
                                    tds += "<input type='checkbox' name=checkbox" + count + " id='chk" + count + "' value='' />";
                                else
                                    tds += "<input type='checkbox' name=checkbox" + count + " id='chk" + count + "' value='' disabled='disabled'/>";
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center'>";
                                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
                                    tds += createTextboxwithvalueDisabled(count, "cd", "95%", msg.d[z].SubjectCode);
                                else
                                    tds += createTextboxwithvalue(count, "cd", "95%", msg.d[z].SubjectCode);
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
                                    tds += createTextboxwithvalueDisabled(count, "code", "90%", msg.d[z].Title);
                                else

                                    tds += createTextboxwithvalue(count, "code", "90%", msg.d[z].Title);
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].DDOMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].DDOMaxMarks + "' readonly/>";
                                tds += "</td>";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].OWMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].OWMaxMarks + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].PRACMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].PRACMaxMarks + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].ACMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].ACMaxMarks + "' readonly/>";
                                tds += "</td>";

                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].PROMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].PROMaxMarks + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].TOBMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].TOBMaxMarks + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].HCWMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].HCWMaxMarks + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].OTHMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].OTHMaxMarks + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totA' id='txtNumerictotA_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].UniformFee + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].THEMaxMarks + "' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].THEMaxMarks + "' />";

                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].OPMaxMarks + "' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].OPMaxMarks + "' />";

                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].PRAMaxMarks + "' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:50%;text-transform: uppercase;' maxlength='2'  value='" + msg.d[z].PRAMaxMarks + "' />";
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totB' id='txtNumerictotB_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].UniformFee2 + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totB' id='txtNumerictotC_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].uniform + "' readonly/>";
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
            $('#CodeTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function keypress(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (control.id.indexOf('txtNumeric') != -1) {
                    if (key != 13) {
                        if (
						(key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
						(key == 8) || (key == 9) || (key == 12) || (key == 27) ||
						(key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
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
                        if (row.getAttribute("id") != "subTitle")
                            table.deleteRow(i);
                        //                        else if (aa1 == "1")
                        //                            table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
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
        function fnDownloadFile() {
            $.ajax({
                type: "POST",
                url: "highersecondarycoursemaster.aspx/DownloadFile",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    getExcelFile(0);
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { //$('#txtbatchno').focus();
                    });
                }
            });
        }
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = 0; //encodeURI(FileId);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";
            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='../reports/DownloadFileHandler.ashx?FileName=primaryMarksDetails.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        } 
    </script>
    <input type="hidden" id="hiddenBatchCode" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" id="hidden1" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master >> Higher Secondary Course Master </span>
    <div class="header" style="padding-left: 26%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr id="trpri">
                    <td id="Td1" style="display:none;">
                 <a  href="kindergardencourseMaster.aspx"> <input type="radio"  value="10" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('kindergardencourseMaster.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
            </td>
                <td id="g38" <%--style="display: none;"--%>>
                    <a href="PrePrimaryCourseMaster.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('PrePrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g39" <%--style="display: none;"--%>>
                    <a href="PrimaryCourseMaster.aspx">
                        <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('PrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g40" <%--style="display: none;"--%>>
                    <a href="CourseMaster.aspx">
                        <input type="radio"  value="4"  id="rbtterm" class="inputRadio" name="menu"
                            onclick="window.open('CourseMaster.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>&nbsp;&nbsp;
                </td>
                    <td id="g41" <%--style="display: none;"--%>>
                    <a href="highersecondarycoursemaster.aspx">
                        <input type="radio"  value="5" checked="checked" id="Radio2" class="inputRadio" name="menu"
                            onclick="window.open('highersecondarycoursemaster.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>&nbsp;&nbsp;
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Semester
                </td>
                <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnGetExistingDetails();">
                        <option value="3">First Unit Test</option>
                        <option value="1">First Semester</option>
                        <option value="4">Second Unit Test</option>
                        <option value="2">Second Semester</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Section&nbsp;
                </td>
                <td style="width: 8%;">
                    <select style="width: 150px;" class="form-control input-sm">
                        <option value="0">JR.COLLEGE</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Standard&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">SELECT</option>
                        <option value="1">XI-COM</option>
                        <option value="2">XI-SCI</option>
                        <option value="3">XI-ARTS</option>
                        <option value="4">XII-COM</option>
                        <option value="5">XII-SCI</option>
                        <option value="6">XII-ARTS</option>
                       
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%;">
            <%-- <tr>
                <td colspan="8" style="background-color: #D6E5F5; color: Navy;" align="Center">
                    SUBJECT CATEGORY
                </td>
                <td style="background-color:#D6E5F5;color:Navy;" align="right">
                    ALL EXAMS
                </td>
                <td align="left" style="background-color:#D6E5F5;color:Navy;">
                    <input type="checkbox" id="Checkbox11" onclick="funcheckall(this);" />
                </td>
                <td style="background-color:#D6E5F5;color:Navy;" colspan="2">
                </td>
            </tr>--%>
            <tr>
<%--                <td align="right" style="width: 246px">
                    Day To Day Observation -
                </td>
                <td align="left" class="style1">
                    <b>DDO</b>
                </td>--%>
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
            <tr>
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
                    <td class="style4" align="right">
                   Unit Test-
                </td>
                <td class="style5">
                    <b>UT</b>
                </td>
          
            </tr>
            <tr>
                  <td align="right">
                    Others -
                </td>
                <td>
                    <b>OTHR</b>
                </td>
                <td align="right" style="width: 246px">
                    Theory -
                </td>
                <td class="style1">
                    <b>WRITTEN</b>
                </td>
                <td class="style3" align="right">
                    Oral Practical -
                </td>
                <td>
                    <b>Oral </b>
                </td>
                <td class="style3" align="right">
                    Practical -
                </td>
                <td colspan="3">
                    <b>PRAC</b>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <div style="overflow: scroll">
            <table class="data-table" id="CodeTable" style="width: 110%">
                <tr>
                    <td colspan="3">
                    </td>
                    <td colspan="9" align="center" style="font-weight: bold;">
                        Formative Evaluation
                    </td>
                    <td colspan="5" align="center" style="font-weight: bold;">
                        Summative Evaluation
                    </td>
                </tr>
                <tr id="subTitle">
                    <td class="" style="width: 1%;" align="center">
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        Subject<br />
                        Code
                    </td>
                    <td class="" style="width: 15%;" align="center">
                        Subject Title
                    </td>
                   <%-- <td class="" style="width: 5%;" align="center">
                        DDO
                    </td>--%>
                    <td class="" style="width: 5%;" align="center">
                        O W
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        PRAC/EXP
                        
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        ACT
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        PROJ
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        TOB
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        HCW
                    </td>
                       <td class="" style="width: 5%;" align="center">
                    UT
                    </td>
                    <td class="" style="width: 5%;" align="center">
                        OTHR
                    </td>
                    <td class="" style="width: 8%; font-weight: bold;" align="center">
                        TOTAL<br />
                        (A)
                    </td>
                    <td class="" style="width: 7%;" align="center">
                        WRITTEN
                    </td>
                    <td class="" style="width: 7%;" align="center">
                        Oral
                    </td>
                    <td class="" style="width: 7%;" align="center">
                        PRAC
                    </td>
                    <td class="" style="width: 10%; font-weight: bold;" align="center">
                        TOTAL<br />
                        (B)
                    </td>
                        
                        <td class="" style="width: 10%; font-weight: bold;" align="center">
                        TOTAL<br />
                        (A)+(B)
                    </td>
                    <%--<td class="Label" style="width: 20%;">
                    <br />
                    Min Marks
                </td>--%>
                </tr>
            </table>
        </div>
        <table class="data-table" style="width: 100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" tabindex="-1" value="Submit" type="button" onclick="fninsertcourse();" />
                    <input class="button" tabindex="-1" id="btndownload" value="DownLoad File" type="button"
                        disabled="disabled" onclick="fnDownloadFile()" />
                    <%--<input class="button" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="window.location='../Master/CourseMaster.aspx'" />--%>
                    <input class="button btn-danger" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(0)" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

