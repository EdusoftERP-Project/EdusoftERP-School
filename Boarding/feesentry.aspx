<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="feesentry.aspx.cs" Inherits="Boarding_feesentry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">   
    <style type="text/css">
   
   
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
                
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
        .style4
        {
            width: 35%;
            height: 41px;
        }
        .style5
        {
            height: 41px;
        }
    </style>


    <script type="text/javascript">
        $(document).ready(function () {
            debugger;


            $('#subHead').text('FEE ENTRY');


            $('#btnUpdate').hide();

            $('#txtDate')[0].value = fngetDate();

            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtadmissnpaymentdate')[0].value = fngetDate();

            $("#txtadmissnpaymentdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#radioAddition").attr("checked", true);
            $("#txtVendorName").focus();

            if ($("#radioAddition").is(":checked")) {

                $("#tableAddition").show();
                $("#tableUpdation").hide();

                $("#btnSubmit").show();
                $("#btnUpdate").hide();

                $("#txtVendorName").focus();
            }

            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                    $("#txtVendorName").focus();
                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }

            });


            $('#txtapplicant').bind('keyup', function (e) {
                debugger;

                if ($('#txtapplicant')[0].value != "") {

                    if ($('#txtapplicant')[0].value.length >= 0 && $('#txtapplicant')[0].value.toLowerCase() != "new") {

                        fngetStudentCodeCode($('#txtapplicant'));
                    }
                    else if (($('#txtapplicant')[0].value.toLowerCase()) == "new") {
                        $('#txtsurname').focus();
                    }
                }
            });

            $('#txtapplicant').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value.toLowerCase() != "new") {
                        fngetStudentCodeNew($('#txtapplicant'));
                    }
                    else if (($('#txtapplicant')[0].value.toLowerCase()) == "new") {
                        $('#txtsurname').prop("disabled", null);
                        $('#txtfathername').prop("disabled", null);
                        $('#txtname').prop("disabled", null);

                    }
                }
            });

            $("#radioUpdation").on("change", function () {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();

                    //DisplayFeesRegistration();
                    fnGetExistingdetails("0");
                }
                else {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    debugger;
                    jAlert('Enter Date', 'Error Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                if ($("#txtapplicant").val() == "") {
                    jAlert('Enter Student Code', 'Error Message', function (r) {
                        $("#txtapplicant").focus();
                    });
                    return;
                }
                else if ($("#txtFees").val() == "") {
                    jAlert('Enter Fees', 'Error Message', function (r) {
                        $("#txtFees").focus();
                    });
                    return;
                }
                if ($("#txtAmountPay").val() == "") {
                    jAlert('Enter Amount', 'Error Message', function (r) {
                        $("#txtAmountPay").focus();
                    });
                    return;
                }
                if ($("#txtRemark").val() == "") {
                    jAlert('Enter Remark', 'Error Message', function (r) {
                        $("#txtRemark").focus();
                    });
                    return;
                }

                var ListDetails =
                     [
                     $("#txtapplicant")[0].value,  //0
                     $('#txtDate')[0].value,  //1
                     $('#txtFees')[0].value,   //2
                     $('#txtAmountPay')[0].value,   //3
                     $('#txtRemark')[0].value,  //4
                     $('#txtsurname')[0].value,   //5
                     $('#txtname')[0].value,  //6
                     $('#txtfathername')[0].value,   //7
                     $('#txtRoomNo')[0].value,   //8
                     $('#txtRemaining')[0].value,  //9
                     $('#txttotalpaid')[0].value,  //10
                      $('input[name="Chknewupdate"]:checked').val(),  //11
                      $('input[name="radiobutton1"]:checked').val(),  //12
                      12,  //13
                      $('#txtbalancefees')[0].value, //14
                      $('#txtbankname')[0].value,  //15
                      $('#txtbankbranch')[0].value,  //16
                      $('#txtChequeNo')[0].value,  //17
                      $('#txtadmissnpaymentdate')[0].value  //18
                     ];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    url: "feesentry.aspx/InsertData",
                    //                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:'" + $('#txtRoomID').val() + "',Total:'" + $('#txtFees').val() + "',PaymentType:'" + $('input[name=radiobutton1]:checked').val() + "',BankName:'" + $('#txtbankname').val() + "',BranchName:'" + $('#txtbankbranch').val() + "',ChequeNo:'" + $('#txtChequeNo').val() + "',ChequeDate:'" + $('#txtadmissnpaymentdate').val() + "',AmountPay:'" + $('#txtAmountPay').val() + "',Remaining: '" + $('#txtRemaining').val() + "',Remark:'" + $('#txtRemark').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    data: jsonText,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {

                                    if (msg.d.length > 0) {
                                        jAlert('Fees Details Inserted', 'Information Message', function (r) {
                                            //                                      //      $('#btnsubmit').prop('disabled',null);


                                            $('#btnSubmit').attr('disabled', 'disabled');
                                        });
                                    }

                                    if ($("#txtbalancefees")[0].val() == "0") {
                                        jAlert('PAID FULL AMOUNT', 'Information Message', function (r) {
                                            $("#btnSubmit").attr("disabled", true);
                                        });
                                        return;
                                    }



                                    else {
                                        debugger;
                                        //       switch ($('input[name=Chknewupdate]:checked').val()) 
                                        //            {
                                        //                case "1":
                                        //                jAlert(' Fees Inserted', 'Information Message', function (r) {
                                        //                                            
                                        //                $('#btnview').prop('disabled', null);
                                        //                $('#btnsubmit').attr('disabled', 'disabled');

                                        //                });
                                        //                break;
                                        //                case "2":
                                        //                jAlert('Fees updated.', 'Information Message', function (r) {
                                        //                $('#btnview').prop('disabled', null);
                                        //                $('#btnsubmit').attr('disabled', 'disabled');

                                        //                });
                                        //                break;
                                        //                default:
                                        //                jAlert('Fees not updated.', 'Information Message', function (r) {
                                        //                });
                                        //                break;
                                        //             }
                                        jAlert('Fees Details Not Inserted', 'Information Message', function (r) {

                                        });

                                    }
                                }
                                else {

                                    jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                        $('#txtapplicant').focus();
                                    });
                                    return;
                                }

                            }
                        }
                        else {
                            jAlert('Error occured while inserting  fees  details', 'Error Message', function (r) {
                            });
                            return;
                        }

                    },

                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            $("#txtRoomNo").focus();
                        });
                        return;

                    }
                });
            });

            //            $("#btnSubmit").click(function () {
            //                debugger;
            //                if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
            //                    debugger;
            //                    jAlert('Enter Date', 'Error Message', function (r) {
            //                        $("#txtDate").focus();
            //                    });
            //                    return;
            //                }
            //                else if ($("#txtapplicant").val() == "") {
            //                    jAlert('Enter Student Code', 'Error Message', function (r) {
            //                        $("#txtapplicant").focus();
            //                    });
            //                    return;
            //                }
            //                else if ($("#txtFees").val() == "") {
            //                    jAlert('Enter Fees', 'Error Message', function (r) {
            //                        $("#txtFees").focus();
            //                    });
            //                    return;
            //                }
            //                else if ($("#txtAmountPay").val() == "") {
            //                    jAlert('Enter Amount', 'Error Message', function (r) {
            //                        $("#txtAmountPay").focus();
            //                    });
            //                    return;
            //                }
            //                else if ($("#txtRemark").val() == "") {
            //                    jAlert('Enter Remark', 'Error Message', function (r) {
            //                        $("#txtRemark").focus();
            //                    });
            //                    return;
            //                }
            //                else {
            //                    debugger;
            //                    $.ajax({
            //                        type: "POST",
            //                        url: "feesentry.aspx/InsertData",
            //                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:'" + $('#txtRoomID').val() + "',Total:'" + $('#txtFees').val() + "',PaymentType:'" + $('input[name=radiobutton1]:checked').val() + "',BankName:'" + $('#txtbankname').val() + "',BranchName:'" + $('#txtbankbranch').val() + "',ChequeNo:'" + $('#txtChequeNo').val() + "',ChequeDate:'" + $('#txtadmissnpaymentdate').val() + "',AmountPay:'" + $('#txtAmountPay').val() + "',Remaining: '" + $('#txtRemaining').val() + "',Remark:'" + $('#txtRemark').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
            //                        contentType: "application/json;charset=utf-8",
            //                        dataType: "json",
            //                        success: function (msg) {
            //                            debugger;
            //                            $("#btnSubmit").attr("disabled", true);
            //                            if (msg.d != "" && msg.d >= 1) {
            //                                debugger;
            //                                jAlert('Details Inserted', 'Information Message', function (r) {

            //                                    $("#btnSubmit").attr("disabled", true);
            //                                    //  window.location = '../Boarding/FeeEntry.aspx';
            //                                });
            //                                return;
            //                            }
            //                            else {
            //                                jAlert(' Details Not Inserted', 'Information Message', function (r) {
            //                                    $("#btnSubmit").attr("disabled", false);
            //                                });
            //                                return;
            //                            }
            //                        },
            //                        error: function (msg) {
            //                            jAlert('Error unable to add product type', 'Information Message', function (r) {
            //                                $("#txtRoomNo").focus();
            //                            });
            //                            return;
            //                        }
            //                    });
            //                }
            //            });



            $("#btnUpdate").click(function () {
                debugger;
                if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Date', 'Error Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtapplicant").val() == "") {
                    jAlert('Enter Student Code', 'Error Message', function (r) {
                        $("#txtapplicant").focus();
                    });
                    return;
                }
                else if ($("#txtFees").val() == "") {
                    jAlert('Enter Fees', 'Error Message', function (r) {
                        $("#txtFees").focus();
                    });
                    return;
                }
                else if ($("#txtAmountPay").val() == "") {
                    jAlert('Enter Amount', 'Error Message', function (r) {
                        $("#txtAmountPay").focus();
                    });
                    return;
                }
                else if ($("#txtRemark").val() == "") {
                    jAlert('Enter Remark', 'Error Message', function (r) {
                        $("#txtRemark").focus();
                    });
                    return;
                }
                else {
                    var ListDetails =
                     [
                     $("#txtapplicant")[0].value, //0
                     $('#txtDate')[0].value,  //1
                     $('#txtFees')[0].value,  //2
                     $('#txtAmountPay')[0].value,  //3
                     $('#txtRemark')[0].value,  //4
                     $('#txtsurname')[0].value,  //5
                     $('#txtname')[0].value,  //6
                     $('#txtfathername')[0].value,  //7
                     $('#txtRoomNo')[0].value,  //8
                     $('#txtRemaining')[0].value,  //9
                     $('#txttotalpaid')[0].value,  //10
                      $('input[name="Chknewupdate"]:checked').val(),  //11
                      $('input[name="radiobutton1"]:checked').val(),  //12
                      12,  //13
                      $('#txtbalancefees')[0].value, //14
                      $('#txtID')[0].value,   //15
                       $('#txtbankname')[0].value,  //16
                      $('#txtbankbranch')[0].value,  //17
                      $('#txtChequeNo')[0].value,  //18
                      $('#txtadmissnpaymentdate')[0].value  //19
                     ];
                    var jsonText = JSON.stringify({ ilist: ListDetails });
                    $.ajax({
                        type: "POST",
                        url: "feesentry.aspx/InsertData",
                        //data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:'" + $('#txtRoomID').val() + "',Total:'" + $('#txtFees').val() + "',PaymentType:'" + $('input[name=radiobutton1]:checked').val() + "',BankName:'" + $('#txtbankname').val() + "',BranchName:'" + $('#txtbankbranch').val() + "',ChequeNo:'" + $('#txtChequeNo').val() + "',ChequeDate:'" + $('#txtadmissnpaymentdate').val() + "',AmountPay:'" + $('#txtAmountPay').val() + "',Remaining: '" + $('#txtRemaining').val() + "',Remark:'" + $('#txtRemark').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ReceiptNo:'" + $('#txtID').val() + "'}",
                        data: jsonText,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Details Not Updated', 'Information Message', function (r) {

                                });
                                return;
                            }
                            else {
                                jAlert(' Details Updated', 'Information Message', function (r) {
                                    // window.location = '../Boarding/FeeEntry.aspx';
                                    $('#btnUpdate').attr('disabled', 'disabled');
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Details not updated', 'Error Message', function (r) {

                            });
                        }
                    });
                }
            });



        });
        function getreceiptno() {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "feesentry.aspx/receiptno",
                data: "{applicant:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            $('#txtID')[0].value = msg.d[0];
                        }
                    }
                    else {
                        jAlert('Receip no. not found', 'Information Message');
                    }
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        
        }

        function fngetStudentCodeNew(control) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "feesentry.aspx/GetstudentCodeByClassNew",
                data: "{StudentCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control)[0].value = msg.d[0].Code;
                    $('#txtsurname')[0].value = msg.d[0].SurName;
                    $('#txtname')[0].value = msg.d[0].Name;
                    $('#txtfathername')[0].value = msg.d[0].FatherName;
                    $('#txtRoomNo')[0].value = msg.d[0].RollNumber;
                    $('#txtFees')[0].value = msg.d[0].Total1;
                    $('#txtRoomID')[0].value = msg.d[0].ID;
                            getPreviousFee($('#txtapplicant')[0].value);                                 
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetStudentCodeCode(control) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "feesentry.aspx/GetstudentCodeByClass",
                data: "{StudentCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    
                            $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtRoomNo')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtFees')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtRoomID')[0].value = LTrim(RTrim(loc_array[6]));
                            getPreviousFee($('#txtapplicant')[0].value);
                            return false;
                        }
                    });

                    
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }



        function getPreviousFee(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "feesentry.aspx/getPreviousFee",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                        if (msg.d[0].TotalFee != 0) {
                            jAlert('All Fee Paid', 'Information Message', function () {
                            });
                            $('#txttotalpaid')[0].value = msg.d[0].GrandPaid;
                            $('#txtbalancefees')[0].value = msg.d[0].TotalFee;
                        }
                        else {
                            jAlert('All Fee Paid', 'Information Message', function () {
                            });
                            return;
                        }
                    }
                    else {
                        $('#txttotalpaid')[0].value = 0.00;
                        $('#txtbalancefees')[0].value = $('#txtFees')[0].value - $('#txttotalpaid')[0].value;
                    }
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtAmountPay')[0].value != "" || $('#txtAmountPay')[0].value != "0" || $('#txtAmountPay')[0].value != "0.00") {

                $('#txtRemaining')[0].value = parseFloat($('#txtbalancefees')[0].value) - parseFloat($('#txtAmountPay')[0].value);
            }
            //            else {
            //                debugger;
            //                $('#txtRemaining')[0].value = parseFloat($('#txtAmountPay')[0].value) - parseFloat($('#txtFees')[0].value);
            //            }
        }


//        function fnGetExistingdetails(ID) {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{ID:'"+ID+"'}",
//                url: "feesentry.aspx/DisplayFeesRegistration",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    $("#tableUpdation").find("tbody").empty();
//                    var data = JSON.parse(msg.d);
//                    $.each(data, function (index, obj) {
//                        $("#tableUpdation").show();
//                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.RoomNo + "</td><td>" + obj.AmountPay + "</td><td> " + obj.RemainingAmt + "</td><td><a href='javascript:void(0);' onclick=fnGetExistingdetails('" + obj.ReceiptNo + "') class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
//                    });
//                },
//                error: function (msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                    });
//                    return;

//                }
//            });
//        }

        function EditFeeInfo(ID) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditFeeInfo2(ID);
                }
            });
        }
        function EditFeeInfo2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            // $("#btnSubmit").val('Update');
            EditFeeInfo3(ID);
        }
//        function EditFeeInfo3(ID) {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{ID: '" + ID + "'}",
//                url: "feesentry.aspx/EditFeeInfo3",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    $("#txtID").val(JSON.parse(msg.d)[0].ReceiptNo);
//                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
//                    $("#txtapplicant").val(JSON.parse(msg.d)[0].Student_Code);
//                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
//                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
//                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
//                    $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);
//                    $("#txtRoomID").val(JSON.parse(msg.d)[0].RoomNumber);
//                    $("#txtFees").val(JSON.parse(msg.d)[0].Total);
//                    $("#txtPaymentMode").val(JSON.parse(msg.d)[0].PaymentMode);
//                    if ($("#txtPaymentMode").val() == "1") {
//                        $('#rdcash').prop('checked', true);
//                    }
//                    else {
//                        $('#rdcheque').prop('checked', true);
//                        $("#txtbankname").val(JSON.parse(msg.d)[0].BankName);
//                        $("#txtbankbranch").val(JSON.parse(msg.d)[0].BranchName);
//                        $("#txtChequeNo").val(JSON.parse(msg.d)[0].ChequeNo);
//                        $("#txtadmissnpaymentdate").val(JSON.parse(msg.d)[0].ChequeDate);
//                        $('#tblbankdetails').show();

//                    }
//                  

//                    $("#txtAmountPay").val(JSON.parse(msg.d)[0].AmountPay);
//                    $("#txtRemaining").val(JSON.parse(msg.d)[0].RemainingAmt);
//                    $('#txtbalancefees').val(json.parse(msg.d)[0].RemainingAmt);
//                    $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
//                },
//                error: function (msg) {
//                    console.log(msg);
//                }
//            });
//        }


        function fnGetExistingdetails(ID) {
            debugger;
            $.ajax
		({
		    type: "POST",
		    data: "{ID: '" + ID + "'}",
		    url: "feesentry.aspx/DisplayFeesRegistration",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            if (ID == "0") {
		                deleteRow('tableUpdation');
		                $('#tableUpdation').show();
		                addTableRow('#tableUpdation', msg);
		                $('#tableUpdation').show();
		            }
		            else {
		                deleteRow('tableUpdation');
		                $('#tableUpdation').hide();
		                AssignvalueTextBoxes(msg.d[0]);
		            }
		        }
		        else {
		            jAlert('Record not found', 'Information Message', function (r) { });
		        }
		    },
		    error: function () {
		        jAlert('Loading Error', 'Error Message', function (r) { });
		    }
		});
}
function deleteRow(tableID) {
    debugger;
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


        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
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
                                tds += "<td style='width:5%;' align='left'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].RollNumber1;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].NewAmount;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;' align='left'>";
                                tds += msg.d[z].AmountToPay;
                                tds += "</td>";
                                break;
                         
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                var username = '<%= Session["UserName"] %>'

                                if ($('input[name=Chknewupdate]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

                                        tds += "<a href='#' onclick='fnGetExistingdetails(" + msg.d[z].ReceiptNo + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
            }
        }

        function fnradiopayment(control) {
            if (control.value == "2") {
                $('#tblbankdetails').show();
            }
            else {
                $('#tblbankdetails').hide();
            }
        }

//        function ShowmodaldialogueBox() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                url: "feesentry.aspx/ViewFile",
//                data: "{ReceiptNo:'" + $('#txtID')[0].value + "'}",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function () {
//                    debugger;
//                    //                    window.open('../reports/ReportViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
//                    window.open('../Reports/ReportViewer.aspx?FileName=FeeReceipt1.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
//                },
//                error: function () {
//                    // alert(msg.d);
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
        //        }
        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "feesentry.aspx/ViewFile",
                data: "{studentcode:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    //                    window.open('../reports/ReportViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    window.open('../Reports/ReportViewer.aspx?FileName=FeeReceipt1.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }


        function txtFees_onclick() {
            $.ajax({
                type: "POST",
                url: "feesentry.aspx/pending",
                data: "{studentcode:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "json",
                success: function () {
                    if (msg.d != "") {
                        if (msg.d != null) {
                            if ($('#txtFees')[0].value != "") { }
                        }

                    }
                },
                error: function () {

                }
            });

        }

        function AssignvalueTextBoxes(item) {
            $('#tableAddition').show();
            $('#txtDate')[0].value = item.Date;
            $('#txtID')[0].value = item.ReceiptNo;
            $('#txtapplicant')[0].value = item.StudentCode;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value=item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#txtRoomNo')[0].value = item.RollNumber1;
            $('#txtFees')[0].value = item.Total1;
            $('#txttotalpaid')[0].value = item.Amount;
            $('#txtbalancefees')[0].value = item.Total2;
            $('#txtAmountPay')[0].value = item.NewAmount;
            $('#txtRemaining')[0].value = item.AmountToPay;
            $('#txtRemark')[0].value = item.Remark1;
            $('#txtbankname')[0].value = item.BankName;
            $('#txtbankbranch')[0].value = item.BranchName;
            $('#txtChequeNo')[0].value = item.ChequeNo;
            $('#txtadmissnpaymentdate')[0].value = item.ChequeDate
           

        }

    </script>
                <input type="hidden" id="HiddenCode" enableviewstate="true" />
<input type="hidden" id="HiddenPhoto" enableviewstate="true" />
        <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
Hostel >>Fees Entry</span> 
   
     <div class="header" style="background-color:#060613;color:FloralWhite; height:30px">
     
                <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    Addition</label>&emsp;&emsp;
                <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation">
                    Updation</label>
</div>
    <table style="width: 100%;" class="table table-bordered table-condensed" id="tableAddition" align="center"
        border="0">
        
         <tr>
            <td  style="vertical-align: middle; text-align: right; width: 35%;">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtDate" disabled="disabled" />
              </td>

           <td id="tdVisitorID" style="vertical-align: middle; text-align: right; width: 35%;" >
              Receipt No : 
            </td>
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"   text-align:"left;" />
            </td>
            <td></td>
           </tr>

            <tr>
                <td style="text-align:right;">
                    Applicant :
                </td>
                <td class="style2">
                      <input id="txtapplicant" onfocus="DoFocus(this);" class="form-control input-sm" />
                </td>
                <td>
                    <input id="txtsurname" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td>
                    <input id="txtname" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td>
                    <input id="txtfathername" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="style1" style="padding-left: 2%">
                </td>
                <td class="style2">
                </td>
                <td align="center">
                    SurName
                </td>
                <td align="center">
                    Student Name
                </td>
                <td align="center">
                    Father Name
                </td>
            </tr>


        <tr>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
               Room  No :
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtRoomNo" style="width:200px;" disabled="disabled"  />
                <input type="text" readonly = "readonly" style="width: 250px; display:none;" id="txtRoomID" class = "form-control input-sm" />
            </td>
          
            <td style="vertical-align: middle; text-align: right; width: 15%;">
             Fees Total :
            </td>
            <td >
                <input type="text" class="form-control input-sm" id="txtFees" style="width:200px;" disabled="disabled" onclick="txtFees_onclick()" />
            </td>
             <td style="text-align: left;" colspan="2">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE
             </td>
             <input type="text" readonly = "readonly" style="width: 250px; display:none;" id="txtPaymentMode" class = "form-control input-sm" />
             </tr>
             <tr>
            <td style="height: 38px; text-align: left;" colspan="6">
                        <table width="100%" id="tblbankdetails" style="display: none;">
                            <tr>
                                <td align="center">
                                    Bank Name
                                </td>
                                <td align="center">
                                    Bank Branch
                                </td>
                                <td align="center">
                                    Cheque No.
                                </td>
                                 <td align="center">
                                   Cheque Date
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <input id="txtbankname" type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase" />
                                </td>
                                <td align="center">
                                    <input id="txtbankbranch" type="text" class="form-control input-sm" style="width: 200px;  text-transform: uppercase" />
                                </td>
                                <td align="center">
                                    <input id="txtChequeNo" type="text" class="form-control input-sm" style="width: 200px;" />
                                </td>
                                 <td align="center">
                                  <input id="txtadmissnpaymentdate"  type="text"  class="form-control input-sm" style="width: 200px;" />
                                </td>
                            </tr>

                        </table>
                        &nbsp;
                    </td>

        </tr>
         <tr>
         <td style="vertical-align: middle; text-align: right; " class="style5">
           Previous Total Paid Fees:
            </td>
            <td colspan="1" class="style5">
                <input type="text" class="form-control input-sm" id="txttotalpaid" style="width: 200px; text-align:left;" disabled="disabled" value="0"/>
              </td>
              <td style="vertical-align:middle; text-align:right; " class="style5">Actual Balance fees:</td>
              <td colspan="2" class="style5">
              <input type="text" class="form-control input-sm" id="txtbalancefees" style="text-align:left;width:200px" disabled="disabled"/>
              </td>
           </tr>
            <tr>
              <td style="vertical-align: middle; text-align: right; " class="style4">
             Amount Pay :
            </td>
            <td class="style5">
                <input type="text" class="form-control input-sm" id="txtAmountPay" style="width:200px; text-align:left;" onblur="OnBlurCalculation(this);" onclick="return txtAmountPay_onclick()" />
              </td>

             <td style="vertical-align: middle; text-align: right; " class="style4">
             Remaining :
            </td>
            <td colspan="2" class="style5">
                <input type="text" class="form-control input-sm" id="txtRemaining" style=" text-align:left; width:200px" disabled="disabled" />
              </td>
           </tr>
          
           <tr>
           <td style="vertical-align: middle; text-align: right; width: 35%;">
           Remark:
            </td>
            <td colspan="4">
                <input type="text" class="form-control input-sm" id="txtRemark" style="width: 200px; text-align:left;" />
              </td>
      
          </tr>
        <tr>
            <td colspan="5" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnUpdate" value="UPDATE" />
                 <input class="btn btn-primary btn-sm" id="Button1" value="RECEIPT" type="button"
                  onclick="ShowmodaldialogueBox();" style="width: 130px;" />
                <input type="button" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%;" class="table table-bordered" id="tableUpdation" align="center" 
        border="0">
        <thead>
            <tr>
                <td>
                    Sr.No
                </td>
                <td>
                  Date
                </td>
                <td>
                Student Code
                </td>
                <td>
                   Room No
                </td>
                 <td>
                 Amount Paid
                </td>
                <td>
                Remaining Amt
                </td>
                <td>
                EDIT
                </td>
            
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>

