<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RefundSecurityDepositeEntry.aspx.cs" Inherits="HOSTEL_RefundSecurityDepositeEntry" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
 <%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
            $('#tableUpdation').hide();
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../Menus/HostelMenu.aspx");
            //            $('#subHead').text('REFUND SECURITY DEPOSITE ENTRY');

            $('#txtapplicant').focus();
            $('#btnUpdate').hide();

            $("#txtapplicant").bind("keyup", function () {
                getAutoStudent();
            });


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

            //======================================================================================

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
                else if ($("#txtFees").val() == "") {
                    jAlert('Enter Fees', 'Information Message', function (r) {
                        $("#txtFees").focus();
                    });
                    return;
                }
                else if ($("#txtReturnAmt").val() == "") {
                    jAlert('Enter Return Amount', 'Information Message', function (r) {
                        // $("#txtReturnAmt").focus();
                    });
                    return;
                }
                else if ($("#txtdeduction").val() == "") {
                    jAlert('Enter Security Deposite', 'Information Message', function (r) {
                        $("#txtdeduction").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "RefundSecurityDepositeEntry.aspx/InsertData",
                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:" + $('#txtRoomNo').val() + ",ReturnAmt:'" + $('#txtReturnAmt').val() + "',DeductionAmt:'" + $('#txtdeduction').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "', IsSelected: '" + Isactive + "',Remark: '" + $('#txtRemark').val() + "',batch:'" + $('#txtbatch').val() + "',Class:'" + $('#txtclass').val() + "',division:'" + $('#txtdivision').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "" && msg.d >= 1) {
                                jAlert('Details Inserted with Receipt Number:' + msg.d, 'Information Message', function (r) {
                                    $('#txtID')[0].value = msg.d;
                                    $("#btnSubmit").attr("disabled", true);
                                    //                                    window.location = '../HOSTEL/RefundSecurityDepositeEntry.aspx';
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

            //Autocomplete

            function getAutoStudent() {
                $.ajax({
                    type: "POST",
                    data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    url: "RefundSecurityDepositeEntry.aspx/GetDetailsOnStudentCode",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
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
                            $("#txtRoomNo")[0].value = LTrim(RTrim(loc_array[4]));
                            $("#txtFees")[0].value = LTrim(RTrim(loc_array[5]));
                            $("#txtbatch")[0].value = LTrim(RTrim(loc_array[6]));
                            $("#txtclass")[0].value = LTrim(RTrim(loc_array[7]));
                            $("#txtdivision")[0].value = LTrim(RTrim(loc_array[8]));
                            //                            $("#txtFees")[0].value = LTrim(RTrim(loc_array[6]));


                            fnchkfee();

                            return false;
                        }
                    });
                    },
                    error: function (msg) {
                    }
                });
            }

            function fnchkfee() {
                $.ajax({
                    type: "POST",
                    data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    url: "RefundSecurityDepositeEntry.aspx/chkforbalance",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        debugger;
                        if (msg.d == 1) {
                            debugger;
                            jAlert('Please Paid The Full Fees.', 'Information Message', function (r) {

                            });
                            $('#btnSubmit').attr('disabled', 'disabled');
                            return;
                        }
                    }
                });
            }

            $("#btnUpdate").click(function () {
                debugger;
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
                else if ($("#txtFees").val() == "") {
                    jAlert('Enter Fees', 'Information Message', function (r) {
                        $("#txtFees").focus();
                    });
                    return;
                }
                else if ($("#txtReturnAmt").val() == "") {
                    jAlert('Enter Duration Of Month', 'Information Message', function (r) {
                        $("#txtReturnAmt").focus();
                    });
                    return;
                }
                else if ($("#DeductionAmt").val() == "") {
                    jAlert('Enter Deduction Amount', 'Information Message', function (r) {
                        $("#DeductionAmt").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "RefundSecurityDepositeEntry.aspx/UpdateRefundInfo",
                        data: "{Date: '" + $("#txtDate").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo:" + $('#txtRoomNo').val() + ",ReturnAmt:'" + $('#txtReturnAmt').val() + "',DeductionAmt:'" + $('#txtdeduction').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ID:'" + $('#txtID').val() + "', Remark:'" + $('#txtRemark').val() + "'}",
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
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Details not updated', 'Information Message', function (r) {

                            });
                        }
                    });
                }
            });
        });

        //        
        function GetDetailsOnStudentCode(control) {
            debugger;
            var loc_array = $(control)[0].value.split('|');
            $(control)[0].value = loc_array[0];
            if (loc_array.length == 1) {
                $.ajax({
                    type: "POST",
                    data: "{ID:'" + $(control)[0].value + "',Iscondition:1}",
                    //data: "{ID: '" + ID + "'}",
                    url: "RefundSecurityDepositeEntry.aspx/GetDetailsOnStudentCode",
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
                                    $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);
                                    // $("#txtRoomID").val(JSON.parse(msg.d)[0].ID);
                                    $("#txtFees").val(JSON.parse(msg.d)[0].SecurityFees);
                                }
                                else {
                                    jAlert('Record not found', 'Information Message', function (r) {
                                        $('#txtapplicant').focus();

                                    });
                                    return;
                                }
                            }
                        }
                    }
                });
            }
        }



        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtdeduction')[0].value == "" || $('#txtdeduction')[0].value == "0" || $('#txtdeduction')[0].value == "0.00") {
                // $('#txtQuantity').value= "0.00";
                $('#txtReturnAmt')[0].value = "0.00";
            }
            else {
                debugger;
                $('#txtReturnAmt')[0].value = parseFloat($('#txtFees')[0].value) - parseFloat($('#txtdeduction')[0].value);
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
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.RoomNo + "</td><td> " + obj.SecurityDeposite + ".00" + "</td><td>" + obj.ReturnAmt + ".00" + "</td><td>" + obj.Deduction + ".00" + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditRefundAmt('" + obj.ReceiptNo + "')>Update</a></td></tr>");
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
            jConfirm('Update?', 'Confirm Action', function (r) {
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
                    $("#txtdeduction").val(JSON.parse(msg.d)[0].Deduction);
                    $("#txtRoomID").val(JSON.parse(msg.d)[0].RoomNo);
                    $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
                    $("#txtbatch").val(JSON.parse(msg.d)[0].batch);
                    $("#txtclass").val(JSON.parse(msg.d)[0].class_name);
                    $("#txtdivision").val(JSON.parse(msg.d)[0].division);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function CalculateFee() {
            debugger;
            //var TotalPaid = parseFloat($("#txtPreviousPaid")[0].value); 
            var depositeamt = parseFloat($("#txtFees")[0].value);

            var deduction = parseFloat($("#txtdeduction")[0].value);

            if (deduction > depositeamt) {
                jAlert('Please check Amount', 'Information Message', function (r) {
                });
                $("#txtdeduction")[0].value = "0";
                return;
            }

            $("#txtReturnAmt")[0].value = depositeamt - deduction;

         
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

      <input type="hidden" value="HOSTEL" class="pageHead"  />  
        <input type="hidden" id="hiddenBatchID" enableviewstate="true"/>
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel >> Refund Security Deposit Entry </span>
     

    <div class="header"style="padding-left:0px;color:White;font-family: Book Antiqua;">
    <center>
      <table id="table1">
        <tr>
            <td colspan="5" >
                <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    <span style=" font-family:Book Antiqua;">ADD</span></label>
                <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation">
                   <span style=" font-family:Book Antiqua;">UPDATE</span> </label>
            </td>
        </tr>
    </table></center>
    </div>

   <table style="width: 90%; font-family: Book Antiqua; " class="data-table" id="tableAddition" align="center"
        border="0">
        
         <tr>
                     <td  style="vertical-align: middle; text-align: right; width: 35%;">
              <%--  <td class="style1" style="padding-left: 20%">--%>
                    Student Code
                </td>
                <td class="style2">
               <%--     <input id="txtapplicant" class="form-control input-sm input-sm" />--%>
                   
                      <input id="txtapplicant" class="form-control input-sm" />
                    <%--    onblur="OnblurApplicant(this);" --%>
                </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtDate"/>
              </td>

           <td id="tdVisitorID" style="vertical-align: middle; text-align: right; width: 35%;" >
            Receipt No :
            </td>
             <td id="tdVisitorID2" style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled" text-align:"left;" />
            </td>

           </tr>

            <tr>

            <td align="right">
                    Student Name :
                </td>

                <td>
                    <input id="txtname" style="min-width: 200px;  class="form-control input-sm" disabled="disabled" />
                </td>

           <td align="right">
                    SurName :
                </td>
             <td style="vertical-align: middle; text-align: right;">
                    <input id="txtsurname" style="min-width: 200px;" class="form-control input-sm" disabled="disabled" />
                </td>
                 
                <td align="right">
                    Father Name :
                </td>
                <td>
                    <input id="txtfathername" style="min-width: 200px;" class="form-control input-sm" disabled="disabled" />
                </td>
                
            </tr>
            <tr>
               <td  style="vertical-align: middle; text-align: right; width: 35%;">
                </td>
                <td class="style2">
                </td>
            
               
                
            </tr>

             <tr>
              <td style="vertical-align: middle; text-align: right; width: 15%; " >
            Batch:
            </td>
            <td style="width:15%;">
                <input type="text" class="form-control input-sm" id="txtbatch" style="width:200px; text-align:left;
                    text-transform: uppercase;" readonly="readonly" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
              Class:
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

           
        </tr>

        <tr>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
               Room  No :
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtRoomNo" style="width:200px; text-align:left;
                    text-transform: uppercase;" disabled="disabled" />
                 <input type="text" readonly = "readonly" style="width: 250px; display:none;" id="txtRoomID" class = "form-control input-sm" />
            </td>
              <td style="vertical-align: middle; text-align: right; width: 15%;">
             Deposite Amount :
            </td>
            <td >
                <input type="text" class="form-control input-sm" id="txtFees" style="width:200px; text-align:left;
                    text-transform: uppercase;"  disabled="disabled" />
            </td>
                          <td style="vertical-align: middle; text-align: right; width: 35%;">
             Return Amt:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtReturnAmt" style="width:200px; text-align:left;" disabled="disabled"  />
              </td>
            
        </tr>
            <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
        Deduction
            </td>
            <td>
                <%--<input type="text" class="form-control input-sm" id="txtBalanceAmt" style="width: 200px; text-align:left;" />--%>
                <input type="text" class="form-control input-sm" value='0' onblur='CalculateFee();' id="txtdeduction" style="width: 200px; text-align:left; "   />
              </td>

            
           
           <td style="vertical-align: middle; text-align: right; width:35%;">
           Remark:          
           </td>
           <td>
           <input type="text" class="form-control input-sm" id="txtRemark" style="width: 200px; text-align:left;" onclick="OnBlurCalculation(this);" />
           </td>
           <td colspan="3" style="text-align: center;">
                <input type="checkbox" id="isSelected" checked="checked" />&nbsp;&nbsp;
                <label class="style1" for="isSelected">
                   InActive(Left)</label>
            </td>
         
                
           </tr>
        <tr>
            <td colspan="6" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnUpdate" value="UPDATE" />
                    <input class="btn btn-primary btn-sm" id="Button1" style="background:orange;" value="Display & Print" type="button"
                  onclick="ShowmodaldialogueBox();" style="width: 130px;" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 90%; font-family: Book Antiqua; " class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td style="color:Blue;">
                    Sr.No
                </td>
                <td style="color:Blue;">
                  Date
                </td>
                <td style="color:Blue;">
                Student Code
                </td>
                <td style="color:Blue;">
                   Room No
                </td>
                 <td style="color:Blue;">
                   Deposite Amt
                </td>
                <td style="color:Blue;">
               Return Amt
                </td>
                <td style="color:Blue;">
               Deduction
                </td>
                <td style="color:Blue;">
                Update
                </td>
              
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>
