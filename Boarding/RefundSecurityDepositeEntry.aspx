<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RefundSecurityDepositeEntry.aspx.cs" Inherits="Boarding_RefundSecurityDepositeEntry" %>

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

    <script type="text/javascript">
        $(document).ready(function () {
            debugger;

            $('#txtapplicant').focus();

            $('#btnUpdate').hide();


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
                    $('#txtapplicant')[0].value = "";
                    $('#txtsurname')[0].value = "";
                    $('#txtname')[0].value = "";
                    $('#txtfathername')[0].value = "";
                    $('#txtRoomNo')[0].value = "";
                    $('#txtID')[0].value = "";
                    $('#txtReturnAmt')[0].value = "";
                    $('#txtFees')[0].value = "";
                    $('#txtBalanceAmt')[0].value = "";
                    $('#txtRemark')[0].value = "";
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
                        GetDetailsOnStudentCode($('#txtapplicant'));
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

                    DisplayRefundSecurityAmt();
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
                var Isactive = "0";
                if ($('#isSelected')[0].checked == true) {
                    Isactive = "1";
                }
                else {
                    Isactive = "0";
                }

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
                else if ($("#txtReturnAmt").val() == "") {
                    jAlert('Enter Duration Of Month', 'Error Message', function (r) {
                        $("#txtReturnAmt").focus();
                    });
                    return;
                }
                else if ($("#txtBalanceAmt").val() == "") {
                    jAlert('Enter Security Deposite', 'Error Message', function (r) {
                        $("#txtBalanceAmt").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "RefundSecurityDepositeEntry.aspx/InsertData",
                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:" + $('#txtRoomNo').val() + ",ReturnAmt:'" + $('#txtReturnAmt').val() + "',BalanceAmt:'" + $('#txtBalanceAmt').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',IsSelected: '" + Isactive + "',Remark: '" + $('#txtRemark').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "" && msg.d >= 1) {
                                jAlert('Details Inserted', 'Information Message', function (r) {
                                    //$("#txtRoomNo").focus();
                                    $("#btnSubmit").attr("disabled", true);
                                    $('#txtID')[0].value = msg.d;

                                });
                                return;
                            }
                            else if (msg.d == "-2") {
                                jAlert('Already Refunded', 'Information Message', function (r) {
                                });
                                return;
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
                else if ($("#txtReturnAmt").val() == "") {
                    jAlert('Enter Duration Of Month', 'Error Message', function (r) {
                        $("#txtReturnAmt").focus();
                    });
                    return;
                }
                else if ($("#txtBalanceAmt").val() == "") {
                    jAlert('Enter Security Deposite', 'Error Message', function (r) {
                        $("#txtBalanceAmt").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "RefundSecurityDepositeEntry.aspx/UpdateRefundInfo",
                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:" + $('#txtRoomID').val() + ",ReturnAmt:'" + $('#txtReturnAmt').val() + "',BalanceAmt:'" + $('#txtBalanceAmt').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ID:'" + $('#txtID').val() + "'}",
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
                                    //window.location = '../Boarding/RefundSecurityDepositeEntry.aspx';
                                    $('#btnUpdate').attr('disabled', true);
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

        function fngetStudentCodeCode(control) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "RefundSecurityDepositeEntry.aspx/GetstudentCodeByClass",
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
                            $('#txtRoomID')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtFees')[0].value = LTrim(RTrim(loc_array[6]));
                            $('#txtapplicant').attr('disabled','disabled');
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

        function GetDetailsOnStudentCode(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "RefundSecurityDepositeEntry.aspx/GetDetailsOnStudentCode",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].Applicant_Type);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
                    $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);
                    $("#txtRoomID").val(JSON.parse(msg.d)[0].ID);
                    $("#txtFees").val(JSON.parse(msg.d)[0].SecurityDeposite);

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtReturnAmt')[0].value == "" || $('#txtReturnAmt')[0].value == "0" || $('#txtReturnAmt')[0].value == "0.00") {
                // $('#txtQuantity').value= "0.00";
                $('#txtBalanceAmt')[0].value = "0.00";
            }
            else {
                debugger;
                $('#txtBalanceAmt')[0].value = parseFloat($('#txtFees')[0].value) - parseFloat($('#txtReturnAmt')[0].value);
            }
        }



        function DisplayRefundSecurityAmt() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "RefundSecurityDepositeEntry.aspx/DisplayRefundSecurityAmt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.RoomNo + "</td><td> " + obj.SecurityDeposite + "</td><td>" + obj.ReturnAmt + "</td><td>" + obj.BalanceAmt + "</td><td><a href='#' onclick=EditRefundAmt2('" + obj.ReceiptNo + "') class='btn btn-info btn-xs '><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'</span></a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function EditRefundAmt(ID) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditRefundAmt2(ID);
                }
            });
        }
        function EditRefundAmt2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            // $("#btnSubmit").val('Update');
            EditRefundAmt3(ID);
        }

        function EditRefundAmt3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "RefundSecurityDepositeEntry.aspx/EditRefundAmt3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtID").val(JSON.parse(msg.d)[0].ReceiptNo);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtapplicant").val(JSON.parse(msg.d)[0].StudentCode);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
                    $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo1);
                    $("#txtFees").val(JSON.parse(msg.d)[0].SecurityDeposite);
                    $("#txtReturnAmt").val(JSON.parse(msg.d)[0].ReturnAmt);
                    $("#txtBalanceAmt").val(JSON.parse(msg.d)[0].BalanceAmt);
                    $("#txtRoomID").val(JSON.parse(msg.d)[0].RoomNo);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "RefundSecurityDepositeEntry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtID')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=RefundSecurityDepositeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

       

    </script>

      &nbsp;<input type="hidden" id="HiddenCode" enableviewstate="true" /><span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">Hostel >>Refund Security Deposite Entry</span> 
      <div class="header" style="background-color:#060613;color:FloralWhite; height:30px">
                <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    Addition</label>&emsp;&emsp;
                <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation">
                    Updation</label>
    
    </div>
   <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center"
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
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right;" colspan="2">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"  style=" text-align:left; width:200px" />
            </td>
           </tr>

            <tr>
                <td class="style1" style="text-align:right">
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
                    <input id="txtfathername" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled"/>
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
                <input type="text" class="form-control input-sm" id="txtRoomNo" style="width:200px; text-align:left; text-transform: uppercase;" disabled="disabled" />
                 <input type="text" readonly = "readonly" style="width: 250px; display:none;" id="txtRoomID" class = "form-control input-sm" />
            </td>
              <td style="vertical-align: middle; text-align: right; width: 15%;">
             Deposite Amount :
            </td>
            <td colspan="2">
                <input type="text" class="form-control input-sm" id="txtFees" style="width:200px; text-align:left;
                    text-transform: uppercase;" disabled="disabled" />
            </td>
        </tr>
            <tr>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
             Return Amt:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtReturnAmt" style="width:200px; text-align:left;" onblur="OnBlurCalculation(this);" />
              </td>

                <td style="vertical-align: middle; text-align: right; width: 35%;">
          Balance Amt:
            </td>
            <td colspan="2">
                <input type="text" class="form-control input-sm" id="txtBalanceAmt" style="width: 200px; text-align:left;" disabled="disabled" />
              </td>
           </tr>
            <tr> 
           <td style="vertical-align: middle; text-align: right; width:35%;">
           Remark:          
           </td>
           <td>
           <input type="text" class="form-control input-sm" id="txtRemark" style="width: 200px; text-align:left;" />
           </td>
           <td colspan="2" style="text-align: center;">
                <input type="checkbox" id="isSelected" checked="checked" />&nbsp;&nbsp;
                <label class="style1" for="isSelected">
                   InActive(Left)</label>&nbsp;
            </td>
                
           </tr>





        <tr>
            <td colspan="5" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnUpdate" value="UPDATE"/>
                    <input class="btn-warning id="Button1" value="Display & Print" type="button"
                  onclick="ShowmodaldialogueBox();" style="width: 130px;" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button"style="background-color:lightgrey" class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%; display:none;" class="table table-bordered" id="tableUpdation" align="center"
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
                   Deposite Amt
                </td>
                <td>
               Return Amt
                </td>
                <td>
               Balance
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

