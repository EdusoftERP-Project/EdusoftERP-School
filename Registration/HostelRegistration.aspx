<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
 CodeFile="HostelRegistration.aspx.cs" Inherits="HOSTEL_HostelRegistration" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
 
<%-- =================================================JAvascript===============================================--%>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('#btnUpdate').hide();
            $('#tableMess').hide();

            $('#txtapplicant').focus();
            $('#txtDate')[0].value = fngetDate();

            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#radioAddition").attr("checked", true);
            $("#txtVendorName").focus();

            $("#txtapplicant").bind("keyup", function () {
                getAutoStudent();
            });




            if ($("#radioAddition").is(":checked")) {
                $("#tableAddition").show();

                $("#tableUpdation").hide();
                $("#tableUpdationmess").hide();
                //                $("#tableUpdationmess").show();
                $("#btnSubmit").show();
                $("#btnUpdate").hide();
                $("#txtRoomID").hide();
                $("#ddlRoomNo").show();
                $("#txtRoomIDhos").hide();
                $("#Td1").hide();
                $("#txtVendorName").focus();
            }

            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                                       
                    $("#radiohostel").show();
                    $("#radiomess").hide();
                    $("#tableUpdation").hide();

                    $("#tableAddition").show();
                    $("#tableHostelAddition").show();
                    $("#tblsubupdatebutton").show();
                    $("#tableMess").hide();
                    $("#tableUpdation").hide();
                    $("#tableUpdationmess").hide();
                    $("#ddlRoomNo").show();
                    $("#txtRoomID").hide();
                    $("#ddlRoomNo").show();
                    $("#txtRoomIDhos").hide();
                    $("#btnSubmit").show();
                    $("#Td1").hide();
                    $("#txtVendorName").focus();

                    if ($("#radiomess").is(":checked")) {
                        if ($("#radioAddition").is(":checked")) {
                            $("#tableAddition").show();
                            $("#tableMess").show();
                            $("#tableHostelAddition").hide();
                            $("#tblsubupdatebutton").show();
                            $("#radiomess").show();
                            $("#ddlRoomNo").hide();
                            $("#txtRoomIDhos").hide();
                            $("#tableUpdationmess").hide();
                            $("#btnSubmit").show();
                            $("#btnUpdate").hide();

                            $("#txtVendorName").focus();
                            $("#roomno1").hide();
                            $("#Td1").hide();
                            $("#btnSubmit").show(); $("#tableAddition").show(); $("#tblsubupdatebutton").show(); $("#btnbtn").show();
                        }
                        else {
                            //$("#tableAddition").hide();
                            //$("#tableUpdation").show();
                            ////                    $("#tableUpdationmess").show();
                            //$("#btnSubmit").hide();
                            //$("#btnUpdate").show();
                        }
                    }
                    if ($("#radiohostel").is(":checked")) {
                        if ($("#radioAddition").is(":checked")) {
                            $("#radiomess").show();
                            $("#tableAddition").show();
                            $("#tableMess").hide();
                            $("#tableHostelAddition").show();
                            $("#tblsubupdatebutton").show();
                            $("#tableUpdationmess").hide();
                            $("#hostelroom").hide();
                            $("#btnSubmit").show();
                            $("#btnUpdate").hide();
                            $("#txtVendorName").focus();
                            $("#txtRoomID").show();
                            $("#ddlRoomNo").show();
                            $("#txtRoomIDhos").hide();
                        }
                    }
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
                        $("#tableMess").show();
                        $("#tableHostelAddition").hide();
                        $("#tblsubupdatebutton").show();

                        $("#ddlRoomNo").hide();
                        $("#txtRoomIDhos").hide();
                        $("#tableUpdationmess").hide();
                        $("#btnSubmit").show();
                        $("#btnUpdate").hide();

                        $("#txtVendorName").focus();
                        $("#roomno1").hide();
                        $("#Td1").hide();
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
                        $("#tableHostelAddition").show();
                        $("#tblsubupdatebutton").show();
                        $("#tableUpdationmess").hide();
                        $("#hostelroom").hide();
                        $("#btnSubmit").show();
                        $("#btnUpdate").hide();
                        $("#txtVendorName").focus();
                        $("#txtRoomID").show();
                        $("#ddlRoomNo").show();
                        $("#txtRoomIDhos").hide();
                        $("#roomno1").show();
                        $("#btnSubmit").show(); $("#tableAddition").show(); $("#tblsubupdatebutton").show(); $("#btnbtn").show();
                    }
                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();
                    //                    $("#tableUpdationmess").show();
                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });
            // =======================================================================================================
            $('#checkbox').on('change', function () {
                if ($('#chkboy').is(':checked')) {
                    function GetHostel() {
                    }
                }
            });
            //===================================================================================================================
            $('#ddlRoomNo').on('change', function () {
                debugger;
                if ($('#txtgender')[0].value == "MALE") {
                    var datatext = "{Id:'" + $('#ddlRoomNo option:selected').text() + "', Val1:'" + 5 + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";
                }
                else {
                    var datatext = "{Id:'" + $('#ddlRoomNo option:selected').text() + "', Val1:'" + 6 + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";
                }
                //var datatext = "{Id:'" + $('#ddlRoomNo').val() + "', Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";

                GetDetails(datatext);
                //  OnBlurCalculation();
            });

            // =======================================================================================================================
            //            $('#txtapplicant').bind('keydown', function (e) {
            //                debugger;
            //                var key = e.which;
            //                if (key == 13) {
            //                    e.preventDefault();
            //                    if ($('input[name="Chknewupdate"]:checked').val() == "1") {
            //                        if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
            //                            GetDetailsOnStudentCode($('#txtapplicant'));
            //                        }
            //                    }
            //                }
            //            });
            // =======================================================================================================================
            $("#radioUpdation").on("change", function () {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    if ($("#radiohostel").is(":checked")) {
                        $("#tableAddition").hide();
                        $("#radiohostel").show();
                        $("#tableHostelAddition").hide();
                        $("#tblsubupdatebutton").hide();
                        $("#tableUpdation").show();
                        $("#tableUpdationmess").hide();
                        $("#btnSubmit").hide();
                        $("#btnUpdate").show();

                        $("#txtRoomID").hide();
                        $("#ddlRoomNo").hide();
                        $("#txtRoomIDhos").show();
                        DisplayHostelRegistration();
                    }
                    else {
                        if ($("#radiomess").is(":checked")) {
                            if ($("#radioUpdation").is(":checked")) {
                                $("#tableAddition").hide();
                                $("#btnbtn").hide();
                                $("#tableMess").hide();
                                $("#tableHostelAddition").hide();
                                //                        $("#tblsubupdatebutton").hide();
                                $("#tblsubupdatebutton").show();
                                $("#tableUpdation").hide();
                                $("#tableUpdationmess").show();
                                $("#txtRoomID").hide();
                                $("#ddlRoomNo").hide();
                                $("#txtRoomIDhos").hide();
                                $("#btnSubmit").hide();
                                $("#btnUpdate").show();
                                $("#txtVendorName").focus();
                                DisplaymessRegistration();
                                $("#roomno1").show();

                            }
                            else {
                                $("#ddlRoomNo").show();
                                $("#roomno1").show();
                            }
                        }
                    }
                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();
                    $("#btnbtn").hide();
                    $("#btnSubmit").hide();
                    $("#btnUpdate").hide();
                }
            });
            $("#radiohostel").on("change", function () {
                debugger;
                if ($("#radiohostel").is(":checked")) {
                    if ($("#radioUpdation").is(":checked")) {
                        $("#tableAddition").hide();
                        $("#tableMess").hide();
                        $("#tableHostelAddition").hide();
                        $("#tblsubupdatebutton").hide();
                        $("#tableUpdation").show();
                        $("#tableUpdationmess").hide();
                        $("#btnSubmit").hide();
                        $("#btnUpdate").show();
                        $("#txtVendorName").focus();
                        $("#hostelroom").show();
                        $("#txtRoomID").hide();
                        $("#ddlRoomNo").hide();

                    }
                }
                else {

                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }

            });

            $("#radiomess").on("change", function () {
                debugger;
                if ($("#radiomess").is(":checked")) {
                    if ($("#radioUpdation").is(":checked")) {
                        $("#tableAddition").hide();
                        $("#btnbtn").hide();
                        $("#tableMess").hide();
                        $("#tableHostelAddition").hide();
                        //                        $("#tblsubupdatebutton").hide();
                        $("#tblsubupdatebutton").show();
                        $("#tableUpdation").hide();
                        $("#tableUpdationmess").show();
                        $("#txtRoomID").hide();
                        $("#ddlRoomNo").hide();
                        $("#txtRoomIDhos").hide();
                        $("#btnSubmit").hide();
                        $("#btnUpdate").show();
                        $("#txtVendorName").focus();
                        DisplaymessRegistration();
                        $("#roomno1").show();

                    }
                    else {
                        $("#ddlRoomNo").show();
                        $("#roomno1").show();
                    }
                }
                else {

                    $("#tableAddition").hide();
                    $("#tableUpdation").hide();
                    $("#tableUpdationMess").hide();
                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }

            });
            //           
            $("#btnSubmit").click(function () {
                debugger;

                var gender = 0;
                debugger;
                if ($('#txtgender')[0].value == "MALE") {
                    gender = 3;
                }
                else {
                    gender = 4;
                }

                var Data = "{StudentCode:'" + $('#txtapplicant').val() + "',Surname:'" + $('#txtsurname').val() + "',Name:'" + $('#txtname').val() + "',Fathername:'" + $('#txtfathername').val() + "',Batchcode:'" + $('#txtBatchCode').val() + "',Class:'" + $('#txtclass').val() + "',Division:'" + $('#txtdivision').val() + "',Rollno:'" + $("#txtRollNo").val() + "',Year:'" + $('#txtyear').val() + "',RoomNo:'" + $('#ddlRoomNo option:selected').text() + "', Date: '" + $("#txtDate").val() + "',Gender:'" + gender + "' ,chkH:'" + $('input[name=HostelFees]:checked').val() + "' ,chkM:'" + $('input[name=Messfees]:checked').val() + "', Hostelfees:'" + $('#txthostelFees').val() + "',Messfees:'" + $('#txtMessFees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',Total:'" + $('#txttotalfess').val() + "',Totalhos:'" + $('#txtTotal').val() + "',MaximumCapacity:'" + $('#txtcapacity').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',Val1:'" + $('input[name=Fees]:checked').val() + "'}";
                var info = Data;

                if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    debugger;
                    jAlert('Enter Date', 'Information Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtapplicant").val() == "") {
                    jAlert('Enter Student Code', 'Information Message', function (r) {
                        $("#txtapplicant").focus();
                    });
                    return;
                }

                //                var gender = 0;
                //                debugger;
                //                if ($('#rdoboy').is(':checked')) {
                //                    gender = 3;
                //                }
                //                else if ($('#rdogirl').is(':checked')) {
                //                    gender = 4;
                //                }

                //                

                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        // data: "{RoomNo:" + $('#ddlRoomNo').val() + ",Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',BatchID: '" + $("#hiddenBatchID").val() + "',Duration: '" + $("#txtDurationMonth").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',SecurityDeposite:'" + $('#txtSecurityDeposite').val() + "'}",
                        // data: Data,     //"{StudentCode:" + $('#txtapplicant').val() + ", Surname:" + $('#txtsurname').val() + ", Name:" + $('#txtname').val() + ", Fathername:" + $('#txtfathername').val() + ", Batchcode:" + $('#txtBatchCode').val() + ", Rollno: '" + $("#txtRollNo").val() + "', Year:" + $('#txtyear').val() + ",  RoomNo:" + $('#ddlRoomNo').val() + ",Date: '" + $("#txtDate").val() + "',Gender:'" + $('input[name=radiogender]:checked').val() + "' , Hostelfees:'" + $('input[name=checkbox]:check').val() + "',Messfees:'" + $('#txtmessfees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',   Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        data: Data, //"{StudentCode:'" + $('#txtapplicant').val() + "',Surname:'" + $('#txtsurname').val() + "',Name:'" + $('#txtname').val() + "',Fathername:'" + $('#txtfathername').val() + "',Batchcode:'" + $('#txtBatchCode').val() + "',Rollno:'" + $("#txtRollNo").val() + "',Year:'" + $('#txtyear').val() + "',RoomNo:'" + $('#ddlRoomNo option:selected').text() + "', Date: '" + $("#txtDate").val() + "',Gender:'" + gender + "' ,chkH:'" + $('input[name=HostelFees]:checked').val() + "' ,chkM:'" + $('input[name=MessFees]:checked').val() + "', Hostelfees:'" + $('#txthostelFees').val() + "',Messfees:'" + $('#txtmessfees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        url: "HostelRegistration.aspx/InsertData",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d == -2) {
                                jAlert('Student Already Exists.', 'Information Message', function (r) {
                                    $("#txtapplicant").focus();
                                });
                                return;
                            }
                            else if (msg.d != "" && msg.d >= 1) {
                                jAlert('Details Inserted', 'Information Message', function (r) {
                                    //$("#txtRoomNo").focus();
                                    $("#btnSubmit").attr("disabled", true);
                                    //window.location = '../HOSTEL/HostelRegistration.aspx';
                                    window.location.reload();
                                });
                                return;
                            }
                            else if (msg.d == null) {
                                jAlert('House Full', 'Information Message', function (r) {
                                    //$("#txtRoomNo").focus();
                                    $("#btnSubmit").attr("disabled", true);
                                    //window.location = '../HOSTEL/HostelRegistration.aspx';
                                    window.location.reload();
                                });
                                return;
                            }
                            else {
                                jAlert(' Details Not Inserted', 'Information Message', function (r) {
                                    $("#txtapplicant").focus();
                                    $("#btnSubmit").attr("disabled", false);
                                    btnClear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to add Details', 'Information Message', function (r) {
                                $("#ddlRoomNo").focus();
                            });
                            return;
                        }
                    });

                }
            });
            //Autocomplete

            function getAutoStudent() {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    url: "HostelRegistration.aspx/GetDetailsOnStudentCode1",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txtapplicant").autocomplete
                            ({
                                source: msg.d,
                                select: function (event, ui) {
                                    var loc_array = ui.item.value.split('|');
                                    debugger;
                                    $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
                                    $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));
                                    $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));
                                    $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));
                                    $('#txtBatchCode')[0].value = LTrim(RTrim(loc_array[4]));
                                    $('#txtRollNo')[0].value = LTrim(RTrim(loc_array[5]));
                                    $('#txtclass')[0].value = LTrim(RTrim(loc_array[6]));
                                    $('#txtdivision')[0].value = LTrim(RTrim(loc_array[7]));
                                    $('#txtyear')[0].value = LTrim(RTrim(loc_array[8]));
                                    $('#txtgender')[0].value = LTrim(RTrim(loc_array[9]));
                                    if ($('#txtgender')[0].value = 'FEMALE') {
                                        $('#txtMessFees')[0].value = LTrim(RTrim(loc_array[10]));
                                        $('#txttotalfess')[0].value = LTrim(RTrim(loc_array[10]));
                                    }
                                    else {
                                        $('#txtMessFees')[0].value = LTrim(RTrim(loc_array[11]));
                                        $('#txttotalfess')[0].value = LTrim(RTrim(loc_array[11]));
                                    }
                                    //  GetUpdateFee();

                                    return false;
                                }
                            });
                    },
                    error: function (msg) {
                    }
                });
            }


            //======================================================================================================
            function GetDetailsOnStudentCode(control) {
                debugger;
                var loc_array = $(control)[0].value.split('|');
                $(control)[0].value = loc_array[0];
                if (loc_array.length == 1) {
                    $.ajax({
                        type: "POST",
                        url: "HostelRegistration.aspx/GetDetailsOnStudentCode",
                        data: "{ID:'" + $(control)[0].value + "',Iscondition:1,Val1:'" + $('input[name=Fees]:checked').val() + "',Val2:'" + $('input[name=rbgirlboy]:checked').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg != null) {
                                if (msg.d != null) {
                                    if (msg.d.length > 0) {
                                        debugger;
                                        $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                                        $('#txtname').val(JSON.parse(msg.d)[0].Name);
                                        $('#txtfathername').val(JSON.parse(msg.d)[0].Father_Name);
                                        $('#txtBatchCode').val(JSON.parse(msg.d)[0].batchCode);
                                        $('#txtRollNo').val(JSON.parse(msg.d)[0].roll_number);
                                        $('#txtyear').val(JSON.parse(msg.d)[0].Acadmic_year);
                                        if (JSON.parse(msg.d)[0].Gender == "1") {

                                            $('#rdoboy').attr('checked', true);
                                            // $('#rdoboy').val(1);
                                        }
                                        else if (JSON.parse(msg.d)[0].Gender == "2") {
                                            $('#rdogirl').attr('checked', true);

                                            // $('#rdogirl').val(1);

                                        }
                                        else {
                                            //                                            $('#Checkbox26').attr('checked', false);
                                            //                                            $('#Checkbox26').val(0);
                                        }

                                        $('#radiogender').val(JSON.parse(msg.d)[0].Gender);

                                        if ($('input[name=Fees]:checked').val() == "4") {

                                            if ($('input[name=rbgirlboy]:checked').val() == "5") {

                                                $('#rbgirlboy').attr('checked', true);
                                                $('#txtMessFees')[0].value = JSON.parse(msg.d)[0].BoysFees;
                                            }
                                            else if ($('input[name=rbgirlboy]:checked').val() == "6") {
                                                $('#rbgirlboy').attr('checked', true);
                                                $('#txtMessFees')[0].value = JSON.parse(msg.d)[0].GirlsFees;
                                            }
                                        }
                                        $('#txttotalfess')[0].value = parseFloat($('#txtMessFees')[0].value);

                                        //$('#txtrollnumber').val(JSON.parse(msg.d)[0].roll_number);
                                        // $('#tdduedate')[0].innerHTML = msg.d[0].Date;
                                        // $('#tdReturnedAmountoStudent')[0].innerHTML = msg.d[0].ReturnAmountTostudent;
                                        // $('#txtbalancefee')[0].innerHTML = msg.d[0].BalanceFee;
                                    }
                                }
                                else {
                                    jAlert('Record not found', 'Information Message', function (r) {
                                        $(control).focus();
                                        $(control)[0].value = "";
                                        $('#txtsurname')[0].value = "";
                                        $('#txtname')[0].value = "";
                                        $('#txtfathername')[0].value = "";
                                        $('#txtBatchCode')[0].value = "";
                                        //  $('#txtgrnumber')[0].innerHTML = "";
                                        // $('#txtbatchfor')[0].innerHTML = "";
                                        $('#txtrollnumber')[0].value = "";
                                        //  $('#tdduedate')[0].innerHTML = "";
                                        //  $('#txtbalancefee')[0].innerHTML = "";
                                        $('#hiddenBatchID')[0].value = "";
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Record not found', 'Information Message', function (r) {
                                    $(control).focus();
                                    $(control)[0].value = "";
                                    $('#txtsurname')[0].value = "";
                                    $('#txtname')[0].value = "";
                                    $('#txtfathername')[0].value = "";
                                    //  $('#txtbatchno')[0].innerHTML = "";
                                    // $('#txtgrnumber')[0].innerHTML = "";
                                    $('#txtBatchCode')[0].value = "";
                                    $('#txtrollnumber')[0].innerHTML = "";
                                    //                                    $('#tdduedate')[0].innerHTML = "";
                                    //                                    $('#txtbalancefee')[0].innerHTML = "";
                                    //                                    $('#hiddenBatchID')[0].value = "";
                                });
                                return
                            }
                        },
                        error: function (msg) {
                            $(control).focus();
                            $(control)[0].value = "";
                            $('#txtsurname')[0].value = "";
                            $('#txtname')[0].value = "";
                            $('#txtfathername')[0].value = "";
                            $('#txtBatchCode')[0].value = "";
                            $('#txtgrnumber')[0].innerHTML = "";
                            $('#txtbatchfor')[0].innerHTML = "";
                            $('#txtrollnumber')[0].innerHTML = "";
                            $('#tdduedate')[0].innerHTML = "";
                            $('#txtbalancefee')[0].innerHTML = "";
                            $('#hiddenBatchID')[0].value = "";
                        }
                    });
                }
            }

            // ======================================================================================================

            $("#btnUpdate").click(function () {
                debugger;

                var gender = 0;
                debugger;
                if ($('#rdoboy').is(':checked')) {
                    gender = 3;

                }
                else if ($('#rdogirl').is(':checked')) {
                    gender = 4;
                }
                var Data1 = "{StudentCode:'" + $('#txtapplicant').val() + "',Surname:'" + $('#txtsurname').val() + "',Name:'" + $('#txtname').val() + "',Fathername:'" + $('#txtfathername').val() + "',Batchcode:'" + $('#txtBatchCode').val() + "',Class:'" + $('#txtclass').val() + "',Division:'" + $('#txtdivision').val() + "',Rollno:'" + $("#txtRollNo").val() + "',Year:'" + $('#txtyear').val() + "',RoomNo:'" + $('#txtRoomIDhos').val() + "', Date: '" + $("#txtDate").val() + "',Gender:'" + gender + "' , Hostelfees:'" + $('#txthostelFees').val() + "',Messfees:'" + $('#txtMessFees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',Total:'" + $('#txttotalfess').val() + "',Totalhos:'" + $('#txtTotal').val() + "',MaximumCapacity:'" + $('#txtcapacity').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',Val1:'" + $('input[name=Fees]:checked').val() + "'}";
                var info = Data1;
                //                var Data1 = "{StudentCode:'" + $('#txtapplicant').val() + "',Surname:'" + $('#txtsurname').val() + "',Name:'" + $('#txtname').val() + "',Fathername:'" + $('#txtfathername').val() + "',Batchcode:'" + $('#txtBatchCode').val() + "',Rollno:'" + $("#txtRollNo").val() + "',Year:'" + $('#txtyear').val() + "',RoomNo:'" + $('#ddlRoomNo option:selected').text() + "', Date: '" + $("#txtDate").val() + "',Gender:'" + gender + "' ,chkH:'" + $('input[name=HostelFees]:checked').val() + "' ,chkM:'" + $('input[name=Messfees]:checked').val() + "', Hostelfees:'" + $('#txthostelFees').val() + "',Messfees:'" + $('#txtMessFees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',Totalhos:'" + $('#txtTotal').val() + "', Total:'" + $('#txttotalfess').val() + "', Val:'" + $('input[name=Chknewupdate]:checked').val() + "',Val1:'" + $('input[name=Fees]:checked').val() + "'}";
                //                //"{StudentCode:'" + $('#txtapplicant').val() + "',Surname:'" + $('#txtsurname').val() + "',Name:'" + $('#txtname').val() + "',Fathername:'" + $('#txtfathername').val() + "',Batchcode:'" + $('#txtBatchCode').val() + "',Rollno:'" + $("#txtRollNo").val() + "',Year:'" + $('#txtyear').val() + "',RoomNo:'" + $('#ddlRoomNo option:selected').text() + "', Date: '" + $("#txtDate").val() + "',Gender:'" + gender + "' ,chk:'" + $('input[name=checkbox]:selected').val() + "' ,Hostelfees:'" + $('#txthostelFees').val() + "',Messfees:'" + $('#txtmessfees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "', ID:'" + $('#txtID').val() + "'}",
                //                var info = Data1;

                if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    debugger;
                    jAlert('Enter Date', 'Information Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtapplicant").val() == "") {
                    jAlert('Enter Student Code', 'Information Message', function (r) {
                        $("#txtapplicant").focus();
                    });
                    return;
                }

                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "HostelRegistration.aspx/UpdateHostelInf",
                        //  data: "{RoomNo:" + $('#ddlRoomNo').val() + ",Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',BatchID: '" + $("#hiddenBatchID").val() + "',Duration: '" + $("#txtDurationMonth").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ID:'" + $('#txtID').val() + "' ,SecurityDeposite:'" + $('#txtSecurityDeposite').val() + "'}",
                        data: Data1,  //"{StudentCode:'" + $('#txtapplicant').val() + "',Surname:'" + $('#txtsurname').val() + "',Name:'" + $('#txtname').val() + "',Fathername:'" + $('#txtfathername').val() + "',Batchcode:'" + $('#txtBatchCode').val() + "',Rollno:'" + $("#txtRollNo").val() + "',Year:'" + $('#txtyear').val() + "',RoomNo:'" + $('#ddlRoomNo option:selected').text() + "', Date: '" + $("#txtDate").val() + "',Gender:'" + $('input[name=radiogender]:checked').val() + "' ,chk:'" + $('input[name=checkbox]:selected').val() + "' ,Hostelfees:'" + $('#txthostelFees').val() + "',Messfees:'" + $('#txtmessfees').val() + "',Securityfees:'" + $('#txtSecurityDeposite').val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "', ID:'" + $('#txtID').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                debugger;
                                jAlert('Details Not Updated', 'Information Message', function (r) {
                                    window.location.reload();
                                });
                                return;
                            }
                            else {
                                jAlert(' Details Updated', 'Information Message', function (r) {
                                    //window.location = '../HOSTEL/HostelRegistration.aspx';
                                    window.location.reload();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Details not updated', 'Information Message', function (r) {
                                window.location.reload();
                            });
                        }
                    });
                }
            });
        });




        function GetDetails(datatext) {
            debugger;
            $.ajax({
                type: "POST",
                //data: "{Id:'" + $('#ddlRoomNo').val() + "', Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}",
                data: datatext,
                url: "HostelRegistration.aspx/GetDetails1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;


                    if ($("input[name='Fees']:checked").val() == "3") {
                        debugger;

                        $('#txtcapacity')[0].value = JSON.parse(msg.d)[0].MaximumStudent;
                        $('#txtRemainingcapacity')[0].value = JSON.parse(msg.d)[0].booked;
                        if ($('input[name=Fees]:checked').val() == "3") {
                            if ($('#txtgender')[0].value == "MALE") {

                                $('#rbgirlboy').attr('checked', true);
                                $('#txthostelFees')[0].value = JSON.parse(msg.d)[0].BoysFees;
                                $('#txtSecurityDeposite')[0].value = JSON.parse(msg.d)[0].SecurityDeposite;

                                var totalamt = parseFloat($('#txthostelFees')[0].value) + parseFloat($('#txtSecurityDeposite')[0].value);
                                $('#txtTotal')[0].value = totalamt;
                            }

                            else if ($('#txtgender')[0].value == "FEMALE") {
                                $('#rbgirlboy').attr('checked', true);
                                $('#txthostelFees')[0].value = JSON.parse(msg.d)[0].fees;
                                $('#txtSecurityDeposite')[0].value = JSON.parse(msg.d)[0].SecurityDeposite;

                                var totalamt = parseFloat($('#txthostelFees')[0].value) + parseFloat($('#txtSecurityDeposite')[0].value);
                                $('#txtTotal')[0].value = totalamt;

                            }
                        }

                    }

                    else {
                        if ($('#txtgender')[0].value == "MALE") {

                            // $('#rbgirlboy').attr('checked', true);
                            $('#txtMessFees')[0].value = JSON.parse(msg.d)[0].BoysFees;
                        }
                        else {
                            // $('#rbgirlboy').attr('checked', true);
                            $('#txtMessFees')[0].value = JSON.parse(msg.d)[0].GirlsFees;
                        }
                        $('#txttotalfess')[0].value = parseFloat($('#txtMessFees')[0].value);

                    }


                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function GetDetails1(datatext) {
            debugger;
            $.ajax({
                type: "POST",
                //data: "{Id:'" + $('#ddlRoomNo').val() + "', Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}",
                data: datatext,
                url: "HostelRegistration.aspx/GetDetails12",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if ($('input[name=Fees]:checked').val() == "4") {
                        debugger;
                        if ($('input[name=rbgirlboy]:checked').val() == "5") {

                            $('#rbgirlboy').attr('checked', true);
                            $('#txtMessFees')[0].value = JSON.parse(msg.d)[0].BoysFees;
                        }
                        else if ($('input[name=rbgirlboy]:checked').val() == "6") {
                            $('#rbgirlboy').attr('checked', true);
                            $('#txtMessFees')[0].value = JSON.parse(msg.d)[0].GirlsFees;
                        }
                        $('#txttotalfess')[0].value = parseFloat($('#txtMessFees')[0].value);

                    }


                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtSecurityDeposite')[0].value == "0") {
                // $('#txtQuantity').value= "0.00";
                $('#txtTotal')[0].value = "0.00";
            }
            else {
                debugger;
                //$('#txtTotal')[0].value = parseFloat($('#txthostelFees')[0].value) + parseFloat($('#txtmessfees')[0].value) + parseFloat($('#txtSecurityDeposite')[0].value);

                var totalamt = parseFloat($('#txthostelFees')[0].value) + parseFloat($('#txtSecurityDeposite')[0].value);
                $('#txtTotal')[0].value = totalamt;

                var tltalroom = parseInt($('#txtcapacity')[0].value) - parseInt($('#txtRemainingcapacity')[0].value);
                $('#txtRemainingcapacity')[0].value = tltalroom;
            }
        }



        //      update click hostel

        function DisplayHostelRegistration() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "HostelRegistration.aspx/DisplayHostelRegistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.date + "</td><td>" + obj.RegistrationID + "</td><td>" + obj.StudentCode + "</td><td>" + obj.BatchCode + "</td><td>" + obj.class_name + "</td><td>" + obj.division + "</td><td>" + obj.RoomNo + "</td><td> " + obj.SecurityFees + ".00" + "</td><td>" + obj.TotalFees + ".00" + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHostelInfo('" + obj.RegistrationID + "')>Update</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }


        function EditHostelInfo(ID) {
            debugger;
            jConfirm('Update?', 'Confirm Action', function (r) {
                if (r) {
                    EditHostelInfo2(ID);
                }
            });
        }

        function EditHostelInfo2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableHostelAddition").show();
            $("#tblsubupdatebutton").show();
            $("#btnUpdate").show();
            $("#btnSubmit").hide();
            $("#tableUpdationmess").hide();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            // $("#btnSubmit").val('Update');
            EditHostelInfo3(ID);
        }


        function EditHostelInfo3(ID) {
            $("#btnUpdate").show();
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "HostelRegistration.aspx/EditHostelInfo3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    debugger;
                    // $("#txtID").val(JSON.parse(msg.d)[0].RegisterID);
                    //  $("#txtProductType").val(JSON.parse(obj).ProductType);
                    $("#txtID").val(JSON.parse(msg.d)[0].RegistrationID);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].StudentCode);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].Surname);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].FatherName);

                    $('#txtBatchCode').val(JSON.parse(msg.d)[0].BatchCode);
                    $('#txtclass').val(JSON.parse(msg.d)[0].class_name);
                    $('#txtdivision').val(JSON.parse(msg.d)[0].division);
                    $('#txtRollNo').val(JSON.parse(msg.d)[0].RollNo);
                    $('#txtyear').val(JSON.parse(msg.d)[0].Year);
                    $('#txtgender').val(JSON.parse(msg.d)[0].Gender);
                    $('#txtRoomIDhos').val(JSON.parse(msg.d)[0].RoomNo);
                    //                    if ($('input[name=rbgirlboy]:checked').val() == "5") {

                    //                        $('#rbgirlboy').attr('checked', true);
                    //                        $('#txtRoomIDhos').val(JSON.parse(msg.d)[0].RoomNo);
                    //                    }
                    //                    else if ($('input[name=rbgirlboy]:checked').val() == "6") {
                    //                        $('#rbgirlboy').attr('checked', true);
                    //                        $('#txtRoomIDhos').val(JSON.parse(msg.d)[0].RoomNo);
                    //                    }
                    //                    if (JSON.parse(msg.d)[0].Gender == "3") {
                    //                        debugger;

                    //                        $('#txtgender')[0].value = "MALE"
                    //                        //$('#rdoboy').val(1);
                    //                    }
                    //                    else if (JSON.parse(msg.d)[0].Gender == "4") {
                    //                        debugger;
                    //                        $('#txtgender')[0].value == "FEMALE"
                    //                        //$('#rdogirl').val(1);

                    //                    }
                    //                    else {
                    //                        //  $('#Checkbox26').attr('checked', false);
                    //                        //  $('#Checkbox26').val(0);
                    //                    }
                    $('#chkboy').val(JSON.parse(msg.d)[0].Hostel).attr('checked', true);
                    $('#chkgirl').val(JSON.parse(msg.d)[0].mess).attr('checked', true);
                    $('#txtcapacity').val(JSON.parse(msg.d)[0].Maximumcapacity);
                    $('#txthostelFees').val(JSON.parse(msg.d)[0].HostelFees);
                    //                    $('#txtmessfees').val(JSON.parse(msg.d)[0].MessFees);
                    $('#txtSecurityDeposite').val(JSON.parse(msg.d)[0].SecurityFees);
                    $('#txtTotal').val(JSON.parse(msg.d)[0].TotalFees);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }



        // update click mess


        function DisplaymessRegistration() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "HostelRegistration.aspx/DisplaymessRegistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdationmess").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdationmess").show();
                        //                        $("#tableUpdationmess").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.RegistrationID + "</td><td>" + obj.date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.BatchCode + "</td><td>" + obj.RoomNo + "</td><td>" + obj.TotalFees + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditmessInfo('" + obj.RegistrationID + "')>Edit</a></td></tr>");
                        $("#tableUpdationmess").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.date + "</td><td>" + obj.RegistrationID + "</td><td>" + obj.StudentCode + "</td><td>" + obj.BatchCode + "</td><td>" + obj.class_name + "</td><td>" + obj.division + "</td><td>" + obj.TotalFees + ".00" + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditmessInfo('" + obj.RegistrationID + "')>Update</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }




        function EditmessInfo(ID) {
            debugger;
            jConfirm('Update?', 'Confirm Action', function (r) {
                if (r) {
                    EditmessInfo2(ID);
                }
            });
        }


        function EditmessInfo2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableHostelAddition").hide();
            $("#tableMess").show();
            $("#tblsubupdatebutton").show();
            $("#btnUpdate").show();
            $("#btnSubmit").hide();;
            $("#tableUpdation").hide();
            $("#tableUpdationmess").hide();
            $("#txtdate").attr("disabled", true);
            // $("#btnSubmit").val('Update');
            EditmessInfo3(ID);
        }


        function EditmessInfo3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "HostelRegistration.aspx/EditmessInfo3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#btnUpdate").show();
                    // $("#txtID").val(JSON.parse(msg.d)[0].RegisterID);
                    //  $("#txtProductType").val(JSON.parse(obj).ProductType);
                    $("#txtID").val(JSON.parse(msg.d)[0].RegistrationID);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].StudentCode);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].Surname);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].FatherName);

                    $("#txtclass").val(JSON.parse(msg.d)[0].class_name);
                    $("#txtdivision").val(JSON.parse(msg.d)[0].division);

                    $('#txtBatchCode').val(JSON.parse(msg.d)[0].BatchCode);
                    $('#txtRollNo').val(JSON.parse(msg.d)[0].RollNo);
                    $('#txtyear').val(JSON.parse(msg.d)[0].Year);
                    $('#txtgender').val(JSON.parse(msg.d)[0].Gender);
                    //$('#ddlRoomNo').val(JSON.parse(msg.d)[0].RoomNo);

                    //                    if ($('input[name=rbgirlboy]:checked').val() == "5") {

                    //                        $('#rbgirlboy').attr('checked', true);
                    //                        $('#txtRoomIDhos').val(JSON.parse(msg.d)[0].RoomNo);
                    //                    }
                    //                    else if ($('input[name=rbgirlboy]:checked').val() == "6") {
                    //                        $('#rbgirlboy').attr('checked', true);
                    //                        $('#txtRoomIDhos').val(JSON.parse(msg.d)[0].RoomNo);
                    //                    }
                    if (JSON.parse(msg.d)[0].Gender == "3") {

                        $('#rdoboy').attr('checked', true);
                        //$('#rdoboy').val(1);
                    }
                    else if (JSON.parse(msg.d)[0].Gender == "4") {
                        $('#rdogirl').attr('checked', true);
                        //$('#rdogirl').val(1);

                    }
                    else {
                        //  $('#Checkbox26').attr('checked', false);
                        //  $('#Checkbox26').val(0);
                    }
                    $('#chkboy').val(JSON.parse(msg.d)[0].Hostel).attr('checked', true);
                    $('#chkgirl').val(JSON.parse(msg.d)[0].mess).attr('checked', true);
                    //                    $('#txtcapacity').val(JSON.parse(msg.d)[0].Maximumcapacity);
                    //                    $('#txthostelFees').val(JSON.parse(msg.d)[0].HostelFees);
                    $('#txtMessFees').val(JSON.parse(msg.d)[0].MessFees);
                    //                    $('#txtSecurityDeposite').val(JSON.parse(msg.d)[0].SecurityFees);
                    $('#txttotalfess').val(JSON.parse(msg.d)[0].TotalFees);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function GetRoomNo() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "HostelRegistration.aspx/GetRoomNo1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlRoomNo").empty();
                    $("#ddlRoomNo").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlRoomNo").append("<option value='" + obj.ID + "'>" + obj.RoomNo + "</option>");
                    });

                },
                error: function (msg) {
                    jAlert('Fess cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }

        GetRoomNo();

        function GetUpdateFee() {
            debugger;
            //            if ($('#txtgender')[0].value = "MALE") {
            //                $("#rdoboy").attr('checked', 'checked');
            //            }
            //            else {
            //                $("#rdogirl").attr('checked', 'checked'); 
            //            }


            if ($("#radiomess").is(":checked")) {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    var datatext = "{Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";
                    GetDetails1(datatext);
                }
                else if ($("#radioAddition").is(":checked")) {
                    var datatext = "{Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";
                    GetDetails1(datatext);
                }
            }
            else {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    var datatext = "{Id:'" + $('#txtRoomIDhos')[0].value + "', Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";
                    GetDetails(datatext);
                }
                else if ($("#radioAddition").is(":checked")) {
                    var datatext = "{Id:'" + $('#ddlRoomNo option:selected').text() + "', Val1:'" + $('input[name=rbgirlboy]:checked').val() + "' , Val2:'" + $('input[name=Fees]:checked').val() + "'}";
                    GetDetails(datatext);
                }
            }
        }


    </script>
<%--    =================================HTML==================================================--%>

      <input type="hidden" value="HOSTEL" class="pageHead"  />  
        <input type="hidden" id="hiddenBatchID" enableviewstate="true"/>
       <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Registration >> Registration For Hostel </span>--%>

     <div class="header"style="padding-left:0px;color:White;">
      <center>
     <table>
     <tr>     
      <td colspan="4" >
                <input type="radio" value="3" id="radiohostel" checked="checked" class="inputRadio"
                    name="Fees" />
                <label for="radioAddition">
                   <span style=" font-family:Book Antiqua;">HOSTEL</span> </label>
                <input type="radio" value="4" id="radiomess" class="inputRadio"
                    name="Fees" />
                <label for="radioAddition">
                  <span style=" font-family:Book Antiqua;">MESS</span>  </label>
                    </td>
                    <%-- <td style="vertical-align: middle; text-align: center; width: 15%;">
             <input type="checkbox"   name="HostelFees" id="chkboy" value="HostelFees" />&nbsp;Hostel &nbsp; &nbsp;
             <input type="checkbox"   name="Messfees" id="chkgirl" value="MessFees" />&nbsp;Mess
            </td>--%>
           
        </tr>
    </table>
    </center>
     </div>
     
    <div class="header" style="background-color:#D6E5F5;padding-left:0px;color:#050D14;">
    <center>
    <table id="table1">
        <tr>
            <td colspan="4" >
                <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    <span style=" font-family:Book Antiqua;">ADD</span></label>
                <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation">
                    <span style=" font-family:Book Antiqua;">UPDATE</span></label>
                    </td>
                    </tr>
     </table>
     </center>
    </div>
    

    <%--for hostel registration / mess registration --%>
   <table style="width: 100%;font-family: Book Antiqua;" class="data-table" id="tableAddition" align="center"
        border="0">
     
         <tr>

                         <td class="style1" style="padding-left: 2%; text-align:right;">
                    Student Code
                </td>
                <td class="style2">
              
                   
                      <input id="txtapplicant" class="form-control input-sm" />
                    <%--    onblur="OnblurApplicant(this);" --%>
                </td>
            <td  style="vertical-align: middle; text-align: right; width: 35%;">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtDate"/>
              </td>

           <%--<td id="tdVisitorID" style="vertical-align: middle; text-align: right; width: 35%; display:none" >
              Registration ID:  
            </td>
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"   text-align:"left;" />
            </td>--%>
            <td></td>
            <td></td>
           </tr>

            <tr>
              <td align="right">
                    Student Name :
                </td>
                <td>
                    <input id="txtname" style="min-width: 200px; " class="form-control input-sm" disabled="disabled"  readonly="readonly" />
                </td>
             <td align="right">
                    SurName :
                </td>
                <td>
                    <input id="txtsurname" style="min-width: 200px; " class="form-control input-sm" disabled="disabled" />
                </td>
               
                <td align="right">
                    Father Name :
                </td>
                <td>
                    <input id="txtfathername" style="min-width: 200px; " class="form-control input-sm" disabled="disabled" />
                </td>
                
            </tr>
          

         <tr>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
               Section :
            </td>
            <td style="width:15px;">
                <input type="text" class="form-control input-sm" id="txtBatchCode" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
              Standard :
            </td>
            <td style="width:15px;">
                <input type="text" class="form-control input-sm" id="txtclass" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
         
             <td style="vertical-align: middle; text-align: right; width: 15%;">
            Division :
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="txtdivision" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
         
             

            <td style="vertical-align: middle; text-align: right; width: 15%; display:none;" >
            Year :
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="txtyear" style="width:200px; text-align:left; display:none;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
        </tr>

        <tr style="display:none;">
            

            <td style="vertical-align: middle; text-align: right; width: 15%; display:none;" >
            Year :
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="Text3" style="width:200px; text-align:left; display:none;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
        </tr>

        <tr>

         <td style="vertical-align: middle; text-align: center; width: 15%; display:none;">
            <input type="radio" value="5" id="rdoboy" class="inputRadio1" checked="checked" name="rbgirlboy"  onclick='GetUpdateFee();'/>&nbsp;Boy
            
             <input type="radio" value="6" id="rdogirl" class="inputRadio1" name="rbgirlboy"  onclick='GetUpdateFee();'/>&nbsp;Girl
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
            Roll No :
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="txtRollNo" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
      <td style="vertical-align: middle; text-align: right; width: 15%;">
              Gender:
            </td>
            <td style="width:15px;">
                <input type="text" class="form-control input-sm" id="txtgender" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
          
         <%--  <td colspan='3'>
           </td>--%>
        </tr>
</table>

<%----for hostel registration fess --%>
 <table style="width: 100%;font-family: Book Antiqua;" class="data-table" id="tableHostelAddition" align="center"
        border="0">
     

        <tr>
          <td style="vertical-align: middle; text-align: right; width: 15%;" id="roomno1">
               Room  No :
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;" id="Td1">
               Mess  No :
            </td>
             <td style="vertical-align: middle; text-align: right; width: 20px;">
                <select class="form-control input-sm" id="ddlRoomNo" style="width: 120px;">
                    <option value="0" selected>--SELECT--</option>
                </select>
                <%-- <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtRoomID" class = "form-control input-sm" />
                  <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtRoomIDhos" class = "form-control input-sm" />--%>
              </td>
         <td style="vertical-align: middle; text-align: right; width: 15%;">
            HOSTEL Fees :
            </td>
            <td >
                <input type="text" class="form-control input-sm" id="txthostelFees" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
               Maximum Capacity :
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="txtcapacity" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
        
        </tr>
            <tr>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
              Security  Deposite:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtSecurityDeposite" style="width:200px; text-align:left;"  readonly="readonly" />
              </td>

                <td style="vertical-align: middle; text-align: right; width: 35%;">
              Total:  
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtTotal" style="width: 200px; text-align:left;" onblur="OnBlurCalculation();" readonly="readonly" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
               Booked
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtRemainingcapacity" style="width: 200px; text-align:left;"  readonly="readonly" />
              </td>
           </tr>


           </table>

<%-- mess registration fess  --%>

                  <table style="width: 100%;font-family: Book Antiqua;" class="data-table" id="tableMess" align="center"
        border="0">
     
        <tr>
        
            <td style="vertical-align: middle; text-align: right; width: 15%;">
            Mess Fees :
            </td>
            <td >
                <input type="text" class="form-control input-sm" id="txtMessFees" style="width:200px; text-align:left;
                    text-transform: uppercase;" value="0" readonly="readonly" />
            </td>
                <td style="vertical-align: middle; text-align: right; width: 35%;">
              Total:  
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txttotalfess" style="width: 200px; text-align:left;" readonly="readonly" />
              </td>
            
           </tr>
      
    </table>

       <%--for hostel registration / mess registration submit update button --%>

            <table style="width: 100%;font-family: Book Antiqua;" class="data-table" id="tblsubupdatebutton" align="center"
        border="0">
     
        <tr id="btnbtn">
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-danger btn-sm" id="btnclear" value="CLEAR" onclick="location.reload();" />
                <input type="button"  id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>



    <%--for Mess Registration --%>


    <%--for updattion record--%>

        <%--for hostel updattion record--%>
    <table style="width: 100%;font-family: Book Antiqua;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td style="color:Blue; text-align:center;">
                    Sr.No
                </td>
                  <td style="color:Blue; text-align:center;">
                  Date
                </td>
                <td style="color:Blue; text-align:center;">
                  RegistrationID
                </td>               
                <td style="color:Blue; text-align:center;">
                Student Code
                </td>
                <td style="color:Blue; text-align:center;">
               Section
                </td>
                 <td style="color:Blue; text-align:center;">
                 Standard
                </td>
                 <td style="color:Blue; text-align:center;">
                Division
                </td>
                <td style="color:Blue; text-align:center;">
                   Room No
                </td>
                 <td style="color:Blue; text-align:center;">
                   Security Deposite
                </td>
              
                <td style="color:Blue; text-align:center;">
                Total
                </td>
                <td style="color:Blue; text-align:center;">
                Update
                </td>
                
            </tr>
        </thead>
        <tbody align="center">
        </tbody>
    </table>

          <%--for mess updattion record--%>

      <table style="width: 100%;font-family: Book Antiqua;" class="data-table" id="tableUpdationmess" align="center"
        border="0">
        <thead>
            <tr>
                <td style="color:Blue; text-align:center;">
                    Sr.No
                </td>
                 <td style="color:Blue; text-align:center;">
                  Date
                </td>
                <td style="color:Blue; text-align:center;">
                  RegistrationID
                </td>
              
                <td style="color:Blue; text-align:center;">
                Student Code
                </td>
                <td style="color:Blue; text-align:center;">
                 Section
                </td>
                  <td style="color:Blue; text-align:center;">
                 Standard
                </td>
                  <td style="color:Blue; text-align:center;">
                 Division
                </td>
              <%--  <td>
                   Room No
                </td>
                 --%>
              
                <td style="color:Blue; text-align:center;">
                Total
                </td>
                <td style="color:Blue; text-align:center;">
               Update
                </td>
                
            </tr>
        </thead>
        <tbody align="center">
        </tbody>
    </table>

</asp:Content>

