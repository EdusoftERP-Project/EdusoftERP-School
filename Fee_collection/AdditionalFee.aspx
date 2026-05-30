<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AdditionalFee.aspx.cs" Inherits="Entry_AdditionalFee"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>--%>
          <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        #g24
        {
            color: Navy;
        }
          .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            
                $('#txtapplicant').focus();
           
            $("#change1").hide();
            $('#tddd').hide();
            $("#Text1").attr('maxlength', '10');
            $('#txtchequedate')[0].value = fngetDate();
            //            GetMenuSubmDetails("6");
            //            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $('#txtchequedate').datepicker({
            //                showOn: "button",
            //                buttonImage: "../Images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date",
            //                dateFormat: 'dd/mm/yy'
            //            });
            //            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            GetBankList(0);

            fnGetBankName();
            $('#cheque').hide();
            $('#cash').hide();
            $('#cheque').hide();
            $('#cheque1').hide();
            $('#cheque2').hide();
            $('#cheque3').hide();
            $('#cheque4').hide();
            $('#cheque5').hide();

          //  $('#tdadditional').hide();


            $('#tdremarks').empty();
            var array;
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
            $('#txtdate')[0].value = fngetDate();

            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length == 10) {
                        var key = e.which;
                        if (key == 13) {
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
                    url: "AdditionalFee.aspx/GetStudentCodeFromRef",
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

            $("#rbtexisting").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change1").show();
                    $("#change").hide();
                }
            });
            $("#rbtnew").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change").show();
                    $("#change1").hide();
                }

            });


            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length >= 1) {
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
            $('#txtapplicant').bind('keydown', function (e) {
              //  $('#ListBox')[0].innerHTML = "";
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else {
                        fnenternewkeyword();
                    }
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
            $('#txtapplicant').focus();
        });
        function OnblurApplicant(fld) {
            //            fld.className = 'normalfld';
            if (LTrim(RTrim(('#txtapplicant')[0].value)) != "") {
                fnenternewkeyword()
            }
            else {
                $('#txtapplicant').focus();
            }
        }
        function fnenternewkeyword() {
           // $('#ListBox')[0].innerHTML = "";
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    fngetdataOnStudentCodeEnter();
            }
        }
        function fngetdataOnStudentCodeEnter() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    data: "{student:'" + $('#txtapplicant')[0].value + "'}",
		    url: "AdditionalFee.aspx/GetdetailsOnStudentEnter",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg != "null" && msg != null) {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    debugger;

		                    $('#Text1')[0].value = msg.d[0].HelperName;
		                    $('#txtsurname')[0].value = msg.d[0].SurName;
		                    $('#txtname')[0].value = msg.d[0].Name;
		                    $('#txtfathername')[0].value = msg.d[0].FatherName;
		                    $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
		                    $('#txtbatchno')[0].value = msg.d[0].BatchCode;
		                    $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
		                    $('#ddlclass').children('option').remove();
		                    $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
		                    $('#txtdivision')[0].value = msg.d[0].Division;
		                    $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
		                    //fnGetAdditionalFees(0);
		                    $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
		                    // fnGetpaidadditionalfeedetails();
		                    $('#hiddenpenalty')[0].value = 0;
		                    $('#hiddenbalance')[0].value = msg.d[0].BalanceFee;
		                    $('#txtnetfee')[0].value = msg.d[0].BalanceFee;
		                    if ($('#hiddenbalance')[0].value != 0 && $('#hiddenbalance')[0].value >= 0)
		                        $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
		                    else
		                        $('#tdremarks').empty();
		                    // $('#ListBox').focus();
		                }
		            }
		        }
		    },
		    error: function (msg) {
		    }
		});
        }
        function fnGetpaidadditionalfeedetails() {
            $.ajax
		({
		    type: "POST",
		    data: "{student:'" + $('#txtapplicant')[0].value + "',receipt_no:'" + $('#txtreceiptno')[0].value + "'}",
		    url: "AdditionalFee.aspx/Getpaidadditionalfeedetails",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg != "null" && msg != null) {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    for (var i = 0; i < msg.d.length; i++) {
		                        $('#hiddenFeetype')[0].value = msg.d[i].Remark1;
		                        checkCheckBox(1);
		                        //                                    totalamount = parseFloat($('#tdprevious')[0].innerHTML==""?"0":
		                        //                                   $('#tdprevious')[0].innerHTML)+parseFloat(msg.d[i].PaidFee==""?"0":msg.d[i].PaidFee);                                 
		                        //                                    $('#tdprevious')[0].innerHTML = totalamount;                                    
		                        //                                    if ($('#tdprevious')[0].innerHTML.indexOf('.') == -1) 
		                        //                                        $('#tdprevious')[0].innerHTML = totalamount + ".00";
		                    }
		                }
		            }
		        }
		    },
		    error: function (msg) {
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


        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AdditionalFee.aspx/getbankname",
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


        function fngetStudentCode(control) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:24,surname:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');

				        $(control)[0].value = LTrim(RTrim(loc_array[5]));

				        fngetdataOnStudentCodeEnter();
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
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/Getstudentforreceiptdetails",
                data: "{isCondition:7,surname:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtreceiptno').autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');

				        $('#txtreceiptno')[0].value = LTrim(RTrim(loc_array[0]));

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

        function fnGetExistingReceiptDetails() {
            var loc_array = $('#txtreceiptno')[0].value.split('|');
            $('#txtreceiptno')[0].value = loc_array[0];

            $.ajax
		({
		    type: "POST",
		    url: "AdditionalFee.aspx/GetExistingFeeEntryDetails",
		    data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
		            AssignvalueTextBoxesReceiptDetails(msg.d[0]);

		        }
		        else {
		            jAlert('Record not found', 'Information Message', function (r) {
		                $('#txtreceiptno').focus();
		            });
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
		            $('#txtreceiptno').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetClass(selectedval) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetClass",
		    data: "{Batch_code:'" + $('#txtbatchno')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlclass').get(0).options.length = 0
		            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
		            });

		            $('#ddlclass').val(parseInt(selectedval));
		        }
		        else {
		            jAlert('Please create class master', 'Information Message', function (r) {
		                $('#ddlclass').focus();
		            });
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
		            $('#ddlclass').focus();
		        });
		        return;
		    }
		});
        }
        function AssignvalueTextBoxesReceiptDetails(item) {
            debugger;
            $('#Text1')[0].value = item.HelperName;
            $('#txtapplicant')[0].value = item.StudentCode;
           // $('#txtCurrency')[0].value = msg.d[0]._EnyStuName;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#txtgrnumber')[0].value = item.GRNumber;
            $('#txtbatchno')[0].value = item.BatchCode;
            $('#ddlclass').children('option').remove();
            $('#tdadditional').children('option').remove();
            $('#HiddenMobile')[0].value = item.SelfMobile;
            $("#ddlclass").append("<option>" + (item.BatchFor) + "</option>");


            if (item.SrNo == "2") {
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
                $('#txtnotecurrency').hide();
                $('#cheque').show();
                $('#tddd').hide();
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#rdcheque').prop('checked', 'checked');
                $('#txtchequeno')[0].value = item.cheque;
                $('#txtbankname')[0].value = item.BankName;
                $('#txtchequedate')[0].value = item.ChequeDate;
                $('#txtbranch')[0].value = item.BranchName;
            }
            if (item.SrNo == "3") {
                $('#cheque').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#tddd').hide();
                $('#txtnotecurrency').hide();
                $('#Radio1').prop('checked', 'checked');
                $('#txtchequeno')[0].value = item.cheque;
                $('#txtbankname')[0].value = item.BankName;
                $('#txtchequedate')[0].value = item.ChequeDate;
                //$('#txtbranch')[0].value = msg.d[0].BranchName;
            }

            if (item.SrNo == "4") {
                $('#cheque').hide();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#cheque').hide();
                $('#tddd').show();
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#rddd').prop('checked', 'checked');
                $('#txtchequeno')[0].value = item.cheque;
                $('#txtbankname')[0].value = item.BankName;
                $('#txtchequedate')[0].value = item.ChequeDate;
                $('#txtbranch')[0].value = item.BranchName;
            }
            if (item.SrNo == "5") {
                $('#cheque').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#tddd').hide();
                $('#txtnotecurrency').hide();
                $('#rdcard').prop('checked', 'checked');
                $('#txtchequeno')[0].value = item.cheque;
                $('#txtbankname')[0].value = item.BankName;
                $('#txtchequedate')[0].value = item.ChequeDate;
                //$('#txtbranch')[0].value = msg.d[0].BranchName;
            }

            //$("#tdadditional").append('<option value="' + msg.BookName + '">' + msg.BookName + '</option>');
            debugger;

           // Avnish start
            let words = item.BookName;
            let av = words.split("xx");

            if (av.length > 0) {
                av.forEach(item => {
                    debugger;
                    if (item !== "") {
                        let newValues = item.split("_");
                        $('#txt' + newValues[0]).attr('disabled', null);
                        $('#txt' + newValues[0]).val(newValues[1]);
                        $('[id="' + newValues[0]+'"]').prop('checked', 'checked');
                    }
                });
            }
            //Avnish End




            $("#tdadditional").append("<option>" + item.BookName + "</option>");
          //  $("#tdadditional").append("<option>" + (msg.d[0].BookName) + "</option>");
            $('#txtdivision')[0].value = item.Division;
            $('#hiddenisbounce')[0].value = item.Source;
            $('#txtrollnumber')[0].value = item.RollNumber;
            $('#txtfeepaid')[0].value = item.PaidFeeNEW;
            $('#txtchequedate')[0].value = item.ChequeDate;
           // $('#txtchequeno')[0].value = item.ChequeNo;
            $('#txtbankname')[0].value = item.BankName;
            $('#txtbranch')[0].value = item.BranchName;
            $('#txtdate')[0].value = item.CreatedDate;
            $('#txtCurrency')[0].value = item.GRNumber1;
            $('#txtreceiptno').attr('disabled', 'disabled'); 
            $('#hiddenFeetype')[0].value = item.Remark1;
            //$('#Text1')[0].value = item.ColContactNo;
            $('#Text1')[0].value = item.ContactNo;
           // fnGetAdditionalFees(1);
            $('#hiddenpenalty')[0].value = item.Amount;


            


            if (parseFloat($('#hiddenpenalty')[0].value) == "") {
                $('#hiddenpenalty')[0].value = 0;
            }
            $('#hiddenbalance')[0].value = 0;
            $('#txttotalfee')[0].value = item.PaidFee;
            if ($('#hiddenbalance')[0].value == "") {
                $('#hiddenbalance')[0].value = 0;
            }
            if ($('#txttotalfee')[0].value.indexOf('.') == -1) {
                $('#txttotalfee')[0].value = item.PaidFee + ".00";
            }
          //  fnGetpaidadditionalfeedetails();
            $('#txtnetfee')[0].value = item.PaidFeeNEW;
            if (item.SubCaste == 1) {
                jAlert('Cheque Bounce on this Receipt.', 'Information Message', function (r) {
                    OnRadioClick($('#rbtnew')[0]);
                });
            }
            else

                $('#txtfeepaid').focus();
        }

        function OnRadioClick(ratio) {
            GetBankList("0");
            $('#table2 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#txttotalfee')[0].value = "0.00";
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').attr('disabled', null);
           // $('#ListBox')[0].innerHTML = "";
            $('#tdremarks').empty();
            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtreceiptno')[0].value = '000';
            if (ratio.value == "2") {
                $('#btnview').attr('disabled', null);
                $('#txtreceiptno').attr('readonly', null);
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#btnDelete').attr('disabled', null);
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnview').attr('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Submit";
                $('#btnDelete').attr('disabled', 'disabled');
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtdate')[0].value = fngetDate();

            }
            $('#txtapplicant').attr('disabled', 'disabled');
            $('#txtfeepaid').attr('disabled', 'disabled');
        }
        function DeleteReceipt() {
            var username = '<%= Session["UserName"] %>'
            var Access = '<%= Session["Access"] %>';
            var alerts = "You don't Have Permission To Delete";
            if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") {
                jAlert('Do you want to Delete this Receipt Number', 'Confirm Message', function (r) {
                    PromptAlert();
                });
            }
            else {
                jAlert(alerts, 'Information Message', function (r) {
                    $('#btnDelete').attr('disabled', 'disabled');
                });
            }
        }
        function PromptAlert() {
            jConfirm('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Are u sure,\nYou wants to delete this receipt', 'Prompt for deletion', function (r) {
                if (r) {
                    DeleteAdditionalFeeRecept();
                }
            });
        }
        function DeleteAdditionalFeeRecept() {
            var ListDetails = [$('#txtreceiptno')[0].value,
							   $('#txtapplicant')[0].value,
							   $('#txtgrnumber')[0].value,
							   $('#txtbatchno')[0].value,
							   $('#txtrollnumber')[0].value,
							   $('#ddlclass option:selected').val(), ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
		({
		    type: "POST",
		    url: "AdditionalFee.aspx/DelAdditionalReceptCS",
		    data: jsonText,
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d != "null" && msg.d != null) {
		                switch (msg.d) {
		                    case "100":
		                        jAlert('Miscellaneous Fee receipt Deleted.', 'Information Message', function (r) {
		                            OnRadioClick($('#rbtnew')[0]);
		                        });
		                        break;
		                    case "150":
		                        jAlert('Miscellaneous Fee receipt Not Deleted.', 'Information Message', function (r) {
		                            $('#btnsubmit').attr('disabled', 'disabled');
		                        });
		                        break;
		                }
		            }
		        }
		    },
		    error: function () {
		        $('#btndownload').attr('disabled', 'disabled');
		        $('#btnview').attr('disabled', 'disabled');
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
            debugger;
            if ($('#txtapplicant')[0].value == "") {
//                jAlert('Please enter student code', 'Information Message', function (r) {
//                    $('#txtapplicant').focus();
//                });
//                return;
            }
           
            if ($('#txtfeepaid')[0].value == "" || $('#txtfeepaid')[0].value == "0"
		 || $('#txtfeepaid')[0].value == "0.00" || $('#txtfeepaid')[0].value == "000") {
                jAlert('Please enter full amount .', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            var strfeetype = "";

            if ($('#txtapplicant')[0].value == "NEW" || $('#txtapplicant')[0].value == "new") {
                strfeetype = 000;
            } else {
                strfeetype = $('#txtapplicant')[0].value;
            }

            var avnish = '';

            var table = document.getElementById("txtMiscellaneousType");
            var rowCount = table.rows.length;
            var colCount = table.rows[0].cells.length;

            for (var i = 0; i < rowCount; i++) {
                if (table.rows[i].cells[0].getElementsByTagName("input")[0].checked) {
                    var cellValue = table.rows[i].cells[0].getElementsByTagName("input")[0].id + '_' + table.rows[i].cells[3].getElementsByTagName("input")[0].value;
                    avnish += cellValue + 'xx';
                }
             
            }
            $('#btnsubmit').attr('disabled', 'disabled');

            var ListDetails = [
		  // $('#txtapplicant')[0].value,
             strfeetype,
		   $('#txtgrnumber')[0].value,
		   $('#txtbatchno')[0].value,
		   $('#txtrollnumber')[0].value,
		   $('#txtfeepaid')[0].value, //4
		 /*  $('#tdadditional option:selected').text(),*/avnish,
		   $('#txtchequedate')[0].value,
		   $('#txtchequeno')[0].value,
            // $('#txtbankname')[0].value,
          $('#txtbankname option:selected').text(),
		   $('#txtbranch')[0].value, //9
		   $('#txtreceiptno')[0].value,
		   $('#ddlclass').text(),
		   $('#txtdivision')[0].value,
		   $('#txtdate')[0].value, //13
		   $('input[name="Chknewupdate"]:checked').val(),
		   $('#hiddenbalance')[0].value,//15
		   $('#HiddenMobile')[0].value,
            $('#txtCurrency')[0].value,
            $('input[name=radiobuttonType1]:checked').val(), //18
             $('#txtsurname')[0].value,
              $('#txtname')[0].value,
               $('#txtfathername')[0].value,
                $('#Text1')[0].value

		   ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "AdditionalFee.aspx/InsertupdateAdmissionForm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        jAlert('Successfully Submitted.\n&nbsp;&nbsp;&nbsp;Receipt Number: ' + msg.d, 'Message', function (r) {
                                            $('#txtreceiptno')[0].value = msg.d;
                                            $('#btnDelete').attr('disabled', null);
//                                            $('#btnaddmobile').css('display', 'inline');
//                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').attr('disabled', null);
                                            $('#btnsubmit').attr('disabled', 'disabled');
                                        });
                                        break;
                                    case "2":
                                        jAlert('Miscellaneous fee details updated.', 'Message', function (r) {
//                                            $('#btnaddmobile').css('display', 'inline');
//                                            $('#btnaddemail').css('display', 'inline');
                                        });
                                        break;
                                    default:
                                        jAlert('Miscellaneous fee details  not updated.', 'Information Message', function (r) {

                                        });
                                        break;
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
                            jAlert('Error occured while inserting Miscellaneous fee details details', 'Error Message', function (r) {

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
        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input', 'textarea');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else {
                        if (fields.eq(index + 2)[0].disabled == false)
                            fields.eq(index + 2).focus();
                    }
                }
                return false;
            });
        };
        function onblurCalculation(fld) {
            //            fld.className = 'normalfld';
            if (($('#txtfeepaid')[0].value) == "")
                $('#txtfeepaid')[0].value = "0.00";
            $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseInt($('#txttotalfee')[0].value);
            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - parseFloat($('#txtfeepaid')[0].value);
            //            fld.className = 'normalfld';

            if (fld.id == "txtfeepaid") {
                //                if((parseFloat($('#hiddenamount')[0].value) < parseFloat($('#txtfeepaid')[0].value)))
                //                {
                //                    if((parseFloat($('#hiddenamount')[0].value) < parseFloat($('#txtfeepaid')[0].value)+".00"))
                //                    {
                //                        jAlert('Miscellaneous fee not exceed than definded.', 'Error Message', function(r) {
                //                                $('#txtfeepaid').focus();
                //                        });
                //                        return;
                //                    }
                //                }
            }
            else {
                var totalamount = 0;
                $('#txttotalfee')[0].value = totalamount;
                if ($('#txttotalfee')[0].value.indexOf('.') == -1)
                    $('#txttotalfee')[0].value = totalamount + ".00";
                $('#txtfeepaid').focus();
            }
            //             if($('#hiddenbalance')[0].value > 0)
            //                {
            //                    
            //                    var fee=parseInt($('#txttotalfee')[0].value) + parseFloat($('#hiddenbalance')[0].value);
            //                    $('#txttotalfee')[0].value=fee;
            //                }
            //                else
            //                {
            //                    var fee=parseInt($('#txttotalfee')[0].value);
            //                    $('#txttotalfee')[0].value=fee
            //                }
        }
        function fnGetAdditionalFees(intEntry) {
            //$('#ListBox')[0].innerHTML = "";
            $('#hiddenamount')[0].value = "0.00";
            $('#txttotalfee')[0].value = "0.00";
            var tds = "";
            $.ajax
		({
		    type: "POST",
		    url: "AdditionalFee.aspx/GetAdditionalFees",
		    data: "{Batchcode:'" + $('#txtbatchno')[0].value + "',Class_name:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length == 0) {
		            jAlert('Please create additional master.', 'Information Message', function (r) {
		                OnRadioClick('rbtnew');
		            });
		            return;
		        }
		        else {

		            tds = "<table  style='width:100%;'>";
		            for (var i = 0; i < msg.d.length; i++) {
		                tds += "<tr class='odd'>";
		                tds += "<td style='width:2%;'><input  type='checkbox' id=chk_" + msg.d[i].ID + " onclick='fnclickcheckbox(" + msg.d[i].ID + "," + msg.d[i].Remark2 + ",this);'/></td>";
		                tds += "<td><a id='g24' href='#'>" + msg.d[i].Remark1 + "-" + msg.d[i].Remark2 + "</a> </td>";
		                $('#hiddenamount')[0].value = parseInt($('#hiddenamount')[0].value) + parseInt(msg.d[i].Remark2);
		            }
		            tds += "</table>"
		            $('#ListBox').append(tds);
		            if (intEntry == 1)
		                checkCheckBox(0);
		        }
		    },
		    error: function () {
		        $('#btndownload').attr('disabled', 'disabled');
		    }
		});
        }
        function checkCheckBox(isdisabled_ischecked) {
            if ($('#hiddenFeetype')[0].value != "") {
                var array = $('#hiddenFeetype')[0].value.split(",");
                if (array.length > 0) {
                    $('#ListBox input:checkbox').each(function () {
                        var checkbox = $(this)[0];
                        var ID = checkbox.id.substr(4, (checkbox.id.length - 4))
                        for (var z = 0; z < array.length; z++) {
                            if (ID == array[z]) {
                                if ($('input[name="Chknewupdate"]:checked').val() == "2") {
                                    checkbox.checked = true;
                                }
                                if (isdisabled_ischecked == 1) {
                                    checkbox.disabled = false;
                                }
                                break;
                            }
                        }
                    });
                }
            }
        }
        function fnclickcheckbox(id, price, control) {
            debugger;
            var totalamount = 0;
            if (control.checked) {
                totalamount = parseFloat($('#txttotalfee')[0].value == "" ? "0" : $('#txttotalfee')[0].value) +
			parseFloat(price == "" ? "0" : price);
            }
            else {
                totalamount = parseFloat($('#txttotalfee')[0].value == "" ? "0" : $('#txttotalfee')[0].value) -
			parseFloat(price == "" ? "0" : price);
            }
            $('#txttotalfee')[0].value = totalamount;
            if ($('#txttotalfee')[0].value.indexOf('.') == -1) {
                $('#txttotalfee')[0].value = totalamount + ".00";
            }
            $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseInt($('#txttotalfee')[0].value);
            $('#txtfeepaid')[0].value = totalamount;
            $('#txtfeepaid').prop('disabled','disabled');
            $('#txtfeepaid').focus();

        }
        function ShowmodaldialogueBox() {
            var strfeetype = "";
            $('#ListBox input:checkbox').each(function () {
                if ($(this)[0].checked == true)
                    if ($(this)[0].disabled == false) {
                        if (strfeetype == "")
                            strfeetype = $(this)[0].id.substr(($(this)[0].id.lastIndexOf('_') + 1));
                        else
                            strfeetype += "," + $(this)[0].id.substr(($(this)[0].id.lastIndexOf('_') + 1));
                    }
            });
            $.ajax
		({
		    type: "POST",
		    url: "AdditionalFee.aspx/ViewFile",
		    data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',strfeetype:'" + strfeetype + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function () {
		        window.open('../Entry/ReceiptViewer.aspx?FileName=additionalfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
		        $('#btnmoti').prop('disabled', null);
		        $('#btnmoti').focus();
		    },
		    error: function () {
		        $('#btndownload').attr('disabled', 'disabled');
		        $('#btnview').attr('disabled', 'disabled');
		    }
		});
}
function fnGetPage() {
    myfunction($("#myfancy"));
}
function fnGetMailPage() {
    myfunction($("#myfancymail"));
}
function myfunction(me) {
    // $(me)[0].click();
    $(me).fancybox({
        'autoScale': false,
        'width': '1000',
        'transitionIn': 'elastic',
        'transitionOut': 'elastic',
        'speedIn': 500,
        'speedOut': 300,
        'autoDimensions': true,
        'centerOnScroll': true // remove the trailing comma!!
    }).click();
}

function addmobile(tableID, isCheck) {
    try {
        debugger;
        var phn = $('#HiddenMobile')[0].value;

        if (phn == "" || phn == "0") {
            jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
            });
        }
        else {
            debugger;
            $.ajax({
                type: "POST",
                url: "AllFeeEntry.aspx/addTOSessionMobile",
                data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] == "100")
                        jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                        });
                    else
                        fnGetPage();
                },
                error: function () {
                    debugger;
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
        }

    } catch (e) {
        alert(e);
    }
}
function addemail(tableID, isCheck) {
    try {
        var email = "";
        email = LTrim(RTrim(email));
        if (email == "" || email == "0") {
            jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
            });
        }
        else {
            $.ajax({
                type: "POST",
                url: "AllFeeEntry.aspx/addTOSession",
                data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] == "100") {
                        jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                        });
                    }
                    else
                        fnGetMailPage();
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
        }

    } catch (e) {
        alert(e);
    }
}

        function GetBankList(sctr) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AdditionalFee.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var tableBody = $("#txtMiscellaneousType");
                    tableBody.empty();
                    var count = 0;
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        count++;
                        var row = "<tr>" +
                            "<td><input type='checkbox' id='" + obj.ID + "' class='Getvalue' onclick='OnRadioClick1(this);' /></td>" +                   // Checkbox column
                            "<td>" + count+ "</td>" +                                               // ID column
                            "<td>" + obj.Additional_Type + "</td>" +                                  // Additional_Type column
                            "<td><input id='txt" + obj.ID + "'  class='form-control input-sm remark-box' disabled='disabled' value='0.00' onkeydown='fnNumericvalidation(this);' onkeyup='OnRadioClick1(this);'/></td>" + // Textbox column
                            "</tr>";

                        tableBody.append(row);
                    });
                },
                error: function (msg) {
                    jAlert('Miscellaneous cannot be added. Try again.', 'Error Message', function (r) { });
                }
            });
        }
        function OnRadioClick1(ratio) {
            debugger;
   
            if (ratio.className == 'Getvalue') {
                if (ratio.checked) {
                    $('#txt' + ratio.id).attr('disabled', null);
                } else {
                    $('#txt' + ratio.id).attr('disabled', 'disabled');
                    $('#txt' + ratio.id).val('0.00')
                }
            }
            if (ratio.value != '' || ratio.className == 'Getvalue') {
                var total = 0;
                
                var table = document.getElementById("txtMiscellaneousType");
                var rowCount = table.rows.length;
                var colCount = table.rows[0].cells.length;

                for (var i = 0; i < rowCount; i++) { 
                    var cellValue = parseFloat(table.rows[i].cells[3].getElementsByTagName("input")[0].value) || 0;
                    total +=  cellValue;
                  
                }
                $('#txtfeepaid').val(total);
            }
        }
function DoBlur11(ratio) {
    debugger;

    if ($('#txtapplicant')[0].value == "NEW" || $('#txtapplicant')[0].value == "new") {
        $('#txtapplicant').attr('disabled', 'disabled');
        $('#txtsurname').attr('disabled', null);
        $('#txtname').attr('disabled', null);
        $("#Text1").attr('maxlength', '10');
        $('#txtfathername').attr('disabled', null);
//        $('#txtbatchno').attr('disabled', null);
//        $('#ddlclass').attr('disabled', null);
//        $('#txtdivision').attr('disabled', null);
//        $('#txtgrnumber').attr('disabled', null);
//        $('#txtrollnumber').attr('disabled', null);
        $('#btnview').attr('disabled', null);

      
    }
}

function fnradiopayment(ratio) {
    debugger;
    if (ratio.value == "1") {
        $('#cheque').hide();
        $('#cheque1').hide();
        $('#cheque2').hide();
        $('#cheque3').hide();
        $('#cheque4').hide();
        $('#cheque5').hide();
        $('#cheque').hide();
        $('#tddd').hide();
        $('#cash').show();
        $('#txtnotecurrency').show();
    }
    else if (ratio.value == "2") {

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
        $('#txtnotecurrency').hide();
        $('#cheque').show();
        $('#tddd').hide();
        $('#cash').hide();
        $('#txtnotecurrency').hide();
    }
    else if (ratio.value == "3") {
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
        $('#cash').hide();
        $('#tddd').hide();
        $('#txtnotecurrency').hide();
    }

    else if (ratio.value == "4") {

        document.getElementById('txtchequeno').value = '';
        $('#cheque').hide();
        $('#cheque1').hide();
        $('#cheque2').show();
        $('#cheque3').show();
        $('#cheque4').show();
        $('#cheque5').show();
        $(document).ready(function () {
            $("#txtchequeno").attr('maxlength', '6');
        });
        $('#cash').hide();
        $('#txtnotecurrency').hide();
        $('#cheque').hide();
        $('#tddd').show();
        $('#cash').hide();
        $('#txtnotecurrency').hide();
    }
    else if (ratio.value == "5") {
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
        $('#cash').hide();
        $('#tddd').hide();
        $('#txtnotecurrency').hide();
    }

}
function chalnikal() {
    $.ajax({
        type: "POST",
        data: "{}",
        url: "AdditionalFee.aspx/getsee",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg.d == "") {
                //jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                //});
                location.reload("AdditionalFee.aspx");
            }
            else {
                debugger;
                //location.href = msg.d;
                window.open(msg.d, 'width=200,height=100');
            }
        }

    });
}
             
    </script>
    <input type="hidden" id="HiddenMobile" enableviewstate="true" />
    <input type="hidden" id="hiddenisbounce" enableviewstate="true" />
    <input type="hidden" id="hiddenbalance" enableviewstate="true" />
    <input type="hidden" id="hiddenfee" enableviewstate="true" />
    <input type="hidden" id="hiddeninsert" enableviewstate="true" />
    <input type="hidden" id="hiddenpenalty" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenClass" enableviewstate="true" />
    <input type="hidden" id="hiddenamount" enableviewstate="true" />
    <input type="hidden" id="hiddenFeetype" enableviewstate="true" />
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Fee Collection  >> <b>Miscellaneous Fee</b> </span>--%>
    <div  class="header"  style="padding-left: 0%; height: 30px; display: none;">
        <table style=" font-size: 16px;" align="center">
            <tr>
                <td id="g6"> <%--style="display: none;"--%>
                    <a href="AllFeeEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                            name="menu" onclick="window.open('AllFeeEntry.aspx','_self');" />&nbsp;&nbsp;FEE</a>&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                 <td id="g7" style="display: none;">
                    <a href="computerfeeentry.aspx">
                        <input type="radio" value="3" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('computerfeeentry.aspx','_self');" />&nbsp;&nbsp;COMPUTER</a>&nbsp;&nbsp;
                </td>
                <td id="g9"> <%--style="display: none;"--%>
                    <a href="AdditionalFee.aspx">
                        <input type="radio" value="7" id="rbtadditional" checked="checked" class="inputRadio" name="menu" onclick="window.open('AdditionalFee.aspx','_self');" />&nbsp;&nbsp;MISCELLANEOUS</a>&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                <td id="g10" style="display: none;">
                    <a href="OtherFee.aspx">
                        <input type="radio" value="14" id="rbtother" class="inputRadio" name="menu" onclick="window.open('OtherFee.aspx','_self');" />&nbsp;&nbsp;OTHER</a>&nbsp;&nbsp;
                </td>
                <td id="g12" style="display: none;">
                    <a href="BookFee.aspx">
                        <input type="radio" value="6" id="rbtbook" class="inputRadio" name="menu" onclick="window.open('BookFee.aspx','_self');" />&nbsp;&nbsp;BOOK</a>&nbsp;&nbsp;
                </td>
                <td id="g13" style="display: none;">
                    <a href="UniformFee.aspx">
                        <input type="radio" value="5" id="rbtuniform" class="inputRadio" name="menu" onclick="window.open('UniformFee.aspx','_self');" />&nbsp;&nbsp;UNIFORM</a>&nbsp;&nbsp;
                </td>
                <td id="g15" style="display: none;">
                    <a href="BusFee.aspx">
                        <input type="radio" value="11" id="rbtbus" class="inputRadio" name="menu" onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;BUS</a>&nbsp;&nbsp;
                </td>
                <td id="g16" style="display: none;">
                    <a href="DanceEntry.aspx">
                        <input type="radio" value="10" id="rbtdance" class="inputRadio" name="menu" onclick="window.open('DanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table id="table2" class="data-table" style="width: 100%">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date&nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                </td>
                <td style="width: 138px">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                    <td align="left" colspan="3" rowspan="2" id="change">
                    <div class="summary-sky-color"  style="font-weight: bold; width:100%; font-size: 12px; text-align: left;">
                    <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                    <span style="font-size:medium;color:red;">For Existing Student :</span><span style="color:green; font-size:medium;"> Put Student Code and Press <u>Enter</u> Key. </span>
                     <br /> <span style="font-size:medium;color:red;"> For Other : </span><span style="color:green; font-size:medium;"> Put "New" and use <u>Tab</u> Key </span>                      
                     
                     </div>
              
                </td>
                 <td align="left" colspan="3" rowspan="2" id="change1">
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">                    
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Receipt No</span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Receipt Information </span></div>
              
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtreceiptno" onfocus="DoFocus(this);" style="width: 145px;" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant&nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur11(this);"
                        class="form-control input-sm" />
                </td>
              
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px; " disabled="disabled" />
                </td>
                  <td style="width: 270px" align="center">
                    <input id="txtsurname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px; " disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" class="form-control input-sm"
                        onblur="DoBlur(this);" style="width: 200px; " disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Contact No.&nbsp;&nbsp; 
                </td>
                <td>  <input id="Text1" onfocus="DoFocus(this);" maxlength="11"
                            class="form-control input-sm" style="width: 145px;" onkeydown="fnNumericvalidation(this);" /> </td>
                <td style="width: 138px ;    display: none;">
                    <input id="txtbatchno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" disabled="disabled">
                </td>
               
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp; Student Name&nbsp;&nbsp;
                </td>
                 <td style="width: 270px" align="center" class="col-sm-2">
                    SurName&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp; Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr style="    display: none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm" disabled="disabled">
                        <option>Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Division&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtdivision" onfocus="DoFocus(this);" style="width: 145px;" class="form-control input-sm"
                            maxlength="1" disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>GR No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            disabled="disabled" style=" width: 145px;" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Roll No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 145px;" disabled="disabled" /></span></span>
                </td>
            </tr>
            <tr>
                <td colspan="7" class="header" style="background-color: #D6E5F5; color: Navy; text-align: center;
                    font-weight: bold">
                    Miscellaneous Fee Types
                </td>

            </tr>

            <tr>
         <%--      <td class="col-sm-2" align="right" style="width: 15%">
                   Miscellaneous Type 
                   &nbsp;&nbsp;<font color="red" style="font-size:larger">*</font>
                </td>
                <td>
                  <select id="tdadditional" class="form-control input-sm" style="width: 200px;">
                            </select>
                </td>--%>
                <td class="col-sm-2" align="right" style="width: 15%;border-right:hidden;">
                   &nbsp;&nbsp; 
                </td>
                <td colspan="5"><table id="txtMiscellaneousType">
</table>

                </td>
            <td class="col-sm-2" align="right" style="width: 15%;display: none;">
                    Total Fee&nbsp;&nbsp;
                </td>
                <td style="width: 138px;display: none;">
                    <input id="txttotalfee" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" alt="int" disabled="disabled" onkeydown="fnNumericvalidation(this);" />
                </td>
                <%--<td class="Label" align="left">
                    Previous Paid Fee&nbsp;&nbsp;
                </td>--%>
                <%--<td id="tdprevious" class="Label">
                    0.00
                </td>--%>
              
                <td class="col-sm-2" align="right" style="width: 270px;display: none;">
                    <span>Net Fee&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtnetfee" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            disabled="disabled" />
                    </span></span>
                </td>
         <%--       <td colspan="0" align="right" style="width: 270px;">
                    <span>Paid Amount&nbsp;<font color="red" style="font-size:larger">*</font>&nbsp;<span style="display: inline-block;">
                        <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            value="0.00"  disabled/>
                    </span></span>
                </td>--%>
                <td class="col-sm-2" align="right" style="width: 270px;display: none;">
                    <span>Balance Fee&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);"
                            class="form-control input-sm" disabled="disabled" value="0.00" style="
                            width: 145px;" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
              <%--   <td  align="right" style="width: 270px">--%>
                <%--    <span>Contact No.&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="Text1" onfocus="DoFocus(this);" maxlength="11"
                            class="form-control input-sm" style="width: 145px;" onkeydown="fnNumericvalidation(this);" />
                    </span></span>--%>
              <%--  </td>
                <td></td>--%>
             
                <tr>
                       <td class="col-sm-2" align="right" style="width: 15%;border-right:hidden;">
                   &nbsp;&nbsp; 
                </td>
                           <td colspan="0" align="right" style="width: 208px;">
                    <span>Paid Amount&nbsp;<font color="red" style="font-size:larger">*</font>&nbsp;<span style="display: inline-block;">  </span></span></td>
                       <td> <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 145px;color:green;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            value="0.00"  disabled/></td>
                  
                </td>
                 <td style="text-align: center;" colspan="3">
                        <input type="radio" id="rdcash" value="1" name="radiobuttonType1" onclick="fnradiopayment(this)"
                            checked="checked" />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobuttonType1" onclick="fnradiopayment(this)" />
                                CHEQUE/DD &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                 <span style="display:none;"><input type="radio" id="Radio1" value="3" name="radiobuttonType1" onclick="fnradiopayment(this)"
                             />ONLINE  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> 

                            <span style="display:none;">  <input type="radio" id="rddd"
                                value="4" name="radiobuttonType1" onclick="fnradiopayment(this)" />
                                DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> 

                                  <input type="radio" id="rdcard" value="5" name="radiobuttonType1" onclick="fnradiopayment(this)"
                             />UPI 

                             
             </td>
            </tr>
            <tr>
               <tr>
                <td class="col-sm-2" align="right" style="width: 15%" id="cheque">
                    Cheque No&nbsp;
                </td>
                <td class="col-sm-2" align="right" style="width: 15%" id="tddd">
                    DD No&nbsp;
                </td>
                 <td class="col-sm-2" align="right" style="width: 15%" id="cheque1">
                    Refrence No&nbsp;
                </td>
                <td style="width: 138px" id="cheque2">
                    <input id="txtchequeno" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="cheque3">
                    <span> Date&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" style="width: 145px" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
                   <td class="col-sm-2" align="right" style="width: 270px" id="cheque4">
                    <span>Bank&nbsp;&nbsp;<span style="display: inline-block;">

                     <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>

                        <%--<input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" />--%>
                    </span></span>
                </td>
                  <td class="col-sm-2" align="right" style="width: 270px" id="cheque5">
                    <span>Branch&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
            </tr>
             <tr id="txtnotecurrency" >
                    <td class="col-sm-2" align="right" style="width: 15%">
                       Currency
                    </td>
                    <td style="width: 275px;" align="left" colspan="2">
                        <textarea id="txtCurrency" style="width: 300" class="form-control input-sm" rows="3"></textarea>
                    </td>

                    </tr>
            <tr>

            <td colspan="3" style="height: 5px;  color: Red; font-weight: bold;
                font-size: large;" align="center" id="tdremarks">
            </td>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                     <input class="fa fa-whatsapp btn btn-success" id="btnmoti" value=" &#xf232; Send Whatsapp" type="button" onclick="chalnikal();"
                      disabled="disabled" style="font-size:18px;"/>
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
                    <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                        disabled="disabled" />--%>
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
        <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('AttendenceTable',1);" />
                </td>
                <td>&nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('AttendenceTable',1);" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
