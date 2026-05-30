<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Registrationhostel.aspx.cs" Inherits="Boarding_Registrationhostel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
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
            //            $('#pageHead').text(elementName).attr("href", "../Menus/BoardingMenu.aspx");
            //            $('#subHead').text('HOSTEL REGISTRATION');


            $('#btnUpdate').hide();

            $('#txtapplicant').focus();
            $('#txtDate')[0].value = fngetDate();

            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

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
                    $('#txtID')[0].value = "";
                    $('#txtapplicant')[0].value = "";
                    $('#txtsurname')[0].value = "";
                    $('#txtfathername')[0].value = "";
                    $('#txtname')[0].value = "";
                    $('#txtRollNo')[0].value = "";
                    $('#txtDurationMonth')[0].value = "";
                    $('#txtSecurityDeposite')[0].value = "";
                    $('#txtTotal')[0].value = "";
                    $('#txtFees')[0].value = "";
                    $('#txtStandard')[0].value = "";
                    $('#txtBatchCode')[0].value = "";
                    GetDetails();

                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });

            $('#ddlRoomNo').on('change', function () {
                debugger;
                GetDetails();
            });

            //            $('#txtapplicant').bind('keyup', function (e) {
            //                debugger;
            //                if ($('#txtapplicant')[0].value != "") {
            //                    debugger;
            //                    if ($('#txtapplicant')[0].value.length >= 0 && $('#txtapplicant')[0].value.toLowerCase() != "new") {
            //                        fngetStudentCodeCode($('#txtapplicant')[0].value());
            //                    }
            //                    else if (($('#txtapplicant')[0].value.toLowerCase()) == "new") {
            //                        $('#txtsurname').focus();
            //                    }
            //                }
            //            });

            $('#txtapplicant').bind('keyup', function (e) {
                debugger;
                if ($('#txtapplicant')[0].value != "") {
                    debugger;
                    if ($('#txtapplicant')[0].value.length >= 0 && $('#txtapplicant')[0].value.toLowerCase() != "new") {
                        fngetStudentCodeCode($('#txtapplicant'));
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
                    if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value.toLowerCase() != "new") {
                        fnenternewkeyword();
                    }
                    else if (($('#txtapplicant')[0].value.toLowerCase()) == "new") {
                        $('#txtsurname').prop("disabled", null);
                        $('#txtfathername').prop("disabled", null);
                        $('#txtname').prop("disabled", null);
                        $('#txtrollnumber').prop("disabled", null);
                        $('#txtbatchcode').prop("disabled", null);
                        $('#txtsurname').addClass('inputText');
                        $('#txtfathername').addClass('inputText');
                        $('#txtname').addClass('inputText');
                        $('#txtsurname').css("background-color", "#FFFFFF");
                        $('#txtfathername').css("background-color", "#FFFFFF");
                        $('#txtname').css("background-color", "#FFFFFF");
                        $('#txtsurname').focus();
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

                    DisplayHostelRegistration();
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
                else if ($("#txtFees").val() == "") {
                    jAlert('Enter Fees', 'Error Message', function (r) {
                        $("#txtFees").focus();
                    });
                    return;
                }
                else if ($("#txtDurationMonth").val() == "") {
                    jAlert('Enter Duration Of Month', 'Error Message', function (r) {
                        $("#txtDurationMonth").focus();
                    });
                    return;
                }
                else if ($("#txtSecurityDeposite").val() == "") {
                    jAlert('Enter Security Deposite', 'Error Message', function (r) {
                        $("#txtSecurityDeposite").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Registrationhostel.aspx/InsertData",
                        data: "{RoomNo:" + $('#ddlRoomNo option:selected').text() + ",Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',BatchID: '" + $("#HiddenCode").val() + "',Duration: '" + $("#txtDurationMonth").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',SecurityDeposite:'" + $('#txtSecurityDeposite').val() + "',classs:'" + $('#txtStandard')[0].value + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "") {
                                if (msg.d == "100") {

                                    jAlert('Respective Room is Full', 'Information Message', function (r) {
                                        //$("#txtRoomNo").focus();
                                        $("#btnSubmit").attr("disabled", false);
                                        //window.location = '../Boarding/HostelRegistration.aspx';
                                    });
                                    return;
                                }
                                else if (msg.d == "-5") {
                                    jAlert('Already Registered', 'Information Message', function (r) {
                                        $('#txtapplicant').focus();
                                    });
                                    return;
                                }

                                else {
                                    jAlert('Record Inserted', 'Information Message', function (r) {
                                        $("#btnSubmit").attr("disabled", true);
                                    });
                                    return;
                                }

                            }


                            else {
                                jAlert(' Details Not Inserted', 'Information Message', function (r) {
                                    $("#txtRoomNo").focus();
                                    $("#btnSubmit").attr("disabled", false);
                                    btnClear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to add product type', 'Information Message', function (r) {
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
                else if ($("#txtFees").val() == "") {
                    jAlert('Enter Fees', 'Error Message', function (r) {
                        $("#txtFees").focus();
                    });
                    return;
                }
                else if ($("#txtDurationMonth").val() == "") {
                    debugger;
                    jAlert('Enter Duration Of Month', 'Error Message', function (r) {
                        $("#txtDurationMonth").focus();
                    });
                    return;
                }
                else if ($("#txtSecurityDeposite").val() == "") {
                    debugger;
                    jAlert('Enter Security Deposite', 'Error Message', function (r) {
                        $("#txtSecurityDeposite").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Registrationhostel.aspx/UpdateHostelInfo",
                        data: "{RoomNo:" + $('#ddlRoomNo').val() + ",Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',BatchID: '" + $("#txtBatchCode")[0].value + "',Duration: '" + $("#txtDurationMonth").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ID:'" + $('#txtID').val() + "' ,SecurityDeposite:'" + $('#txtSecurityDeposite').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                debugger;
                                jAlert('Details Not Updated', 'Information Message', function (r) {

                                });
                                return;
                            }
                            else {
                                jAlert(' Details Updated', 'Information Message', function (r) {
                                    window.location = '../Boarding/Registrationhostel.aspx';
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

        function fnenternewkeyword() {
            debugger;
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                    fngetStudentCodeCode();
                }
            }
        }
        function fngetStudentCodeCode() {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "Registrationhostel.aspx/GetstudentCodeByClass",
                data: "{StudentCode:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtapplicant').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));  //1
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));     //2
                            $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));    //3
                            $('#txtBatchCode')[0].value = LTrim(RTrim(loc_array[4]));       //4
                            $('#HiddenCode')[0].value = LTrim(RTrim(loc_array[5]));    //5
                            $('#txtStandard')[0].value = LTrim(RTrim(loc_array[6]));      //6
                            $('#txtRollNo')[0].value = LTrim(RTrim(loc_array[7]));        //7
                            $('#txtapplicant').attr('disabled', 'disabled');
                            return false;
                        }
                    });
                    // $('#txtapplicant').attr('disabled','disabled');
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function GetDetails() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id:'" + $('#ddlRoomNo').val() + "'}",
                url: "Registrationhostel.aspx/GetDetails1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtFees').val(JSON.parse(msg.d)[0].Fees);
                    // $('#txtDurationMonth').val(JSON.parse(msg.d)[0].Duration); 
                    $('#txtSecurityDeposite').val(JSON.parse(msg.d)[0].SecurityDeposite);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function GetDetailsOnStudentCode(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "Registrationhostel.aspx/GetDetailsOnStudentCode",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].Student_Code);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
                    $("#txtBatchCode").val(JSON.parse(msg.d)[0].batchCode);
                    $("#txtRollNo").val(JSON.parse(msg.d)[0].roll_number);
                    $("#txtStandard").val(JSON.parse(msg.d)[0].Class);
                    $("#hiddenBatchID").val(JSON.parse(msg.d)[0].batch_id);
                    $('#txtapplicant').attr('disabled', 'disabled');
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtSecurityDeposite')[0].value == "" || $('#txtSecurityDeposite')[0].value == "0" || $('#txtSecurityDeposite')[0].value == "0.00") {
                // $('#txtQuantity').value= "0.00";
                $('#txtTotal')[0].value = "0.00";
            }
            else {
                debugger;
                $('#txtTotal')[0].value = parseFloat($('#txtFees')[0].value) * parseFloat($('#txtDurationMonth')[0].value) + parseFloat($('#txtSecurityDeposite')[0].value);
            }
        }



        function DisplayHostelRegistration() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Registrationhostel.aspx/DisplayHostelRegistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.BatchCode + "</td><td>" + obj.RoomNo + "</td><td> " + obj.SecurityDeposite + "</td><td>" + obj.Duration + "</td><td>" + obj.Total + "</td><td><a href='javascript:void(0);' onclick=EditHostelInfo('" + obj.RegisterID + "') class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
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
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditHostelInfo2(ID);
                }
            });
        }
        function EditHostelInfo2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            // $("#btnSubmit").val('Update');
            EditHostelInfo3(ID);
        }
        function EditHostelInfo3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "Registrationhostel.aspx/EditHostelInfo3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtID").val(JSON.parse(msg.d)[0].RegisterID);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].Student_Code);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
                    $("#txtBatchCode").val(JSON.parse(msg.d)[0].batch_Code);
                    $("#txtStandard").val(JSON.parse(msg.d)[0].Class_name);
                    $("#txtRollNo").val(JSON.parse(msg.d)[0].roll_number);
                    //                    $("#ddlRoomNo").val(JSON.parse(msg.d)[0].RoomNo);
                    $('#ddlRoomNo').children('option').remove();
                    $('#ddlRoomNo').append("<option>" + JSON.parse(msg.d)[0].RoomNo + "</option>");
                    $("#txtFees").val(JSON.parse(msg.d)[0].Fees);
                    $("#txtSecurityDeposite").val(JSON.parse(msg.d)[0].SecurityDeposite);
                    $("#txtDurationMonth").val(JSON.parse(msg.d)[0].Duration);
                    $("#txtTotal").val(JSON.parse(msg.d)[0].Total);
                    $("#hiddenBatchID").val(JSON.parse(msg.d)[0].batch_id);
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
                url: "Registrationhostel.aspx/GetRoomNo1",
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
                    jAlert('Product cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        GetRoomNo();
    </script>
<%--
      <input type="hidden" value="BOARDING" class="pageHead"  />  
        <input type="hidden" id="hiddenBatchID" enableviewstate="true"/>--%>
            <input type="hidden" id="HiddenCode" enableviewstate="true" />
<input type="hidden" id="HiddenPhoto" enableviewstate="true" />
        <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
Hostel >>Registration for Hostel</span> 
   
    <div class="header" style="background-color:#060613;color:FloralWhite; height:30px">
                <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    Addition</label>&emsp;&emsp;
                <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation">
                    Updation</label>
                    </div>
     
   <table  class="table table-bordered" id="tableAddition" align="center"
        border="0">
        
         <tr>
            <td  style="vertical-align: middle; text-align: right; ">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtDate"/>
              </td>

           <td id="tdVisitorID" style="vertical-align: middle; text-align: right;" >
              Registration ID:  
            </td>
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right;" colspan="1">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"   text-align:"left;" />
            </td>
            <td colspan="2"></td>
    
           </tr>

            <tr>
                <td class="style1" style="text-align:right;">
                    Applicant:
                </td>
                <td class="style2">
               <%--     <input id="txtapplicant" class="form-control input-sm input-sm" />--%>
                   
                      <input id="txtapplicant" onfocus="DoFocus(this);" class="form-control input-sm" />
                    <%--    onblur="OnblurApplicant(this);" --%>
                </td>
                <td>
                    <input id="txtsurname" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td>
                    <input id="txtname" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td colspan="2">
                    <input id="txtfathername" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm"  disabled="disabled"/>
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
                <td align="center" colspan="2">
                    Father Name
                </td>
            </tr>

         <tr>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
               Section Code:
            </td>
            <td style="width:15px;">
                <input type="text" class="form-control input-sm" id="txtBatchCode" style="width:200px; text-align:left;
                    text-transform: uppercase;" disabled="disabled" />
            </td>
           <td style="vertical-align: middle; text-align: right; width: 15%;">
             Standard :
            </td>
            <td style="width:15%;" >
                <input type="text" class="form-control input-sm" id="txtStandard" style="width: 200px; text-align:left;
                    text-transform: uppercase;" disabled="disabled" />
            </td>
             <td style="vertical-align: middle; text-align: right; width: 15%;">
            Roll No :
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="txtRollNo" style="width:200px; text-align:left;
                    text-transform: uppercase;" disabled="disabled" />
            </td>
        </tr>

        <tr>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
               Room  No :
            </td>
           <%-- <td>
                <input type="text" class="form-control input-sm" id="txtRoomNo" style="width:200px; text-align:left;
                    text-transform: uppercase;" />
            </td>--%>
             <td style="vertical-align: middle; text-align: right; width: 20px;">
                <select class="form-control input-sm" id="ddlRoomNo" style="width: 200px;">
                    <option value="0" selected>--SELECT--</option>
                </select>
                 <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtRoomID" class = "form-control input-sm" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 15%;">
             Fees :
            </td>
            <td >
                <input type="text" class="form-control input-sm" id="txtFees" disabled="disabled" style="width:200px; text-align:left; 
                    text-transform: uppercase;" />
            </td>

              <td style="vertical-align: middle; text-align: right; width: 15%;">
              Duration(Month):
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtDurationMonth" style="width:200px; text-align:left;
                    text-transform: uppercase;"onblur="OnBlurCalculation(this);"  />
            </td>
        </tr>
            <tr>
             <%-- <td style="vertical-align: middle; text-align: right; width: 35%;">
              Security  Deposite:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtSecurityDeposite"  style="width:200px; text-align:left;"  disabled="disabled"/>
              </td>--%>

                <td style="vertical-align: middle; text-align: right; width: 35%;">
              Total:
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" id="txtTotal" style="width: 200px; text-align:left;"  disabled="disabled"/>
              </td>
           </tr>
        <tr>
            <td colspan="6" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnUpdate" value="UPDATE" />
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
                 Section
                </td>
                <td>
                   Room No
                </td>
                 <td>
                   Security Deposite
                </td>
                <td>
                Dutation
                </td>
                <td>
                Total
                </td>
                <td>
                EDIT
                </td>
                <td>
                DELETE
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>

