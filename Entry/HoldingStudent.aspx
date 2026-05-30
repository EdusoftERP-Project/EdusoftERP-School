<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="HoldingStudent.aspx.cs" Inherits="Entry_HoldingStudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <%-- <script src="../js/bootstrap-datepicker.js" type="text/javascript"></script>--%>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
          /*  jAlert('Put student code, then press enter key', 'Information Message', function (r) {*/
                $('#txtapplicant').focus();
          // });
            //$('#txtapplicant').focus();
            var data = fngetTodaysDate();
            $('#txtdate')[0].innerHTML = data;
            $('#txtdate')[0].value = fngetDate();
            fnGetBankName();
            //            $('#txtchequedate').datepicker({
            //            format: 'dd/mm/yyyy',
            //            startDate: '-3d'
            //           });
            $('#cheque').hide();
            $('#trcheque').hide();
            $('#trbank').hide();
            $('#cheque1').hide();
            $('#cheque2').hide();
            $('#cheque3').hide();
            $('#cheque4').hide();
            $('#cheque5').hide();
            $('#txtchequedate')[0].value = fngetDate();
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtduedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate').mask("99/99/9999", {placeholder:'dd/mm/yyyy'});

            $("#txtchequedate").blur(function () {
                return validateDate($("#txtchequedate")[0].value, $("#txtchequedate"));
            });
            $("#txtduedate").blur(function () {
                return validateDate($("#txtduedate")[0].value, $("#txtduedate"));
            });
//            $('#txtapplicant').bind('keydown', function (e) {
//                if ($('#txtapplicant')[0].value != "") {
//                    fngetStudentCode($('#txtapplicant'));
//                }
            //            });

            //moti start
            $('#txtapplicant').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else
                        getmoti();
                    $('#txtapplicant').prop('disabled', 'disabled');
                    $('#txtdate').prop('disabled', 'disabled');
                }
            });
            //moti end
            $('#txtapplicant').bind('keyup', function (e) {
                debugger;
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length == 10) {
                        var key = e.which;
                        if (key == 13) {
                            debugger;
                            fnGetStudentRef();
                        }
                    }
                    else if ($('#txtapplicant')[0].value.length >= 1 && $('#txtapplicant')[0].value.length < 6) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }

            });
           
            function fnGetStudentRef() {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "HoldingStudent.aspx/GetStudentCodeFromRef",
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
        });
        function fngetStudentCode(control) {
            debugger;
            var datas = "";
            if ($('input[name="rbtnew"]:checked').val() == "1")
                datas = "{isCondition:24,surname:'" + $(control)[0].value + "'}";
            else
                datas = "{isCondition:31,surname:'" + $(control)[0].value + "'}";

            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: datas,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				       
				        var loc_array = ui.item.value.split('|');
				        $(control)[0].value = LTrim(RTrim(loc_array[5]));
				        //				        if ($('input[name="rbtnew"]:checked').val() =="1")
				        fnGetExistingReceiptDetails();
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



        function fngetReceiptNo(control) {
            var iscondition = $('input[name="rbtnew"]:checked').val() == "1" ? 1 : 8;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/Getstudentforreceiptdetails",
                data: "{isCondition:" + iscondition + ",surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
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
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Press Down Arrow Then Select', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "../Master/BatchMaster.aspx/GetExistingBatchDetails",
                data: "{BatchCode:'" + $('#txtbatchno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtbatchno').focus(); });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) { $('#txtbatchno').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtbatchno')[0].value = item.BatchCode;
            //            $('#txtbatchfor')[0].innerText = item.BatchFor;
            //            $('#txtbatchfor')[0].textContent = item.BatchFor;
            $('#txtdivision')[0].value = item.Division;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option value='" + item.BatchFor + "'>" + (item.BatchFor) + "</option>");
            $('#txtnetpayable')[0].value = item.TotalFee;
            
            $('#txtrollnumber')[0].value = item.RollNumber;
            $('#txtadmissionfee')[0].value = item.AdmissionFee;
            $('#txtelectronic')[0].value = item.ElectronicFee;
            $('#txtcomputerscfee')[0].value = item.ComputerFee;
            $('#txtlabfee')[0].value = item.SceinceFee;
            $('#txtlibrary')[0].value = item.LibraryFee;
            $('#txtitfee')[0].value = item.ITFee;
            $('#txtidfee')[0].value = item.IDCardFee;
            $('#txtgymkhanafee')[0].value = item.GymkhanaFee;
            $('#txtexamfee')[0].value = item.ExaminationFee;
            $('#txttermfee')[0].value = item.TermFee;
            $('#txtdate')[0].value = item.DueDate;
            $('#txttutionfee')[0].value = item.TutionFee;
            $('#txttotalfee')[0].innerText = item.TotalFee + ".00";
            $('#txttotalfee')[0].textContent = item.TotalFee + ".00";
            $('#txtformnumber').focus();
        }
        function getmoti() {
            //            var loc_array = $('#txtreceiptno')[0].value.split('|');
            //            $('#txtreceiptno')[0].value = loc_array[0];
            debugger;
            var los = "";
            $.ajax({
                type: "POST",
                url: "HoldingStudent.aspx/GetExistingadmissionFormDetails",
                data: "{ReceiptNumber:'" + $('#txtapplicant')[0].value + "',IsUpdation:'" + $('input[name="rbtnew"]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {                        
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                    }
                },               
            });
        }
        function fnGetExistingReceiptDetails() {
            //            var loc_array = $('#txtreceiptno')[0].value.split('|');
            //            $('#txtreceiptno')[0].value = loc_array[0];
            debugger;
            var los = "";
            $.ajax({
                type: "POST",
                url: "HoldingStudent.aspx/GetExistingadmissionFormDetails",
                data: "{ReceiptNumber:'" + $('#txtapplicant')[0].value + "',IsUpdation:'" + $('input[name="rbtnew"]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        //                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
                        $('#txtapplicant').focus();
                    });
                    return;
                }
            });
        }

        function AssignvalueTextBoxesReceiptDetails(item) {
            debugger;
            if ($('input[name="rbtnew"]:checked').val() == 2)
              
              $('#txtdate')[0].value = item.DueDate;
             
            $('#txtbatchno')[0].value = item.BatchCode;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option value='" + item.BatchFor + "'>" + (item.BatchFor) + "</option>");
            $('#txtrollnumber')[0].value = item.RollNumber;
            $('#txtapplicant')[0].value = item.Applicant;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#txtdivision')[0].value = item.Division;
            $('#txtgrnumber')[0].value = item.GRNumber;
            $('#txtformnumber')[0].value = item.FormNumber;
            if ($('input[name="rbtnew"]:checked').val() == 2) {
                $('#txtfeepaid')[0].value = item.PaidFee;
            }
            else {
                $('#txtfeepaid')[0].value = item.SingleMonthFee;
            }
            $('#txtremarks')[0].value = item.Remarks;

            $('#hiddenAmount')[0].value = item.PaidFee;
            $('#hiddenDate')[0].value = item.Date;

            $('#txtfeededuct')[0].value = item.DiscountFee;
            $('#txtrefund')[0].value = item.BalanceFee;

            if (item.ID == "1") {
                $('#cheque').hide();
                $('#trcheque').hide();
                $('#trbank').hide();
                $('#cheque1').hide();
                $('#cheque2').hide();
                $('#cheque3').hide();
                $('#cheque4').hide();
                $('#cheque5').hide();

                $('#Radio1').prop('checked', true);
                $('#Radio2').prop('checked', false);
                $('#Radio5').prop('checked', false);
                $('#rbtdd').prop('checked', false);
                $('#Radio6').prop('checked', false);
            }
            else if (item.ID == "2") {
                $('#trcheque').show();
                $('#trbank').show();
                $('#txtchequeno').focus();
                document.getElementById('txtchequeno').value = '';
                $('#cheque').show();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#cheque').show();

                $('#Radio2').prop('checked', true);
                $('#Radio1').prop('checked', false);
                $('#Radio5').prop('checked', false);
                $('#rbtdd').prop('checked', false);
                $('#Radio6').prop('checked', false);
            }

            else if (item.ID == "4") {
                $('#trcheque').show();
                $('#trbank').show();
                $('#txtbranch').show(); 
                $('#txtchequeno').focus();
                document.getElementById('txtchequeno').value = '';
                $('#cheque').show();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#cheque').show();
                $('#cheque')[0].innerHTML = "DD No";

                $('#Radio2').prop('checked', false);
                $('#Radio1').prop('checked', false);
                $('#Radio5').prop('checked', false);
                $('#rbtdd').prop('checked', true);
                $('#Radio6').prop('checked', false);
            }

            else if (item.ID == "5") {
                $('#trcheque').show();
                $('#trbank').show();
                $('#txtbranch').show(); 
                $('#txtchequeno').focus();
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#cheque').hide();
                $('#cheque1').show();

                $('#Radio2').prop('checked', false);
                $('#Radio1').prop('checked', false);
                $('#Radio5').prop('checked', false);
                $('#rbtdd').prop('checked', false);
                $('#Radio6').prop('checked', true);
            }

            else {
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });

                $('#Radio5').prop('checked', true);
                $('#Radio1').prop('checked', false);
                $('#Radio2').prop('checked', false);
                $('#rbtdd').prop('checked', false);
                $('#Radio6').prop('checked', false);
            }
            $('#txtchequeno')[0].value = item.cheque;
            $('#txtchequedate')[0].value = item.ChequeDate;
            $('#txtbankname')[0].value = item.BankName;
            $('#txtbranch')[0].value = item.BranchName;
         //   if (item.num == "1")
          //      $('#trcheque').hide();
         //   else {
//                $('#trcheque').show();
//                $('#txtchequeno')[0].value = item.ChequeNo;
//                $('#cheque3')[0].value = item.ChequeDate;
//                $('#cheque4')[0].value = item.BankName;
//                $('#cheque5')[0].value = item.BranchName;
              
            //}
//            if (item.BankName == "" && item.BranchName == "")
//                $('#Radio1').prop('checked', true);
//            else
//                $('#Radio2').prop('checked', true);
            $('#txtfeededuct').focus();


        }
        function DoColulationBlur(control) {
            if (control.value != "") {
                control.className = 'normalfld';
                $('#txtrefund')[0].value = parseFloat($('#txtfeepaid')[0].value) - parseFloat($('#txtfeededuct')[0].value);
            }
        }
        function OnRadioClick(ratio) {
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#Radio3').prop('checked', 'checked');
            $('#txtapplicant')[0].value = "";
            $('#trcheque').hide();
            $('#ddlclass').val("0");
            $('#txtremarks')[0].value = "";
            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            if (ratio.value == "2") {
                $('#txtdate').attr('disabled', 'disabled');
                $('#Radio4').attr('checked', 'checked');
                $('#Radio3').prop('checked', null);
                $('#txtrollnumber').prop('readonly', null);
                $('#btnsubmit')[0].value = "Update";

            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#txtapplicant')[0].value = '';
                $('#txtrollnumber').attr('readonly', 'readonly');
                $('#Radio3').attr('checked', 'checked');
                $('#Radio4').prop('checked', null);
                $('#txtdate')[0].innerHTML = fngetTodaysDate();
            }
            $('#txtapplicant').focus();
        }
        function onBlurvalidation(obj) {
            if (obj.value == "") {

                if (obj.id == "txtformnumber") {
                    jAlert('Please enter form number.', 'Information Message', function (r) {
                        $('#txtformnumber').focus();
                    });
                    return
                }
                if (obj.id == "txtbatchno") {
                    jAlert('Please enter Section.', 'Information Message', function (r) {
                        $('#txtbatchno').focus();
                    });
                    return
                }
                if (obj.id == "txtfeepaid") {
                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                        $('#txtfeepaid').focus();
                    });
                    return
                }
            }
        }
        function fninsertFormadmission() {
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtfeepaid')[0].value == "") {
                jAlert('Please enter full amount.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [
               $('#txtbatchno')[0].value,
               $('#txtapplicant')[0].value,
               $('#txtfeepaid')[0].value,
               $('#txtfeededuct')[0].value, //3
               $('input[name=name="Chkcashcheque"]:checked').val(),
               $('#txtchequeno')[0].value,
               $('#txtchequedate')[0].value, //6
               $('#txtbankname option:selected').text(),
               $('#txtbranch')[0].value,
               $('#txtremarks')[0].value, //9
               $('input[name="rbtnew"]:checked').val(),
               $('#txtrefund')[0].value,
               $('#hiddenAmount')[0].value, //12
               $('#txtdate')[0].value
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "HoldingStudent.aspx/InsertupdateAdmissionCancellation",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //alert(msg.d);
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Form number already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtformnumber').focus();
                                    });
                                }
                                else if (msg.d == "50") {
                                    jAlert('Error occured while inserting.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                    });
                                }
                                else if (msg.d == "100") {
                                    jAlert('Long Absent Student details inserted.', 'Information Message', function (r) {
                                        //$('#btnsubmit').prop('disabled', true);
                                        window.location.reload();
                                    });
                                }
                                else {
                                    switch ($('input[name=rbtnew]:checked').val()) {
                                        case "1":
                                            jAlert('Long Absent Student details inserted.', 'Information Message', function (r) {
                                                $('#btnview').focus();
                                                $('#btnview').prop('disabled', null);
                                                window.location.reload();
                                                if ($('#txtapplicant')[0].value.toLowerCase() == "new") {
                                                    $('#btnstudent').show();
                                                }
                                            });
                                            break;
                                        case "2":
                                            jAlert('Long Absent Student details updated.', 'Information Message', function (r) {
                                                //ClearForm();
                                                window.location.reload();
                                                $('#btnview').prop('disabled', null);
                                                $('#btnview').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('Long Absent Student details not updated.', 'Information Message', function (r) {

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
                            jAlert('Error occured while inserting Long Absent Student details', 'Error Message', function (r) {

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
            debugger;
            //window.open('../Entry/ReceiptViewer.aspx?FileName=cancellationreceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
            $.ajax({
                type: "POST",
                url: "HoldingStudent.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                   // window.open('../reports/ReportViewer.aspx??FileName=AdmissionCancellationReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');

                    window.open('../Entry/ReceiptViewer.aspx?filename=AdmissionCancel.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function OnCashRadioClick(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#trcheque').hide();
                $('#trbank').hide();
                $('#cheque1').hide();
                $('#cheque2').hide();
                $('#cheque3').hide();
                $('#cheque4').hide();
                $('#cheque5').hide();
              //  $('#cash').show();
               // $('#txtnotecurrency').show();
            }
            else if (ratio.value == "2") {
                $('#trcheque').show();
                $('#trbank').show();
                $('#txtchequeno').focus();
                document.getElementById('txtchequeno').value = '';
                $('#cheque').show();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
///$('#txtnotecurrency').hide();
                $('#cheque').show();
                $('#cheque')[0].innerHTML = "Cheque No";
               // $('#cash').hide();
               // $('#txtnotecurrency').hide();
            }

            else if (ratio.value == "4") {
                $('#trcheque').show();
                $('#trbank').show();
                $('#txtchequeno').focus();
                document.getElementById('txtchequeno').value = '';
                $('#cheque').show();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                ///$('#txtnotecurrency').hide();
                $('#cheque').show();
                $('#cheque')[0].innerHTML = "DD No";
                // $('#cash').hide();
                // $('#txtnotecurrency').hide();
            }

            else if (ratio.value == "5") {
                $('#trcheque').show();
                $('#trbank').show();
                $('#txtchequeno').focus();
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                ///$('#txtnotecurrency').hide();
                $('#cheque').hide();
                $('#cheque1').show();
                // $('#cash').hide();
                // $('#txtnotecurrency').hide();
            }

            else {
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
              //  $('#cash').hide();
              //  $('#txtnotecurrency').hide();
            }
        }


        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "HoldingStudent.aspx/getbankname",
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

 
    </script>
    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <div id="breadcrumb">
     <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
              Entries  >> Long Absent Student </span>--%>
        <div class="header" style=" color: FloralWhite;">
            <input type="radio" value="1" id="Radio3" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="rbtnew" />&nbsp;&nbsp;INACTIVE&nbsp;&nbsp;<input type="radio" value="2" id="Radio4"
                    class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;ACTIVE
        </div>
    </div>
    <div>
        <table cellpadding="1" class="data-table" width="100%" id="table1">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 194px">
                    Date&nbsp;&nbsp;
                </td>
              <%--  <td class="Label" id="txtdate" style="height: 5px;">
                </td>--%>
                <td>
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        style="width: 145px;" class="form-control input-sm" />
                </td>
                    <td align="left" colspan="4" rowspan="1" >
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center; font: bold 12px/1px Georgia,serif;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <%--<span style="font-size:medium;"> for </span>--%><%--<span style="color:blue; font-size:medium;"> Existing Student Details </span>--%><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox Press Down Arow</span></div>
              
                </td>
            </tr>
            <tr>
                <%--<td align="right" class="col-sm-2" style="width: 194px">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtreceiptno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);" style="width:145px;"
                        class="form-control input-sm" value="000" />
                </td>--%>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 194px">
                    Applicant&nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                </td>
                <td>
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        style="width: 145px;" class="form-control input-sm" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtsurname" class="form-control input-sm" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        disabled="disabled" style="width: 200px;" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        disabled="disabled" style="width: 200px;" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" class="form-control input-sm"
                        onblur="DoBlur(this);" disabled="disabled" style="width: 200px;  " />
                </td>
            </tr>
            <tr>
                <td style="width: 194px">
                </td>
                <td>
                </td>
                <td align="center" style="width: 270px" class="col-sm-2">
                    SurName&nbsp;&nbsp;
                </td>
                <td align="center" style="width: 250px" class="col-sm-2">
                    Student Name&nbsp;&nbsp;
                </td>
                <td align="center" style="width: 250px" class="col-sm-2">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 194px">
                    Section 
                    &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="col-sm-2" align="right" style="width: 194px">
                    Standard&nbsp;
               <%-- </td>
                <td>--%>
                    <select id="ddlclass" style="width: 145px; display:inline;" onchange="fngetClassDetails();" class="form-control input-sm "disabled="disabled" >
                       <%-- <option value="0">Select</option>--%>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                  Division
                        <input id="txtdivision" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                            class="form-control input-sm" disabled="disabled" style="width: 145px; display:inline;" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px; display:none;">
                    <span>GR No&nbsp;<span style="display: inline-block;">
                        <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            disabled="disabled" style="width: 145px;" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px;">
                    <span>Roll No&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            disabled="disabled" style="width: 145px;"/></span></span>
                </td>
            </tr>
            <tr style="display: none;">
                <td class="col-sm-2" align="right" style="width: 194px">
                    Admission Form No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtformnumber" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        style="width: 145px;"  class="form-control input-sm" maxlength="6" disabled="disabled" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Fee Paid&nbsp;<span style="display: inline-block;">
                        <input id="txtfeepaid" onfocus="DoFocus(this);" style="width: 145px;"  onblur="DoBlur(this);"
                    class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled" /></span></span>
                </td>
                <!--<td class="col-sm-2" align="right" style="width: 270px">
                    <span>Left School&nbsp;<span style="display: inline-block;">
                        <input id="Text1" onfocus="DoFocus(this);" style="width: 145px;"  onblur="DoBlur(this);"
                    class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled" /></span></span>
                </td>
                 <td class="col-sm-2" align="right" style="width: 270px">
                    <span>LC Issued&nbsp;<span style="display: inline-block;">
                        <input id="Text2" onfocus="DoFocus(this);" style="width: 145px;"  onblur="DoBlur(this);"
                    class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled" /></span></span>
                </td>-->
            </tr>
            <%-- <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>--%>
            <%--<tr>
                <td class="Label" align="right" style="width: 194px">
                    Fee Paid&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfeepaid" onfocus="DoFocus(this);" style="width:145px;" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="fnNumericvalidation(this);" disabled="disabled" />
                </td>
            </tr>--%>
            <tr style="display: none;">
                <td class="col-sm-2" align="right" style="width: 194px">
                    Fee Deducted&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfeededuct" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);"
                        style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Fee Refunded&nbsp;<span style="display: inline-block;">
                        <input id="txtrefund" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 145px;"  onkeydown="fnNumericvalidation(this);" disabled="disabled" /></span></span>
                </td>
                <td colspan="2" class="Label" align="center" style="width: 270px;">
             <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio" onclick="OnCashRadioClick(this);"name="Chkcashcheque" />
                    &nbsp;&nbsp;CASH&nbsp;&nbsp;
 <input type="radio" value="2" style="display: none;" id="Radio2" class="inputRadio" onclick="OnCashRadioClick(this);" name="Chkcashcheque" >&nbsp;&nbsp;CHEQUE&nbsp;&nbsp;
    <span style="display:none"> <input type="radio" value="3"
      id="Radio5" class="inputRadio" onclick="OnCashRadioClick(this);" name="Chkcashcheque" />
      &nbsp;&nbsp;ONLINE </span>
      <input type="radio" class="Label"
      value="4" id="rbtdd" onclick="OnCashRadioClick(this);" name="Chkcashcheque" />
      &nbsp;&nbsp;&nbsp;DD
      <input type="radio" class="Label"
 value="5" id="Radio6" onclick="OnCashRadioClick(this);"name="Chkcashcheque" />&nbsp;&nbsp;&nbsp;TRANSFER
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right" style="width: 194px">
                    Fee Refunded&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtrefund" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:145px;"
                        onkeydown="fnNumericvalidation(this);" disabled="disabled" />
                </td>
            </tr>--%>
            <%--<tr>
                <td class="Label" align="right" colspan="2">
                    <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio" onclick="OnCashRadioClick(this);"
                        name="Chkcashcheque" />&nbsp;&nbsp;CASH&nbsp;&nbsp;<input type="radio" value="2" id="Radio2"
                            class="inputRadio" onclick="OnCashRadioClick(this);" name="Chkcashcheque" />&nbsp;&nbsp;CHEQUE
                </td>
            </tr>--%>
            <tr style="display: none;">
                <td class="col-sm-2" align="right" style="width: 15%" id="cheque">
                    Cheque&nbsp;
                </td>
                 <td class="col-sm-2" align="right" style="width: 15%" id="cheque1">
                    Refrence No&nbsp;
                </td>
                <td style="width: 138px" id="cheque2">
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="cheque3">
                    <span>Date&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
                 <td class="col-sm-2" align="right" style="width: 270px" id="cheque4">
                    <span>Bank Name&nbsp;<span style="display: inline-block;">
                       <%-- <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" onkeypress="return ValidateAlpha(event);" />--%>
                             <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                            </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="cheque5">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;"
                            onkeypress="return ValidateAlpha(event);" class="form-control input-sm" /></span></span>
                </td>
            </tr>
            <tr id="trbank" style="display: none;">
                <td class="Label" align="right" style="width: 194px">
                    <table>
                        <tr>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style=" display:none;">
                <td class="col-sm-2" align="right" style="width: 194px">
                    Reason For&nbsp; Cancellation&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <textarea id="txtremarks" rows="1" style="width: 88%; height: 50px;" onfocus="DoFocus(this);"
                        onblur="DoBlur(this);" onkeypress="return ValidateAlpha(event);" class="form-control input-sm"></textarea>
                </td>
            </tr>
           
            <tr> 
                
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px; display:none;" />
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="window.location='../Entry/HoldingStudent.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
