<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="VendorMaster.aspx.cs" Inherits="Stock_VendorMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
        .even{background-color: #E5E4E2}
    </style>
 <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../Menus/StockMenu.aspx");
            //            $('#subHead').text('VENDOR MASTER');

            $('#btnUpdate').hide();


            $('#txtDate')[0].value = fngetDate();

            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            //            $("#txtDate").click(function () {
            //                return validateDate($("#txtDate")[0].value, "#txtDate");
            //            });
            //            $("#txtDate").blur(function () {

            //                if ($("#txtDate")[0].value != "")
            //                    return validateDate($("#txtDate")[0].value, "#txtDate");
            //                else
            //                    $("#txtDate").focus();
            //            });

            //$("#radioAddition").attr("checked", true);
            $("#radioUpdation").attr("checked", true);
            $("#txtVendorName").focus();

            if ($("#radioAddition").is(":checked")) {
                $("#tableAddition").show();
                $("#tableUpdation").hide();

                $("#btnSubmit").show();
                $("#btnUpdate").hide();
                $("#btnSubmit")[0].value = "SUBMIT";
                $("#txtVendorName").focus();
            }
            else {
                $('#wait').show();
                $("#tableAddition").hide();
                $("#tableUpdation").show();

                $("#btnSubmit").hide();
                $("#btnUpdate").show();

                DisplayVendorInformation();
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

            $("#radioUpdation").on("change", function () {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    $('#wait').show();
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();

                    DisplayVendorInformation();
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
                if ($("#txtVendorName").val() == "") {
                    jAlert('Enter Vendor Name.', 'Error Message', function (r) {
                        $("#txtVendorName").focus();
                    });
                    return;
                }
                else if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Date', 'Error Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtAddress").val() == "") {
                    jAlert('Enter Address', 'Error Message', function (r) {
                        $("#txtAddress").focus();
                    });
                    return;
                }
                else if ($("#txtContactNo").val() == "") {
                    jAlert('Enter Contact Number', 'Error Message', function (r) {
                        $("#txtContactNo").focus();
                    });
                    return;
                }
                else if ($("#txtEmail").val() == "") {
                    jAlert('Enter Email ID', 'Error Message', function (r) {
                        $("#txtEmail").focus();
                    });
                    return;
                }
                else if ($("#txtPurpose").val() == "") {
                    jAlert('Enter Purposse', 'Error Message', function (r) {
                        $("#txtPurpose").focus();
                    });
                    return;
                }
                else {
                    $.ajax({
                        type: "POST",
                        data: "{VendorName: '" + $("#txtVendorName").val() + "',Date: '" + $("#txtDate").val() + "',Address: '" + $("#txtAddress").val() + "',ContactNo: '" + $("#txtContactNo").val() + "',Email_ID: '" + $("#txtEmail").val() + "',Purpose: '" + $("#txtPurpose").val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ContactNAME: '" + $("#txtcontpers").val() + "'}",
                        url: "VendorMaster.aspx/InsertData",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "" && msg.d >= 1) {
                                jAlert('Vendor Details Inserted', 'Information Message', function (r) {
                                    $("#txtVendorName").focus();
                                    $("#btnSubmit").attr("disabled", true);
                                    btnClear();
                                });
                                return;
                            }
                            else {
                                jAlert('Vendor Details Not Inserted', 'Information Message', function (r) {
                                    $("#txtVendorName").focus();
                                    $("#btnSubmit").attr("disabled", false);
                                    btnClear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to add product type', 'Information Message', function (r) {
                                $("#txtVendorName").focus();
                            });
                            return;
                        }
                    });
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "VendorMaster.aspx/UpdateVendorInfo",
                    data: "{Date:'" + $("#txtDate").val() + "', Name: '" + $("#txtVendorName").val() + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContactNo").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  purpose: '" + $("#txtPurpose").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtVendorID").val() + "',ContactNAME: '" + $("#txtcontpers").val() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-1") {
                            debugger;
                            jAlert('Vendor Details Not Updated', 'Information Message', function (r) {
                                btnClear();
                            });
                            return;
                        }
                        else {
                            jAlert('Vendor Details Updated', 'Information Message', function (r) {

                                // btnClear();
                                $("#btnSubmit").show();
                                $("#btnUpdate").hide();
                                btnClear();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Vendor Details not updated', 'Error Message', function (r) {
                            $('#txtVendorName').focus();
                            btnClear();
                        });
                    }
                });
            });


        });

//          function validateDate(FromDate, FieldName) {
//            if (FromDate != "") {
//                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
//                if (filter.test(FromDate)) {
//                }
//                else {
//                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
//                        $(FieldName)[0].value = "";
//                        $(FieldName).focus();
//                    });
//                }
//            }
//        }

        function DisplayVendorInformation() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "VendorMaster.aspx/DisplayVendorInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#tableUpdation").find("tbody").empty();
                    $('#wait').hide();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr  class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + (obj.Vender_Name).toUpperCase() + "</td><td>" + (obj.Address).toUpperCase() + "</td><td>" + obj.Contact_No + "</td><td style=' text-transform: lowercase;'>" + (obj.Email_ID).toLowerCase() + "</td><td>" + (obj.Purpose).toUpperCase() + "</td><td>" + (obj.ContactPerson).toUpperCase() + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditVendor('" + obj.ID + "')>Edit</a></td><td><a href='javascript:void(0);' style='text-decoration: none; color:red' onclick=DeleteVendor('" + obj.ID + "')>Delete</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function EditVendor(ID) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditVendor2(ID);
                }
            });
        }
        function DeleteVendor(ID) {
            debugger;
            jConfirm('Delete?', 'Confirm Action', function (r) {
                if (r) {
                    DeleteVendor2(ID);
                }
            });
        }
        function DeleteVendor2(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Vendorid: '" + Id + "'}",
                url: "VendorMaster.aspx/DeleteVendorMaster",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "200") {
                        jAlert('Vendor Delete Successfully', 'Information Message', function (r) {
                            window.location.href = "VendorMaster.aspx";
                        });
                        return;
                    }
                    else {
                        jAlert('Error modifying vendor type', 'Information Message', function (r) {                           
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
        function EditVendor2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            $("#btnsubmit").val('Update');
            EditVendor3(ID);
        }
        function EditVendor3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "VendorMaster.aspx/EditVendor3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtVendorName").val(JSON.parse(msg.d)[0].Vender_Name);
                    $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
                    $("#txtContactNo").val(JSON.parse(msg.d)[0].Contact);
                    $("#txtEmail").val(JSON.parse(msg.d)[0].Email);
                    $("#txtPurpose").val(JSON.parse(msg.d)[0].Purpose);
                    $("#txtVendorID").val(JSON.parse(msg.d)[0].ID);
                    $("#txtcontpers").val(JSON.parse(msg.d)[0].contperson);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function btnClear() {
            $('#txtVendorName')[0].value = "";
            $('#txtDate')[0].value = "";
            $('#txtAddress')[0].value = "";
            $('#txtContactNo')[0].value = "";
            $('#txtEmail')[0].value = "";
            $('#txtPurpose')[0].value = "";
            $("#radioAddition").attr("checked", true);
            $('#txtcontpers')[0].value = "";
        }

    </script>
        <input type="hidden" value="STOCK" class="pageHead"  />
     <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      Stock >>Vendor Master </span>--%>
     <table style="width: 90%; color:White;" class="header" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="radioAddition"  class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    +CREATE</label>&nbsp;
                <input type="radio" value="2" style="display:none;" id="radioUpdation" checked="checked" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation"  style="display:none;">
                    UPDATE</label>
            </td>
        </tr>
    </table>
    <table style="width: 90%;" class="data-table" id="tableAddition" align="center"
        border="0">
        <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
               Vender Name :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtVendorName" style="width: 350px; text-align:left;
                    text-transform: uppercase;" />
                <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtVendorID" class = "form-control input-sm" />
            </td>
           <td style="vertical-align: middle; text-align: right; width: 35%;">
              Date :
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
               <%-- <input type="text" class="form-control input-sm" id="txtDate" style="width: 250px; text-align:left;"  placeholder="DD/MM/YYYY"  />--%>
              <input type="text" class="form-control input-sm" style="width: 107px;" id="txtDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>

         <tr>
            <td rowspan="3" style="vertical-align: middle; text-align: right; width: 35%;">
               Address:

            </td>
            <td rowspan="3">
               <%-- <input type="text" class="form-control input-sm" id="txtAddress" style="width: 250px;height:70px text-align:left;" />--%>
                <textarea id="txtAddress"  class="form-control input-sm" style="width: 350px;height:70px; text-align:left;" ></textarea>
              
            </td>

            </tr>
            <tr>
           <td style="vertical-align: middle; text-align: right; width: 35%;">
              Contact No.:
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtContactNo" maxlength="10" style="width: 250px; text-align:left;" />
              </td>
           </tr>

         <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
               Email :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text"  id="txtEmail" style="width: 250px; text-align:left " />
               
            </td>
            </tr>
            <tr>
           <td style="vertical-align: middle; text-align: right; width: 35%;">
            Purpose :
             <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtPurpose" style="width: 350px; text-align:left;" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
              Contact Person Name:
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
              <td>
                <input type="text" class="form-control input-sm" id="txtcontpers"  style="width: 250px; text-align:left;" />
              </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-danger" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 90%;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
                    Sr.No
                </td>
                <td>
                    Vendor Name
                </td>
                  <td>
                    Address
                </td>
                <td>
                    Contact No
                </td>
               
                <td>
                    Email ID
                </td>
                
                 <td>
                    Purpose
                </td>
                 <td>
                    Contact Person
                </td>
                <td>
                    Update
                </td>
              <td>
                    Delete
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

