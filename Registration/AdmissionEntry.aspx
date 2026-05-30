<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AdmissionEntry.aspx.cs" Inherits="Entry_AdmissionEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.4.0/css/font-awesome.min.css">
    <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
        .style1
        {
            width: 177px;
        }

    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $(function () {
                debugger;

                fnGetBankName();



                //                window.onload = function () {
                //                    debugger;
                // $('#itfee').hide();
                //  $('#itfee1').hide();
                $('#trcon').hide();
                $("#Textarea1").hide();
                $("#change1").hide();
                $("#card").hide();
                $("#txtd1").hide();

                $('#card1').hide();
                $("#txtdd1").hide();
                $("#txtdd2").hide();
                $('#chkdiscount').attr('disabled', 'disabled');
                $('#radio1').attr('checked', 'checked');
                $('#radio2').prop('checked', null);
                $('#radio3').prop('checked', null);
                $('#rbtdd').prop('checked', null);
                //window.oncontextmenu = function () {
                //    return false;
                //}

                // var session_value = '<%=Session["UserName"]%>';


                //  }

                var User = '<%=Session["UserName"]%>';
                if (User.toLowerCase().trim() !== "admin" && User.toUpperCase().trim() !== "SUPERADMIN" && User.toLowerCase().trim() !== "superadmin") {
                    debugger;
                    $('#rbtexisting').attr('disabled', 'disabled');
                }

                //   if (User !== "Shiwani" && User !== "Irisschool") {
                debugger;
                //                $('#itfee').hide();
                //                $('#itfee1').hide();
                //                } else {
                //                    $('#itfee').show();
                //                    $('#itfee1').show();
                //                }

                if (User.toLowerCase() == "admin" || User.toLowerCase() == "principal" || User.toLowerCase() == "superadmin") {
                    debugger;
                    //  $('#Checkbox2').attr('disabled', 'disabled');
                    //                    $("#txttrustdiscount").removeAttr("disabled");
                    //code by madhuri
                    $('#chkcon').on('change', function () {
                        debugger;
                        if (this.checked) {
                            $('#trcon').show();
                            $("#txttrustdiscount").removeAttr("disabled");
                        }
                        else {
                            $('#trcon').hide();
                            $("#txttrustdiscount").attr("disabled", "disabled");
                        }
                    });

                    //code by madhuri
                  

                } else {
                    //  $("#Checkbox2").removeAttr("disabled");
                    //                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#txttrustdiscount").attr("disabled", "disabled");

                }
                //                 $('#tdRTE').hide();

                //                   $("#Checkbox3").click(function () {
                //                    if ($(this).is(":checked")) {
                //                         $('#tdRTE').show();
                //                    } else {
                //                         $('#tdRTE').hide();
                //                    }
                //                });
                //            });




                $('#tdRTE').hide();
                $("#Checkbox3").click(function () {
                    if ($('#Checkbox3').is(":checked")) {
                        //  alert("Hello! I am an alert box!!");
                        $('#tdRTE').show();
                    } else {
                        $('#tdRTE').hide();
                    }
                });




                $("#Checkbox2").click(function () {
                    if ($(this).is(":checked")) {
                        $("#Checkbox4").prop('checked', false);
                        $("#txtfeepaid").val('0.00');
                        //                        $("#txttrustdiscount").removeAttr("disabled");
                        $("#txttrustdiscount").removeAttr("disabled");
                        $("#Textarea1").show();
                        $("#txttrustdiscount").focus();
                    } else {
                        $("#txttrustdiscount").attr("disabled", "disabled");
                        $("#Textarea1").hide();
                    }
                });
            });

            $("#rbtnew").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change").show();
                    $("#change1").hide();

                }

            });

            $('#rtedicount').click(function () {
                ($(this).is(":checked"))
                {
                    $("#chkdiscount").prop('disabled', false);
                }
            });

            $("#rbtexisting").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change1").show();
                    $("#change").hide();
                    $("#txtapplicant").prop('disabled', true);
                    $("#txtsurname").prop('disabled', true);
                    $("#txtname").prop('disabled', true);
                    $("#txtfathername").prop('disabled', true);

                }

            });


            $('#txtbank').hide();
            $('#txtrefund').hide();

            //$('#sdf').hide();
            $('#Charitable').hide();
            $('#Security').hide();
            $('#Deposit').hide();
            // $('#deve').hide();
            $('#Fees').hide();
            $('#txtdd').hide();
            $('#txtformnumber').focus();
            $('#txtadmissiondate').mask("99/99/9999", { placeholder: "DD/MM/YYYY" });
            $('#txtadmissiondate')[0].value = fngetDate();
            //            $('#txtsd').prop('disabled', 'disabled');
            //            $('#chkcanceladmsion').prop('disabled', true);
            fngetbatchcode($('input[name=Chknewupdate]:checked').val());

            $('#Checkboxcomp').on('change', function () {
                if (this.checked) {
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "1") {
                        if ($('#Checkboxcomp').prop("checked") == true && $('#Checkboxcomp').prop("checked") == true)
                            $('#txtitfee')[0].value = parseFloat($('#hiddenitlabfee')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
                        else
                            $('#txtitfee')[0].value = $('#hiddenitlabfee')[0].value;
                    }
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {

                    }


                }
                else {

                }
            });

            //            $('#txtapplicant').blur(function () {
            //                debugger;
            //                if ($('#txtapplicant')[0].value == "new") {
            //                    $('#txtadmissiondate').focus();
            //                }
            //                else {
            //                    $('#txtadmissiondate').attr("disabled","disabled");
            //                }
            //            });
            //            $('#txtapplicant').blur(function () {
            //                debugger;
            //                if (($('#txtapplicant')[0].value) != "" && ($('#txtapplicant')[0].value).toUpperCase() != "NEW") {
            //                    GetArrearsdata();
            //                }
            //            });
            $('#chkstatus1').on('change', function () {
                if (this.checked) {
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "1") {
                        if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
                            $('#txtbookfees')[0].value = parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
                        else
                            $('#txtbookfees')[0].value = $('#hiddenIDcard')[0].value;
                    }
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
                            $('#txtbookfees')[0].value = parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
                        else if ($('#chkstatus1').prop("checked") == true)
                            $('#txtbookfees')[0].value = $('#hiddenIDcard')[0].value;
                    }

                    onblurCalculation(this);
                }
                else {
                    if ($('#chkstatus2').prop("checked") == true && $('#chkstatus1').prop("checked") == false) {
                        jAlert('Please select Sem-I First', 'Information Message', function (r) {
                            $('#txtbookfees')[0].value = 0.00;
                        });
                        return;
                    }
                    $('#txtbookfees')[0].value = 0.00;
                    onblurCalculation(this);
                }
            });



            $('#chkstatus2').on('change', function () {
                if (this.checked) {
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "1") {
                        if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
                            $('#txtbookfees')[0].value = parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
                        else if ($('#chkstatus2').prop("checked") == true && $('#chkstatus1').prop("checked") == false) {
                            jAlert('Please select Sem-I First', 'Information Message', function (r) {
                                $('#txtbookfees')[0].value = 0.00;
                            });
                            return;
                        }
                    }
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
                            $('#txtbookfees')[0].value = parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
                        else if ($('#chkstatus1').prop("checked") == true)
                            $('#txtbookfees')[0].value = $('#hiddenIDcard')[0].value;
                    }
                    onblurCalculation(this);
                }
                else {
                    if ($('#chkstatus1').prop("checked") == true)
                        $('#txtbookfees')[0].value = $('#hiddenIDcard')[0].value;
                    else
                        $('#txtbookfees')[0].value = 0.00;
                    onblurCalculation(this);
                }
            });
            $('#chkstatus').on('change', function () {
                debugger;
                if (this.checked) {
                    $('#txttermfeeii')[0].value = $('#hiddebterm2')[0].value;
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        $('#txttermfeeii')[0].value = termfee2;
                    }
                    onblurCalculation(this);
                }
                else {
                    $('#txttermfeeii')[0].value = 0.00;
                    onblurCalculation(this);
                }
            });
            $('#Checkbox1').on('change', function () {
                if (this.checked) {
                    $('#txttermfeei')[0].value = $('#hiddebterm1')[0].value;
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        $('#txttermfeei')[0].value = termfee1;
                    }
                    onblurCalculation(this);
                }
                else {
                    $('#txttermfeei')[0].value = 0.00;
                    onblurCalculation(this);
                }
            });

            $('#txtnoofmonth').on('change', function () {
                debugger;
                if ($('#txtnoofmonth')[0].value < 7 && $('#txtnoofmonth')[0].value != 0) {
                    $('#Checkbox1').prop("checked", "checked");
                    $('#chkstatus').prop("checked", false);
                    $('#txttermfeei')[0].value = $('#hiddebterm1')[0].value;
                    $('#txttermfeeii')[0].value = "0";
                    $('#txtbookfees')[0].value = $('#hiddenexam')[0].value;

                    $('#chkstatus1').prop("checked", "checked");
                    $('#chkstatus2').prop("checked", false);

                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        $('#txttermfeei')[0].value = termfee1;
                    }
                    onblurCalculation(this);
                }
                else if ($('#txtnoofmonth')[0].value == "0") {
                    $('#Checkbox1').prop("checked", false);
                    $('#txttermfeei')[0].value = "0";
                    $('#txttermfeeii')[0].value = "0";
                    $('#txttermfeei')[0].value = "0";

                    $('#chkstatus1').prop("checked", false);
                    $('#chkstatus2').prop("checked", false);
                    $('#txtbookfees')[0].value = "0";


                }
                else {

                    $('#chkstatus').prop("checked", "checked");
                    $('#Checkbox1').prop("checked", "checked");
                    $('#txttermfeei')[0].value = $('#hiddebterm1')[0].value;
                    $('#txttermfeeii')[0].value = $('#hiddebterm2')[0].value;
                    $('#txtbookfees')[0].value = parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);

                    $('#chkstatus1').prop("checked", "checked");
                    $('#chkstatus2').prop("checked", "checked");

                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        $('#txttermfeeii')[0].value = termfee2;
                    }
                    onblurCalculation(this);
                }


                


            });








            fnImagesave();
            $('#txtchequedate')[0].value = fngetDate();
            //            $('#txtchequedate').datepicker({
            //                showOn: "button",
            //                buttonImage: "../Images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date",
            //                dateFormat: 'dd/mm/yy'
            //            });
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $('#txtdate').datepicker({
            //                dateFormat: 'dd/mm/yy'
            //            });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#tdremarks').empty();
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "");
            fnGetUniformType();
            fnAccessApply(Controlarr);
            $('#txtdate')[0].value = fngetDate();
            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }
            });
            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length > 0) {
                        fngetReceiptNo($('#txtreceiptno'));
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
            $("#txtchequedate").blur(function () {
                return validateDate($("#txtchequedate")[0].value, "#txtchequedate");
            });
            $("#txtduedate").blur(function () {
                return validateDate($("#txtduedate")[0].value, "#txtduedate");
            });

            $('#ddlbatch').blur(function () {
                onblurCalculation(0);
                $('#ddlclass').focus();
            });
            $('#txtapplicant').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter applicant', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else {
                        //fnGetStudentRef();

                    }
                }
            });
            $('#ddlclass').blur(function () {
                $('#ddldivision').focus();
            });
            $('#ddlclass').bind("change", function () {                
                if ($(this).val() != "0") {
                    fnGetAdmissionOpenCheck();
                    fnGetBookType();
                    fnGetDivision();                    
                    $('#ddldivision').focus();                    
                }                
            });
            $('#txtchequeno').blur(function () {
                if ($('#txtchequeno')[0].value != "6" && $('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0") {
                    //  checkLength($('#txtchequeno'));
                }
            });

            $('#txtchequeno').blur(function () {
                if ($('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0" && $('#txtchequeno')[0].value.length >= "4") {
                    $('#txtbankname').focus();
                }
            });
            $('#txtbankname').blur(function () {
                if ($('#txtbankname')[0].value == "" && $('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0") {
                    jAlert('Please enter bank name', 'Information Message', function (r) {
                        $('#txtbankname').focus();
                    });
                }
            });
            //$('#txtmothername').blur(function () {
            //    if ($('#txtmothername')[0].value == "") {
            //        jAlert('Please enter mother name', 'Information Message', function (r) {
            //            $('#txtmothername').focus();
            //        });
            //    }
            //});
            $('#txtbranch').blur(function () {
                if ($('#txtbankname')[0].value != "" && $('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0") {
                    if ($('#txtbranch')[0].value == "") {
                        jAlert('Please enter branch', 'Information Message', function (r) {
                            $('#txtbranch').focus();
                        });
                    }
                }
            });

            $('#ddldivision').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    fngebatch($('#ddlbatch option:selected')[0].text, $('#ddlclass option:selected')[0].text, $('#ddldivision option:selected')[0].text);


                }
            });

            $('#txtreceiptno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") {
                        jAlert('Please enter receipt no', 'Information Message', function (r) {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingReceiptDetails();

                    }
                }
            });
            $('#txtbookset').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbookset')[0].value != "")
                        $('#txtfeepaid').focus();
                }
            });
            $('#txtbookset').blur(function () {
                if ($('#txtbookset')[0].value != "")
                    $('#txtfeepaid').focus();
            });

            $('#ddldivision').blur(function () {
                if ($('#ddldivision')[0].value != "")
                    if ($('#ddlbatch option:selected').val() != "0")
                        if ($('#ddlclass option:selected').val() != "0")
                            GetRollNumber($('#txtnetpayable')[0]);
                if ($('#txtapplicant')[0].value == 'new' || $('#txtapplicant')[0].value == 'NEW') {
                    // GetFormNumber();
                }
                else {
                    //GetFormNumber();
                }
            });
            $('#txtapplicant').focus();
            $("#txtapplicant").live("keydown", function (e) {
                if (e.which == 9)
                    $('#txtapplicant').prop('disabled', true);
            });

            $('#txtapplicant').live("keydown", function (e) {
                if (e.keyCode == 13) {
                    debugger;
                    var keyCode = e.which;
                    //alert("Enter pressed");
                    if ($('#txtapplicant')[0].value == "new") {
                        $('#txtapplicant').prop('disabled', true);
                    }
                    else {
                        jAlert('Please enter proper code');
                        $('#txtapplicant').focus();


                    }

                    // return false; // prevent the button click from happening
                }
            });
            $('#txtsurname').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });
            $('#txtname').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });
            $('#txtfathername').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });
            $('#txtmothername').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });


            //            if(<%= Session["UserName"] %> == "admin")
            //            {
            //            $("#txtdate").attr('disabled',true);
            //            }
        });
        var discountamount = 0;
        function OnblurApplicant(fld) {
            //            fld.className = 'normalfld';
            if (LTrim(RTrim(('#txtapplicant')[0].value)) != "")
                fnenternewkeyword()
            else
                $('#txtapplicant').focus();
        }

        function fnGetStudentRef() {
            debugger;
            //alert('crap');
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/GetStudentCodeFromRef",
                data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "-10") {
                        jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                        });
                    }
                    else {
                        var studentcode = msg.d;
                        $('#txtapplicant')[0].value = studentcode;
                        fngetdataOnStudentCodeEnter();
                    }
                },
                error: function (msg) {
                }
            });

        }
        function fnGetBookType(selectval) {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetBookTypeWithClass",
		    data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlbooktype').get(0).options.length = 0
		            $('#ddlbooktype').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlbooktype').get(0).options[$('#ddlbooktype').get(0).options.length] = new Option(item.BookType, item.ID);
		            });
		            $('#ddlbooktype').bind("change", function () {
		                if ($(this).val() != "0") {
		                    fnGetbookfees();
		                }
		            });
		            $('#ddlbooktype').val(selectval);
		            $('#ddlbooktype').focus();
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error in book type', 'Error Message', function (r) {
		            $('#ddlbooktype').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetDivision(selectval) {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetDivision",
		    data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected')[0].text + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddldivision').get(0).options.length = 0
		            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
		            });
		            $('#ddldivision').val(selectval);
		            $('#ddldivision').focus();
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error in book type', 'Error Message', function (r) {
		            $('#ddldivision').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetAdmissionOpenCheck(selectval) {            
            $.ajax
                ({
                    type: "POST",
                    url: "AdmissionEntry.aspx/GetAdmissiondata",
                    data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected')[0].text + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {                        
                        if (msg.d == "1")
                        {
                            $('#btnsubmit').attr('disabled', null);
                            $('#ddlbatch').attr('disabled', null);
                            $('#ddlclass').attr('disabled', null);
                            $('#ddldivision').attr('disabled', null);
                        }                       
                        else
                        {
                            jAlert('This Standard is Admission  Closed', 'Information Message', function (r) {
                                $('#btnsubmit').attr('disabled', 'disabled');
                                //$('#ddlbatch').attr('disabled', 'disabled');
                                //$('#ddlclass').attr('disabled', 'disabled');
                                //$('#ddldivision').attr('disabled', 'disabled');
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error', 'Error Message', function (r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
        }        

        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AdmissionEntry.aspx/getbankname",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //                    $("#ddlstaandard").empty();
                    //                   $("#ddlstaandard").append("<option value='0'>--STANDARD--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#txtbankname").append("<option value='" + obj.bankname + "'>" + obj.bankname + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }




        function fngebatch(Batch, Standard, division) {
            debugger;
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/getlimitofstudent",
                data: "{Batch:'" + Batch + "',standard:'" + Standard + "',division:'" + division + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "1") {

                    }
                    if (msg.d == "2") {
                        jAlert('Division is Full Select Other Division.', 'Information Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                }
            });
        }

        function fnenternewkeyword() {
            if (RTrim(LTrim($('#txtapplicant')[0].value.toLowerCase())) == "new") {
                $('#txtsurname').prop("disabled", null);
                $('#txtfathername').prop("disabled", null);
                $('#txtmothername').prop("disabled", null);
                $('#txtname').prop("disabled", null);
                $('#txtsurname').addClass('inputText');
                $('#txtfathername').addClass('inputText');
                $('#txtmothername').addClass('inputText');
                $('#txtname').addClass('inputText');
                $('#txtsurname').css("background-color", "#FFFFFF");
                $('#txtfathername').css("background-color", "#FFFFFF");
                $('#txtmothername').css("background-color", "#FFFFFF");
                $('#txtname').css("background-color", "#FFFFFF");
                $('#txtsurname').focus();
            }
            else {
                if ($('#txtapplicant')[0].value.length > 5)
                    fngetdataOnStudentCodeEnter();
                else
                    $('#ddlbatch').focus();
            }
        }
        function fngetdataOnStudentCodeEnter() {
            $.ajax
		({
		    type: "POST",
		    data: "{student:'" + $('#txtapplicant')[0].value + "'}",
		    url: "AdmissionEntry.aspx/GetdetailsOnStudentEnter",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {

		        $('#txtapplicant').autocomplete
				({
				    source: msg.d,
				    selectFirst: true,
				    select: function (event, ui) {
				        $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
				        $('#txtsurname')[0].value = LTrim(RTrim(loc_array[3]));
				        $('#txtname')[0].value = ltrim(RTrim(loc_array[1]));
				        $('#txtfathername')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#txtmothername')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#ddlbatch').focus();
				        return false;
				    }
				});
		    },
		    error: function (msg) {

		    }
		});
        }
        function GetRollNumber(control) {
            $.ajax
		({
		    type: "POST",
		    data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
		    url: "AdmissionEntry.aspx/GetRollNumber",
		    contentType: "application/json;charset=utf-8",
		    success: function (msg) {
		        $('#txtrollnumber')[0].value = msg.d;
		    },
		    error: function (msg) {
		    }
		});
        }
        function fnImagesave() {
            debugger;
            var button = $('#img1'), interval;
            $.ajax_upload(button,
		{
		    action: 'FileHandler.ashx',
		    name: 'myfile',
		    onSubmit: function (file, ext) {
		    },
		    onComplete: function (file, response) {
		        button.removeClass('hover');
		        window.clearInterval(interval);
		        $('#img1').show();
		        $('#img1')[0].src = "../Images/Student/" + file;
		        $('#HiddenPhoto')[0].value = "../Images/Student/" + file;
		    }
		});
        }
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
        function fngetStudentCode(control) {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:0,surname:'" + $(control)[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        debugger;
				        var loc_array = ui.item.value.split('|');
				        $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[3]));
				        $('#txtapplicant').prop('disabled', 'disabled');
				        $('#txtsurname')[0].value = LTrim(RTrim(loc_array[0]));
				        $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
				        $('#txtfathername')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#txtmothername')[0].value = LTrim(RTrim(loc_array[2]));
				        // $('#img1')[0].value = LTrim(RTrim(loc_array[4]));
				        // $("#img1").attr("alt", loc_array[4]);

				        //document.getElementById('img1').src = 'loc_array[4])'
				        $("#img1").attr("src", LTrim(RTrim(loc_array[9])));

				        fnCheckDuplicateNEW();

				        $('#txtformnumber')[0].value = LTrim(RTrim(loc_array[4]));
				        $('#txtgrnumber')[0].value = LTrim(RTrim(loc_array[8]));
				        //				        $('#ddlbatch').focus();
				        if (($('#txtapplicant')[0].value) != "" && ($('#txtapplicant')[0].value).toUpperCase() != "NEW") {
				            GetArrearsdata(LTrim(RTrim(loc_array[4])));
				        }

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


        function fnCheckDuplicateNEW() {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/CheckDuplicateStudentCodeNEW",
		    data: "{StudentCode:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "1") {
		            jAlert('Student Code already exists.Due to chechk Bounce cannot take The admission.please pay the Bounce panulty of RS.500 and  then proceed.', 'Information Message', function (r) {

		                $('#hiddenstudentcode')[0].value = $('#txtapplicant')[0].value;
		                jConfirm('Student Code Acitivation?', 'Confirm Action', function (r) {
		                    if (r) {
		                        fnCheckadmissioncancelcheque($('#hiddenstudentcode')[0].value);
		                    }
		                });
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		        else if (msg.d == "0") {
		            // OnRadioClick(2);
		            $('#txtapplicant').focus();
		        }
		        else {
		            jAlert('Student Code already exists Contact to admin.', 'Information Message', function (r) {
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		    },
		    error: function (msg) {
		    }
		});
        }

        function fnCheckadmissioncancelcheque(dsgf) {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/CheckDuplicateStudentCodeNEW1",
		    data: "{StudentCode:'" + dsgf + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "1") {
		            jAlert('Student Has Been Activeted.', 'Information Message', function (r) {
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		        else {
		            jAlert('Student Has Not Active Contact to admin.', 'Information Message', function (r) {
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		    },
		    error: function (msg) {
		    }
		});
        }


        function fngetReceiptNo(control) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:14,surname:'" + $(control)[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d > 0) {
		            $(control).autocomplete
					({
					    source: msg.d,
					    select: function (event, ui) {
					        var loc_array = ui.item.value.split('|');
					        $(control)[0].value = LTrim(RTrim(loc_array[0]));
					        return false;
					    }
					});
		        }
		    },
		    error: function (msg) {
		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
		        });
		        return;
		    }
		});
        }
        function fnGetExistingDetails() {
            if (LTrim(RTrim($('#ddlbatch option:selected').val())) != "0") {

            }
        }
        function AssignvalueTextBoxes(item) {
            debugger;
            $('#ddlbatch')[0].value = item.BatchCode;
            //		$('#tdbatchfor')[0].textContent = item.BatchFor;
            //            if ($('#chkstatus').checked == 1) {
            //                $('#txtsd')[0].value = item.AccountId;
            //            }


            $('#txtlatefees')[0].value = item.LateFee;
            $('#txtsd')[0].value = item.AccountId;
            $('#txtrollnumber')[0].value = item.RollNumber;
            $('#txtadmissionfee')[0].value = item.AdmissionFee;
            $('#txtformfee')[0].value = item.PaidFeeNEW;
            $('#hiddenmonthfee')[0].value = item.monthfee;
            if ($('#txtnoofmonth')[0].value == "0" || $('#txtnoofmonth')[0].value == null) {
                $('#txtmonthfee')[0].value == 0.00;
            }
            else {
                $('#txtmonthfee')[0].value = item.monthfee;
            }
            $('#ddlcomputermonth')[0].value = item.num;
            $('#txtmaterial')[0].value = item.calenderfee;
            $('#txtidcardfee')[0].value = item.IDCardFee;
            $('#txtotherFee')[0].value = item.OtherFee;
            $('#txtdevelopment')[0].value = item.GrandBalance;
            $('#txtbookfees')[0].value = item.GrandBook;
            $('#txtsports')[0].value = item.GrandOther;
            $('#txtactivities')[0].value = item.GrandCalender;
            $('#txtuniformnoofset')[0].value = "1";
            $('#hiddenIDcard')[0].value = item.GrandBook;
            $('#hiddenIDcard1')[0].value = item.GrandBook;
            $('#Hiddentotal')[0].value = item.Charitablefee;
            $('#txtcharitablefee')[0].value = item.Charitablefee;

            //            $("#chkstatus1").attr("checked", true);
            //            $("#chkstatus2").attr("checked", true);

            if ($('#chkstatus1').prop("checked") == true)
                $('#txtbookfees')[0].value = item.GrandBook;

            $('#hiddenexam')[0].value = item.GrandBook;

            //if ($('#chkstatus1').checked == "1")
            if ($('#chkstatus2').prop("checked") == true)
                $('#txtbookfees')[0].value = (item.GrandBook * 2);
            else
                $('#txtbookfees')[0].value = "0.00";
            //            $('#txttermfeei')[0].value = item.TermFee;
            $('#hiddebterm1')[0].value = item.TermFee;
            if ($('#Checkbox1').checked == "1") {
                $('#txttermfeei')[0].value = item.TermFee;
            }
            else {
                $('#txttermfeei')[0].value = "0.00";
            }
            $('#hiddebterm2')[0].value = item.TermFee2;
            if ($('#chkstatus').checked == "1")
                $('#txttermfeeii')[0].value = item.TermFee2 + ".00";
            else
                $('#txttermfeeii')[0].value = "0.00";
            $('#hiddenitlabfee')[0].value = item.ComputerFee;
            if ($('#txtlabmonth')[0].value == "0" || $('#txtlabmonth')[0].value == null) {
                $('#txtitfee')[0].value = 0.00;
            }
            else {
                $('#txtitfee')[0].value = item.ComputerFee;
            }

            $('#txttotalfee')[0].innerHTML = item.TotalFee;
            if ($('#Hiddenbatchtotal')[0].value == "")
                $('#Hiddenbatchtotal')[0].value = "0";
            else
                $('#Hiddenbatchtotal')[0].value = item.TotalFee;
            onblurCalculation($('#txttotalfee')[0].innerHTML);
            $('#txtfeepaid')[0].value = $('#txtnetpayable')[0].value;
            romankey = item.Remark1;
            //            if ((romankey).toUpperCase() == "NR" || (romankey).toUpperCase() == "I" || (romankey).toUpperCase() == "V" || ($('#txtapplicant')[0].value).toUpperCase() == "NEW")
            //                $('#txtformnumber').attr('disabled', null);
            //            else
            //                $('#txtformnumber').attr('disabled', true);
            if (parseFloat($('#txtmonthfee')[0].value) == "0.00" || parseFloat($('#txtmonthfee')[0].value) == "0")
                $('#txtnoofmonth')[0].value = "0";
            $('#ddlclass').focus();
        }
        var romankey = "";
        function fnGetExistingReceiptDetails() {
            var loc_array = $('#txtreceiptno')[0].value.split('|');
            $('#txtreceiptno')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/GetExistingadmissionFormDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtreceiptno').focus();
                            OnRadioClick($('#rbtexisting'));
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }
        var termfee2 = 0, termfee1 = 0, idcardfee = 0;
        function AssignvalueTextBoxesReceiptDetails(item) {
            debugger;
            //            $('#itfee').hide();
            //            $('#itfee1').hide();
            $('#txtadmissiondate')[0].value = item.size;
            $('#txtCurrency')[0].value = item.AtktExamAttempt;
            $('#Textarea1')[0].value = item.institute;
            if ($('#Textarea1')[0].value != "") {
                $('#Textarea1').show();
            }
            if ($("#Checkbox2")[0].value != "") {
                $("#Checkbox2").prop('checked', false);
            }
            else { $("#Checkbox2").prop('checked', true); }
            if ($('#radio3')[0].value != "") {
                $("#radio3").prop('checked', true);

            }


            $('#txtreceiptno').attr("disabled", "disabled");

            $('#txtsurname').prop("disabled", "disabled");
            $('#txtfathername').prop("disabled", "disabled");
            $('#txtmothername').prop("disabled", "disabled");
            $('#txtname').prop("disabled", "disabled");
            $('#txtsd')[0].value = item.April;
            $('#txtdate')[0].value = item.CreatedDate;
            $('#ddlbatch')[0].value = item.BatchCode;
            $('#ddlbatch').attr("disabled", "disabled");
            //		$('#tdbatchfor')[0].textContent = item.BatchFor;
            $('#hiddenitlabfee')[0].value = item.ITFee;

            $('#hiddenmonthfee')[0].value = item.NewAmount;
            $('#Hiddenbatchtotal')[0].value = item.TotalFee;
            if (item.Source != "") {
                var id = item.Source;
                var Sem = id.split(',');
                for (var i = 0; i < Sem.length; i++) {
                    if (Sem[i] == "1")
                        $('#chkstatus1').prop('checked', true);
                    else if (Sem[i] == "2")
                        $('#chkstatus2').prop('checked', true);
                }
            }
            $('#txtlatefees')[0].value = item.LateFee;
            $('#txtrollnumber')[0].value = item.RollNumber;
            $('#txtrollnumber').prop("disabled", "disabled");
            $('#txtadmissionfee')[0].value = item.AdmissionFee;
            $('#txtformfee')[0].value = item.PaidFeeNEW;
            $('#txtmaterial')[0].value = item.CalenderFee;
            $('#hiddenIDcard')[0].value = item.Grandbookfees;
            $('#hiddenIDcard1')[0].value = item.Grandbookfees;
            termfee1 = item.GrandTermI;
            termfee2 = item.TermFee1;
            if (item.Charitablefee == "") {
                $('#Hiddentotal')[0].value = "0";
                $('#txtcharitablefee')[0].value = "0";
            }
            else {
                $('#Hiddentotal')[0].value = item.Charitablefee;
                $('#txtcharitablefee')[0].value = item.Charitablefee;
            }
            if (parseFloat(item.GrandBook) != "0.00" && parseFloat(item.GrandBook) != "0") {
                $('#txtbookfees')[0].value = item.GrandBook;
            }
            else {
                $('#chkstatus1').prop('checked', false);
                $('#txtbookfees')[0].value = "0.00";
                $('#chkstatus2').prop('checked', false);
                $('#txtbookfees')[0].value = "0.00";
            }
            //            $('#txttermfeei')[0].value = item.TermFee;
            if (parseFloat(item.TermFee) != "0.00" && parseFloat(item.TermFee) != "0") {
                $('#Checkbox1').prop('checked', true);
                $('#txttermfeei')[0].value = parseFloat(item.TermFee);
            }
            else {
                $('#Checkbox1').prop('checked', false);
                $('#txttermfeei')[0].value = "0.00";
            }

            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option value='" + item.BatchFor + "'>" + (item.BatchFor) + "</option>");
            $("#ddlclass").attr("disabled", "disabled");
            $('#txtlabmonth')[0].value = item.GrandComputer;
            if (parseFloat(item.GrandComputer) !== "0" || parseFloat(item.GrandComputer) !== "0.00" || parseFloat(item.GrandComputer) !== "") {
                //                $('#itfee').hide();
                //                $('#itfee1').hide();
                $('#Checkboxcomp').prop('checked', false);
            } else {
                //                $('#itfee').hide();
                //                $('#itfee1').hide();
                $('#Checkboxcomp').prop('checked', false);
            }
            $('#ddldivision').children('option').remove();
            $("#ddldivision").append('<option value="' + item.Division + '">' + item.Division + '</option>');
            $("#ddldivision")[0].value = item.Division;
            $('#hiddebterm1')[0].value = item.TermFee;
            $('#hiddebterm2')[0].value = item.TermFee2;
            if (parseFloat(item.TermFee2) != "0.00" && parseFloat(item.TermFee2) != "0") {
                $('#chkstatus').prop('checked', true);
                $('#txttermfeeii')[0].value = parseFloat(item.TermFee2);
            }
            else {
                $('#chkstatus').prop('checked', false);
                $('#txttermfeeii')[0].value = "0.00";
            }

            $('#txtitfee')[0].value = item.ComputerFee;
            $('#txtmonthfee')[0].value = item.monthfee;
            $('#ddlcomputermonth')[0].value = item.num;
            $('#txtotherFee')[0].value = item.OtherFee;
            $('#txtdevelopment')[0].value = item.GrandBalance;
            $('#txtbookfees')[0].value = item.GrandBook;
            $('#txtsports')[0].value = item.GrandOther;
            $('#txtactivities')[0].value = item.GrandCalender;
            $('#txtmaterial')[0].value = item.calenderfee;
            $('#txtnoofmonth')[0].value = item.NO;
            $('#txttotalfee')[0].innerHTML = item.TotalFee;
            $('#txtapplicant')[0].value = item.Applicant;
            $('#txtapplicant').attr("disabled", "disabled");
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#txtmothername')[0].value = item.MotherName;
            $('#hiddenBatchID')[0].value = item.ID;
            $('#txtgrnumber')[0].value = item.GRNumber;
            $('#txtformnumber')[0].value = item.FormNumber;
            $('#txtformnumber').prop("disabled", "disabled");
            // $('#txtformnumber').attr("disabled", "disabled");
            $('#txttrustdiscount')[0].value = item.DiscountFee;
            discountamount = item.DiscountFee;
            //code by madhuri
            if (parseFloat(item.DiscountFee) != "0.00" && parseFloat(item.DiscountFee) != "0" || item.Wednesday != "") {
                $('#chkcon').prop('checked', true);
                $('#txtcon')[0].value = item.Wednesday;
                $('#trcon').show();
                
            }
            else {
                $('#chkcon').prop('checked', false);
                $('#txtcon')[0].value = item.Wednesday;
                $('#trcon').hide();
               
            }
           // code by madhuri
            $('#txtcontact')[0].value = item.ContactNo;
            $('#txtmail')[0].value = item.EmailAddress;
            $('#txtcard')[0].value = item.Exam;


            $('#txtnetpayable')[0].value = item.NetFee + parseFloat($('#Hiddentotal')[0].value);

            $('#txtfeepaid')[0].value = item.PaidFee + parseFloat($('#Hiddentotal')[0].value);
            if ($('#txttrustdiscount')[0].value == "")
                $('#txttrustdiscount')[0].value = 0;
            if (item.RollNumber1 == 1)
                $('#radioamount').prop('checked', true);
            else if (item.RollNumber1 == 2)
                $('#radiopercent').prop('checked', true);
            RadioMenu();
            if (parseFloat($('#txttrustdiscount')[0].value) > 0) {
                $('#txtbalance')[0].value = (parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount) - parseFloat($('#txtfeepaid')[0].value));
            }
            else {
                $('#txtbalance')[0].value = (parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value));
            }

            if (item.DanceCode == 1) {
                debugger;
                $('#txtbank').hide();
                $('#txtdd').hide();
                $('#txtnotecurrency').show();
                $('#txtnotecurrency1').show();
                $('#radio1').attr('checked', 'checked');
                // $('input[name="modify_increase"]')[0].checked = true;
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd1').hide();
                $('#txtd1').hide();
                $('#tdbranch').hide();
            }
            if (item.DanceCode == 2) {
                $('#txtbank').show();
                $('#txtdd').show();
                $("#txtd1").show();
                $('#txtnotecurrency').hide();
                $('#tdbranch').show();
                $('#txtnotecurrency1').hide();
                $('#radio2').attr('checked', 'checked');
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd1').show();
                $('#txtdd')[0].innerHTML = "Cheque No";
            }
            if (item.DanceCode == 3) {
                $('#txtbank').show();
                $('#txtdd').show();
                $('#txtd1').show();
                $('#txtdd1').show();
                $('#tdbranch').hide();
                $('#radio3').attr('checked', 'checked');
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd')[0].innerHTML = "Reference No";
            }

            //dd
            if (item.DanceCode == 4) {
                $('#txtbank').show();
                $('#txtdd').show();
                $("#txtd1").show();
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#tdbranch').show();
                $('#rbtdd').attr('checked', 'checked');
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd1').show();
                $('#txtdd')[0].innerHTML = "DD No";
            }

            if (item.DanceCode == 5) {
                $('#txtbank').show();
                $('#txtdd').show();
                $('#txtd1').show();
                $('#txtdd1').show();
                $('#tdbranch').hide();
                $('#Radio4').attr('checked', 'checked');
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#card').hide();
                $('#card1').hide();
               
                $('#txtdd')[0].innerHTML = "Reference No";
            }


            $('#hiddenAmount')[0].value = item.PaidFee;
            $('#hiddenDate')[0].value = item.Date;
            $('#txtchequeno')[0].value = item.Thursday;


            $('#txtchequedate')[0].value = item.ChequeDate;

            $('#ddldivision').attr("disabled", "disabled");
            $('#txtbankname')[0].value = item.BankName;
            $('#txtbranch')[0].value = item.BranchName;
            if (item.Imagepath != null && item.Imagepath != "null" && item.Imagepath != "NULL" && item.Imagepath != "")
                $('#img1')[0].src = item.Imagepath;
            $('#HiddenPhoto')[0].value = item.Imagepath;
            $('#txtbookset')[0].value = item.BookSet;
            $('#txtidcardfee')[0].value = item.IDCardFee;
            $('#txtbookfee')[0].value = item.BookFee;

            $('#Hiddennoofset')[0].value = item.UniformSet;
            fnGetBookType(item.BookType);
            if (item.Isselected) {
                $('#chkdiscount').attr('checked', 'checked');
                $('#chkstatus').prop('disabled', true);
                $('#chkstatus1').prop('disabled', true);
                $('#chkstatus2').prop('disabled', true);
                $('#txttrustdiscount').attr('disabled', 'disabled');
            }
            else {
                $('#chkdiscount').prop('checked', null);
            }
            //            fnGetUniformType(item.UniformType);
            //            fnGetSize(item.size, item.UniformType);
            //            $('#txtuniformfee')[0].value = item.UniformFee;
            //            $('#txtuniformnoofset')[0].value = item.UniformSet;
            $('#txtuniformfee')[0].value = item.UniformFee;
            $('#txtuniformnoofset')[0].value = item.UniformSet;
            $('#ddluniformtype').val(item.UniformType);
            fnGetSize(item.Unifomrsize, item.UniformType);

            $('#txtuniformfee2')[0].value = item.UniformFee2;
            $('#txtuniformnoofset2')[0].value = item.UniformSet2;
            $('#ddluniformtype2').val(item.UniformType2);
            fnGetSize2(item.Unifomrsize2, item.UniformType2);

            var vall = item.size;
            //            $('#chkcanceladmsion').prop('disabled', true);
            $('#txtrefund')[0].value = "0.00";
        }
        function DoCalculationOnBlur(control) {
            $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
            var totalfee = parseFloat($('#txtadmissionfee')[0].value) + parseFloat($('#txtformfee')[0].value) + parseFloat($('#txtidcardfee')[0].value) + parseFloat($('#txtmaterial')[0].value) +
								   parseFloat($('#txtotherFee')[0].value) + parseFloat($('#txttermfeei')[0].value) + parseFloat($('#txttermfeeii')[0].value) +
								   parseFloat($('#txtmonthfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value) + parseFloat($('#txtitfee')[0].value) * parseFloat($('#txtlabmonth')[0].value) +
            //                                       parseFloat($('#txttuitionfee  ')[0].value) + 
								   parseFloat($('#txtuniformfee')[0].value) + parseFloat($('#txtbookfee')[0].value) +
								   parseFloat($('#txtbookfees')[0].value) + parseFloat($('#txtsports')[0].value) + parseFloat($('#txtactivities')[0].value)
								   + parseFloat($('#txtdevelopment')[0].value);
        }
        function OnRadioClick(ratio) {
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#tdremarks').empty();
            $('#txttrustdiscount')[0].value = "0";
            $('#txttrustdiscount').attr("disabled", null);
            $('#txtnoofmonth')[0].value = "1";
            $('#ddluniformtype').attr("disabled", null);
            $('#ddluniformsize').attr("disabled", null);
            $('#chkstatus1').prop('checked', false);
            $('#chkstatus2').prop('checked', false);
            $('#ddlbatch').val("0");
            $('#chkstatus').prop('checked', false);
            $('#txtarrears')[0].value = "0.00";
            $('#ddlbooktype').attr("disabled", null);
            $('#txtreceiptno').attr("disabled", null);
            //            $('#txtformnumber').attr('disabled', null);
            $('#txtapplicant').prop("disabled", null);
            $('#chkstatus').prop('disabled', null);
            $('#chkstatus1').prop('disabled', null);
            $('#chkstatus2').prop('disabled', null);
            fngetbatchcode($('input[name=Chknewupdate]:checked').val());
            $('#ddluniformtype').val("0");
            $('#ddluniformtype2').val("0");
            $('#ddluniformsize').val("0");
            $('#ddluniformsize2').val("0");
            $('#ddlcomputermonth').val("0");
            $('#ddlbooktype').val("0");
            $('#txtbookset')[0].value = "1";
            $('#txtuniformnoofset')[0].value = "1";
            $('#img1')[0].src = "../Images/boy_100x100.jpg"
            //		$('#tdbatchfor')[0].innerText = "";
            $('#txttotalfee')[0].innerText = "";
            $('#txttotalfee')[0].innerHTML = "0.00";
            $('#txttotalfee')[0].textContent = "";
            $('#ddldivision').val("0");
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#HiddenPhoto')[0].value = "";
            $('#txtdate')[0].value = fngetDate();
            $('#txtnoofmonth')[0].value = "1";
            $('#txtlabmonth')[0].value = "1";
            $('#btnstudent').hide();
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#txtreceiptno')[0].value = '000';
            $('#chkdiscount').prop('checked', null);
            $('#txtfeepaid')[0].value = "0.00";
            $('#txtbalance')[0].value = "0.00";
            $('#txtnetpayable')[0].value = "0.00";
            $('#txtadmissionfee')[0].value = "0.00";
            $('#txtformfee')[0].value = "0.00";
            $('#txtmaterial')[0].value = "0.00";
            $('#txttermfeei')[0].value = "0.00";
            $('#txtitfee')[0].value = "0.00";
            $('#txtidcardfee')[0].value = "0.00";
            $('#txttermfeeii')[0].value = "0.00";
            $('#txtotherFee')[0].value = "0.00";
            $('#txtbookfees')[0].value = "0.00";
            $('#txtdevelopment')[0].value = "0.00";
            $('#txtsports')[0].value = "0.00";
            $('#txtactivities')[0].value = "0.00";
            $('#txtmonthfee')[0].value = "0.00";
            $('#txtnoofmonth')[0].value = 1;
            $('#txtuniformfee')[0].value = "0.00";
            $('#txtbookfee')[0].value = "0.00";
            $('#txtlatefees')[0].value = "0.00";
            //            $('#chkcanceladmsion').prop('checked', null);
            if (ratio.value == "2") {
                $('#txttrustdiscount').attr('disabled', 'disabled');
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#txtrollnumber').prop('readonly', null);
                $('#txtarrears')[0].value = "0.00";
                $('#btnDelete').prop('disabled', null);
                $('#ddlbatch').val("0");
                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
                $('#txtnoofmonth')[0].value = "0";
                $('#txtlabmonth')[0].value = "0";

                //                $('#chkcanceladmsion').prop('disabled', null);
            }
            else {
                $('#btnDelete').attr('disabled', 'disabled');
                //                $('#chkcanceladmsion').attr('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Submit";
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#txtrollnumber').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#ddlbatch').val("0");
                $('#txtdate')[0].value = fngetDate();
                $('#txtapplicant').focus();
            }
            $('#txtrollnumber').prop("disabled", "disabled");
            //            $('#txtsurname').css("background-color", "#FFFFCC");
            //            $('#txtfathername').css("background-color", "#FFFFCC");
            //            $('#txtname').css("background-color", "#FFFFCC");
            //		$('#txtsurname').attr("disabled", "disabled");
            //		$('#txtfathername').attr("disabled", "disabled");
            //		$('#txtname').attr("disabled", "disabled");
        }
        function GetArrearsdata(control) {
            debugger;
            $.ajax
		({
		    type: "POST",
		    // data: "{student:'" + control + "'}",

		    data: "{student:'" + $('#txtapplicant')[0].value + "'}",

		    url: "AdmissionEntry.aspx/GetStudentArrearsdata",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "" && msg.d != "null") {
		            $('#txtarrears')[0].value = msg.d[0].Arrears;
		        }
		        else {
		            $('#txtarrears')[0].value = "0.00";
		        }
		    },
		    error: function (msg) {
		    }
		});
        }
        function onBlurvalidation(obj) {
            //            obj.className = 'normalfld';
            if (obj.value == "") {
                if (obj.id == "txtreceiptno") {
                    jAlert('Please enter receipt no.', 'Information Message', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return
                }
                if (obj.id == "txtrollnumber") {
                    jAlert('Please enter roll no.', 'Information Message', function (r) {
                        $('#txtrollnumber').focus();
                    });
                    return
                }
                //                if (obj.id == "txtformnumber") {
                //                    jAlert('Please enter form no.', 'Information Message', function (r) {
                //                        $('#txtformnumber').focus();
                //                    });
                //                    return
                //                }
                if (obj.id == "txtfeepaid") {
                    jAlert('Please enter paid Fees.', 'Information Message', function (r) {
                        $('#txtfeepaid').focus();
                    });
                    return
                }
            }
            else {
                if (obj.id == "txtformnumber" && $('input[name=name="Chknewupdate"]:checked').val() == 1) {
                    $.ajax
				({
				    type: "POST",
				    url: "AdmissionEntry.aspx/CheckDuplicateFormNumber",
				    data: "{FormNumber:'" + obj.value + "'}",
				    contentType: "application/json;charset=utf-8",
				    dataType: "json",
				    success: function (msg) {
				        if (msg != null) {
				            if (msg.d != null) {
				                switch (msg.d) {
				                    case "true":
				                        jAlert('Form number already exists.', 'Information Message', function (r) {
				                            $('#txtformnumber').focus();
				                        });
				                        return
				                        break;
				                    default:
				                        break;
				                }
				            }
				        }
				    },
				    error: function (msg) {
				    }
				});
                }
                else if (obj.id == "txtformnumber" && $('input[name=name="Chknewupdate"]:checked').val() == 2) {
                    $.ajax
				({
				    type: "POST",
				    url: "AdmissionEntry.aspx/CheckDuplicateFormNumberOnUpdation",
				    data: "{FormNumber:'" + obj.value + "',Applicant:'" + $('#txtapplicant')[0].value + "'}",
				    contentType: "application/json;charset=utf-8",
				    dataType: "json",
				    success: function (msg) {
				        if (msg != null) {
				            if (msg.d != null) {
				                switch (msg.d) {
				                    case "true":
				                        jAlert('Form number already exists.', 'Information Message', function (r) {
				                            $('#txtformnumber').focus();
				                        });
				                        return
				                        break;
				                    default:
				                        break;
				                }
				            }
				        }
				    },
				    error: function (msg) {
				    }
				});
                }
                if (obj.id == "txtrollnumber" && $('input[name=name="Chknewupdate"]:checked').val() == 1) {
                    $.ajax
				({
				    type: "POST",
				    url: "AdmissionEntry.aspx/CheckDuplicateRollNumber",
				    data: "{RollNumber:'" + obj.value + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',classid:'" + $('#ddlclass option:selected').text() + "'}",
				    contentType: "application/json;charset=utf-8",
				    dataType: "json",
				    success: function (msg) {
				        if (msg != null) {
				            if (msg.d != null) {
				                switch (msg.d) {
				                    case "true":
				                        jAlert('Roll number already exists.', 'Information Message', function (r) {
				                            $('#txtrollnumber').focus();
				                        });
				                        return
				                        break;
				                    default:
				                        break;
				                }
				            }
				        }
				    },
				    error: function (msg) {
				    }
				});
                }
            } //if blank
        }
        function StudentCodeValidation(obj) {
            debugger;
            //           obj.className = 'normalfld';
            if (obj.value != "") {
                if (obj.id == "txtapplicant" && $('input[name=name="Chknewupdate"]:checked').val() == 1) {
                    $.ajax
				({
				    type: "POST",
				    url: "AdmissionEntry.aspx/CheckDuplicateStudentCode",
				    data: "{StudentCode:'" + obj.value + "'}",
				    contentType: "application/json;charset=utf-8",
				    dataType: "json",
				    success: function (msg) {
				        if (msg != null) {
				            if (msg.d != null) {
				                switch (msg.d) {
				                    case "1":
				                        jAlert('Student Code already exists.Due to chechk Bounce cannot take The admission.please pay the Bounce panulty of RS.500 and  then proceed.', 'Information Message', function (r) {
				                            OnRadioClick(2);
				                            $('#txtapplicant').focus();
				                        });
				                    case "0":
				                        jAlert('Student Code already exists Contact to admin.', 'Information Message', function (r) {
				                            OnRadioClick(2);
				                            $('#txtapplicant').focus();
				                        });
				                        return
				                        break;
				                    default:
				                        break;
				                }
				            }
				        }
				    },
				    error: function (msg) {
				    }
				});
                }
            }
        }

        function StudentCodeValidation1(obj) {
            debugger;
            //           obj.className = 'normalfld';
            if (obj.value != "") {
                if (obj.id == "txtapplicant" && $('input[name=name="Chknewupdate"]:checked').val() == 1) {
                    $.ajax
				({
				    type: "POST",
				    url: "AdmissionEntry.aspx/CheckDuplicateStudentCode1",
				    data: "{StudentCode:'" + obj.value + "'}",
				    contentType: "application/json;charset=utf-8",
				    dataType: "json",
				    success: function (msg) {
				        if (msg != null) {
				            if (msg.d != null) {
				                switch (msg.d) {
				                    case "true":
				                        jAlert('Student Code already exists.Due to chechk Bounce cannot take The admission.please pay the Bounce panulty of RS.500 and  then proceed.', 'Information Message', function (r) {
				                            OnRadioClick(2);
				                            $('#txtapplicant').focus();
				                        });
				                        return
				                        break;
				                    default:
				                        break;
				                }
				            }
				        }
				    },
				    error: function (msg) {
				    }
				});
                }
            }
        }
//        function fninsertFormadmission() {
//            debugger;
//            fnImagesave();
//            var Trustdiscount = 0, duration = 0, amountad = 0, Exam = 0;
//            if ($("#txtdate")[0].value == "") {
//                jAlert('Please enter admission date', 'Information Message', function (r) {
//                    $('#txtdate').focus();
//                });
//                return;
//            }
//            if ($('#txtapplicant')[0].value == "") {
//                debugger;
//                jAlert('Please enter student code', 'Information Message', function (r) {
//                    // StudentCodeValidation($('#txtapplicant'));
//                    // StudentCodeValidation1($('#txtapplicant'));
//                    $('#txtapplicant').focus();
//                });
//                return;
//            }
//            if ($('#txtname')[0].value == "") {
//                jAlert('Please Enter first name.', 'Information Message', function (r) {
//                    $('#txtname').focus();
//                });
//                return;
//            }
//            if ($('#txtmothername')[0].value == "") {
//                jAlert('Please enter mother name', 'Information Message', function (r) {
//                    $('#txtmothername').focus();
//                });
//                return;
//            }

//            //            if ($('#txtfathername')[0].value == "") {
//            //                jAlert('Please Enter father name.', 'Information Message', function (r) {
//            //                    $('#txtfathername').focus();
//            //                });
//            //                return;
//            //            }
//            if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
//                jAlert('Please select standard.', 'Information Message', function (r) {
//                    $('#ddlclass').focus();
//                });
//                return;
//            }
//            if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") {
//                jAlert('Please select division.', 'Information Message', function (r) {
//                    $('#ddldivision').focus();
//                });
//                return;
//            }
//            if ($('#txtcontact')[0].value == "") {
//                jAlert('Please contact number.', 'Information Message', function (r) {
//                    $('#txtcontact').focus();
//                });
//                return;
//            }
//            if ($('#txtcontact')[0].value.length < 10) {
//                jAlert('Please Enter Proper Mobile No..', 'Information Message', function (r) {
//                    $('#txtcontact').focus();
//                });
//                return;
//            }


//            if ($('#txtfeepaid')[0].value == "") {
//                jAlert('Please enter paid Fees.', 'Information Message', function (r) {
//                    $('#txtfeepaid').focus();
//                });
//                return;
//            }
//            // onBlurvalidation($('#txtformnumber'));
//            if ($('#txtformnumber')[0].value == "") {
//                jAlert('Please enter form number', 'Information Message', function (r) {

//                    $('#txtformnumber').focus();
//                });
//                return;
//            }
//            if (parseFloat($('#txtrefund')[0].value) != "0" || parseFloat($('#txtrefund')[0].value != "0.00")) {
//                jAlert('Refund Fees should be 0.', 'Information Message', function (r) {
//                    $('#txtfeepaid').focus();
//                });
//                return;
//            }
//            if (($('#hiddenuniformsize')[0].value == $('#ddluniformsize option:selected').text()) && ($('#hiddenuniformid')[0].value == $('#ddluniformtype option:selected').val())) {
//                jAlert('Uniform for that size not remaining.', 'Information Message', function (r) {
//                    $('#hiddenuniformsize').focus();
//                });
//                return;
//            }
//            if ((parseFloat($('#txtfeepaid')[0].value) - parseFloat($('#hiddenuniformtotal')[0].value)) < parseFloat($('#Hiddentotal')[0].value)) {
//                jAlert('Please enter amount.', 'Information Message', function (r) {
//                    $('#txtfeepaid').focus();
//                });
//                return;
//            }
//            if ((parseFloat($('#Hiddentotal')[0].value) + parseFloat($('#hiddenuniformtotal')[0].value)) < parseFloat($('#txtfeepaid')[0].value)) {
//                if (parseFloat($('#txtfeepaid')[0].value + ".00") > parseFloat($('#txtnetpayable')[0].value)) {
//                    jAlert('Please enter amount.', 'Information Message', function (r) {
//                        $('#txtfeepaid').focus();
//                    });
//                    return;
//                }
//            }
//            if (parseFloat($('#txttrustdiscount')[0].value) != "0" || parseFloat($('#txttrustdiscount')[0].value) != "0.00")
//                Trustdiscount = $('input[name=radiobuttonType]:checked').val();
//            else
//                Trustdiscount = 0;
//            if (parseFloat($('#txtitfee')[0].value) == "0" || parseFloat($('#txtitfee')[0].value) == "0.00")
//                $('#txtlabmonth')[0].value = "0.00";
//            if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
//                Exam = 1 + "," + 2;
//            else if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == false)
//                Exam = 1;
//            else
//                Exam = 0;
//            var cancel_admission = 0;

//            //            if ($('#chkcanceladmsion')[0].checked == true)
//            //                cancel_admission = 1;
//            //            else
//            //                cancel_admission = 0;
//            var Isdiscount = 0;
//            if ($('#chkdiscount')[0].checked)
//                Isdiscount = 1;
//            if (parseFloat($('#txtmonthfee')[0].value) == "0.00" || parseFloat($('#txtmonthfee')[0].value) == "0")
//                $('#txtnoofmonth')[0].value = "0";

//            var uniform = 0;
//            if ($('#ddluniformtype').val() != "0" && $('#ddluniformtype2').val() != "0")
//                uniform = $('#ddluniformtype option:selected').val() + "," + $('#ddluniformtype2 option:selected').val();
//            else if ($('#ddluniformtype').val() != "0" && $('#ddluniformtype2').val() == "0")
//                uniform = $('#ddluniformtype option:selected').val();

//            var size = 0, unifrmfee = 0, NoUniset = 0;

//            if ($('#ddluniformsize').val() != "0" && $('#ddluniformsize2').val() != "0")
//                size = $('#ddluniformsize option:selected').val() + "," + $('#ddluniformsize2 option:selected').val();
//            else if ($('#ddluniformsize').val() != "0" && $('#ddluniformsize2').val() == "0")
//                size = $('#ddluniformsize option:selected').val();



//            if (parseFloat($('#txtuniformfee')[0].value) > "0" && parseFloat($('#txtuniformfee2')[0].value) > "0") {
//                unifrmfee = (parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtuniformnoofset')[0].value)) + (parseFloat($('#txtuniformfee2')[0].value) * parseInt($('#txtuniformnoofset2')[0].value));
//                NoUniset = parseInt($('#txtuniformnoofset')[0].value) + "," + parseInt($('#txtuniformnoofset2')[0].value);
//            }
//            else if (parseFloat($('#txtuniformfee')[0].value) > "0" && parseFloat($('#txtuniformfee2')[0].value) == "0") {
//                unifrmfee = parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtuniformnoofset')[0].value);
//                NoUniset = parseInt($('#txtuniformnoofset')[0].value);
//            }

//            $('#btnsubmit').attr('disabled', 'disabled');

//            var ListDetails = [$('#txtapplicant')[0].value, //0
//		   $('#txtsurname')[0].value,
//		   $('#txtname')[0].value,
//		   $('#txtfathername')[0].value, //3
//		   $('#ddlbatch option:selected').val(),
//		   $('#txtgrnumber')[0].value,
//		   $('#txtformnumber')[0].value, //6
//            //               $('#txttotalfee')[0].innerText
//			$('#txttotalfee')[0].innerText,
//		   $('#txttrustdiscount')[0].value,
//		   $('#txtnetpayable')[0].value, //9
//		   $('#txtfeepaid')[0].value,
//		   $('#txtbalance')[0].value,
//		   $('#txtchequeno')[0].value, //12
//		   $('#txtchequedate')[0].value,
//		   null,
//		   $('#txtbankname option:selected').text(), //15
//		   $('#txtbranch')[0].value,
//		   $('#txtreceiptno')[0].value,
//		   $('input[name=name="Chknewupdate"]:checked').val(), //18
//		   $('#hiddenAmount')[0].value,
//		   $('#hiddenDate')[0].value,
//		   $('#txtrollnumber')[0].value, //21
//		   $('#HiddenPhoto')[0].value,
//		   $('#txtdate')[0].value,
//		   $('#ddlclass option:selected').text(), //24
//		   $('#ddldivision option:selected').text(),
//		   $('#txtadmissionfee')[0].value,
//		   $('#txtmonthfee')[0].value, //27
//		   $('#txttermfeei')[0].value,
//		   $('#txtitfee')[0].value,
//		   $('#txtmaterial')[0].value, //30
//		   $('#txtidcardfee')[0].value,
//		   $('#txtnoofmonth')[0].value,
//		   uniform,     //$('#ddluniformtype option:selected').val(), //33
//		   unifrmfee,     //$('#txtuniformfee')[0].value,
//		   NoUniset,     //$('#txtuniformnoofset')[0].value,
//		   $('#ddlbooktype option:selected').val(), //36
//		   $('#txtbookfee')[0].value,
//		   $('#txtbookset')[0].value,
//		   Isdiscount, //39
//		   size,     //$('#ddluniformsize option:selected').text(),
//		   0, //$('#txttuitionfee')[0].value,
//		   $('#txttermfeeii')[0].value, //42
//		   $('#txtotherFee')[0].value,
//		   cancel_admission,
//		   $('#Hiddennoofset')[0].value,
//		   $('#txtbookfees')[0].value, //46
//		   $('#txtsports')[0].value,
//		   $('#txtactivities')[0].value, //48
//		   Trustdiscount,
//		   $('#txtformfee')[0].value, //50
//            //               duration
//		   $('#txtlabmonth')[0].value,
//		   $('#txtdevelopment')[0].value, //52
//		   Exam,
//		   $('#Hiddentotal')[0].value,
//           $('#txtsd')[0].value,       //55
//            // $('#txtcomment')[0].value,
//           $('#txtlatefees')[0].value, //56
//           $('input[name=radiobuttonType]:checked').val(), //57

//           $('#txtadmissiondate')[0].value, //58

//            $('input[name=radiobuttonType1]:checked').val(), //59
//            $('#txtCurrency')[0].value, //60

//             $('#txtcontact')[0].value, //61
//            $('#txtmail')[0].value, //62
//            $('#Textarea1')[0].value, //63
//            $('#txtcard')[0].value,//64
//            $('#txtmothername')[0].value

//		   ];
//            var jsonText = JSON.stringify({ ilist: ListDetails });
//            $.ajax
//		({
//		    type: "POST",
//		    data: jsonText,
//		    url: "AdmissionEntry.aspx/InsertupdateAdmissionForm",
//		    contentType: "application/json; charset=utf-8",
//		    dataType: "json",
//		    success: function (msg) {
//		        if (msg.d != "") {
//		            if (msg.d.toLowerCase() != "error") {
//		                if (msg.d != "null" && msg.d != null) {
//		                    if (msg.d == "-2") {
//		                        jAlert('Student already exists or form no. already exists .', 'Information Message', function (r) {
//		                            $('#txtapplicant').focus();
//		                        });
//		                    }
//		                    else if (msg.d == "-4") {
//		                        jAlert('Max number of student admitted into selected batch.', 'Information Message', function (r) {
//		                            $('#ddlbatch').focus();
//		                        });
//		                    }
//		                    else if (msg.d == "-1" || msg.d == "0") {
//		                        jAlert('Record not inserted,please contact to administrator.', 'Information Message', function (r) {

//		                            $('#ddlbatch').focus();
//		                        });
//		                    }
//		                    else {
//		                        switch ($('input[name=Chknewupdate]:checked').val()) {
//		                            case "1":
//		                                jAlert('Details inserted successfully. Receipt Number:' + msg.d, 'Information Message', function (r) {
//		                                    $('#txtreceiptno')[0].value = msg.d;
//		                                    $('#btnview').prop('disabled', null);
//		                                    $('#btnview').focus();
//		                                    if ($('#txtapplicant')[0].value.toLowerCase() == "new") {
//		                                        $('#btnstudent').show();
//		                                    }

//		                                    //  fnsendMessageforStudentAboutFeePaid();
//		                                });
//		                                break;
//		                            case "2":
//		                                jAlert('Admission Fees updated.', 'Information Message', function (r) {
//		                                    $('#btnview').prop('disabled', null);
//		                                    $('#btnview').focus();
//		                                    //fnsendMessageforStudentAboutFeePaid();

//		                                });
//		                                break;
//		                            default:
//		                                jAlert('Admission Fees  not updated.', 'Information Message', function (r) {

//		                                });
//		                                break;
//		                        }
//		                    }
//		                }
//		                else {
//		                    jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
//		                        $('#txtapplicant').focus();
//		                    });
//		                    return;
//		                }
//		            }
//		            else {
//		                jAlert('Error occured while inserting Admission Fees  details', 'Error Message', function (r) {
//		                });
//		                return;
//		            }
//		        }
//		        else {
//		            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
//		            });
//		            return;
//		        }
//		    },
//		    error: function (msg) {
//		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//		        });
//		        return;
//		    }
//		});
        //        }
        

        //new model
        function fninsertFormadmission() {
            debugger;
            fnImagesave();
            var Trustdiscount = 0, duration = 0, amountad = 0, Exam = 0;
            if ($("#txtdate")[0].value == "") {
                jAlert('Please enter admission date', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            if ($('#txtformnumber')[0].value == "") {
                jAlert('Please enter form number', 'Alert', function (r) {

                    $('#txtformnumber').focus();
                });
                return;
            }
            if ($('#txtapplicant')[0].value == "") {
                debugger;
                jAlert('Please enter student code', 'Information Message', function (r) {
                    // StudentCodeValidation($('#txtapplicant'));
                    // StudentCodeValidation1($('#txtapplicant'));
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtname')[0].value == "") {
                jAlert('Please Enter Student Name.', 'Information Message', function (r) {
                    $('#txtname').focus();
                });
                return;
            }
            if ($('#txtmothername')[0].value == "") {
                jAlert('Please Enter Mother name.', 'Information Message', function (r) {
                    $('#txtmothername').focus();
                });
                return;
            }
            if ($('#txtcontact')[0].value == "") {
                jAlert('Please Enter Father contact number.', 'Information Message', function (r) {
                    $('#txtcontact').focus();
                });
                return;
            }
            if ($('#txtcontact')[0].value.length < 10) {
                jAlert('Please Enter Proper Mobile No.', 'Information Message', function (r) {
                    $('#txtcontact').focus();
                });
                return;
            }
            if ($('#txtmail')[0].value == "") {
              jAlert('Please Enter Proper Email ID', 'Information Message', function (r) {
                  $('#txtmail').focus();
               });
               return;
            }
            



            //            if ($('#txtfathername')[0].value == "") {
            //                jAlert('Please Enter father name.', 'Information Message', function (r) {
            //                    $('#txtfathername').focus();
            //                });
            //                return;
            //            }
            if ($('#ddlbatch option:selected').text() == "0" || $('#ddlbatch option:selected').text().toLowerCase() == "select") {
                jAlert('Please Select Section.', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text().toLowerCase() == "select") {
                jAlert('Please Select Standard.', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text().toLowerCase() == "select") {
                jAlert('Please Select Division.', 'Information Message', function (r) {
                    $('#ddldivision').focus();
                });
                return;
            }
            
           
            // onBlurvalidation($('#txtformnumber'));
            
            if (parseFloat($('#txtrefund')[0].value) != "0" || parseFloat($('#txtrefund')[0].value != "0.00")) {
                jAlert('Refund Fees should be 0.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            if (($('#hiddenuniformsize')[0].value == $('#ddluniformsize option:selected').text()) && ($('#hiddenuniformid')[0].value == $('#ddluniformtype option:selected').val())) {
                jAlert('Uniform for that size not remaining.', 'Information Message', function (r) {
                    $('#hiddenuniformsize').focus();
                });
                return;
            }
            if ((parseFloat($('#txtfeepaid')[0].value) - parseFloat($('#hiddenuniformtotal')[0].value)) < parseFloat($('#Hiddentotal')[0].value)) {
                jAlert('Please enter amount.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            if ((parseFloat($('#Hiddentotal')[0].value) + parseFloat($('#hiddenuniformtotal')[0].value)) < parseFloat($('#txtfeepaid')[0].value)) {
                if (parseFloat($('#txtfeepaid')[0].value + ".00") > parseFloat($('#txtnetpayable')[0].value)) {
                    jAlert('Please enter amount.', 'Information Message', function (r) {
                        $('#txtfeepaid').focus();
                    });
                    return;
                }
            }
            if ($('#txtfeepaid')[0].value != "" || $('#txtfeepaid')[0].value == "0") {
                debugger;
                //get();
                //jConfirm('Are you sure to take the admission without paid fees is 0.00 ?', 'Alert', function (r) {
                //    if (r) {
                //        debugger;
                //        //$('#txtfeepaid').focus();
                //        return true;
                //    }
                //    else
                //    { return; }
                    
                //});
                //return false;
            }
            if ($('#txttotalfee')[0].value != "0" && $('#txttotalfee')[0].value != null) {
                if ($('#txtfeepaid')[0].value == "0" || $('#txtfeepaid')[0].value == "" || $('#txtfeepaid')[0].value == "0.00") {
                    if ($('#chkcon').prop('checked') == true) {
                        if (parseFloat($('#txtnetpayable')[0].value) != parseFloat($('#txttrustdiscount')[0].value)) {
                            jAlert('Please enter full discount amount.', 'Information Message', function (r) {
                                $('#txttrustdiscount').focus();
                            });
                            return;
                        }
                    }
                    else {
                        if ($('#txtfeepaid')[0].value != "0" || $('#txtfeepaid')[0].value != "0.00" || $('#txtfeepaid')[0].value != null) {
                            jAlert('Please enter amount.', 'Information Message', function (r) {
                                $('#txtfeepaid').focus();
                            });
                            return;
                        }
                    }
                }
            }
            if (parseFloat($('#txttrustdiscount')[0].value) != "0" || parseFloat($('#txttrustdiscount')[0].value) != "0.00")
                Trustdiscount = $('input[name=radiobuttonType]:checked').val();
                
            else
                Trustdiscount = 0;
            if (parseFloat($('#txtitfee')[0].value) == "0" || parseFloat($('#txtitfee')[0].value) == "0.00")
                $('#txtlabmonth')[0].value = "0.00";
            if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
                Exam = 1 + "," + 2;
            else if ($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == false)
                Exam = 1;
            else
                Exam = 0;
            var cancel_admission = 0;

            //            if ($('#chkcanceladmsion')[0].checked == true)
            //                cancel_admission = 1;
            //            else
            //                cancel_admission = 0;
            var Isdiscount = 0;
            if ($('#chkdiscount')[0].checked)
                Isdiscount = 1;
            if (parseFloat($('#txtmonthfee')[0].value) == "0.00" || parseFloat($('#txtmonthfee')[0].value) == "0")
                $('#txtnoofmonth')[0].value = "0";

            var uniform = 0;
            if ($('#ddluniformtype').val() != "0" && $('#ddluniformtype2').val() != "0")
                uniform = $('#ddluniformtype option:selected').val() + "," + $('#ddluniformtype2 option:selected').val();
            else if ($('#ddluniformtype').val() != "0" && $('#ddluniformtype2').val() == "0")
                uniform = $('#ddluniformtype option:selected').val();

            var size = 0, unifrmfee = 0, NoUniset = 0;

            if ($('#ddluniformsize').val() != "0" && $('#ddluniformsize2').val() != "0")
                size = $('#ddluniformsize option:selected').val() + "," + $('#ddluniformsize2 option:selected').val();
            else if ($('#ddluniformsize').val() != "0" && $('#ddluniformsize2').val() == "0")
                size = $('#ddluniformsize option:selected').val();



            if (parseFloat($('#txtuniformfee')[0].value) > "0" && parseFloat($('#txtuniformfee2')[0].value) > "0") {
                unifrmfee = (parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtuniformnoofset')[0].value)) + (parseFloat($('#txtuniformfee2')[0].value) * parseInt($('#txtuniformnoofset2')[0].value));
                NoUniset = parseInt($('#txtuniformnoofset')[0].value) + "," + parseInt($('#txtuniformnoofset2')[0].value);
            }
            else if (parseFloat($('#txtuniformfee')[0].value) > "0" && parseFloat($('#txtuniformfee2')[0].value) == "0") {
                unifrmfee = parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtuniformnoofset')[0].value);
                NoUniset = parseInt($('#txtuniformnoofset')[0].value);
            }

            $('#btnsubmit').attr('disabled', 'disabled');

            var ListDetails = [$('#txtapplicant')[0].value, //0
		   $('#txtsurname')[0].value,
		   $('#txtname')[0].value,
		   $('#txtfathername')[0].value, //3
		   $('#ddlbatch option:selected').val(),
		   $('#txtgrnumber')[0].value,
		   $('#txtformnumber')[0].value, //6
            //               $('#txttotalfee')[0].innerText
			$('#txttotalfee')[0].innerText,
		   $('#txttrustdiscount')[0].value,
		   $('#txtnetpayable')[0].value, //9
		   $('#txtfeepaid')[0].value,
		   $('#txtbalance')[0].value,
		   $('#txtchequeno')[0].value, //12
		   $('#txtchequedate')[0].value,
		   null,
		   $('#txtbankname option:selected').text(), //15
		   $('#txtbranch')[0].value,
		   $('#txtreceiptno')[0].value,
		   $('input[name=name="Chknewupdate"]:checked').val(), //18
		   $('#hiddenAmount')[0].value,
		   $('#hiddenDate')[0].value,
		   $('#txtrollnumber')[0].value, //21
		   $('#HiddenPhoto')[0].value,
		   $('#txtdate')[0].value,
		   $('#ddlclass option:selected').text(), //24
		   $('#ddldivision option:selected').text(),
		   $('#txtadmissionfee')[0].value,
		   $('#txtmonthfee')[0].value, //27
		   $('#txttermfeei')[0].value,
		   $('#txtitfee')[0].value,
		   $('#txtmaterial')[0].value, //30
		   $('#txtidcardfee')[0].value,
		   $('#txtnoofmonth')[0].value,
		   uniform,     //$('#ddluniformtype option:selected').val(), //33
		   unifrmfee,     //$('#txtuniformfee')[0].value,
		   NoUniset,     //$('#txtuniformnoofset')[0].value,
		   $('#ddlbooktype option:selected').val(), //36
		   $('#txtbookfee')[0].value,
		   $('#txtbookset')[0].value,
		   Isdiscount, //39
		   size,     //$('#ddluniformsize option:selected').text(),
		   0, //$('#txttuitionfee')[0].value,
		   $('#txttermfeeii')[0].value, //42
		   $('#txtotherFee')[0].value,
		   cancel_admission,
		   $('#Hiddennoofset')[0].value,
		   $('#txtbookfees')[0].value, //46
		   $('#txtsports')[0].value,
		   $('#txtactivities')[0].value, //48
		   Trustdiscount,
		   $('#txtformfee')[0].value, //50
            //               duration
		   $('#txtlabmonth')[0].value,
		   $('#txtdevelopment')[0].value, //52
		   Exam,
		   $('#Hiddentotal')[0].value,
           $('#txtsd')[0].value,       //55
            // $('#txtcomment')[0].value,
           $('#txtlatefees')[0].value, //56
           $('input[name=radiobuttonType]:checked').val(), //57

           $('#txtadmissiondate')[0].value, //58

            $('input[name=radiobuttonType1]:checked').val(), //59
            $('#txtCurrency')[0].value, //60

             $('#txtcontact')[0].value, //61
            $('#txtmail')[0].value, //62
            $('#Textarea1')[0].value, //63
            $('#txtcard')[0].value, //64
            $('#txtmothername')[0].value,
            $('#txtcon')[0].value    //66

		   ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
		({
		    type: "POST",
		    data: jsonText,
		    url: "AdmissionEntry.aspx/InsertupdateAdmissionForm",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d.toLowerCase() != "error") {
		                if (msg.d != "null" && msg.d != null) {
		                    if (msg.d == "-2") {
		                        jAlert('Student already exists or form no. already exists .', 'Information Message', function (r) {
                                    $('#txtapplicant').focus();
                                    $('#btnsubmit').prop('disabled', null);
		                        });
		                    }
		                    else if (msg.d == "-4") {
		                        jAlert('Max number of student admitted into selected batch.', 'Information Message', function (r) {
		                            $('#ddlbatch').focus();
		                        });
		                    }
		                    else if (msg.d == "-1" || msg.d == "0") {
		                        jAlert('Record not inserted,please contact to administrator.', 'Information Message', function (r) {

		                            $('#ddlbatch').focus();
		                        });
		                    }
		                    else {
		                        switch ($('input[name=Chknewupdate]:checked').val()) {
		                            case "1":
		                                jAlert('Details inserted successfully. Receipt Number:' + msg.d, 'Information Message', function (r) {
		                                    $('#txtreceiptno')[0].value = msg.d;
		                                    $('#btnview').prop('disabled', null);		                                   
		                                    $('#btnview').focus();
		                                    if ($('#txtapplicant')[0].value.toLowerCase() == "new") {
		                                        $('#btnstudent').show();
		                                    }

		                                    //  fnsendMessageforStudentAboutFeePaid();
		                                });
		                                break;
		                            case "2":
		                                jAlert('Admission Fees updated.', 'Information Message', function (r) {
		                                    $('#btnview').prop('disabled', null);
		                                    $('#btnview').focus();		                                   
		                                    //fnsendMessageforStudentAboutFeePaid();

		                                });
		                                break;
		                            default:
		                                jAlert('Admission Fees  not updated.', 'Information Message', function (r) {

		                                });
		                                break;
		                        }
		                    }
		                }
		                else {
		                    jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
		                        $('#txtapplicant').focus();
		                    });
		                    return;
		                }
		            }
		            else {
		                jAlert('Error occured while inserting Admission Fees  details', 'Error Message', function (r) {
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
        function ShowmodaldialogueBox() {
            if ($('#SelectRecipt option:selected').val() == 0) {
                jAlert('Please Select Receipt to Print:', 'Information Message', function (r) {
                });
                return;
            }
            debugger;
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',currentmonth:'" + $('#txtnoofmonth')[0].value + "',val:'" + $('#SelectRecipt option:selected').val() + "',radio: '" + $('input[name=radiobuttonType]:checked').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('#SelectRecipt option:selected').val() == 1)
                        window.open('../Entry/ReceiptViewer.aspx?FileName=admissionreceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if ($('#SelectRecipt option:selected').val() == 3)
                        window.open('../Entry/ReceiptViewer.aspx?FileName=Charitablereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if ($('#SelectRecipt option:selected').val() == 2)
                        window.open('../Entry/ReceiptViewer.aspx?FileName=UniformandBookreceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    
                    $('#btnmoti').prop('disabled', null);
                    $('#btnmoti').focus();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fnclick() {
            debugger;
            window.location = '../master/StudentsMaster.aspx?formno=' + $('#txtformnumber')[0].value;
        }
        //        function ValidateAlpha(evt) {
        //            var keyCode = (evt.which) ? evt.which : evt.keyCode
        //            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)

        //                return false;
        //            return true;
        //        }
        function GetFormNumber() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    data: "{student:'" + $('#txtapplicant')[0].value + "'}",
		    url: "AdmissionEntry.aspx/GetFormNo",
		    contentType: "application/json;charset=utf-8",
		    success: function (msg) {
		        debugger;
		        $('#txtformnumber')[0].value = msg.d;
		        //$('#txtformnumber').prop('disabled', false);
		    },
		    error: function (msg) {
		    }
		});
        }
        function onblurCalculation(fld) {
            debugger;

            if ($('#Hiddenbatchtotal')[0].value == "")
                $('#Hiddenbatchtotal')[0].value = "0";
            if ($('#Hiddentotal')[0].value == "")
                $('#Hiddentotal')[0].value = "0";
            //               if($('#'))
            if ($('#ddlcomputermonth')[0].value == "1") {
                if (parseInt($('#txtlabmonth')[0].value) > "12") {
                    jAlert('Total no of Month 12.', 'Information Message', function (r) {
                        $('#txtlabmonth').focus();
                    });
                    return;
                }
            }
            else if ($('#ddlcomputermonth')[0].value == "2") {
                if (parseInt($('#txtlabmonth')[0].value) > "4") {
                    jAlert('Total no of Month 4.', 'Information Message', function (r) {
                        $('#txtlabmonth').focus();
                    });
                    return;
                }
            }
            else if ($('#ddlcomputermonth')[0].value == "3") {
                if (parseInt($('#txtlabmonth')[0].value) > "2") {
                    jAlert('Total no of Month 2.', 'Information Message', function (r) {
                        $('#txtlabmonth').focus();
                    });
                    return;
                }
            }
            else if ($('#ddlcomputermonth')[0].value == "4") {
                if (parseInt($('#txtlabmonth')[0].value) > "1") {
                    jAlert('Total no of Month 1.', 'Information Message', function (r) {
                        $('#txtlabmonth').focus();
                    });
                    return;
                }
            }
            if (fld.id == "txtnoofmonth" || fld.id == "txtuniformnoofset") {
                if (fld.value == "")
                    fld.value = "1";
                $('#txtfeepaid').focus();
            }
            else {
                if (fld.value == "")
                    fld.value = "0.00";
            }
            //            $('#txtmonthfee')[0].value = 0.00;
            if ($('#txtnoofmonth')[0].value != "0" && $('#txtnoofmonth')[0].value != null) {
                $('#txtmonthfee')[0].value = parseInt(parseInt($('#hiddenmonthfee')[0].value) * parseInt($('#txtnoofmonth')[0].value));
            }
            else {
                $('#txtmonthfee')[0].value = 0.00;
            }
            if ($('#txtlabmonth')[0].value != "0" && $('#txtlabmonth')[0].value != null) {
                $('#txtitfee')[0].value = parseInt(parseInt($('#hiddenitlabfee')[0].value) * parseInt($('#txtlabmonth')[0].value));
            }
            else {
                $('#txtitfee')[0].value = 0.00;
            }
            var totalamount;
            totalamount = parseFloat($('#txtadmissionfee')[0].value == "" ? "0" : $('#txtadmissionfee')[0].value) +
            //                      parseFloat($('#txttuitionfee')[0].value == "" ? "0" : $('#txttuitionfee')[0].value) +
						parseFloat($('#txtformfee')[0].value == "" ? "0" : $('#txtformfee')[0].value) +
						(parseFloat($('#txtmonthfee')[0].value == "" ? "0" : $('#txtmonthfee')[0].value) +

					parseFloat($('#txttermfeei')[0].value == "" ? "0" : $('#txttermfeei')[0].value) +
					parseFloat($('#txttermfeeii')[0].value == "" ? "0" : $('#txttermfeeii')[0].value) +
					parseFloat($('#txtitfee')[0].value == "" ? "0" : $('#hiddenitlabfee')[0].value == "" ? "0" : $('#hiddenitlabfee')[0].value) * parseFloat($('#txtlabmonth')[0].value) +
					parseFloat($('#txtmaterial')[0].value == "" ? "0" : $('#txtmaterial')[0].value) +
					parseFloat($('#txtidcardfee')[0].value == "" ? "0" : $('#txtidcardfee')[0].value) +
                    			parseFloat($('#txtsd')[0].value == "" ? "0" : $('#txtsd')[0].value) +
					parseFloat($('#txtotherFee')[0].value == "" ? "0" : $('#txtotherFee')[0].value) +
					parseFloat($('#txtcharitablefee')[0].value == "" ? "0" : $('#txtcharitablefee')[0].value) +
					parseFloat($('#txtbookfees')[0].value == "" ? "0" : $('#txtbookfees')[0].value) +
					parseFloat($('#txtdevelopment')[0].value == "" ? "0" : $('#txtdevelopment')[0].value) +
					parseFloat($('#txtsports')[0].value == "" ? "0" : $('#txtsports')[0].value) +
					parseFloat($('#txtactivities')[0].value == "" ? "0" : $('#txtactivities')[0].value) +
					(parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
					parseInt($('#txtuniformnoofset')[0].value == "" ? "0" : $('#txtuniformnoofset')[0].value)) +
                    (parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
					parseInt($('#txtuniformnoofset2')[0].value == "" ? "0" : $('#txtuniformnoofset2')[0].value)) +
					(parseInt($('#txtbookfee')[0].value == "" ? "0" : $('#txtbookfee')[0].value) *
					parseInt($('#txtbookset')[0].value == "" ? "0" : $('#txtbookset')[0].value)));

            var uniformtotal = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
						parseInt($('#txtuniformnoofset')[0].value == "" ? "0" : $('#txtuniformnoofset')[0].value)) +
                        (parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
						parseInt($('#txtuniformnoofset2')[0].value == "" ? "0" : $('#txtuniformnoofset2')[0].value)) +
						(parseInt($('#txtbookfee')[0].value == "" ? "0" : $('#txtbookfee')[0].value) *
						parseInt($('#txtbookset')[0].value == "" ? "0" : $('#txtbookset')[0].value));
            $('#hiddenuniformtotal')[0].value = uniformtotal;
            //		var ttl= parseFloat(totalamount) - parseFloat($('#txttrustdiscount')[0].value);

            $('#txtnetpayable')[0].value = totalamount + ".00";
            $('#txttotalfee')[0].innerHTML = parseFloat($('#Hiddenbatchtotal')[0].value);
            RadioMenu();
            $('#txtbalance')[0].value = parseFloat(parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount)) - parseFloat($('#txtfeepaid')[0].value);
            if ((parseFloat(totalamount) - parseFloat(uniformtotal) - parseFloat(discountamount)) < parseFloat($('#txtcharitablefee')[0].value)) {
                jAlert('Please enter no of tuition month.', 'Information Message', function (r) {
                    $('#txtnoofmonth').focus();
                    onblurCalculation();
                });
                return;
            }
            if (parseFloat($('#txtfeepaid')[0].value) > parseFloat($('#txtnetpayable')[0].value) && (parseFloat($('#txttrustdiscount')[0].value) == "0" || parseFloat($('#txttrustdiscount')[0].value) == "0.00")) {
                if (parseFloat($('#txtfeepaid')[0].value + ".00") > parseFloat($('#txtnetpayable')[0].value)) {
                    jAlert('Please enter proper amount.', 'Information Message', function (r) {
                        $('#txtfeepaid').focus();
                    });
                    return;
                }
            }
            if (((parseFloat($('#txtfeepaid')[0].value) + parseFloat(discountamount)) > parseFloat($('#txtnetpayable')[0].value)) && (parseFloat($('#txttrustdiscount')[0].value) != "0.00")) {
                jAlert('Please enter proper amount.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            $('#txtbalance')[0].value = parseFloat(parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount)) - parseFloat($('#txtfeepaid')[0].value);
            if (parseInt($('#txtbalance')[0].value) < 0)
                $('#txtbalance')[0].value = "0.00";

            if ($('#Checkbox4').is(":checked")) {
                $('#txtfeepaid')[0].value = totalamount;
            }

            $("#Checkbox4").click(function () {
                if ($(this).is(":checked")) {
                    $("#txtfeepaid").attr("disabled", "disabled");
                    $('#txtfeepaid')[0].value = totalamount;
                }

                else {
                    $("#txtfeepaid").removeAttr("disabled");
                    $("#txtfeepaid").focus();
                }

            });

        }
        function OnDropdownChange(control) {
            if (control.value != "0") {
                if (control.id == "ddluniformtype" || control.id == "ddluniformtype2" || control.id == "ddlbooktype") {
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus(); $('#ddluniformtype2').val("0");
                        });
                        return;
                    }
                    if ($('#ddlbatch option:selected').val() == "0") {
                        jAlert('Please select batch.', 'Information Message', function (r) {
                            $('#ddlbatch').focus(); $('#ddluniformtype2').val("0");
                        });
                        return;
                    }
                    if ($('#ddlclass option:selected').val() == "0") {
                        jAlert('Please select standard', 'Information Message', function (r) {
                            $('#ddlclass').focus(); $('#ddluniformtype2').val("0");
                        });
                        return;
                    }
                }
                if (control.id == "ddluniformtype2") {
                    if ($('#ddluniformtype').val() == "0") {
                        jAlert('Please select form Type1', 'Information Message', function (r) {
                            $('#ddluniformtype').focus(); $('#ddluniformtype2').val("0");
                        });
                        return;
                    }
                }
                if (control.id == "ddluniformtype") {
                    fnGetSize();
                    $('#txtbookset').focus();
                }
                if (control.id == "ddlbooktype") {
                    fnGetbookfees();
                }
            }
            else {
                if ($('#ddluniformtype')[0].value == "0") {
                    $('#txtuniformfee')[0].value = "0.00";
                    $('#txtuniformnoofset')[0].value = "1";
                }
                if ($('#ddlbooktype')[0].value == "0") {
                    $('#txtbookfee')[0].value = "0.00";
                    $('#txtbookset')[0].value = "1";
                }
            }
        }
        function fnGetbookfees() {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetBookFees",
		    data: "{Booktype:'" + $('#ddlbooktype option:selected').val() + "',class_id:'" + $('#ddlclass option:selected').val() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "0" || msg.d == "0.00") {
		            jAlert('Record Not Found Please Create Book Master.', 'Error Message', function (r) {
		                $('#txtbookfee')[0].value = "0.00";
		            });
		            return;
		        }
		        else
		            $('#txtbookfee')[0].value = msg.d;
		    },
		    error: function () {
		    }
		});
        }
        function fnGetuniformfees() {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetUniformFees",
		    data: "{Uniformtype:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddluniformsize option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "0" || msg.d == "0.00") {
		            jAlert('Record Not Found. Please create uniform master.', 'Information Message', function (r) {
		                $('#txtuniformfee')[0].value = "0.00";
		            });
		            return;
		        }
		        else {
		            $('#txtuniformfee')[0].value = msg.d;
		        }
		    },
		    error: function () {
		    }
		});
        }
        function fnGetuniformfees2() {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetUniformFees",
		    data: "{Uniformtype:'" + $('#ddluniformtype2 option:selected').val() + "',size:'" + $('#ddluniformsize2 option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "0" || msg.d == "0.00") {
		            jAlert('Record Not Found. Please create uniform master.', 'Error Message', function (r) {
		                $('#txtuniformfee2')[0].value = "0.00";
		            });
		            return;
		        }
		        else {
		            $('#txtuniformfee2')[0].value = msg.d;
		        }
		    },
		    error: function () {
		    }
		});
        }
        function fnGetSize2(selectvals, val) {
            var UniformTypeID;
            if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                UniformTypeID = $('#ddluniformtype2 option:selected').val();
            }
            else {
                UniformTypeID = val;
                if (val == 0)
                    UniformTypeID = $('#ddluniformtype2 option:selected').val();
            }
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetSize",
		    data: "{UniformTypeID:'" + UniformTypeID + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddluniformsize2').get(0).options.length = 0
		            $('#ddluniformsize2').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformsize2').get(0).options[$('#ddluniformsize2').get(0).options.length] = new Option(item.size, item.size);
		            });
		            $('#ddluniformsize2').bind("change", function () {
		                if ($(this).val() != "0") {
		                    //		                    GetUniformAlert();
		                    fnGetuniformfees2();
		                }
		            });
		            $('#ddluniformsize2').val(selectvals);
		        }
		        else {

		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error1 ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformsize2').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetSize(selectvals, val) {
            var UniformTypeID;
            if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                UniformTypeID = $('#ddluniformtype option:selected').val();
            }
            else {
                UniformTypeID = val;
                if (val == 0)
                    UniformTypeID = $('#ddluniformtype option:selected').val();
            }
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetSize",
		    data: "{UniformTypeID:'" + UniformTypeID + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddluniformsize').get(0).options.length = 0
		            $('#ddluniformsize').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformsize').get(0).options[$('#ddluniformsize').get(0).options.length] = new Option(item.size, item.size);
		            });
		            $('#ddluniformsize').bind("change", function () {
		                if ($(this).val() != "0") {
		                    //		                    GetUniformAlert();
		                    fnGetuniformfees();
		                }
		            });
		            $('#ddluniformsize').val(selectvals);
		        }
		        else {

		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error2 ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformsize').focus();
		        });
		        return;
		    }
		});
        }
        function GetUniformAlert() {
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetUniformAlert",
		    data: "{uniform:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddluniformsize option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg != "null" && msg != null) {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    $('#hiddenuniform')[0].value = msg.d[0].UniformType;
		                    $('#hiddenuniformid')[0].value = msg.d[0].ID;
		                    $('#hiddenuniformsize')[0].value = msg.d[0].Source;
		                    $('#hiddenuniformset')[0].value = msg.d[0].num;
		                    if (msg.d[0].num <= 20) {
		                        jAlert("Uniform Stock Remaing:\t" + msg.d[0].num + "<br/> Uniform Type:\t " + msg.d[0].UniformType + "<br/> Uniform Size:\t " + msg.d[0].Source + "", "information message", function (r) {

		                        });
		                    }
		                    if (msg.d[0].num == 0) {
		                        $('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
		                        $('#ddluniformsize').get(0).options[0] = new Option("Select", "0");
		                    }
		                }
		            }
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformtype').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetUniformType(selectval) {
            var val = 0;
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetUniformType",
		    data: "{}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            //1
		            $('#ddluniformtype').get(0).options.length = 0
		            $('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformtype').get(0).options[$('#ddluniformtype').get(0).options.length] = new Option(item.UniformType, item.ID);
		            });
		            $('#ddluniformtype').bind("change", function () {
		                if ($(this).val() != "0") {
		                    fnGetSize(selectval, val);
		                }
		            });
		            $('#ddluniformtype').val(selectval);
		            //2
		            $('#ddluniformtype2').get(0).options.length = 0
		            $('#ddluniformtype2').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformtype2').get(0).options[$('#ddluniformtype2').get(0).options.length] = new Option(item.UniformType, item.ID);
		            });
		            $('#ddluniformtype2').bind("change", function () {
		                if ($('#ddluniformtype').val() == "0") {
		                    jAlert('Please select form Type1', 'Information Message', function (r) {
		                        $('#ddluniformtype').focus(); $('#ddluniformtype2').val("0");
		                    });
		                    return;
		                }
		                else if ($(this).val() != "0") {
		                    fnGetSize2(selectval, val);
		                }
		            });
		            $('#ddluniformtype2').val(selectval);
		        }
		        else {
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error3 ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformtype').focus();
		        });
		        return;
		    }
		});
        }
        function OnCheckBoxChange(control) {
            debugger;

            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please enter batch', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;

            }
            if ($("#chkdiscount").prop("checked", true)) {
                debugger;
                if (confirm('Please Confirm for RTE Student?')) {
                    // control.checked = false;
                    $('#chkdiscount').prop('checked', true);
                    // $('#chkdiscount').prop('disabled', 'disabled');
                    $('#rtedicount').prop('disabled', 'disabled');
                    funcyionn(control.checked);
                } else {
                    $('#chkdiscount').prop('checked', null);
                    $('#rtedicount').prop('checked', null);
                    $('#chkdiscount').prop('disabled', 'disabled');
                    //$('#rtedicount').prop('disabled', 'disabled');
                    $('#txtnoofmonth')[0].value = "1";
                    $('#txtlabmonth')[0].value = "1";
                    $('#txttrustdiscount').attr("disabled", null);
                    $('#chkstatus').prop('disabled', null);
                    $('#chkstatus1').prop('disabled', null);
                    $('#chkstatus2').prop('disabled', null);
                    fngetClassDetails();
                    fnGetExistingDetails();
                    return;
                }
            }

            function funcyionn(control) {
                debugger;
                // if (control.checked == "true") {

                $('#chkstatus').prop('disabled', true);
                $('#chkstatus1').prop('disabled', true);
                $('#chkstatus2').prop('disabled', true);
                $('#txtmonthfee')[0].value = "0";
                $('#txtnoofmonth')[0].value = "0";
                $('#txtadmissionfee')[0].value = "0.00";
                $('#txtformfee')[0].value = "0.00";
                $('#txttrustdiscount').attr('disabled', 'disabled');
                $('#txtmonthfee')[0].value = "0.00";
                $('#ddlcomputermonth').val("0");
                $('#txtmaterial')[0].value = "0.00";
                $('#txtotherFee')[0].value = "0.00";
                $('#txtbookfees')[0].value = "0.00";
                $('#Hiddentotal')[0].value = "0.00";
                $('#txtdevelopment')[0].value = "0.00";
                $('#txtsports')[0].value = "0.00";
                $('#txtactivities')[0].value = "0.00";
                $('#txtuniformnoofset')[0].value = "1";
                $('#hiddenIDcard')[0].value = "0.00";
                $('#txtidcardfee')[0].value = "0.00";
                $('#txtcharitablefee')[0].value = "0.00";
                $('#txttermfeei')[0].value = "0.00";
                $('#txttermfeeii')[0].value = "0.00";
                $('#txtitfee')[0].value = "0.00";
                $('#txtnoofmonth')[0].value = "0";
                $('#txtlabmonth')[0].value = "0";
                $('#txtnetpayable')[0].value = "0.00";
                $('#txtfeepaid')[0].value = "0.00";
                $('#txtbalance')[0].value = "0";
                //  }
                //else {
                //                    $('#txtnoofmonth')[0].value = "1";
                //                    $('#txtlabmonth')[0].value = "1";
                //                    $('#txttrustdiscount').attr("disabled", null);
                //                    $('#chkstatus').prop('disabled', null);
                //                    $('#chkstatus1').prop('disabled', null);
                //                    $('#chkstatus2').prop('disabled', null);
                //                    fngetClassDetails();
                //                    fnGetExistingDetails();
                //                }
            }
        }
        function DeleteReceipt() {
            jAlert('Do you want to Delete this Receipt Number:', 'ConfIrm Message', function (r) {
                PromptAlert();
            });
        }
        function PromptAlert() {
            jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function (r) {
                if (r) {
                    DeleteNewAdmissionRecept();
                    fndeleteClass(strClassID, strBatchID);
                }
            });
        }
        function DeleteNewAdmissionRecept() {
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtrollnumber')[0].value == "") {
                jAlert('Please enter Roll Number', 'Information Message', function (r) {
                    $('#txtrollnumber').focus();
                });
                return;
            }
            if ($('#ddldivision')[0].value == "") {
                jAlert('Please select division', 'Information Message', function (r) {
                    $('#ddldivision').focus();
                });
                return;
            }
            if ($('#txtreceiptno')[0].value == "") {
                jAlert('Please enter receipt no', 'Information Message', function (r) {
                    $('#txtreceiptno').focus();
                });
                return;
            }
            if ($('#txtformnumber')[0].value == "") {
                jAlert('Please enter form no', 'Alert', function (r) {
                    $('#txtformnumber').focus();
                });
                return;
            }
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard.', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/DeleteNewAdmssion",
                data: "{Applicant:'" + $('#txtapplicant')[0].value + "',ReceiptNo:'" + $('#txtreceiptno')[0].value + "',BatchID:'" + $('#hiddenBatchID')[0].value + "',Classid:'" + $('#ddlclass option:selected').val() + "',Roll_Number:'" + $('#txtrollnumber')[0].value + "',Division:'" + $('#ddldivision option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "',form_number:'" + $('#txtformnumber')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "0" || msg.d != "0.00") {
                        jAlert('New Admission record Deleted.', 'Information Message', function (r) {
                            OnRadioClick(2);
                        });
                        return;
                    }
                    else {
                        jAlert('Record not Deleted.', 'Information Message', function (r) {
                        });
                        return;
                    }
                },
                error: function () {
                }
            });
        }
        function divstudent() {
            var totalremainingstud = $('#hiddenAmount')[0].value;
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/divstudent",
                data: "{rollnumber:'" + $('#txtrollnumber')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (totalremainingstud >= 0) {
                        totalremainingstud -= $('#rollnumber')[0].value;
                        jAlert("Total student remaining:" + totalremainingstud, function (r) {

                        });
                    }
                    else {
                        jAlert("Student Distribution are full:" + totalremainingstud, function (r) {

                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                }
            });
        }

        //        function checkLength(el) {
        //            if (el[0].value.length != 6) {
        //                jAlert('please enter 6 digit value.', 'Information Message', function (r) {
        //                    $('#txtchequeno').focus();
        //                });
        //                return;
        //            }
        //        }

        function fngetClassDetails() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "AdmissionEntry.aspx/GetClassDetails",
		    data: "{Batchcode:'" + $('#ddlbatch option:selected').val() + "',Class:'" + $('#ddlclass option:selected')[0].text + "',Code:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            AssignvalueTextBoxes(msg.d[0]);
		        }
		        else {
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformtype').focus();
		        });
		        return;
		    }
		});
        }
        function RadioMenu() {
            debugger;
            if (parseFloat($('#txttrustdiscount')[0].value) == "0" || $('#txttrustdiscount')[0].value == "")
                discountamount = 0;
            $('#txtrefund')[0].value = "0.00";
            if ($('input[name=radiobuttonType]:checked').val() == "1") {
                if ($('#txttrustdiscount')[0].value != "0.00" && $('#txttrustdiscount')[0].value != "0") {
                    //                    var totalAmount = parseFloat($("#txttotalfee")[0].innerHTML);
                    var totalAmount = parseFloat($("#txtnetpayable")[0].innerHTML);

                    var specialamount = $('#txttrustdiscount')[0].value;
                    discountamount = parseFloat(specialamount);
                    $('#tdremarks').empty();
                }
            }
            if ($('#txttrustdiscount')[0].value == "0.00" || $('#txttrustdiscount')[0].value == "0") {
                $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                $('#tdremarks').empty();
            }
            if ($('input[name=radiobuttonType]:checked').val() == "2") {
                {
                    if ($('#txttrustdiscount')[0].value != "0.00" && $('#txttrustdiscount')[0].value != "0") {
                        //                        var totalAmount = parseFloat($("#txttotalfee")[0].innerHTML);
                        var totalAmount = parseFloat($("#txtnetpayable")[0].value);

                        var specialamount = $('#txttrustdiscount')[0].value;
                        var discount = ((parseFloat(specialamount) / 100) * parseFloat(totalAmount));
                        discountamount = parseFloat(discount);0
                        $('#tdremarks')[0].innerHTML = "This Student Is Discount for " + specialamount + " %";
                    }
                }
            }
            if ($('#txttrustdiscount')[0].value != "0.00" && $('#txttrustdiscount')[0].value != "0") {

                if (parseFloat(discountamount) >= parseFloat($("#txtnetpayable")[0].value)) {
                    $('#txtrefund')[0].value = parseFloat(discountamount) - parseFloat($("#txtnetpayable")[0].value);
                }
                else {
                    $('#txtrefund')[0].value = "0.00";
                }
                discountamount = parseFloat($('#txttrustdiscount')[0].value);
                $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount) - parseFloat($('#txtfeepaid')[0].value);
                if (parseInt($('#txtbalance')[0].value) < 0)
                    $('#txtbalance')[0].value = "0.00";
                if (parseFloat($('#txtrefund')[0].value) != "0.00" || parseFloat($('#txtrefund')[0].value) != "0") {
                    jAlert('Refund should be 0', 'Information Message', function () {
                        $('#ddluniformtype').attr("disabled", true);
                        $('#ddluniformsize').attr("disabled", true);
                        $('#ddlbooktype').attr("disabled", true);
                    });
                } else {
                    $('#ddluniformtype').attr("disabled", null);
                    $('#ddluniformsize').attr("disabled", null);
                    $('#ddlbooktype').attr("disabled", null);
                }
            }
        }


        function RadioMenu1(control) {
            debugger;
            if (control.value == 1) {
                $('#txtbank').hide();
                $('#txtdd').hide();
                $('#txtnotecurrency').show();
                $('#txtnotecurrency1').show();
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd1').hide();
                $('#txtdd2').hide();
                $('#txtd1').hide();
                $('#tdbranch').hide();
                if ($('#Checkbox2').is(":checked")) {
                    $("#txttrustdiscount").removeAttr("disabled");
                    $("#Textarea1").show();
                    $("#txttrustdiscount").focus();
                    $("#tdtxtarea").show();
                } else {
                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#Textarea1").hide();
                }


            }
            if (control.value == 4) {
                $('#txtbranch').show();
                $('#txtbank').show();
                $('#txtdd').show();
                $("#txtd1").show();
                $("#txtdd2").show();
                
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd1').show();
                $('#tdbranch').show();
                $('#txtdd')[0].innerHTML = "DD No";
                $('#txtchequeno').attr('maxlength', '6');
                if ($('#Checkbox2').is(":checked")) {
                    $("#txttrustdiscount").removeAttr("disabled");
                    $("#Textarea1").show();
                    $("#txttrustdiscount").focus();
                    $("#tdtxtarea").show();
                } else {
                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#Textarea1").hide();
                }



            }

            if (control.value == 2) {
                $('#txtbranch').show();
                $('#txtbank').show();
                $('#txtdd').show();
                $("#txtd1").show();
                $("#txtdd2").show();
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd1').show();
                $('#tdbranch').show();
                $('#txtdd')[0].innerHTML = "Cheque No";
                $('#txtchequeno').attr('maxlength', '6');
                if ($('#Checkbox2').is(":checked")) {
                    $("#txttrustdiscount").removeAttr("disabled");
                    $("#Textarea1").show();
                    $("#txttrustdiscount").focus();
                    $("#tdtxtarea").show();
                } else {
                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#Textarea1").hide();
                }



            }
            if (control.value == 3) {
                $('#txtbank').show();
                $('#txtdd').show();
                $('#txtd1').show();
                $('#txtdd1').show();
                $("#txtdd2").show();
                $('#tdbranch').hide();
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd')[0].innerHTML = "Reference No";
                $('#txtchequeno').attr('maxlength', '16');
                if ($('#Checkbox2').is(":checked")) {
                    $("#txttrustdiscount").removeAttr("disabled");
                    $("#Textarea1").show();
                    $("#txttrustdiscount").focus();
                    $("#tdtxtarea").show();
                } else {
                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#Textarea1").hide();
                }
            }

            if (control.value == 5) {
                $('#txtbranch').hide();
                $('#txtbank').show();
                $('#txtdd').show();
                $('#txtd1').show();
                $('#txtdd1').show();
                $('#tdbranch').hide();
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency1').hide();
                $('#card').hide();
                $('#card1').hide();
                $('#txtdd')[0].innerHTML = "Reference No";
                $('#txtchequeno').attr('maxlength', '16');
                if ($('#Checkbox2').is(":checked")) {
                    $("#txttrustdiscount").removeAttr("disabled");
                    $("#Textarea1").show();
                    $("#txttrustdiscount").focus();
                    $("#tdtxtarea").show();
                } else {
                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#Textarea1").hide();
                }
                $("#txtdd2").show();

                //New
                $("#upiModal").show();
                loadUPIQRCode();
                //end
            }
        }


        function loadUPIQRCode() {
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/GetQRCode",
                data: JSON.stringify({ amount: $("#txtfeepaid").val() }),
                contentType: "application/json; charset=utf-8",
                success: function (res) {
                    $("#upiQR").attr("src", res.d);
                }
            });
        }
        function closeModal() {
            $("#upiModal").hide();
        }
        function checkPayment() {

            // normally backend API check hota hai
            // but simple version me manual confirm

            if (confirm("Payment completed?")) {
                alert("Payment Successful");

                // amount set / confirm
                $("#txtfeepaid").val($("#txtfeepaid").val());

                closeModal();
            }
        }
        function getconputer(number) {
            debugger;
            var numhsd = number;
            var User = '<%=Session["UserName"]%>';
            var numhsd = number;

            //   if (User !== "Shiwani" && User !== "Irisschool") {
            //                $('#itfee').hide();
            //                $('#itfee1').hide();
            //            } else {
            //                $('#itfee').show();
            //                $('#itfee1').show();
            //            }

        }

        function getconputer1(number) {
            debugger;
            var numhsd = number;
            var User = '<%=Session["UserName"]%>';
            var numhsd = number;
            // if (User !== "Shiwani" && User !== "Irisschool") {
            //                $('#itfee').hide();
            //                $('#itfee1').hide();
            //            } else {
            //                $('#itfee').hide();
            //                $('#itfee1').hide();
            //            }

        }


        function fnsendMessageforStudentAboutFeePaid() {
            debugger;
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/newaddTOSessionMobile",
                data: "{AdmissionFormNo:'" + $('#txtformnumber')[0].value + "'}",
                // data: "{MobileNumber:'" + $('#txtContactNo')[0].value + "',PaidAmount: '" + $('#txtamounttopay')[0].value + "' }",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "101") {
                        jAlert('PLEASE SELECT VALID PHONE..!', 'Error  Message', function (r) {
                        });
                    }
                    if (msg.d == "100") {
                        jAlert('Your Admission Message has been sent.', 'Information Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key != 13) {
                    // if ((key >= 65 && key <= 90) || (key == 32) || (key == 39) || (key == 45) || (key == 46) || (key == 48) || (key == 8)) {
                    if ((key >= 65 && key <= 90) || (key >= 97 && key <= 122) || (key == 46)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            });
        }
        function chalnikal() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AdmissionEntry.aspx/getsee",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "") {
                        //jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                        //});
                        location.reload("AdmissionEntry.aspx");
                    }
                    else {
                        debugger;                       
                        //location.href = msg.d;
                        window.open(msg.d);                                                 
                    }
                }

            });
        } 
        function FnCheckLAstFmNo()
        {            
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/GetLastFormNumber",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    console.log("✅ Server responded:", response);
                    $("#txtFormLstNo").text(response.d);
                },
                error: function (xhr, status, error) {
                    console.error("❌ AJAX error:", error);
                    console.error(xhr.responseText);
                    $("#txtFormLstNo").text("Error calling server");
                }
            });
        }
    </script>
    <input type="hidden" id="hiddenuniformtotal" enableviewstate="true" />
       <input type="hidden" id="hiddenstudentcode" enableviewstate="true" />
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
     <input type="hidden" id="hiddenexam" enableviewstate="true" />
    <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      Registration >> Registration For New Admission </span>--%>
    <div class="header" style=" color: FloralWhite;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
     </center>
    </div>
    <div class="form">
        <table id="table1" style="width: 100%;" class="data-table">
            <tbody>
            <tr>
             <td colspan="4"  id="change">
                        <div style="font: bold 12px/30px Georgia,serif;">
                           <center> <span style="color:red; font-size:medium;"><strong>Admission Page&nbsp;</strong></span><span style="color:green; font-size:medium;"><strong>&nbsp; for New Student</strong></span> </center>                    
                        </div>
                    </td>
                    <td  colspan="4"  id="change1">
                        <div style="font: bold 12px/30px Georgia,serif;">
                           <center> <span style="color:Green; font-size:medium;"><strong>Enter</strong></span><span style="color:red; font-size:medium;"><strong>&nbsp;Reecipt No</strong></span> <span style="color:green; font-size:medium;"><strong>&nbsp;for</strong></span><span style="color:red; font-size:medium;"><strong>&nbsp;Receipt Information</strong></span> </center>                    
                        </div>
                    </td>
             <td colspan="2" id="Td2">
                        <div style="font: bold 12px/30px Georgia,serif;">
                           <center> <span style="color:red; font-size:medium;"><strong>Fees&nbsp;</strong></span><span style="color:green; font-size:medium;"><strong>&nbsp;Description</strong></span> </center>                    
                        </div> 
                    </td>

            </tr>
            <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Date
                    </td>
                    <td style="width: 205px" colspan=""><input id="txtdate" style="width: 180px;" class="form-control input-sm" /> <%--disabled="disabled"--%>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Receipt No
                    </td>
                    <td style="width: 180px;" colspan="">
                        <input id="txtreceiptno" onblur="onBlurvalidation(this);" class="form-control input-sm"
                            readonly="readonly" value="0" style="width: 180px;" display:inline;" />
                    </td>

                    
                        <td rowspan="16" colspan="2" align="left" style="width: 32%;">
                        <table class="data-table" style="width: 100%; border: 1px solid black;">
                            <tr>
                                <td style="width: 50%" align="right">
                                    &nbsp;Admission<label id="Label1" onclick="getconputer(this);" style="font-size: 13px;font-weight: 45;">&nbsp;Fee</label> &nbsp;
                                </td>
                                <td>
                                    <input id="txtadmissionfee" style="width: 145px;"
                                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" 
                                        value="0.00" onblur="onblurCalculation(this);" disabled="disabled" />
                                </td>
                            </tr>
                            <tr style="display:none">
                                <td style="width: 45%" align="right">
                                    &nbsp; Registration Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtformfee" style=" width: 145px;" class="form-control input-sm"
                                        onkeydown="fnNumericvalidation(this);" disabled="disabled" value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp;Tuition <label id="Label2" onclick="getconputer1(this);" style="font-size: 13px;font-weight: 45;">&nbsp;Fee</label>&nbsp;
                                </td>
                                <td>
                                    <input id="txtmonthfee" style="width: 145px;" class="form-control input-sm"
                                        onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    <input type="checkbox" id="Checkbox1" />
                                    &nbsp; Term Fee I&nbsp;
                                </td>
                                <td>
                                    <input id="txttermfeei" style="width: 145px;" class="form-control input-sm"
                                        disabled="disabled" onkeydown="fnNumericvalidation(this);" value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    <input type="checkbox" id="chkstatus" />&nbsp; Term Fee II&nbsp;
                                </td>
                                <td>
                                    <input id="txttermfeeii" class="form-control input-sm" style=" width: 145px;" disabled="disabled" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                   <%--         <tr style="display:none">
                                <td style="width: 45%; display:none" align="right">
                                    &nbsp; Computer&nbsp;
                                </td>
                                <td>
                                    <input id="txtitfee" class="form-control input-sm" style="background-color: Transparent;
                                        width: 145px; display:none" disabled="disabled" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        onblur="onblurCalculation(this);" />
                                </td>
                            </tr>--%>
                            <tr id="itfee">
                                <td style="width: 45%;" align="right">
                                 <input type="checkbox" id="Checkboxcomp" style="display:none;"/>
                                    &nbsp; &nbsp;&nbsp; Computer Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtitfee" class="form-control input-sm" style="width: 145px;" disabled="disabled" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr style="display:none">
                                <td style="width: 45%;" align="right">
                                    &nbsp; Computer Fee Type&nbsp;
                                </td>
                                <td>
                                    <select style="width: 145px;" id="ddlcomputermonth" disabled="disabled" class="form-control input-sm">
                                        <option value="0">SELECT</option>
                                        <option value="1">MONTHLY</option>
                                        <option value="2">QUARTERLY</option>
                                        <option value="3">HALF YEARLY</option>
                                        <option value="4">YEARLY</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; Lab Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtmaterial" class="form-control input-sm" style=" width: 145px;" disabled="disabled" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; I-Card & Class Photo&nbsp;
                                </td>
                                <td>
                                    <input id="txtidcardfee" style=" width: 145px;" class="form-control input-sm"
                                        disabled="disabled" onblur="onblurCalculation(this);" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; I.T Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtotherFee" style=" width: 145px;" onblur="onblurCalculation(this);"
                                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        disabled="disabled" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; Activity Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtactivities" style="width: 145px;" onblur="onblurCalculation(this);"
                                        disabled="disabled" class="form-control input-sm" disabled="disabled" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; Smart Class Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtsports" style="width: 145px;" onblur="onblurCalculation(this);"
                                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        disabled="disabled" />
                                </td>
                            </tr>
                            <tr>
                                  <td style="width: 45%" align="right">
                                   Exam&nbsp;
                                    Sem-I
                                    <input type="checkbox" id="chkstatus1" value="1" />
                                    Sem-II
                                    <input type="checkbox" id="chkstatus2" value="2"/>
                                </td>
                              <%--  <td style="width: 45%" align="right">
                                    &nbsp; Exam Fees&nbsp;<br />
                                    Sem-I
                                    <input type="checkbox" id="chkstatus1" value="1" />
                                    Sem-II
                                    <input type="checkbox" id="chkstatus2" value="2" />
                                </td>--%>
                                <td>
                                    <input id="txtbookfees" style="width: 145px;" onblur="onblurCalculation(this);"
                                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00"
                                        disabled="disabled" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right" id="sdf">
                                    &nbsp; Student Welfare Fund&nbsp;
                                </td>
                                <td id="deve">
                                    <input id="txtdevelopment" style="width: 145px;" onblur="onblurCalculation(this);"
                                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; No of Months<span style="color:red;">(Tuition)</span>&nbsp;
                                </td>
                                <td>
                                    <input id="txtnoofmonth" value="0" onblur="onblurCalculation(this);" style="width: 145px;"
                                        onkeydown="fnNumericvalidation(this);" class="form-control input-sm" />
                                </td>
                            </tr>
                            <tr id="itfee1">
                                <td style="width: 45%; ;" align="right" >
                                    &nbsp;No of Months<span style="color:red;">(Computer)</span>&nbsp;
                                </td>
                                <td>
                                    <input id="txtlabmonth" value="0" onblur="onblurCalculation(this);" style="width: 145px;"
                                        onkeydown="fnNumericvalidation(this);" class="form-control input-sm "  />
                                </td>
                            </tr>
                          
                            <tr >
                                <td style="width: 45%" align="right">
                                    &nbsp;&nbsp;
                                </td>
                                <td>
                                   &nbsp;&nbsp;
                                </td>
                            </tr>
                          
                            <tr style="display:none">
                                <td style="width: 45%" align="right" id="Charitable">
                                    &nbsp; Charitable Fees&nbsp;
                                </td>
                                <td id="Fees">
                                    <input id="txtcharitablefee" style="background-color: Transparent; width: 145px;"
                                        onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" />
                                </td>
                            </tr>
                        </table>

                        <table class="data-table" style="width: 100%; display:none" border: 1px solid black;">
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; Book Type
                                </td>
                                <td>
                                    <select style="width: 145px;" id="ddlbooktype" onchange="OnDropdownChange(this);"
                                        onblur="onblurCalculation(this);" class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; Book Fees
                                </td>
                                <td>
                                    <input id="txtbookfee" style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 45%" align="right">
                                    &nbsp; No Of Sets
                                </td>
                                <td>
                                    <input id="txtbookset" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                                        value="1" onblur="onblurCalculation(this);" class="form-control input-sm" maxlength="3" />
                                </td>
                            </tr>
                        </table>

                        <table class="data-table" style="width: 100%; display:none; border: 1px solid black;">
                            <tr>
                                <td align="center" colspan="3">
                                    <b>Uniform & PT Uniform</b>
                                </td>
                            </tr>
                            <tr>
                                <td width="25px;" align="right">
                                    &nbsp; Type
                                </td>
                                <td style="width: 140px;">
                                    <select style="width: 145px;" id="ddluniformtype" onchange="OnDropdownChange(this);"
                                        class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                                <td style="width: 140px;">
                                    <select style="width: 145px;" id="ddluniformtype2" onchange="OnDropdownChange(this);"
                                        class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td width="25px;" align="right">
                                    &nbsp; Size
                                </td>
                                <td style="width: 140px;">
                                    <select style="width: 145px;" id="ddluniformsize" class="form-control input-sm" onblur="onblurCalculation(this);">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                                <td style="width: 140px;">
                                    <select style="width: 145px;" id="ddluniformsize2" class="form-control input-sm"
                                        onblur="onblurCalculation(this);">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td width="25px;" align="right">
                                    &nbsp; Fees
                                </td>
                                <td style="width: 140px;">
                                 <input id="txtuniformfee" style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" />
                                </td>
                                <td style="width: 140px;">
                                <input id="txtuniformfee2" style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td width="25px;" align="right">
                                    &nbsp; Sets
                                </td>
                                <td style="width: 140px;">
                                    <input id="txtuniformnoofset" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                          value="1" onblur="onblurCalculation(this);" class="form-control input-sm" maxlength="3" />
                                </td>
                                <td style="width: 140px;">
                                    <input id="txtuniformnoofset2" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                          value="1" onblur="onblurCalculation(this);" class="form-control input-sm" maxlength="3" />
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Applicant
                    </td>
                    <td class="col-sm-2">
                        <input id="txtapplicant"  class="form-control input-sm" value="NEW" disabled style="width: 180px;" />
                    </td>
                    <td style="width: 275px;" align="right" >
                      <span >Form No&nbsp;&nbsp;</span>
                      <font color="red" style="font-size:larger">*</font>
                      </td>
                      <td>                   
                          <div style="display: flex; gap: 5px; align-items: center;">
                          <input id="txtformnumber" class="form-control input-sm" maxlength="10" style="width: 136px;" />
                          <input type='button' class='btn btn-default glow-on-hover' data-toggle='modal' id='btnCheckLastFRMNo' data-target='#myModal' value="👁" onclick="FnCheckLAstFmNo()"/>
                          </div>
                      </td>

                     <td align="right" style="width:100px; display:none;" >
                     <div style="float:left; display:none;">
                         <asp:Label ID="lb1" runat="server"> Arrears</asp:Label>
                     </div>
                     <div style="float: right; width:121px;  display:none;">
                        <input id="txtarrears" disabled="disabled" class="form-control input-sm" onblur="onblurCalculation(this);"style="width: 125px" onkeydown="fnNumericvalidation(this);" value="0.00" />
                     </div>
                    </td>

                   

                  <%--  <td class="style1">
                        <input id="Text1" onblur="StudentCodeValidation(this);" class="form-control input-sm"
                            style="width: 145px" />
                    </td>--%>





                    <%--<td style="width: 205px;">
                        &nbsp;<span>Arrears&nbsp;&nbsp;<span style="display: inline-block;">
                            <input id="txtarrears" disabled="disabled" class="form-control input-sm" onblur="onblurCalculation(this);"
                                style="width: 145px" onkeydown="fnNumericvalidation(this);" value="0.00" /></span></span>
                        </td>--%>

                </tr>
                <tr>
                   
                    <td style="width: 170px; text-align:right;" >
                        Student Name
                        <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 170px;" >
                        <input id="txtname" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" style="width: 180px;"/>
                    </td>
                     <td style="width: 275px; text-align:right;"  >
                        Surname
                    </td>
                    <td style="width: 275px; " >
                        <input id="txtsurname" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);"  style="width: 180px;"/>
                    </td>
                    
                </tr>

             
              
               
                <tr>
                <td style="width: 170px; " align="right" >
                        Father Name
                </td>
                <td style="width: 170px; " >
                        <input id="txtfathername" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" style="width: 180px;"/>
                </td>
                <td style="width: 170px; " align="right">
                        Mother Name
                        <font color="red" style="font-size:larger">*</font>
                </td>
                <td style="width: 170px; " >
                        <input id="txtmothername" class="form-control input-sm" onKeyPress="return ValidateAlpha(event);" style="width: 180px;"/>
                </td>
                 


               </tr>
                
                <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                       Father Contact Number
                       <font color="red" style="font-size:larger">*</font>
                 </td>
                 <td style="width: 205px;" >
                        <input id="txtcontact" style="width: 180px;" class="form-control input-sm"   maxlength="10" onkeydown="fnNumericvalidation(this);"  />
                 </td>
                    <td style="width: 275px;" align="right">
                        E-mail <b>:</b> <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 205px;"> 
                      <input id="txtmail" style="width: 180px;text-transform: lowercase;"  placeholder="Enter valid email" class="form-control input-sm" />
                    </td>
                </tr>
                  <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Section
                        <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 205px;" >
                        <select id="ddlbatch" style="width: 180px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Standard
                        <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 205px;" >
                        <select id="ddlclass" style="width: 180px;" onchange="fngetClassDetails();" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </td>

                    <td rowspan="3" style="width: 275px; display:none" align="center">
                        <img style="width: 120px; height: 120px; border: 1px dotted #1593c7;" alt="" id="img1"
                            src="../Images/boy_100x100.jpg" /><b style="color: Red">Upload Photo</b>
                    </td>


                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Division
                        <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 205px;" >
                        <select id="ddldivision" style="width: 180px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </td>

                     <td class="col-sm-2" align="right" style="width: 18%">
                        Roll No
                        <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 205px;" >
                        <input id="txtrollnumber" style="width: 180px;" disabled="disabled" class="form-control input-sm" />
                    </td>

                </tr>


                <tr style="display:none">
                    <td class="col-sm-2" align="right" style="width: 18%">
                        GR No
                    </td>
                    <td style="width: 205px;" colspan="2">
                        <input id="txtgrnumber" class="form-control input-sm" disabled="disabled" style="width: 180px;"/>
                    </td>
                    
                </tr>
              
                <tr style="display:none">
                    <td class="col-sm-2" align="right" style="width: 18%">
                     Form No
                    </td>
                    <td style="width: 205px;" colspan="2">
                        <input  class="form-control input-sm" maxlength="6" style="width: 180px;" disabled="disabled" />
                    </td>
                    <td style="width: 275px;" align="right" >
                        <span style="display:none">Late Fees&nbsp;&nbsp;<span style="display:none">
                            <input id="txtlatefees" onblur="onblurCalculation(this);" style="width: 180px;" onkeydown="fnNumericvalidation(this);"
                                class="form-control input-sm" value="" />
                        </span></span>
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Total Yearly Fees 
                    </td>
                    <td id="txttotalfee" style="width: 205px; color:Red; font-weight:bold;" >
                        0.00
                    </td>
                    <td style="width: 275px;" align="right">
                        Selected Amount
                        <td>
                         <input id="txtnetpayable" class="form-control input-sm" disabled="disabled" style="width: 180px;" onkeydown="fnNumericvalidation(this);" value="0.00" />
                        </td>
                    </td>

                </tr>
                <tr >
                    <td class="col-sm-2" align="right" style="width: 18%">
                         Concession Amount
                        <input type="radio" class="Label" checked="checked" value="1" id="radioamount" onclick="RadioMenu();"
                            name="radiobuttonType" style="display:none" />&nbsp;&nbsp; 
                            <span style="display:none;">Percent&nbsp;<input type="radio" class="Label"
                   
                   value="2" id="radiopercent" onclick="RadioMenu(); onblurCalculation(0)" name="radiobuttonType" /></span>
                    </td>
                    <td class="style1" style="width: 18%">
                  
                  <input id="txttrustdiscount" onblur="RadioMenu(this);onblurCalculation(0);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" style="width: 145px;   display: inline-block;" value="0" disabled="disabled" />
                  <%--code by madhuri--%>
                &ensp;Tick <input type="checkbox" id="chkcon" value="1" />
                  <%--code by madhuri--%>
                    </td>

                    <td style="width: 205px; display:none;">
                        &nbsp;  <span style="display:none;">  &nbsp; <input type="checkbox" id="Checkbox2" value="1" name="radiobutton1" onclick="EnableDisableTextBox(this)"/></span>
                        <span style="display:none;"><span style="display: inline-block;">Concession&nbsp;</span >
                          &nbsp;  <span>  &nbsp; <input type="checkbox" id="Checkbox3" value="1" name="radiobutton2"/></span><span style="display: inline-block;">RTE&nbsp;</span ></span>
                        </td>
                    <td style="width: 275px; display:none;" align="right">
                         <input type="checkbox" style="display:none;" id="Checkbox4" value="1" name="radiobutton1" /></span> &nbsp;  
                    </td>
                    <td align="right">
                    Paid Fees
                    <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td>
                     <input id="txtfeepaid" onblur="onblurCalculation(this);" style="width: 180px;" onkeydown="fnNumericvalidation(this);"
                         class="form-control input-sm" value="0.00" />
                    </td>
                </tr>

                     <tr>
                    <td class="col-sm-2" align="right" style="width: 18%">
                       Selected Balance
                    </td>
                    <td style="width: 205px;" >
                        <input id="txtbalance" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"style="width: 180px;"  disabled="disabled" value="0.00" />
                    </td>
                    <%--<td style="width: 275px;" display:"null" align="right">
                        <span>Refund Fees&nbsp;&nbsp;<span style="display: inline-block;">
                            <input id="txtrefund" onblur="onblurCalculation(this);" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                                disabled="disabled" class="form-control input-sm" value="0.00"  />
                        </span></span>
                    </td>--%>

                    <td align="right">
                    Mode of Payment
                    </td>
                   
                    <td style="width: 275px; display:none" align="right" id="span1" >
                        <span>Admission Date&nbsp;&nbsp;<span style="display: inline-block;">
                    <input id="txtadmissiondate" style="width: 180px;" class="form-control input-sm" />
                        </span></span>
                    </td>




                      <td class="form-control input-sm" align="left" style=" border-bottom: none;"  >
                          Cash<input type="radio" class="Label" checked="checked" value="1" id="radio1" onclick="RadioMenu1(this);"
                          name="radiobuttonType1" />
                          Cheque/DD<input type="radio" class="Label"
                          value="2" id="radio2" onclick="RadioMenu1(this);" name="radiobuttonType1" />  
                          <span style="display:none;"> Online<input type="radio" class="Label"
                          value="3" id="radio3" onclick="RadioMenu1(this);" name="radiobuttonType1" /></span>        
                         <span style="display:none;">  DD<input type="radio" class="Label"
                          value="4" id="rbtdd" onclick="RadioMenu1(this);" name="radiobuttonType1" />  </span>      
                          UPI<input type="radio" class="Label"
                          value="5" id="Radio4" onclick="RadioMenu1(this);" name="radiobuttonType1" />

                    </td>

                </tr>
                <tr id="Tr1">
                 
                </tr>

                 
               <tr >
                  
                    <td class="col-sm-2" align="right" style="width: 18%" id="card">
                        Refrence No.
                    </td>
                    <td style="width: 205px;" id="card1">
                        <input id="txtcard" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            maxlength="16" style="width: 145px" />
                    </td>
                    
             
                  <td class="col-sm-2" align="right" style="width: 18%" id="txtdd">
                        Cheque No
                    </td>
                    <td style="width: 205px;"  id="txtd1">
                        <input id="txtchequeno" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            maxlength="16" style="width: 145px" />
                    </td>

                    <td style="width: 275px;" align="right" id="txtdd1" >
                        <span>Date&nbsp;&nbsp;<span style="display: inline-block;">
                           
                        </span></span>
                    </td>
                    <td id="txtdd2">
                     <input id="txtchequedate" style="width: 145px" class="form-control input-sm" />
                    </td>
                    
                </tr>
               
                <tr id="txtbank">
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Bank Name
                    </td>
                    <td style="width: 205px;" >
                        <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <%--<td style="width: 205px;" colspan="2">
                        <input id="txtbankname" style="width: 145px" class="form-control input-sm" />
                    </td>--%>
                    <td style="width: 275px;" align="right" id="tdbranch">
                       Branch
                    </td>
                    <td>
                    <input id="txtbranch" style="width: 145px;" class="form-control input-sm" />
                    </td>
                </tr>

                 
                <tr>
                <td class="col-sm-2" id="Security" align="right" style="width: 18%; display:none;">
                        Security Deposit
                 </td>
               <td id="Deposit" style="width: 275px; display:none;" align="left" colspan="2">
                        <input id="txtsd" style="width: 145px" class="form-control input-sm" />
              </td>



               <td style="width: 275px; display:none "  align="right">
                        <span>&nbsp;&nbsp;<span style="display: inline-block;">
                            <input id="txtrefund" onblur="onblurCalculation(this);" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                                disabled="disabled" class="form-control input-sm" value="0.00"  />
                        </span></span>
                    </td>

<%--
                    <td style="width: 275px;" align="right" id="span1">
                        <span>Admission Date&nbsp;&nbsp;<span style="display: inline-block;">
                            <input id="txtadmissiondate" style="width: 145px;" class="form-control input-sm" />
                        </span></span>
                    </td>--%>
                </tr>
                <tr>
                    <td class="col-sm-2" id="tdRTE" colspan="4" align="center" style="width: 18%; display:none" >
                        <div style="font: bold 12px/30px Georgia, serif;">
                            <font color="red"><input type="checkbox"
                                    id="rtedicount" name="chkdiscount" onclick="OnCheckBoxChange(this);" /><strong>If student have discount under RTE Act then only check the
                                discount checkbox. </strong></font>Is Discount student&nbsp;:&nbsp;<input type="checkbox"
                                    id="chkdiscount" name="chkdiscount" onclick="OnCheckBoxChange(this);" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" colspan="4" align="center" style="width:18%; display:none">
                        <span>Receipt to Print: &nbsp;<span style="display: inline-block;">
                            <select id="SelectRecipt" style="width: 145px;" class="form-control input-sm">
                                <option value="1">Admission</option>
                               <%-- <option value="2">Uniform</option>--%>
                                <%--<option value="3">Charitable</option>--%>
                            </select>
                        </span></span>
                    </td>
                </tr>

                <tr>
                    <td class="col-sm-2" align="right" style="width: 18%"  id="txtnotecurrency">
                       Currency
                    </td>
                    <td style="width: 18%; align="right"  id="txtnotecurrency1">
                        <textarea id="txtCurrency" style="width: 200px" class="form-control input-sm"></textarea>
                    </td>
                    
                 
                    </tr>

                    <%--code by madhuri--%>
                <tr id="trcon">
                    <td class="col-sm-2" align="right" style="width: 18%; " >
                        Concession Reason
                    </td>
                    <td style="width: 18%;" align="left" >
                        <textarea id="txtcon" style="width: 250px; " class="form-control input-sm" placeholder="Enter Concession Reason"></textarea>
                    </td>
                </tr>
                  <%--  code by madhuri--%>
                    <tr id="tdtxtarea">  
                      <td class="col-sm-2" align="right" style="width: 18%"  >
                       
                    </td>
                    <td style="width: 275px;" align="right" colspan="2" >
                       
                    </td>
                     <td style="width: 250px; display:none;" align="left" >
                        <textarea id="Textarea1" style="width: 175px;" class="form-control input-sm" placeholder="Enter Concession Reasons"></textarea>
                    </td>
                    </tr>
              

                <td colspan="12" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
                <tr>
                    <td colspan="12" align="center">


                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                <input class="button" id="btnview" value=" Receipt " type="button" disabled="disabled" onclick="ShowmodaldialogueBox();" />
                 <input class="fa fa-whatsapp btn btn-success" id="btnmoti" value=" &#xf232; Send Whatsapp" type="button" onclick="chalnikal();"
                      disabled="disabled" style="font-size:18px;"/>                     
                        <input class="button" id="btnclear" value="Refresh" type="button" onclick="window.location.reload();" />
                        <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                            disabled="disabled" />--%>
                        <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                        <input class="button" id="btnstudent" value="UPDATE STUDENT MASTER" type="button"
                            onclick="fnclick();" style="display: none;" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>


        <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog modal-sm">            
            <div class="modal-content" style="width: 130%;">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h4 class="modal-title">
                        View Form No </h4>
                </div>
                <div class="modal-body">
                    <p>
                        Current Form Number : <span style="color:red;font-family:bold;" id="txtFormLstNo">0</span></p>                
                </div>               
            </div>
        </div>
    </div>
    <div id="upiModal" style="display:none; position:fixed; top:20%; left:45%; background:#fff; padding:20px; border-radius:10px; box-shadow:0 0 10px #000; z-index:9999;">
    <h3 style="text-align:center;">Scan & Pay</h3>
    <img id="upiQR" style="height:180px;width:180px;" />
    <br/><br/>
   <div style="display:flex; gap:10px;">
    <button onclick="checkPayment(); return false;" 
        class="form-control input-sm btn btn-success fa fa-whatsapp btn btn-success">
        I Have Paid
    </button>

    <button onclick="closeModal(); return false;" 
        class="form-control input-sm">
        Close
    </button>
</div>

</div>
</asp:Content>
