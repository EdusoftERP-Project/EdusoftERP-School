<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="FeeEntry.aspx.cs" Inherits="HOSTEL_FeeEntry" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <%--<link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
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
    </style>
 <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../Menus/HostelMenu.aspx");
            //            $('#subHead').text('FEE ENTRY'); 


            $('#btnUpdate').hide();
            $('#txtpreviousamount1').hide();

            $('#txtDate')[0].value = fngetDate();

            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtadmissnpaymentdate')[0].value = fngetDate();

            $("#txtadmissnpaymentdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtddDate')[0].value = fngetDate();
            $("#txtddDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#radioAddition").attr("checked", true);
            $("#txtVendorName").focus();
            $("#txtapplicant").focus();

            if ($("#radioAddition").is(":checked")) {
                $("#tableAddition").show();
                $("#hostelfess").show();
                $("#messfess").hide();
                $("#tableUpdation").hide();
                $('#txtpreviousamount1').hide();
                $("#btnSubmit").show();
                $("#btnUpdate").hide();

                $("#txtVendorName").focus();
            }

            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                    $("#radiohostel").show();
                    $("#radiomess").hide();
                    $("#tableUpdation").hide();
                    //  $("#tableAddition").show();
                    $("#tableAddition").show();
                    $("#hostelfess").show();
                    $("#messfess").hide();

                    $("#tableUpdation").hide();



                    $("#btnSubmit").show();
                    //   $("#btnUpdate").hide();
                    $("#txtVendorName").focus();
                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });


            $("#radiomess").on("change", function () {
                debugger;
                if ($("#radiomess").is(":checked")) {
                    if ($("#radioAddition").is(":checked")) {
                        $("#tableAddition").show();
                        $("#hostelfess").hide();
                        $("#messfess").show();
                        $("#tblsubupdatebutton").show();

                        $("#tableUpdationmess").hide();
                        $("#btnSubmit").show();
                        $("#btnUpdate").hide();
                        $("#txtVendorName").focus();
                    }
                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });

            $("#radiohostel").on("change", function () {
                debugger;
                if ($("#radiohostel").is(":checked")) {
                    if ($("#radioAddition").is(":checked")) {

                        $("#tableAddition").show();
                        $("#tableMess").hide();
                        $("#hostelfess").show();
                        $("#tblsubupdatebutton").show();
                        $("#tableUpdationmess").hide();

                        $("#btnSubmit").show();
                        $("#btnUpdate").hide();
                        $("#txtVendorName").focus();
                    }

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
                    debugger;
                    if ($('#txtapplicant')[0].value.length >= 0 && $('#txtapplicant')[0].value.toLowerCase() != "new") {
                        debugger;
                        //                     
                    }
                    else if (($('#txtapplicant')[0].value.toLowerCase()) == "new") {
                        $('#txtsurname').focus();
                    }
                }
            });


            $('#txtapplicant').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                        if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
                            GetDetailsOnStudentCode($('#txtapplicant'));
                        }
                    }
                }
            });

            //======================================================================================================

            $("#radioUpdation").on("change", function () {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();

                    DisplayFeesRegistration();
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
                else if ($("#txtapplicant").val() == "") {
                    jAlert('Enter Student Code', 'Error Message', function (r) {
                        $("#txtapplicant").focus();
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
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "FeeEntry.aspx/InsertData",
                        data: "{Date: '" + $("#txtDate").val() + "',Balance: '" + $("#txtbalance").val() + "', StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:'" + $('#txtRoomNo').val() + "',Total:'" + $('#txttotalfees').val() + "',Concession:'" + $('#txtconcession').val() + "', PaymentType:'" + $('input[name=radiobutton1]:checked').val() + "',BankName:'" + $('#txtbankname').val() + "',BranchName:'" + $('#txtbankbranch').val() + "',ChequeNo:'" + $('#txtChequeNo').val() + "',ChequeDate:'" + $('#txtadmissnpaymentdate').val() + "',AmountPay:'" + $('#txtAmountPay').val() + "',Remark:'" + $('#txtRemark').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',Val1:'" + $('input[name=Fees]:checked').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "" && msg.d >= 1) {
                                debugger;


                                if ($("#txtRemaining").val() == "0") {
                                    jAlert('PAID FULL AMOUNT', 'Information Message', function (r) {
                                        $("#btnSubmit").attr("disabled", true);
                                    });
                                    return;
                                }
                                else {
                                    switch ($('input[name=Chknewupdate]:checked').val()) {
                                        case "1":
                                            jAlert('Details Inserted with Receipt Number:' + msg.d, 'Information Message', function (r) {
                                                $('#txtID')[0].value = msg.d;
                                                $("#btnSubmit").attr("disabled", true);
                                                $("#btnprint").attr("disabled", false);
                                            });
                                            break;
                                        default:
                                            jAlert('Admission fee not updated.', 'Information Message', function (r) {

                                            });
                                            break;
                                    }



                                }

                            }
                            else {
                                jAlert(' Details Not Inserted', 'Information Message', function (r) {
                                    $("#btnSubmit").attr("disabled", false);
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to add Details type', 'Information Message', function (r) {
                                $("#txtRoomNo").focus();
                            });
                            return;
                        }
                    });
                }
            });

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
                    $.ajax({
                        type: "POST",
                        url: "FeeEntry.aspx/UpdateFeesInfo",
                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:'" + $('#txtRoomNo').val() + "',Total:'" + $('#txttotalfees').val() + "',Concession:'" + $('#txtconcession').val() + "', PaymentType:'" + $('input[name=radiobutton1]:checked').val() + "',BankName:'" + $('#txtbankname').val() + "',BranchName:'" + $('#txtbankbranch').val() + "',ChequeNo:'" + $('#txtChequeNo').val() + "',ChequeDate:'" + $('#txtadmissnpaymentdate').val() + "',AmountPay:'" + $('#txtAmountPay').val() + "',Remaining: '" + $('#txtRemaining').val() + "',Remark:'" + $('#txtRemark').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ReceiptNo:'" + $('#txtID').val() + "',val1:'" + $('input[name=Fees]:checked').val() + "'}",
                        contentType: "application/json;charset=utf-8",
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

                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Details not updated !!!', 'Error Message', function (r) {

                            });
                        }
                    });
                }
            });

        });

    
        function GetDetailsOnStudentCode(ID) {
            debugger;

            $.ajax({
                type: "POST",
                data: "{ID:'" + $('#txtapplicant')[0].value + "',Iscondition:1,Val2:'" + $('input[name=Fees]:checked').val() + "'}",
                //data: "{ID: '" + ID + "'}",
                url: "FeeEntry.aspx/GetDetailsOnStudentCode",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                $("#txtapplicant").val(JSON.parse(msg.d)[0].StudentCode);
                                $("#txtsurname").val(JSON.parse(msg.d)[0].Surname);
                                $("#txtname").val(JSON.parse(msg.d)[0].Name);
                                $("#txtfathername").val(JSON.parse(msg.d)[0].FatherName);
//                                $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);

                                $("#cbkhostelfees").val(JSON.parse(msg.d)[0].TotalFees).attr('checked', true);
                                $("#cbkmessfees").val(JSON.parse(msg.d)[0].MessFees).attr('checked', true);
                                if ($('input[name=Fees]:checked').val() == "3") {

                                    $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);

                                    $('#txthostelFees').val(JSON.parse(msg.d)[0].HostelFees);
                                }
                                else if ($('input[name=Fees]:checked').val() == "4") {

                                    $('#txtMessFees').val(JSON.parse(msg.d)[0].MessFees);
                                }
                                $("#txttotalfees").val(JSON.parse(msg.d)[0].TotalFees);
                                $("#txtnetamount").val(JSON.parse(msg.d)[0].TotalFees);

                                if ($('input[name=Fees]:checked').val() == "3") {
                                    getPreviousFee($('#txtapplicant')[0].value);
                                }
                                else if ($('input[name=Fees]:checked').val() == "4") {

                                    getPreviousFee1($('#txtapplicant')[0].value);
                                }
                                //                               
                            }
                        }
                    }
                }
            });
        }

        function getPreviousFee(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "',Val2:'" + $('input[name=Fees]:checked').val() + "'}",
                url: "FeeEntry.aspx/GetBankList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                       
                       
                        if (msg.d.length > 0) {

                          
                            $('#txttotalpaid')[0].value = msg.d[0].TotalFee;
                          
                            
                            $('#txtbalance')[0].value = parseFloat($('#txttotalfees')[0].value) - parseFloat($('#txttotalpaid')[0].value);
                            $("#txtRemaining")[0].value = parseFloat($('#txttotalfees')[0].value) - parseFloat($('#txttotalpaid')[0].value);
                            $("#txtprevamount")[0].value = msg.d[0].PaidFee;

                           
                        }

                        else {
                            jAlert('All Fee Paid', 'Information Message', function () {
                            });
                            return;
                        }
                    }
                    else {
                       
                        $('#txttotalpaid')[0].value = 0.00;
                        $('#txtbalance')[0].value = $('#txttotalfees')[0].value - $('#txttotalpaid')[0].value;
                      
                        $('#txtRemaining')[0].value = $('#txtbalance')[0].value;
                       
                    }
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function getPreviousFee1(ID, Val2) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "',Val2:'" + $('input[name=Fees]:checked').val() + "'}",
                url: "FeeEntry.aspx/GetBankList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;


                        if (msg.d.length > 0) {


                            $('#txttotalpaid')[0].value = msg.d[0].TotalFee;
                            $('#txtbalance')[0].value = parseFloat($('#txttotalfees')[0].value) - parseFloat($('#txttotalpaid')[0].value);
                            $("#txtRemaining")[0].value = parseFloat($('#txttotalfees')[0].value) - parseFloat($('#txttotalpaid')[0].value);
                            $("#txtprevamount")[0].value = msg.d[0].PaidFee;


                        }

                        else {
                            jAlert('All Fee Paid', 'Information Message', function () {
                            });
                            return;
                        }
                    }
                    else {

                        $('#txttotalpaid')[0].value = 0.00;
                        $('#txtbalance')[0].value = $('#txttotalfees')[0].value - $('#txttotalpaid')[0].value;

                        $('#txtRemaining')[0].value = $('#txtbalance')[0].value;

                    }
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function getPreviousFeeCal() {
            debugger;
            if ($('#txtAmountPay')[0].value != "" || $('#txtAmountPay')[0].value == "0") {
                $('#txtbalance')[0].value;
            }
            else {
           
                $('#txtAmountPay')[0].value = $('#txtRemaining')[0].value - $('#txtRemaining')[0].value;
            }

        }


 

        function GetBankList112() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{StudentCode:'" + $("#txtapplicant")[0].value + "'}",
                url: "FeeEntry.aspx/GetBankList112",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtRemaining").empty();
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        //                        $("#txtpreviousamount").append("<option value='" + obj.ID + "'>" + obj.RemainingAmt + "</option>");
                        $("#txtRemaining").show();
                        $("#txtRemaining")[0].value = obj.Amounttopay;
                        $('#txtnetamount')[0].value = parseInt($('#txttotalfees')[0].value) - parseInt($('#txtconcession')[0].value);
                       // calculate111();

                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function GetBankList11() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{StudentCode:'" + $("#txtapplicant")[0].value + "'}",
                url: "FeeEntry.aspx/GetBankList11",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtconcession").empty();
                    $.each(JSON.parse(msg.d), function (index, obj) {
                      
                        $("#txtconcession")[0].value = obj.concession;
                        var counting = '<%=Session["counting"]%>';
                        if (counting == 0) {
                            $('#txtconcession').attr('readonly', false);
                        } else {
                            $('#txtconcession').attr('readonly', true);
                        }

                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }


     
 
        
//========================================================================================================================================
        function calculate(control) {
            debugger;
            var counting = '<%=Session["counting"]%>';
            if (control.value != "") {
                control.className = 'normalfld';

                if (control.id == "txtAmountPay") {
                    if (parseInt($('#txtAmountPay')[0].value) > parseInt($('#txtnetamount')[0].value)) 
                    {
                        jAlert('Please enter Amount.', 'Warning Message', function (r) {
                            $('#txtAmountPay').focus();
                        });
                        return;
//                       
                        $('#txtRemark').focus();
                        
                    }
                    else { $('#txtbalance')[0].value = parseInt($('#txtRemaining')[0].value) - parseInt($('#txtAmountPay')[0].value); }
                    }
                    else
                  
                    { $('#txtbalance')[0].value = parseInt($('#txtRemaining')[0].value) - parseInt($('#txtAmountPay')[0].value); }
                    $('#txtRemark').focus();
                        
                }
            }
        //}

        function onBlurvalidation(obj) {

            obj.className = 'normalfld';
            if (obj.value == "") {
                if (obj.id == "txtAmountPay") {
                    jAlert('Please enter Amount .', 'Warning Message', function (r) {
                        $('#txtAmountPay').focus();
                    });
                    return
                }
            }
        }
//========================================================================================================================================



        function DisplayFeesRegistration() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{val:'" + $('input[name=Chknewupdate]:checked').val() + "', val1:'" + $('input[name=Fees]:checked').val() + "'}",
                url: "FeeEntry.aspx/DisplayFeesRegistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.RoomNo + "</td><td>" + obj.AmountPay + "</td><td> " + obj.RemainingAmt + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditFeeInfo('" + obj.ReceiptNo + "')>Edit</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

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
          
            EditFeeInfo3(ID);
        }
        function EditFeeInfo3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "', val1:'" + $('input[name=Fees]:checked').val() + "'}",
                url: "FeeEntry.aspx/EditFeeInfo3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtID").val(JSON.parse(msg.d)[0].ReceiptNo);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].Student_Code);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);

                    $("#txttotalfees").val(JSON.parse(msg.d)[0].Total);
                    $("#txtconcession").val(JSON.parse(msg.d)[0].Concession);

                    $("#txtPaymentMode").val(JSON.parse(msg.d)[0].PaymentMode);
                    if ($("#txtPaymentMode").val() == "1") {
                        $('#rdcash').prop('checked', true);
                    }
                    else {
                        $('#rdcheque').prop('checked', true);
                        $('#tblbankdetails').show();
                    }
                    if ($('input[name=Fees]:checked').val() == "3") {

                        $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);

                        $('#txthostelFees').val(JSON.parse(msg.d)[0].HostelFees);
                    }
                    else if ($('input[name=Fees]:checked').val() == "4") {

                        $('#txtMessFees').val(JSON.parse(msg.d)[0].MessFees);
                    }

                    $("#txtbankname").val(JSON.parse(msg.d)[0].BankName);
                    $("#txtbankbranch").val(JSON.parse(msg.d)[0].BranchName);
                    $("#txtChequeNo").val(JSON.parse(msg.d)[0].ChequeNo);
                    $("#txtadmissnpaymentdate").val(JSON.parse(msg.d)[0].ChequeDate);

                    $("#txtAmountPay").val(JSON.parse(msg.d)[0].AmountPay);
                    $("#txtRemaining").val(JSON.parse(msg.d)[0].RemainingAmt);
                    $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);


                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }



        function fnradiopayment(control) {
            if (control.value == "2") {
                $('#tblbankdetails').show();
                $('#tblDDDetails').hide();
            }
            else if (control.value == "3") {
                $('#tblDDDetails').show();
                $('#tblbankdetails').hide();
            }
            else {
                $('#tblbankdetails').hide();
                $('#tblDDDetails').hide();
            }
        }

        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "FeeEntry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtID')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function OnBlurCalculation(amt, id) {
            debugger;

            var amount = amt.value;
            var studentid = id.value;
            $.ajax({
                type: "POST",
                data: "{ID: '" + studentid + "'}",
                url: "FeeEntry.aspx/getremainingamt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    var remaining = '0';
                    remaining = JSON.parse(msg.d);
                    if ($('#txtAmountPay')[0].value != "" || $('#txtAmountPay')[0].value != "0" || $('#txtAmountPay')[0].value != "0.00") {

                        $('#txtRemaining')[0].value = parseFloat($('#txtbalancefees')[0].value) - parseFloat($('#txtAmountPay')[0].value);
                    }

                },
                error: function (msg) {
                    console.log(msg);
                }
            });



            //            else {
            //                debugger;
            //                $('#txtRemaining')[0].value = parseFloat($('#txtAmountPay')[0].value) - parseFloat($('#txtFees')[0].value);
            //            }
        }

    </script>

      <input type="hidden" value="HOSTEL" class="pageHead"  />  
        <input type="hidden" id="hiddenBatchID" enableviewstate="true"/>
         <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel >> Fees Entry </span>
     <table style="width: 80%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    Addition</label>&emsp;&emsp;
                <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation">
                    Updation</label>
            </td>
           
        </tr>
        <tr>
   
          <td colspan="4" align="center">
                <input type="radio" value="3" id="radiohostel" checked="checked" class="inputRadio"
                    name="Fees" />
                <label for="radioAddition">
                    Hostel</label>&emsp;&emsp;
                <input type="radio" value="4" id="radiomess" class="inputRadio"
                    name="Fees" />
                <label for="radioAddition">
                    Mess</label>
                    </td>

        
        </tr>
    </table>
    <table style="width: 80%; padding: 1px 5px 4px 8px;" class="data-table" id="tableAddition" align="center"
        border="0">
        
         <tr>
            <td  style="vertical-align: middle; text-align: right; width: 35%;">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtDate"/>
              </td>

           <td id="tdVisitorID" style="vertical-align: middle; text-align: right; width: 35%;" >
              Receipt No : 
            </td>
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"   text-align:"left;" />
            </td>
            <td></td>
            <td></td>
           </tr>

            <tr>
                <td class="style1">
                    Applicant 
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
                <td></td>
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
                <td></td>
            </tr>


        <tr id="hostelfess" >
            <td style="vertical-align: middle; text-align: right; width: 10%;">
               Room  No :
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtRoomNo" style="width:200px;" disabled="disabled" />
                <input type="text" readonly = "readonly" style="width: 250px; display:none;" id="txtRoomID" class = "form-control input-sm" />
            </td>
          
            <td style="vertical-align: middle; text-align: right; width: 10%;">
          Hostel Fees :
            </td>
            <td >
              <input type="text" class="form-control input-sm" id="txthostelFees" style="width:200px;" disabled="disabled" value="0" />
            </td>


          
             <td></td>
              <td></td>

        </tr>

            <tr id="messfess" >
           
            <td style="vertical-align: middle; text-align: right; width: 10%;">
        mess Fees :
            </td>
            <td >
              <input type="text" class="form-control input-sm" id="txtMessFees" style="width:200px;" disabled="disabled" value="0" />
            </td>


          
             <td></td>
              <td></td>

        </tr>
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 10%;">
          Total  Fees:
            </td>
            <td colspan="1" class="style5">
                <input id="txttotalfees" type="text" class="form-control input-sm" style="width:200px;" disabled="disabled" value="0"/>
              </td>
              <td style="vertical-align: middle; text-align: right; width: 10%;">
          Concession:
            </td>
            <td colspan="1" class="style5">
                <input id="txtconcession" type="text" class="form-control input-sm" style="width:200px;" value="0" onblur="calculate(this);" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 15%;">
             Net Amount:
              </td>
              <td colspan="2" class="style5">
              <input id="txtnetamount" type="text" class="form-control input-sm" style="width:200px;" disabled="disabled" value="0" onblur="calculate(this);"  />
              </td>
           </tr>
            <tr>
           <tr>
             <td style="vertical-align: middle; text-align: right; width: 35%;">
             Remaining Amount :
            </td>
            <td id="txtpreviousamount1">
                <input type="text" class="form-control input-sm" id="txtpreviousamount" style="width: 200px; text-align:left;" disabled="disabled" />
              </td>
                <td>
                <input type="text" class="form-control input-sm" id="txtRemaining" style="width: 200px; text-align:left;" disabled="disabled"  onblur="calculate(this);" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
             Previous Amount :
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtprevamount" style="width: 200px; text-align:left;" disabled="disabled" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
             Total Paid :
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txttotalpaid" style="width: 200px; text-align:left;" disabled="disabled" />
              </td>
        </tr>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
             Amount Pay :
            </td>
            <td>
                <%--<input type="text" disabled="disabled" class="form-control input-sm" id="txtAmountPay" style="width:200px; text-align:left;" onblur="OnBlurCalculation(txtAmountPay,txtapplicant);" />--%>
                <input type="text"  class="form-control input-sm" id="txtAmountPay" style="width:200px; text-align:left;" onblur="calculate(this);" />
              </td>
             
             <td style="vertical-align: middle; text-align: right; width: 35%;">
             Balance Amount :
            </td>
            <td><input type="text"  class="form-control input-sm" id="txtbalance" style="width:200px; text-align:left;" readonly="readonly" /></td>
          
              <td style="text-align: left;" colspan="2">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <input type="radio" id="rddd"
                                value="3" name="radiobutton1" onclick="fnradiopayment(this)" />Demand Draft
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
                        <table width="100%" id="tblDDDetails" style="display: none;">
                            <tr>
                                <td align="center">
                                   DD Bank Name
                                </td>
                                <td align="center">
                                  DD Bank Branch
                                </td>
                                <td align="center">
                                    DD No.
                                </td>
                                 <td align="center">
                                   DD Date
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <input id="txtddbankname" type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase" />
                                </td>
                                <td align="center">
                                    <input id="txtddbranch" type="text" class="form-control input-sm" style="width: 200px;  text-transform: uppercase" />
                                </td>
                                <td align="center">
                                    <input id="txtddno" type="text" class="form-control input-sm" style="width: 200px;" />
                                </td>
                                 <td align="center">
                                  <input id="txtddDate"  type="text"  class="form-control input-sm" style="width: 200px;" />
                                </td>
                            </tr>

                        </table>
                        &nbsp;
                    </td>
           </tr>
           <tr>
         <td style="vertical-align: middle; text-align: right; width: 35%;">
           Remark
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtRemark" style="width: 200px; text-align:left;" />
              </td>
              <td></td>
               <td></td>
                <td></td>
                 <td></td>
           </tr>
              </table>

             <table style="width: 80%; padding: 1px 5px 4px 8px;" class="data-table" id="table2" align="center"
        border="0">
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-warning btn-sm" id="btnprint" value="PRINT" onclick="ShowmodaldialogueBox();" />
               <%--  <input class="btn btn-primary btn-sm" id="Button1" value="RECEIPT" type="button"
                  onclick="ShowmodaldialogueBox();" style="width: 130px;" />--%>
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="tableUpdation" align="center"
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
